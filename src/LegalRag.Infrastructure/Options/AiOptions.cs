namespace LegalRag.Infrastructure.Options;

public sealed class AiOptions
{
    public const string SectionName = "Ai";

    public string Provider { get; set; } = "DeterministicLocal";

    public string? ApiKey { get; set; }

    public string Model { get; set; } = "local-hash-v1";
}
