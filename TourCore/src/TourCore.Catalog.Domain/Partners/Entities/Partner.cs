using TourCore.Domain.Common.Exceptions;
using TourCore.Domain.Geography.Entities;
using TourCore.Shared.Primitives;

namespace TourCore.Domain.Partners.Entities;

/// <summary>Контрагент с общими реквизитами для всех деловых ролей.</summary>
public sealed class Partner : AuditableEntity
{
    private readonly List<PartnerRole> _roles = [];

    public long Revision { get; private set; }
    public string Name { get; private set; }
    public string NameEn { get; private set; }
    public string FullName { get; private set; }
    public string Code { get; private set; }
    public int? CityId { get; private set; }
    public City City { get; private set; }
    public int? GroupId { get; private set; }
    public PartnerGroup Group { get; private set; }
    public bool IsDisabled { get; private set; }
    public IReadOnlyCollection<PartnerRole> Roles => _roles.AsReadOnly();

    private Partner()
    {
    }

    public Partner(PartnerDetails details, DateTime createdAt)
    {
        Apply(details);
        Revision = 1;
        SetCreated(createdAt);
    }

    public void Update(PartnerDetails details, DateTime updatedAt)
    {
        Apply(details);
        Revision = checked(Revision + 1);
        SetUpdated(updatedAt);
    }

    private void Apply(PartnerDetails details)
    {
        var roles = details.RoleCodes;
        if (roles == null || roles.Any(code => !PartnerRole.IsSupported(code))
            || roles.Distinct().Count() != roles.Count)
            throw new DomainException("Invalid partner roles.");

        if (details.CityId is <= 0 || details.GroupId is <= 0)
            throw new DomainException("Partner references must be positive.");

        var name = PartnerDetails.RequiredName(details.Name);
        var nameEn = PartnerDetails.Optional(details.NameEn, PartnerDetails.NameLength);
        var fullName = PartnerDetails.Optional(details.FullName, PartnerDetails.FullNameLength);
        var code = PartnerDetails.Optional(details.Code, PartnerDetails.CodeLength);

        Name = name;
        NameEn = nameEn;
        FullName = fullName;
        Code = code?.ToUpperInvariant();
        CityId = details.CityId;
        GroupId = details.GroupId;
        IsDisabled = details.IsDisabled;

        _roles.RemoveAll(role => !roles.Contains(role.RoleCode));
        foreach (var roleCode in roles)
        {
            if (!_roles.Any(role => role.RoleCode == roleCode))
                _roles.Add(new PartnerRole(roleCode));
        }
    }
}
