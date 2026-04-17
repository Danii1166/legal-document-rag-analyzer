using LegalRag.Domain.ValueObjects;

namespace LegalRag.Domain.Entities;

public sealed class DocumentSection
{
    private DocumentSection(
        Guid id,
        MatterId matterId,
        string title,
        string content,
        string sourceDocument,
        int ordinal,
        float[] embedding)
    {
        Id = id;
        MatterId = matterId;
        Title = title;
        Content = content;
        SourceDocument = sourceDocument;
        Ordinal = ordinal;
        Embedding = embedding;
    }

    public Guid Id { get; }
    public MatterId MatterId { get; }
    public string Title { get; }
    public string Content { get; }
    public string SourceDocument { get; }
    public int Ordinal { get; }
    public float[] Embedding { get; private set; }

    public static DocumentSection Create(
        MatterId matterId,
        string title,
        string content,
        string sourceDocument,
        int ordinal,
        float[]? embedding = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentException.ThrowIfNullOrWhiteSpace(content);
        ArgumentException.ThrowIfNullOrWhiteSpace(sourceDocument);
        ArgumentOutOfRangeException.ThrowIfNegative(ordinal);

        return new DocumentSection(
            Guid.NewGuid(),
            matterId,
            title.Trim(),
            content.Trim(),
            sourceDocument.Trim(),
            ordinal,
            embedding ?? Array.Empty<float>());
    }

    public static DocumentSection Restore(
        Guid id,
        MatterId matterId,
        string title,
        string content,
        string sourceDocument,
        int ordinal,
        float[] embedding)
    {
        return new DocumentSection(id, matterId, title, content, sourceDocument, ordinal, embedding);
    }

    public void AssignEmbedding(float[] embedding)
    {
        ArgumentNullException.ThrowIfNull(embedding);
        if (embedding.Length == 0)
        {
            throw new ArgumentException("Embedding vector cannot be empty.", nameof(embedding));
        }

        Embedding = embedding;
    }

    public string Excerpt(int maxLength = 220)
    {
        if (Content.Length <= maxLength)
        {
            return Content;
        }

        var slice = Content[..maxLength];
        var lastSpace = slice.LastIndexOf(' ');
        return lastSpace > 40 ? slice[..lastSpace] + "…" : slice + "…";
    }
}
