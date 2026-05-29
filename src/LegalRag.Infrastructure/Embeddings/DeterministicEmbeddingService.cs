using System.Security.Cryptography;
using System.Text;
using LegalRag.Application.Abstractions;

namespace LegalRag.Infrastructure.Embeddings;

/// <summary>
/// Hash-based local embedding adapter (no external API key required).
/// Similar token bags produce correlated vectors so cosine ranking is meaningful.
/// </summary>
public sealed class DeterministicEmbeddingService : IEmbeddingService
{
    public const int DefaultDimensions = 64;

    public DeterministicEmbeddingService(int dimensions = DefaultDimensions)
    {
        if (dimensions < 8)
        {
            throw new ArgumentOutOfRangeException(nameof(dimensions), "Dimensions must be at least 8.");
        }

        Dimensions = dimensions;
    }

    public int Dimensions { get; }

    public Task<float[]> EmbedAsync(string text, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(Embed(text));
    }

    public Task<IReadOnlyList<float[]>> EmbedBatchAsync(
        IReadOnlyList<string> texts,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(texts);
        cancellationToken.ThrowIfCancellationRequested();

        IReadOnlyList<float[]> vectors = texts.Select(Embed).ToList();
        return Task.FromResult(vectors);
    }

    public float[] Embed(string text)
    {
        var vector = new float[Dimensions];
        if (string.IsNullOrWhiteSpace(text))
        {
            return vector;
        }

        var tokens = Tokenize(text);
        foreach (var token in tokens)
        {
            var hash = SHA256.HashData(Encoding.UTF8.GetBytes(token));
            for (var i = 0; i < Dimensions; i++)
            {
                var b = hash[i % hash.Length];
                var signed = (b / 255f) * 2f - 1f;
                vector[i] += signed;
            }

            // Secondary feature: character n-grams stabilize short legal phrases.
            if (token.Length >= 3)
            {
                var trigram = token[..3];
                var triHash = SHA256.HashData(Encoding.UTF8.GetBytes("tg:" + trigram));
                for (var i = 0; i < Dimensions; i++)
                {
                    vector[i] += ((triHash[i % triHash.Length] / 255f) * 2f - 1f) * 0.35f;
                }
            }
        }

        Normalize(vector);
        return vector;
    }

    private static IEnumerable<string> Tokenize(string text)
    {
        var buffer = new StringBuilder();
        foreach (var ch in text.ToLowerInvariant())
        {
            if (char.IsLetterOrDigit(ch))
            {
                buffer.Append(ch);
                continue;
            }

            if (buffer.Length > 0)
            {
                yield return buffer.ToString();
                buffer.Clear();
            }
        }

        if (buffer.Length > 0)
        {
            yield return buffer.ToString();
        }
    }

    private static void Normalize(float[] vector)
    {
        double sumSquares = 0;
        for (var i = 0; i < vector.Length; i++)
        {
            sumSquares += vector[i] * vector[i];
        }

        if (sumSquares <= 0)
        {
            return;
        }

        var norm = (float)Math.Sqrt(sumSquares);
        for (var i = 0; i < vector.Length; i++)
        {
            vector[i] /= norm;
        }
    }
}
