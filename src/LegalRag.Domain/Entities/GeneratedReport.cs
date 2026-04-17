using LegalRag.Domain.ValueObjects;

namespace LegalRag.Domain.Entities;

public sealed class GeneratedReport
{
    private readonly List<Citation> _citations;

    private GeneratedReport(
        Guid id,
        MatterId matterId,
        string title,
        string body,
        IEnumerable<Citation> citations,
        DateTimeOffset generatedAtUtc)
    {
        Id = id;
        MatterId = matterId;
        Title = title;
        Body = body;
        _citations = citations.ToList();
        GeneratedAtUtc = generatedAtUtc;
    }

    public Guid Id { get; }
    public MatterId MatterId { get; }
    public string Title { get; }
    public string Body { get; }
    public IReadOnlyList<Citation> Citations => _citations;
    public DateTimeOffset GeneratedAtUtc { get; }

    public static GeneratedReport Create(
        MatterId matterId,
        string title,
        string body,
        IEnumerable<Citation> citations)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentException.ThrowIfNullOrWhiteSpace(body);
        ArgumentNullException.ThrowIfNull(citations);

        var citationList = citations.ToList();
        if (citationList.Count == 0)
        {
            throw new ArgumentException("A report must cite at least one source section.", nameof(citations));
        }

        return new GeneratedReport(
            Guid.NewGuid(),
            matterId,
            title.Trim(),
            body.Trim(),
            citationList,
            DateTimeOffset.UtcNow);
    }

    public bool CitesSection(Guid sectionId) =>
        _citations.Any(c => c.SectionId == sectionId);
}
