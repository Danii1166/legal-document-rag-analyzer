using LegalRag.Domain.Entities;
using LegalRag.Domain.ValueObjects;

namespace LegalRag.Application.Abstractions;

public interface IDocumentStore
{
    Task AddSectionsAsync(IReadOnlyList<DocumentSection> sections, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<DocumentSection>> GetSectionsByMatterAsync(
        MatterId matterId,
        CancellationToken cancellationToken = default);

    Task<DocumentSection?> GetSectionAsync(Guid sectionId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<MatterId>> ListMattersAsync(CancellationToken cancellationToken = default);
}
