using TourCore.Domain.Common.Exceptions;

namespace TourCore.Domain.Partners.Entities;

/// <summary>Реквизиты карточки и полный набор деловых ролей.</summary>
public sealed record PartnerDetails(
    string Name,
    string NameEn,
    string FullName,
    string Code,
    int? CityId,
    int? GroupId,
    bool IsDisabled,
    IReadOnlyCollection<string> RoleCodes)
{
    public const int NameLength = 200;
    public const int FullNameLength = 500;
    public const int CodeLength = 50;

    internal static string RequiredName(string value)
    {
        return Optional(value, NameLength) ?? throw new DomainException("Name is required.");
    }

    internal static string Optional(string value, int limit)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        var trimmed = value.Trim();
        if (trimmed.Length > limit)
            throw new DomainException("Value exceeds the allowed length.");

        return trimmed;
    }
}
