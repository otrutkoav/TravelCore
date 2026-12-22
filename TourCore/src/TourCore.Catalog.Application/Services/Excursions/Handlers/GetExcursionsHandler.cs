using TourCore.Application.Abstractions.Persistence.Services;
using TourCore.Application.Abstractions;
using TourCore.Application.Common.Errors;
using TourCore.Application.Common.Exceptions;
using TourCore.Application.Common.Queries;
using TourCore.Application.Services.Excursions.Mappings;
using TourCore.Application.Services.Excursions.Queries;
using TourCore.Contracts.Common;
using TourCore.Contracts.Services.Excursions;

namespace TourCore.Application.Services.Excursions.Handlers;

public sealed class GetExcursionsHandler :
    IQueryHandler<GetExcursionsQuery, PagedResponseDto<ExcursionListItemDto>>,
    IQueryHandler<GetExcursionByIdQuery, ExcursionDto>
{
    private readonly IExcursionRepository _excursionRepository;
    private readonly PagedQueryExecutor _pagedQueryExecutor;

    public GetExcursionsHandler(IExcursionRepository excursionRepository, PagedQueryExecutor pagedQueryExecutor)
    {
        _excursionRepository = excursionRepository;
        _pagedQueryExecutor = pagedQueryExecutor;
    }

    public async Task<ExcursionDto> Handle(GetExcursionByIdQuery query, CancellationToken cancellationToken)
    {
        var entity = await _excursionRepository.GetByIdAsync(query.Id, cancellationToken);
        if (entity == null)
            throw new NotFoundException(ErrorMessages.ExcursionNotFound, ErrorCode.ExcursionNotFound);

        return entity.ToDto(entity.City);
    }

    public async Task<PagedResponseDto<ExcursionListItemDto>> Handle(
        GetExcursionsQuery query,
        CancellationToken cancellationToken)
    {
        var filter = query.Filter ?? new ExcursionListFilter();
        var records = QuerySpecification.For(_excursionRepository);
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.Trim().ToUpperInvariant();
            records = records.Where(x => (x.Code != null && x.Code.Contains(search))
                || x.Name.ToUpper().Contains(search)
                || (x.NameEn != null && x.NameEn.ToUpper().Contains(search)));
        }

        if (filter.StartHotelId.HasValue)
            records = records.Where(x => x.StartHotels.Any(link => link.HotelId == filter.StartHotelId.Value));
        if (filter.TransportId.HasValue)
            records = records.Where(x => x.Transports.Any(link => link.TransportId == filter.TransportId.Value));
        if (filter.AllowsWithoutTransport.HasValue)
            records = records.Where(x => x.AllowsWithoutTransport == filter.AllowsWithoutTransport.Value);
        if (filter.CountryId.HasValue)
            records = records.Where(x => x.City.CountryId == filter.CountryId.Value);
        if (filter.CityId.HasValue)
            records = records.Where(x => x.CityId == filter.CityId.Value);
        if (filter.IsDisabled.HasValue)
            records = records.Where(x => x.IsDisabled == filter.IsDisabled.Value);

        var projection = records.ApplySorting(query, ExcursionSortDefinition.Instance)
            .ThenBy(x => x.Id)
            .Select(ExcursionMappings.ListItem);
        var page = await _pagedQueryExecutor.ExecuteAsync(projection, query, cancellationToken);
        return new PagedResponseDto<ExcursionListItemDto>(page.Items, page.Page, page.PageSize, page.TotalCount);
    }
}
