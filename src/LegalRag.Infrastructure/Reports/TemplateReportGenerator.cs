using System.Text;
using LegalRag.Application.Abstractions;
using LegalRag.Application.Common;
using LegalRag.Domain.Entities;
using LegalRag.Domain.ValueObjects;

namespace LegalRag.Infrastructure.Reports;

public sealed class TemplateReportGenerator : IReportGenerator
{
    private readonly IEmbeddingService _embeddingService;

    public TemplateReportGenerator(IEmbeddingService embeddingService)
    {
        _embeddingService = embeddingService;
    }

    public async Task<GeneratedReport> GenerateDemandLetterAsync(
        MatterId matterId,
        string claimSummary,
        IReadOnlyList<DocumentSection> supportingSections,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(claimSummary);
        ArgumentNullException.ThrowIfNull(supportingSections);

        if (supportingSections.Count == 0)
        {
            throw new ArgumentException("Supporting sections are required.", nameof(supportingSections));
        }

        var claimVector = await _embeddingService.EmbedAsync(claimSummary, cancellationToken);
        var citations = new List<Citation>();
        var body = new StringBuilder();

        body.AppendLine("DEMAND LETTER — DRAFT FOR REVIEW");
        body.AppendLine($"Matter: {matterId}");
        body.AppendLine($"Prepared: {DateTimeOffset.UtcNow:yyyy-MM-dd} UTC");
        body.AppendLine();
        body.AppendLine("I. Statement of Claim");
        body.AppendLine(claimSummary.Trim());
        body.AppendLine();
        body.AppendLine("II. Factual Grounds Supported by the Record");

        foreach (var section in supportingSections)
        {
            // Cosine can be negative; citation relevance is displayed on a 0..1 scale.
            var score = Math.Clamp(VectorMath.CosineSimilarity(claimVector, section.Embedding), 0d, 1d);
            var quote = section.Excerpt(180);
            var citation = new Citation(
                section.Id,
                section.Title,
                quote,
                score,
                section.SourceDocument);

            citations.Add(citation);
            body.AppendLine(
                $"• {citation.Marker}: \"{quote}\" (source: {section.SourceDocument}).");
        }

        body.AppendLine();
        body.AppendLine("III. Demand");
        body.AppendLine(
            "Based on the cited record, we demand that the opposing party cure the breach, " +
            "compensate documented damages, and confirm written compliance within fourteen (14) days.");
        body.AppendLine();
        body.AppendLine("IV. Citation Index");
        foreach (var citation in citations)
        {
            body.AppendLine(
                $"{citation.Marker} — relevance {citation.RelevanceScore:0.000} — {citation.SourceDocument}");
        }

        return GeneratedReport.Create(
            matterId,
            "Demand Letter Draft",
            body.ToString(),
            citations);
    }
}
