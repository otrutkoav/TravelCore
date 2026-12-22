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

public sealed class GetHotelExtraOffersHandler :
    IQueryHandler<GetHotelExtraOffersQuery, PagedResponseDto<HotelExtraOfferDto>>,
    IQueryHandler<GetHotelExtraOfferQuery, HotelExtraOfferDto>
{
    private readonly IHotelExtraOfferRepository _hotelExtraOfferRepository;
    private readonly PagedQueryExecutor _pagedQueryExecutor;

    public GetHotelExtraOffersHandler(IHotelExtraOfferRepository hotelExtraOfferRepository, PagedQueryExecutor pagedQueryExecutor)
    {
        _hotelExtraOfferRepository = hotelExtraOfferRepository;
        _pagedQueryExecutor = pagedQueryExecutor;
    }

    public async Task<HotelExtraOfferDto> Handle(GetHotelExtraOfferQuery query, CancellationToken cancellationToken)
    {
        var entity = await _hotelExtraOfferRepository.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new NotFoundException(ErrorMessages.HotelExtraOfferNotFound, ErrorCode.HotelExtraOfferNotFound);
        return HotelExtraOfferMappings.ToDto(entity);
    }

    public async Task<PagedResponseDto<HotelExtraOfferDto>> Handle(
        GetHotelExtraOffersQuery query, CancellationToken cancellationToken)
    {
        var filter = query.Filter ?? new HotelExtraOfferFilter();
        var records = QuerySpecification.For(_hotelExtraOfferRepository);
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.Trim().ToUpperInvariant();
            records = records.Where(x => x.Hotel.Name.ToUpper().Contains(search)
                || x.ExtraType.Name.ToUpper().Contains(search)
                || (x.Description != null && x.Description.ToUpper().Contains(search)));
        }
        if (filter.CountryId.HasValue)
            records = records.Where(x => x.Hotel.CountryId == filter.CountryId.Value);
        if (filter.CityId.HasValue)
            records = records.Where(x => x.Hotel.CityId == filter.CityId.Value);
        if (filter.HotelId.HasValue)
            records = records.Where(x => x.HotelId == filter.HotelId.Value);
        if (filter.ExtraTypeId.HasValue)
            records = records.Where(x => x.ExtraTypeId == filter.ExtraTypeId.Value);
        if (filter.IsAvailable.HasValue)
            records = records.Where(x => (!x.IsDisabled && !x.ExtraType.IsDisabled) == filter.IsAvailable.Value);
        if (filter.IsDisabled.HasValue)
            records = records.Where(x => x.IsDisabled == filter.IsDisabled.Value);

        var projection = records.ApplySorting(query, HotelExtraOfferSortDefinition.Instance)
            .ThenBy(x => x.Id)
            .Select(HotelExtraOfferMappings.Projection);
        var page = await _pagedQueryExecutor.ExecuteAsync(projection, query, cancellationToken);
        return new PagedResponseDto<HotelExtraOfferDto>(page.Items, page.Page, page.PageSize, page.TotalCount);
    }
}
