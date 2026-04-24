using LegalRag.Domain.ValueObjects;

namespace LegalRag.Application.Models;

public sealed record MatterSummary(MatterId MatterId, int SectionCount, string DisplayName);
