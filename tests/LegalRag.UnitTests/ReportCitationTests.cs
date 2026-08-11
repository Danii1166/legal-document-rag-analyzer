using Xunit;
using LegalRag.Application.Commands.GenerateReport;
using LegalRag.Infrastructure.Embeddings;
using LegalRag.Infrastructure.Persistence;
using LegalRag.Infrastructure.Reports;

namespace LegalRag.UnitTests;

public sealed class ReportCitationTests
{
    [Fact]
    public async Task GenerateReport_IncludesCitations_FromRetrievedSections()
    {
        var embeddings = new DeterministicEmbeddingService();
        var store = new InMemoryDocumentStore(embeddings);
        var generator = new TemplateReportGenerator(embeddings);
        var handler = new GenerateReportHandler(store, embeddings, generator);

        var result = await handler.HandleAsync(new GenerateReportCommand(
            InMemoryDocumentStore.SampleMatterId.ToString(),
            "Buyer defaulted on payment after notice; we seek liquidated damages under the agreement.",
            TopK: 3));

        Assert.True(result.IsSuccess);
        var report = result.Value!;
        Assert.NotEmpty(report.Citations);
        Assert.All(report.Citations, c =>
        {
            Assert.False(c.SectionId == Guid.Empty);
            Assert.False(string.IsNullOrWhiteSpace(c.Marker));
            Assert.Contains(c.Marker, report.Body, StringComparison.Ordinal);
        });

        var sectionIds = (await store.GetSectionsByMatterAsync(InMemoryDocumentStore.SampleMatterId))
            .Select(s => s.Id)
            .ToHashSet();

        Assert.All(report.Citations, c => Assert.Contains(c.SectionId, sectionIds));
    }

    [Fact]
    public async Task GenerateReport_Fails_WhenClaimSummaryMissing()
    {
        var embeddings = new DeterministicEmbeddingService();
        var store = new InMemoryDocumentStore(embeddings);
        var handler = new GenerateReportHandler(store, embeddings, new TemplateReportGenerator(embeddings));

        var result = await handler.HandleAsync(new GenerateReportCommand(
            InMemoryDocumentStore.SampleMatterId.ToString(),
            "  ",
            TopK: 2));

        Assert.True(result.IsFailure);
        Assert.Contains("Claim summary", result.Error, StringComparison.OrdinalIgnoreCase);
    }
}
