using TourCore.Application.Abstractions;
using TourCore.Application.Abstractions.Persistence.Partners;
using TourCore.Application.Common.Errors;
using TourCore.Application.Common.Exceptions;
using TourCore.Application.Common.Queries;
using TourCore.Application.Partners.Mappings;
using TourCore.Application.Partners.Queries;
using TourCore.Contracts.Common;
using TourCore.Contracts.Partners;

namespace TourCore.Application.Partners.Handlers;

public sealed class GetPartnerGroupsHandler :
    IQueryHandler<GetPartnerGroupsQuery, PagedResponseDto<PartnerGroupDto>>,
    IQueryHandler<GetPartnerGroupByIdQuery, PartnerGroupDto>
{
    private readonly IPartnerGroupRepository _repository;
    private readonly PagedQueryExecutor _pagedQueryExecutor;

    public GetPartnerGroupsHandler(IPartnerGroupRepository repository, PagedQueryExecutor pagedQueryExecutor)
    {
        _repository = repository;
        _pagedQueryExecutor = pagedQueryExecutor;
    }

    public async Task<PartnerGroupDto> Handle(GetPartnerGroupByIdQuery query, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(query.Id, cancellationToken);
        if (entity == null)
            throw new NotFoundException(ErrorMessages.PartnerGroupNotFound, ErrorCode.PartnerGroupNotFound);

        return entity.ToDto();
    }

    public async Task<PagedResponseDto<PartnerGroupDto>> Handle(
        GetPartnerGroupsQuery query,
        CancellationToken cancellationToken)
    {
        var filter = query.Filter ?? new PartnerGroupListFilter();
        var records = QuerySpecification.For(_repository);
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.Trim().ToUpperInvariant();
            records = records.Where(x => x.Name.ToUpper().Contains(search)
                || (x.NameEn != null && x.NameEn.ToUpper().Contains(search)));
        }

        if (filter.IsDisabled.HasValue)
            records = records.Where(x => x.IsDisabled == filter.IsDisabled.Value);

        var projection = records.ApplySorting(query, PartnerGroupSortDefinition.Instance)
            .ThenBy(x => x.Id)
            .Select(PartnerGroupMappings.ListItem);
        var page = await _pagedQueryExecutor.ExecuteAsync(projection, query, cancellationToken);
        return new PagedResponseDto<PartnerGroupDto>(page.Items, page.Page, page.PageSize, page.TotalCount);
    }
}
