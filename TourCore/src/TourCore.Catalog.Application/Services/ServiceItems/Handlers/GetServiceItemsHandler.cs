using TourCore.Application.Abstractions.Persistence.Services;
using TourCore.Application.Abstractions;
using TourCore.Application.Common.Errors;
using TourCore.Application.Common.Exceptions;
using TourCore.Application.Common.Queries;
using TourCore.Application.Services.ServiceItems.Mappings;
using TourCore.Application.Services.ServiceItems.Queries;
using TourCore.Contracts.Common;
using TourCore.Contracts.Services.ServiceItems;

namespace TourCore.Application.Services.ServiceItems.Handlers;

public sealed class GetServiceItemsHandler :
    IQueryHandler<GetServiceItemsQuery, PagedResponseDto<ServiceItemDto>>,
    IQueryHandler<GetServiceItemByIdQuery, ServiceItemDto>
{
    private readonly IServiceItemRepository _serviceItemRepository;
    private readonly PagedQueryExecutor _pagedQueryExecutor;

    public GetServiceItemsHandler(IServiceItemRepository serviceItemRepository, PagedQueryExecutor pagedQueryExecutor)
    {
        _serviceItemRepository = serviceItemRepository;
        _pagedQueryExecutor = pagedQueryExecutor;
    }

    public async Task<ServiceItemDto> Handle(GetServiceItemByIdQuery query, CancellationToken cancellationToken)
    {
        var entity = await _serviceItemRepository.GetByIdAsync(query.Id, cancellationToken);
        if (entity == null)
            throw new NotFoundException(ErrorMessages.ServiceItemNotFound, ErrorCode.ServiceItemNotFound);

        return entity.ToDto();
    }

    public async Task<PagedResponseDto<ServiceItemDto>> Handle(
        GetServiceItemsQuery query,
        CancellationToken cancellationToken)
    {
        var filter = query.Filter ?? new ServiceItemListFilter();
        var records = QuerySpecification.For(_serviceItemRepository);
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.Trim().ToUpperInvariant();
            records = records.Where(x => (x.Code != null && x.Code.Contains(search))
                || x.Name.ToUpper().Contains(search)
                || (x.NameEn != null && x.NameEn.ToUpper().Contains(search)));
        }

        if (filter.ServiceTypeId.HasValue)
            records = records.Where(x => x.ServiceTypeId == filter.ServiceTypeId.Value);
        if (filter.CountryId.HasValue)
            records = records.Where(x => (x.CountryId ?? x.City.CountryId) == filter.CountryId.Value);
        if (filter.CityId.HasValue)
            records = records.Where(x => x.CityId == filter.CityId.Value);
        if (filter.IsDisabled.HasValue)
            records = records.Where(x => x.IsDisabled == filter.IsDisabled.Value);

        var projection = records.ApplySorting(query, ServiceItemSortDefinition.Instance)
            .ThenBy(x => x.Id)
            .Select(ServiceItemMappings.ListItem);
        var page = await _pagedQueryExecutor.ExecuteAsync(projection, query, cancellationToken);
        return new PagedResponseDto<ServiceItemDto>(page.Items, page.Page, page.PageSize, page.TotalCount);
    }
}
