using System.Linq.Expressions;
using TourCore.Contracts.Services.Visas;
using TourCore.Domain.Services.Entities;

namespace TourCore.Application.Services.Visas.Mappings;

internal static class VisaDeadlineMappings
{
    public static readonly Expression<Func<VisaDeadline, VisaDeadlineDto>> Projection =
        x => new VisaDeadlineDto
        {
            Id = x.Id,
            Revision = x.Revision,
            ServiceItemId = x.ServiceItemId,
            CityId = x.CityId,
            ArrivalDate = x.ArrivalDate,
            SubmissionDate = x.SubmissionDate,
            IsDisabled = x.IsDisabled,
            CityName = x.City.Name
        };

    public static readonly Func<VisaDeadline, VisaDeadlineDto> ToDto = Projection.Compile();
}
