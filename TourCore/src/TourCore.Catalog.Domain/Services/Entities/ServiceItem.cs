using TourCore.Domain.Common.Exceptions;
using TourCore.Domain.Geography.Entities;
using TourCore.Domain.Services.Enums;
using TourCore.Shared.Primitives;

namespace TourCore.Domain.Services.Entities;

public sealed record ServiceItemDetails(
    string Name, string NameEn, string Code, int? CountryId, int? CityId,
    TimeOnly? TimeFrom, TimeOnly? TimeTo, int? EndDayOffset, bool? IsDisabled)
{
    public bool IsValidForClass(int typeId)
    {
        return typeId != (int)ServiceTypeEnum.Visa || (CountryId is > 0 && CityId == null
            && TimeFrom == null && TimeTo == null && EndDayOffset == null);
    }

    public bool HasValidInterval()
    {
        return ServiceTimeInterval.IsValid(TimeFrom, TimeTo, EndDayOffset);
    }
}

public sealed class ServiceItem : AuditableEntity
{
    public const int NameLength = 200;
    public const int CodeLength = 50;
    private readonly List<ServiceVariant> _variants = [];

    public long Revision { get; private set; }
    public int ServiceTypeId { get; private set; }
    public string Name { get; private set; }
    public string NameEn { get; private set; }
    public string Code { get; private set; }
    public int? CountryId { get; private set; }
    public int? CityId { get; private set; }
    public Country Country { get; private set; }
    public City City { get; private set; }
    public TimeOnly? TimeFrom { get; private set; }
    public TimeOnly? TimeTo { get; private set; }
    public int? EndDayOffset { get; private set; }
    public bool IsDisabled { get; private set; }
    public IReadOnlyCollection<ServiceVariant> Variants => _variants.AsReadOnly();

    private ServiceItem()
    {
    }

    public ServiceItem(int serviceTypeId, ServiceItemDetails details, City city, DateTime createdAt,
        bool createBaseVariant = true)
    {
        if (serviceTypeId <= 0)
            throw new DomainException("Invalid service type.");
        ServiceTypeId = serviceTypeId;
        Apply(details, city);
        Revision = 1;
        SetCreated(createdAt);
        if (createBaseVariant)
            _variants.Add(new ServiceVariant([]));
    }

    public ServiceVariant AddVariant(ServiceType type, IReadOnlyCollection<VariantChoice> choices, DateTime updatedAt)
    {
        if (IsDisabled || ServiceTypeId != type.Id || !ServiceVariant.Accepts(type, choices))
            throw new DomainException("Invalid service variant.");

        var variant = new ServiceVariant(choices);
        _variants.Add(variant);
        VariantChanged(updatedAt);
        return variant;
    }

    public void SetVariantDisabled(ServiceVariant variant, ServiceType type, bool disabled, DateTime updatedAt)
    {
        if (variant.ServiceItemId != Id || ServiceTypeId != type.Id
            || (!disabled && (IsDisabled || !ServiceVariant.Accepts(type, variant.Choices()))))
            throw new DomainException("Invalid variant state change.");
        if (variant.IsDisabled == disabled)
            return;

        variant.SetDisabled(disabled);
        VariantChanged(updatedAt);
    }

    public void SetInsuranceCoverage(ServiceVariant variant, CoverageDetails details, DateTime updatedAt)
    {
        if (ServiceTypeId != (int)ServiceTypeEnum.Insurance || IsDisabled || Id <= 0
            || variant.ServiceItemId != Id || variant.IsDisabled)
            throw new DomainException("Expected an active insurance variant.");

        variant.SetCoverage(details);
        VariantChanged(updatedAt);
    }

    private void VariantChanged(DateTime updatedAt)
    {
        Revision = checked(Revision + 1);
        SetUpdated(updatedAt);
    }

    public void Update(ServiceItemDetails details, City city, DateTime updatedAt)
    {
        Apply(details, city);
        Revision = checked(Revision + 1);
        SetUpdated(updatedAt);
    }

    private void Apply(ServiceItemDetails details, City city)
    {
        if (string.IsNullOrWhiteSpace(details.Name) || details.Name.Trim().Length > NameLength
            || details.NameEn?.Trim().Length > NameLength || details.Code?.Trim().Length > CodeLength
            || !details.IsDisabled.HasValue || !details.HasValidInterval() || !details.IsValidForClass(ServiceTypeId))
            throw new DomainException("Invalid service item details.");
        if (details.CountryId is <= 0 || details.CityId is <= 0 || city?.Id != details.CityId
            || (city != null && details.CountryId.HasValue && details.CountryId != city.CountryId))
            throw new DomainException("Invalid service location.");

        Name = details.Name.Trim();
        NameEn = string.IsNullOrWhiteSpace(details.NameEn) ? null : details.NameEn.Trim();
        Code = string.IsNullOrWhiteSpace(details.Code) ? null : details.Code.Trim().ToUpperInvariant();
        City = city;
        CityId = city?.Id;
        CountryId = city == null ? details.CountryId : null;
        TimeFrom = details.TimeFrom;
        TimeTo = details.TimeTo;
        EndDayOffset = details.EndDayOffset;
        IsDisabled = details.IsDisabled.Value;
    }
}
