namespace LegalRag.Domain.ValueObjects;

public readonly record struct MatterId(Guid Value) : IEquatable<MatterId>
{
    public static MatterId New() => new(Guid.NewGuid());

    public static MatterId Parse(string value)
    {
        if (!Guid.TryParse(value, out var guid) || guid == Guid.Empty)
        {
            throw new ArgumentException("Matter id must be a non-empty GUID.", nameof(value));
        }

        return new MatterId(guid);
    }

    public static bool TryParse(string? value, out MatterId matterId)
    {
        matterId = default;
        if (string.IsNullOrWhiteSpace(value) || !Guid.TryParse(value, out var guid) || guid == Guid.Empty)
        {
            return false;
        }

        matterId = new MatterId(guid);
        return true;
    }

    public override string ToString() => Value.ToString("D");
}
