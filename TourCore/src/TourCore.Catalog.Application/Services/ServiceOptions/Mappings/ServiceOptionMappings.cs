using System.Linq.Expressions;
using TourCore.Contracts.Services.ServiceOptions;
using TourCore.Domain.Services.Entities;

namespace TourCore.Application.Services.ServiceOptions.Mappings;

internal static class ServiceOptionMappings
{
    public static ServiceParametersDto ToParametersDto(this ServiceType type)
    {
        return new ServiceParametersDto
        {
            Revision = type.Revision,
            Parameters = type.Parameters.OrderBy(x => x.SortOrder).ThenBy(x => x.Id)
                .Select(p => new ServiceParameterDto
                {
                    Id = p.Id,
                    Code = p.Code,
                    Name = p.Name,
                    NameEn = p.NameEn,
                    SortOrder = p.SortOrder,
                    IsRequired = p.IsRequired,
                    IsDisabled = p.IsDisabled,
                    Values = p.Values.OrderBy(x => x.SortOrder).ThenBy(x => x.Id)
                        .Select(v => new ParameterValueDto
                        {
                            Id = v.Id,
                            Code = v.Code,
                            Name = v.Name,
                            NameEn = v.NameEn,
                            SortOrder = v.SortOrder,
                            IsDisabled = v.IsDisabled
                        }).ToArray()
                }).ToArray()
        };
    }

    public static readonly Expression<Func<ServiceVariant, ServiceVariantDto>> Variant =
        x => new ServiceVariantDto
        {
            Id = x.Id,
            ServiceItemId = x.ServiceItemId,
            Coverage = x.Coverage == null ? null : new InsuranceCoverageDto
            {
                Program = x.Coverage.Program,
                Territory = x.Coverage.Territory,
                Risks = x.Coverage.Risks.ToArray(),
                InsuredAmount = x.Coverage.InsuredAmount,
                Deductible = x.Coverage.Deductible,
                RateId = x.Coverage.RateId
            },
            IsDisabled = x.IsDisabled,
            Values = x.Values.OrderBy(v => v.ParameterId)
                .Select(v => new VariantValueDto(v.ParameterId, v.ValueId)).ToArray()
        };

    internal static readonly Func<ServiceVariant, ServiceVariantDto> ToDto = Variant.Compile();

    public static VariantResultDto ToResult(this ServiceVariant variant, ServiceItem item)
    {
        return new VariantResultDto(item.Revision, ToDto(variant));
    }
}
