using TourCore.Application.Abstractions.Persistence.Services;
using TourCore.Application.Abstractions;
using TourCore.Application.Common.Errors;
using TourCore.Application.Common.Exceptions;
using TourCore.Application.Common.Queries;
using TourCore.Application.Services.HotelExtras.Mappings;
using TourCore.Application.Services.HotelExtras.Queries;
using TourCore.Contracts.Common;
using TourCore.Contracts.Services.HotelExtras;

namespace TourCore.Application.Services.HotelExtras.Handlers;

public sealed class GetHotelExtraTypesHandler :
    IQueryHandler<GetHotelExtraTypesQuery, PagedResponseDto<HotelExtraTypeDto>>,
    IQueryHandler<GetHotelExtraTypeQuery, HotelExtraTypeDto>
{
    private readonly IHotelExtraTypeRepository _hotelExtraTypeRepository;
    private readonly PagedQueryExecutor _pagedQueryExecutor;

    public GetHotelExtraTypesHandler(IHotelExtraTypeRepository hotelExtraTypeRepository, PagedQueryExecutor pagedQueryExecutor)
    {
        _hotelExtraTypeRepository = hotelExtraTypeRepository;
        _pagedQueryExecutor = pagedQueryExecutor;
    }

    public async Task<HotelExtraTypeDto> Handle(GetHotelExtraTypeQuery query, CancellationToken cancellationToken)
    {
        var entity = await _hotelExtraTypeRepository.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new NotFoundException(ErrorMessages.HotelExtraTypeNotFound, ErrorCode.HotelExtraTypeNotFound);
        return HotelExtraTypeMappings.ToDto(entity);
    }

    public async Task<PagedResponseDto<HotelExtraTypeDto>> Handle(
        GetHotelExtraTypesQuery query, CancellationToken cancellationToken)
    {
        var filter = query.Filter ?? new HotelExtraTypeFilter();
        var records = QuerySpecification.For(_hotelExtraTypeRepository);
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.Trim().ToUpperInvariant();
            records = records.Where(x => x.Name.ToUpper().Contains(search)
                || (x.NameEn != null && x.NameEn.ToUpper().Contains(search))
                || (x.Code != null && x.Code.Contains(search)));
        }
        if (filter.IsDisabled.HasValue)
            records = records.Where(x => x.IsDisabled == filter.IsDisabled.Value);

        var projection = records.ApplySorting(query, HotelExtraTypeSortDefinition.Instance)
            .ThenBy(x => x.Id)
            .Select(HotelExtraTypeMappings.Projection);
        var page = await _pagedQueryExecutor.ExecuteAsync(projection, query, cancellationToken);
        return new PagedResponseDto<HotelExtraTypeDto>(page.Items, page.Page, page.PageSize, page.TotalCount);
    }
}
