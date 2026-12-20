using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TourCore.Application.Abstractions;
using TourCore.Application.Abstractions.Persistence.Geography;
using TourCore.Application.Common.Queries;
using TourCore.Application.Geography.GeoPoints.Queries;
using TourCore.Contracts.Common;
using TourCore.Contracts.Geography.GeoPoints;

namespace TourCore.Application.Geography.GeoPoints.Handlers
{
    public class GetGeoPointsHandler : IQueryHandler<GetGeoPointsQuery, PagedResponseDto<GeoPointListItemDto>>
    {
        private readonly IGeoPointRepository _geoPointRepository;
        private readonly PagedQueryExecutor _pagedQueryExecutor;

        public GetGeoPointsHandler(
            IGeoPointRepository geoPointRepository,
            PagedQueryExecutor pagedQueryExecutor)
        {
            _geoPointRepository = geoPointRepository;
            _pagedQueryExecutor = pagedQueryExecutor;
        }

        public async Task<PagedResponseDto<GeoPointListItemDto>> Handle(
            GetGeoPointsQuery query,
            CancellationToken cancellationToken)
        {
            query = query ?? new GetGeoPointsQuery();

            var geoPoints = QuerySpecification.For(_geoPointRepository);

            if (query.Filter != null)
            {
                if (!string.IsNullOrWhiteSpace(query.Filter.Search))
                {
                    var search = query.Filter.Search.Trim();

                    geoPoints = geoPoints.Where(x =>
                        x.Name.Contains(search) ||
                        (x.NameEn != null && x.NameEn.Contains(search)));
                }

                if (query.Filter.CountryId.HasValue)
                    geoPoints = geoPoints.Where(x => x.City.CountryId == query.Filter.CountryId.Value);

                if (query.Filter.CityId.HasValue)
                    geoPoints = geoPoints.Where(x => x.CityId == query.Filter.CityId.Value);

                if (query.Filter.ClassId.HasValue)
                    geoPoints = geoPoints.Where(x => x.ClassId == query.Filter.ClassId.Value);
            }

            geoPoints = geoPoints.ApplySorting(query, GeoPointSortDefinition.Instance)
                .ThenBy(x => x.Id);

            var dtoQuery = geoPoints.Select(GeoPointProjections.ListItem);

            var result = await _pagedQueryExecutor.ExecuteAsync(
                dtoQuery,
                query,
                cancellationToken);

            return new PagedResponseDto<GeoPointListItemDto>(
                result.Items,
                result.Page,
                result.PageSize,
                result.TotalCount);
        }
    }
}
