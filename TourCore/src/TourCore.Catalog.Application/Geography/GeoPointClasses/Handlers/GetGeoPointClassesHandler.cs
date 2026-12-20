using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TourCore.Application.Abstractions;
using TourCore.Application.Abstractions.Persistence.Geography;
using TourCore.Application.Common.Queries;
using TourCore.Application.Geography.GeoPointClasses.Queries;
using TourCore.Contracts.Common;
using TourCore.Contracts.Geography.GeoPointClasses;

namespace TourCore.Application.Geography.GeoPointClasses.Handlers
{
    public class GetGeoPointClassesHandler : IQueryHandler<GetGeoPointClassesQuery, PagedResponseDto<GeoPointClassListItemDto>>
    {
        private readonly IGeoPointClassRepository _geoPointClassRepository;
        private readonly PagedQueryExecutor _pagedQueryExecutor;

        public GetGeoPointClassesHandler(
            IGeoPointClassRepository geoPointClassRepository,
            PagedQueryExecutor pagedQueryExecutor)
        {
            _geoPointClassRepository = geoPointClassRepository;
            _pagedQueryExecutor = pagedQueryExecutor;
        }

        public async Task<PagedResponseDto<GeoPointClassListItemDto>> Handle(
            GetGeoPointClassesQuery query,
            CancellationToken cancellationToken)
        {
            query = query ?? new GetGeoPointClassesQuery();

            var geoPointClasses = QuerySpecification.For(_geoPointClassRepository);

            if (query.Filter != null)
            {
                if (!string.IsNullOrWhiteSpace(query.Filter.Search))
                {
                    var search = query.Filter.Search.Trim();

                    geoPointClasses = geoPointClasses.Where(x =>
                        x.Name.Contains(search) ||
                        (x.NameEn != null && x.NameEn.Contains(search)));
                }

            }

            geoPointClasses = geoPointClasses.ApplySorting(query, GeoPointClassSortDefinition.Instance)
                .ThenBy(x => x.Id);

            var dtoQuery = geoPointClasses.Select(GeoPointClassProjections.ListItem);

            var result = await _pagedQueryExecutor.ExecuteAsync(
                dtoQuery,
                query,
                cancellationToken);

            return new PagedResponseDto<GeoPointClassListItemDto>(
                result.Items,
                result.Page,
                result.PageSize,
                result.TotalCount);
        }
    }
}
