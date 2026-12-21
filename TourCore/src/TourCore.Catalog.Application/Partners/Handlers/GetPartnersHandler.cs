using TourCore.Application.Abstractions;
using TourCore.Application.Abstractions.Persistence.Partners;
using TourCore.Application.Common.Errors;
using TourCore.Application.Common.Exceptions;
using TourCore.Application.Common.Queries;
using TourCore.Application.Partners.Mappings;
using TourCore.Application.Partners.Queries;
using TourCore.Contracts.Common;
using TourCore.Contracts.Partners;
using TourCore.Domain.Partners.Entities;

namespace TourCore.Application.Partners.Handlers;

public sealed class GetPartnersHandler :
    IQueryHandler<GetPartnersQuery, PagedResponseDto<PartnerListItemDto>>,
    IQueryHandler<GetPartnerByIdQuery, PartnerDto>
{
    private readonly IPartnerRepository _repository;
    private readonly PagedQueryExecutor _pagedQueryExecutor;

    public GetPartnersHandler(IPartnerRepository repository, PagedQueryExecutor pagedQueryExecutor)
    {
        _repository = repository;
        _pagedQueryExecutor = pagedQueryExecutor;
    }

    public async Task<PartnerDto> Handle(GetPartnerByIdQuery query, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(query.Id, cancellationToken);
        if (entity == null)
            throw new NotFoundException(ErrorMessages.PartnerNotFound, ErrorCode.PartnerNotFound);

        return entity.ToDto();
    }

    public async Task<PagedResponseDto<PartnerListItemDto>> Handle(
        GetPartnersQuery query,
        CancellationToken cancellationToken)
    {
        var filter = query.Filter ?? new PartnerListFilter();
        var records = QuerySpecification.For(_repository);
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.Trim().ToUpperInvariant();
            records = records.Where(x => x.Name.ToUpper().Contains(search)
                || (x.NameEn != null && x.NameEn.ToUpper().Contains(search))
                || (x.FullName != null && x.FullName.ToUpper().Contains(search))
                || (x.Code != null && x.Code.Contains(search)));
        }

        if (!string.IsNullOrWhiteSpace(filter.ExactName))
        {
            var name = filter.ExactName.Trim().ToUpperInvariant();
            records = records.Where(x => x.Name.ToUpper() == name);
        }

        if (filter.IsDisabled.HasValue)
            records = records.Where(x => x.IsDisabled == filter.IsDisabled.Value);

        if (filter.Id.HasValue)
            records = records.Where(x => x.Id == filter.Id.Value);

        if (filter.Ids is { Length: > 0 } ids)
        {
            if (ids.Length > 100 || ids.Any(id => id <= 0))
                throw new ValidationException(new Dictionary<string, string[]>
                {
                    ["Ids"] = [ids.Length > 100 ? ErrorCode.MaxLength : ErrorCode.GreaterThanZero]
                });
            records = records.Where(x => ids.Contains(x.Id));
        }

        if (filter.CityId.HasValue)
            records = records.Where(x => x.CityId == filter.CityId.Value);

        if (filter.CountryId.HasValue)
            records = records.Where(x => x.City.CountryId == filter.CountryId.Value);

        if (filter.GroupId.HasValue)
            records = records.Where(x => x.GroupId == filter.GroupId.Value);

        if (!string.IsNullOrWhiteSpace(filter.RoleCode))
        {
            if (!PartnerRole.IsSupported(filter.RoleCode))
                throw new ValidationException(new Dictionary<string, string[]>
                {
                    ["RoleCode"] = [ErrorCode.PartnerRolesInvalid]
                });

            records = records.Where(x => x.Roles.Any(role => role.RoleCode == filter.RoleCode));
        }

        var projection = records.ApplySorting(query, PartnerSortDefinition.Instance)
            .ThenBy(x => x.Id)
            .Select(PartnerMappings.ListItem);
        var page = await _pagedQueryExecutor.ExecuteAsync(projection, query, cancellationToken);
        return new PagedResponseDto<PartnerListItemDto>(page.Items, page.Page, page.PageSize, page.TotalCount);
    }
}
