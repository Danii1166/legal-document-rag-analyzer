using LegalRag.Domain.Entities;
using LegalRag.Domain.ValueObjects;

namespace LegalRag.Application.Abstractions;

public interface IReportGenerator
{
    Task<GeneratedReport> GenerateDemandLetterAsync(
        MatterId matterId,
        string claimSummary,
        IReadOnlyList<DocumentSection> supportingSections,
        CancellationToken cancellationToken = default);
}
