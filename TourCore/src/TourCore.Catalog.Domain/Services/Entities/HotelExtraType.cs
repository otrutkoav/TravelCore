using TourCore.Domain.Common.Exceptions;
using TourCore.Shared.Primitives;

namespace TourCore.Domain.Services.Entities;

public sealed class HotelExtraType : AuditableEntity
{
    public const int NameLength = 200;
    public const int CodeLength = 50;
    public string Name
    {
        get; private set;
    }
    public string NameEn
    {
        get; private set;
    }
    public string Code
    {
        get; private set;
    }
    public bool IsDisabled
    {
        get; private set;
    }
    public long Revision
    {
        get; private set;
    }

    private HotelExtraType()
    {
    }

    public HotelExtraType(string name, string nameEn, string code, bool disabled, DateTime now)
    {
        Apply(name, nameEn, code, disabled);
        Revision = 1;
        SetCreated(now);
    }

    public void Update(string name, string nameEn, string code, bool disabled, DateTime now)
    {
        Apply(name, nameEn, code, disabled);
        Revision = checked(Revision + 1);
        SetUpdated(now);
    }

    private void Apply(string name, string nameEn, string code, bool disabled)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Trim().Length > NameLength
            || nameEn?.Trim().Length > NameLength || code?.Trim().Length > CodeLength)
            throw new DomainException("Invalid hotel extra type.");

        Name = name.Trim();
        NameEn = string.IsNullOrWhiteSpace(nameEn) ? null : nameEn.Trim();
        Code = string.IsNullOrWhiteSpace(code) ? null : code.Trim().ToUpperInvariant();
        IsDisabled = disabled;
    }
}
