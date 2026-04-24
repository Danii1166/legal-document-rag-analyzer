namespace LegalRag.Application.Models;

public sealed record SearchHit(
    Guid SectionId,
    string Title,
    string Excerpt,
    string SourceDocument,
    int Ordinal,
    double Score);
