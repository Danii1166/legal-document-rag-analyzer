using LegalRag.Application.Abstractions;
using LegalRag.Application.Common;
using LegalRag.Application.Models;
using LegalRag.Application.Queries.SearchSections;
using LegalRag.Domain.ValueObjects;

namespace LegalRag.Application.Commands.GenerateReport;

public sealed record GenerateReportCommand(string MatterId, string ClaimSummary, int TopK = 4);

public sealed class GenerateReportHandler
{
    private readonly IDocumentStore _documentStore;
    private readonly IEmbeddingService _embeddingService;
    private readonly IReportGenerator _reportGenerator;

    public GenerateReportHandler(
        IDocumentStore documentStore,
        IEmbeddingService embeddingService,
        IReportGenerator reportGenerator)
    {
        _documentStore = documentStore;
        _embeddingService = embeddingService;
        _reportGenerator = reportGenerator;
    }

    public async Task<Result<ReportDto>> HandleAsync(
        GenerateReportCommand command,
        CancellationToken cancellationToken = default)
    {
        if (!MatterId.TryParse(command.MatterId, out var matterId))
        {
            return Result<ReportDto>.Failure("Matter id must be a valid non-empty GUID.");
        }

        if (string.IsNullOrWhiteSpace(command.ClaimSummary))
        {
            return Result<ReportDto>.Failure("Claim summary is required to draft a demand letter.");
        }

        var sections = await _documentStore.GetSectionsByMatterAsync(matterId, cancellationToken);
        if (sections.Count == 0)
        {
            return Result<ReportDto>.Failure($"No sections found for matter {matterId}.");
        }

        var queryVector = await _embeddingService.EmbedAsync(command.ClaimSummary, cancellationToken);
        var topK = Math.Clamp(command.TopK, 1, 10);
        var supporting = SearchSectionsHandler.RankByCosineSimilarity(sections, queryVector)
            .Take(topK)
            .Select(x => x.Section)
            .ToList();

        var report = await _reportGenerator.GenerateDemandLetterAsync(
            matterId,
            command.ClaimSummary.Trim(),
            supporting,
            cancellationToken);

        var dto = new ReportDto(
            report.Id,
            report.MatterId,
            report.Title,
            report.Body,
            report.Citations.Select(c => new CitationDto(
                c.SectionId,
                c.SectionTitle,
                c.Quote,
                c.RelevanceScore,
                c.SourceDocument,
                c.Marker)).ToList(),
            report.GeneratedAtUtc);

        return Result<ReportDto>.Success(dto);
    }
}
