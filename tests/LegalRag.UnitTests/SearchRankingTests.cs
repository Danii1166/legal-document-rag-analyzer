using Xunit;
using LegalRag.Application.Common;
using LegalRag.Application.Queries.SearchSections;
using LegalRag.Domain.Entities;
using LegalRag.Infrastructure.Embeddings;
using LegalRag.Infrastructure.Persistence;

namespace LegalRag.UnitTests;

public sealed class SearchRankingTests
{
    [Fact]
    public async Task Search_RanksLiquidatedDamagesSectionHighest_ForDamagesQuery()
    {
        var embeddings = new DeterministicEmbeddingService();
        var store = new InMemoryDocumentStore(embeddings);
        var handler = new SearchSectionsHandler(store, embeddings);

        var result = await handler.HandleAsync(new SearchSectionsQuery(
            InMemoryDocumentStore.SampleMatterId.ToString(),
            "liquidated damages unpaid balance attorneys fees",
            TopK: 3));

        Assert.True(result.IsSuccess);
        Assert.NotEmpty(result.Value!);
        Assert.Contains("Liquidated Damages", result.Value![0].Title, StringComparison.OrdinalIgnoreCase);
        Assert.True(result.Value[0].Score >= result.Value.Last().Score);
    }

    [Fact]
    public void CosineSimilarity_IsHigher_ForMatchingTokenBags()
    {
        var embeddings = new DeterministicEmbeddingService();
        var payment = embeddings.Embed("payment obligations purchase price material breach");
        var notice = embeddings.Embed("written notice cure period electronic delivery");
        var query = embeddings.Embed("buyer failed payment purchase price breach");

        var paymentScore = VectorMath.CosineSimilarity(query, payment);
        var noticeScore = VectorMath.CosineSimilarity(query, notice);

        Assert.True(paymentScore > noticeScore);
    }

    [Fact]
    public void RankByCosineSimilarity_OrdersByScoreDescending()
    {
        var embeddings = new DeterministicEmbeddingService();
        var matter = InMemoryDocumentStore.SampleMatterId;

        var strong = DocumentSection.Create(
            matter,
            "Payment Default",
            "failure to tender payment liquidated damages unpaid balance",
            "seed.docx",
            1,
            embeddings.Embed("failure to tender payment liquidated damages unpaid balance"));

        var weak = DocumentSection.Create(
            matter,
            "Venue Clause",
            "exclusive venue lies in Delaware Chancery Court",
            "seed.docx",
            2,
            embeddings.Embed("exclusive venue lies in Delaware Chancery Court"));

        var query = embeddings.Embed("payment liquidated damages");
        var ranked = SearchSectionsHandler.RankByCosineSimilarity([strong, weak], query);

        Assert.Equal(strong.Id, ranked[0].Section.Id);
        Assert.True(ranked[0].Score > ranked[1].Score);
    }
}
