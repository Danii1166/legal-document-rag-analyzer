using System.Collections.Concurrent;
using LegalRag.Application.Abstractions;
using LegalRag.Domain.Entities;
using LegalRag.Domain.ValueObjects;
using LegalRag.Infrastructure.Embeddings;

namespace LegalRag.Infrastructure.Persistence;

public sealed class InMemoryDocumentStore : IDocumentStore
{
    public static readonly MatterId SampleMatterId =
        MatterId.Parse("3f2a9c1e-7b84-4d6a-9e21-8c0f5a4b1d90");

    private readonly ConcurrentDictionary<Guid, DocumentSection> _sections = new();
    private readonly DeterministicEmbeddingService _embeddings;

    public InMemoryDocumentStore(DeterministicEmbeddingService? embeddings = null)
    {
        _embeddings = embeddings ?? new DeterministicEmbeddingService();
        Seed();
    }

    public Task AddSectionsAsync(
        IReadOnlyList<DocumentSection> sections,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(sections);
        cancellationToken.ThrowIfCancellationRequested();

        foreach (var section in sections)
        {
            _sections[section.Id] = section;
        }

        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<DocumentSection>> GetSectionsByMatterAsync(
        MatterId matterId,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        IReadOnlyList<DocumentSection> result = _sections.Values
            .Where(s => s.MatterId.Equals(matterId))
            .OrderBy(s => s.Ordinal)
            .ToList();

        return Task.FromResult(result);
    }

    public Task<DocumentSection?> GetSectionAsync(
        Guid sectionId,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        _sections.TryGetValue(sectionId, out var section);
        return Task.FromResult(section);
    }

    public Task<IReadOnlyList<MatterId>> ListMattersAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        IReadOnlyList<MatterId> matters = _sections.Values
            .Select(s => s.MatterId)
            .Distinct()
            .OrderBy(m => m.ToString())
            .ToList();

        return Task.FromResult(matters);
    }

    private void Seed()
    {
        var samples = new[]
        {
            (
                Id: Guid.Parse("11111111-1111-4111-8111-111111111111"),
                Title: "§2.1 Payment Obligations",
                Content:
                    "Buyer shall remit the purchase price of two hundred fifty thousand dollars ($250,000) " +
                    "within thirty (30) days of the Closing Date. Failure to tender payment constitutes a " +
                    "material breach entitling Seller to accelerate remaining obligations and pursue " +
                    "liquidated damages as set forth in §7.3.",
                Source: "Asset Purchase Agreement — Meridian Devices",
                Ordinal: 1
            ),
            (
                Id: Guid.Parse("22222222-2222-4222-8222-222222222222"),
                Title: "§4.2 Notice of Default",
                Content:
                    "Prior to exercising remedies, the non-breaching party shall deliver written notice " +
                    "describing the alleged default with reasonable particularity and afford a cure period " +
                    "of ten (10) business days. Notices are effective upon confirmed electronic delivery " +
                    "to the addresses listed in Exhibit C.",
                Source: "Asset Purchase Agreement — Meridian Devices",
                Ordinal: 2
            ),
            (
                Id: Guid.Parse("33333333-3333-4333-8333-333333333333"),
                Title: "§7.3 Liquidated Damages",
                Content:
                    "If Buyer defaults on payment after notice and the cure period expires, Seller may " +
                    "recover liquidated damages equal to fifteen percent (15%) of the unpaid balance, " +
                    "plus reasonable attorneys' fees. The parties stipulate that such amount is a genuine " +
                    "pre-estimate of harm and not a penalty.",
                Source: "Asset Purchase Agreement — Meridian Devices",
                Ordinal: 3
            )
        };

        foreach (var sample in samples)
        {
            var embedding = _embeddings.Embed($"{sample.Title}\n{sample.Content}");
            var section = DocumentSection.Restore(
                sample.Id,
                SampleMatterId,
                sample.Title,
                sample.Content,
                sample.Source,
                sample.Ordinal,
                embedding);

            _sections[section.Id] = section;
        }
    }
}
