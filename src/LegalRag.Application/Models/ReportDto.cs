using LegalRag.Domain.ValueObjects;

namespace LegalRag.Application.Models;

public sealed record ReportDto(
    Guid ReportId,
    MatterId MatterId,
    string Title,
    string Body,
    IReadOnlyList<CitationDto> Citations,
    DateTimeOffset GeneratedAtUtc);

public sealed record CitationDto(
    Guid SectionId,
    string SectionTitle,
    string Quote,
    double RelevanceScore,
    string SourceDocument,
    string Marker);
