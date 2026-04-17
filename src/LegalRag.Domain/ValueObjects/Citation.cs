namespace LegalRag.Domain.ValueObjects;

public sealed class Citation : IEquatable<Citation>
{
    public Citation(Guid sectionId, string sectionTitle, string quote, double relevanceScore, string sourceDocument)
    {
        if (sectionId == Guid.Empty)
        {
            throw new ArgumentException("Section id is required.", nameof(sectionId));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(sectionTitle);
        ArgumentException.ThrowIfNullOrWhiteSpace(quote);
        ArgumentException.ThrowIfNullOrWhiteSpace(sourceDocument);
        ArgumentOutOfRangeException.ThrowIfNegative(relevanceScore);

        SectionId = sectionId;
        SectionTitle = sectionTitle.Trim();
        Quote = quote.Trim();
        RelevanceScore = Math.Clamp(relevanceScore, 0d, 1d);
        SourceDocument = sourceDocument.Trim();
    }

    public Guid SectionId { get; }
    public string SectionTitle { get; }
    public string Quote { get; }
    public double RelevanceScore { get; }
    public string SourceDocument { get; }

    public string Marker => $"[{SectionTitle}]";

    public bool Equals(Citation? other) =>
        other is not null &&
        SectionId == other.SectionId &&
        string.Equals(Quote, other.Quote, StringComparison.Ordinal);

    public override bool Equals(object? obj) => Equals(obj as Citation);

    public override int GetHashCode() => HashCode.Combine(SectionId, Quote);
}
