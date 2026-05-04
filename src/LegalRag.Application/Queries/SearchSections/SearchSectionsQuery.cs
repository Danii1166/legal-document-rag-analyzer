using LegalRag.Application.Abstractions;
using LegalRag.Application.Common;
using LegalRag.Application.Models;
using LegalRag.Domain.Entities;
using LegalRag.Domain.ValueObjects;

namespace LegalRag.Application.Queries.SearchSections;

public sealed record SearchSectionsQuery(string MatterId, string Query, int TopK = 5);

public sealed class SearchSectionsHandler
{
    private readonly IDocumentStore _documentStore;
    private readonly IEmbeddingService _embeddingService;

    public SearchSectionsHandler(IDocumentStore documentStore, IEmbeddingService embeddingService)
    {
        _documentStore = documentStore;
        _embeddingService = embeddingService;
    }

    public async Task<Result<IReadOnlyList<SearchHit>>> HandleAsync(
        SearchSectionsQuery query,
        CancellationToken cancellationToken = default)
    {
        if (!MatterId.TryParse(query.MatterId, out var matterId))
        {
            return Result<IReadOnlyList<SearchHit>>.Failure("Matter id must be a valid non-empty GUID.");
        }

        if (string.IsNullOrWhiteSpace(query.Query))
        {
            return Result<IReadOnlyList<SearchHit>>.Failure("Search query is required.");
        }

        var topK = Math.Clamp(query.TopK, 1, 25);
        var sections = await _documentStore.GetSectionsByMatterAsync(matterId, cancellationToken);
        if (sections.Count == 0)
        {
            return Result<IReadOnlyList<SearchHit>>.Failure($"No sections found for matter {matterId}.");
        }

        var queryVector = await _embeddingService.EmbedAsync(query.Query, cancellationToken);
        var ranked = RankByCosineSimilarity(sections, queryVector)
            .Take(topK)
            .Select(x => new SearchHit(
                x.Section.Id,
                x.Section.Title,
                x.Section.Excerpt(),
                x.Section.SourceDocument,
                x.Section.Ordinal,
                Math.Round(x.Score, 4)))
            .ToList();

        return Result<IReadOnlyList<SearchHit>>.Success(ranked);
    }

    public static IReadOnlyList<(DocumentSection Section, double Score)> RankByCosineSimilarity(
        IReadOnlyList<DocumentSection> sections,
        float[] queryVector)
    {
        return sections
            .Select(section => (Section: section, Score: Math.Clamp(VectorMath.CosineSimilarity(queryVector, section.Embedding), 0d, 1d)))
            .OrderByDescending(x => x.Score)
            .ThenBy(x => x.Section.Ordinal)
            .ToList();
    }
}
