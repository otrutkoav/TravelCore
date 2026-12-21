using TourCore.Shared.Primitives;

namespace TourCore.Domain.Partners.Entities;

/// <summary>Группа справочника без влияния на роли и условия продаж.</summary>
public sealed class PartnerGroup : AuditableEntity
{
    public long Revision { get; private set; }
    public string Name { get; private set; }
    public string NameEn { get; private set; }
    public bool IsDisabled { get; private set; }

    private PartnerGroup()
    {
    }

    public PartnerGroup(string name, string nameEn, bool isDisabled, DateTime createdAt)
    {
        Apply(name, nameEn, isDisabled);
        Revision = 1;
        SetCreated(createdAt);
    }

    public void Update(string name, string nameEn, bool isDisabled, DateTime updatedAt)
    {
        Apply(name, nameEn, isDisabled);
        Revision = checked(Revision + 1);
        SetUpdated(updatedAt);
    }

    private void Apply(string name, string nameEn, bool isDisabled)
    {
        var normalizedName = PartnerDetails.RequiredName(name);
        NameEn = PartnerDetails.Optional(nameEn, PartnerDetails.NameLength);
        Name = normalizedName;
        IsDisabled = isDisabled;
    }
}
