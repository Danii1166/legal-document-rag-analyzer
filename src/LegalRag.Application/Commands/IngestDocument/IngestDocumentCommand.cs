using LegalRag.Application.Abstractions;
using LegalRag.Application.Common;
using LegalRag.Domain.Entities;
using LegalRag.Domain.ValueObjects;

namespace LegalRag.Application.Commands.IngestDocument;

public sealed record IngestDocumentCommand(
    string MatterId,
    string SourceDocument,
    IReadOnlyList<IngestSectionInput> Sections);

public sealed record IngestSectionInput(string Title, string Content, int Ordinal);

public sealed class IngestDocumentHandler
{
    private readonly IDocumentStore _documentStore;
    private readonly IEmbeddingService _embeddingService;

    public IngestDocumentHandler(IDocumentStore documentStore, IEmbeddingService embeddingService)
    {
        _documentStore = documentStore;
        _embeddingService = embeddingService;
    }

    public async Task<Result<IngestDocumentResponse>> HandleAsync(
        IngestDocumentCommand command,
        CancellationToken cancellationToken = default)
    {
        if (!MatterId.TryParse(command.MatterId, out var matterId))
        {
            return Result<IngestDocumentResponse>.Failure("Matter id must be a valid non-empty GUID.");
        }

        if (string.IsNullOrWhiteSpace(command.SourceDocument))
        {
            return Result<IngestDocumentResponse>.Failure("Source document name is required.");
        }

        if (command.Sections is null || command.Sections.Count == 0)
        {
            return Result<IngestDocumentResponse>.Failure("At least one section is required for ingest.");
        }

        var texts = command.Sections.Select(s => $"{s.Title}\n{s.Content}").ToList();
        var embeddings = await _embeddingService.EmbedBatchAsync(texts, cancellationToken);

        var sections = new List<DocumentSection>(command.Sections.Count);
        for (var i = 0; i < command.Sections.Count; i++)
        {
            var input = command.Sections[i];
            if (string.IsNullOrWhiteSpace(input.Title) || string.IsNullOrWhiteSpace(input.Content))
            {
                return Result<IngestDocumentResponse>.Failure($"Section at index {i} is missing title or content.");
            }

            var section = DocumentSection.Create(
                matterId,
                input.Title,
                input.Content,
                command.SourceDocument,
                input.Ordinal,
                embeddings[i]);

            sections.Add(section);
        }

        await _documentStore.AddSectionsAsync(sections, cancellationToken);

        return Result<IngestDocumentResponse>.Success(
            new IngestDocumentResponse(matterId.ToString(), sections.Select(s => s.Id).ToList()));
    }
}

public sealed record IngestDocumentResponse(string MatterId, IReadOnlyList<Guid> SectionIds);
