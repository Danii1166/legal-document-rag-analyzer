using LegalRag.Application.Abstractions;
using LegalRag.Application.Common;
using LegalRag.Application.Models;

namespace LegalRag.Application.Queries.ListMatters;

public sealed class ListMattersHandler
{
    private readonly IDocumentStore _documentStore;

    public ListMattersHandler(IDocumentStore documentStore)
    {
        _documentStore = documentStore;
    }

    public async Task<Result<IReadOnlyList<MatterSummary>>> HandleAsync(
        CancellationToken cancellationToken = default)
    {
        var matters = await _documentStore.ListMattersAsync(cancellationToken);
        var summaries = new List<MatterSummary>();

        foreach (var matterId in matters)
        {
            var sections = await _documentStore.GetSectionsByMatterAsync(matterId, cancellationToken);
            var display = sections
                .Select(s => s.SourceDocument)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(x => x)
                .FirstOrDefault() ?? matterId.ToString();

            summaries.Add(new MatterSummary(matterId, sections.Count, display));
        }

        return Result<IReadOnlyList<MatterSummary>>.Success(
            summaries.OrderBy(s => s.DisplayName).ToList());
    }
}
