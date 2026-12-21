using TourCore.Domain.Common.Exceptions;
using TourCore.Domain.Geography.Entities;
using TourCore.Domain.Services.Enums;
using TourCore.Shared.Primitives;

namespace TourCore.Domain.Services.Entities;

public sealed class VisaDeadline : AuditableEntity
{
    public int ServiceItemId { get; private set; }
    public int CityId { get; private set; }
    public City City { get; private set; }
    public DateOnly ArrivalDate { get; private set; }
    public DateOnly SubmissionDate { get; private set; }
    public bool IsDisabled { get; private set; }
    public long Revision { get; private set; }

    private VisaDeadline()
    {
    }

    public VisaDeadline(ServiceItem visa, City city, DateOnly arrival, DateOnly submission, bool disabled, DateTime now)
    {
        if (visa.ServiceTypeId != (int)ServiceTypeEnum.Visa || visa.IsDisabled || !visa.CountryId.HasValue)
            throw new DomainException("Expected an active visa.");

        ServiceItemId = visa.Id;
        Apply(city, arrival, submission, disabled);
        Revision = 1;
        SetCreated(now);
    }

    public void Update(City city, DateOnly arrival, DateOnly submission, bool disabled, DateTime now)
    {
        Apply(city, arrival, submission, disabled);
        Revision = checked(Revision + 1);
        SetUpdated(now);
    }

    private void Apply(City city, DateOnly arrival, DateOnly submission, bool disabled)
    {
        if (city == null || submission == default || submission > arrival)
            throw new DomainException("Invalid visa submission deadline.");

        City = city;
        CityId = city.Id;
        ArrivalDate = arrival;
        SubmissionDate = submission;
        IsDisabled = disabled;
    }
}
