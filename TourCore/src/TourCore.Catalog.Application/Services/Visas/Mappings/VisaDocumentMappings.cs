using System.Linq.Expressions;
using TourCore.Contracts.Services.Visas;
using TourCore.Domain.Services.Entities;

namespace TourCore.Application.Services.Visas.Mappings;

internal static class VisaDocumentMappings
{
    public static readonly Expression<Func<VisaDocument, VisaDocumentDto>> Projection =
        x => new VisaDocumentDto
        {
            Id = x.Id,
            Revision = x.Revision,
            Name = x.Name,
            Description = x.Description,
            CountryIds = x.Countries.OrderBy(c => c.Id).Select(c => c.Id).ToArray(),
            IsDisabled = x.IsDisabled,
            CountryNames = x.Countries.OrderBy(c => c.Id).Select(c => c.Name).ToArray()
        };

    public static readonly Func<VisaDocument, VisaDocumentDto> ToDto = Projection.Compile();
}
