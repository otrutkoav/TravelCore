using System.Threading;
using System.Threading.Tasks;
using TourCore.Application.Abstractions;
using TourCore.Application.Abstractions.Persistence.Geography;
using TourCore.Application.Common.Errors;
using TourCore.Application.Common.Exceptions;
using TourCore.Application.Geography.GeoPoints.Mappings;
using TourCore.Application.Geography.GeoPoints.Queries;
using TourCore.Contracts.Geography.GeoPoints;

namespace TourCore.Application.Geography.GeoPoints.Handlers
{
    public class GetGeoPointByIdHandler : IQueryHandler<GetGeoPointByIdQuery, GeoPointDto>
    {
        private readonly IGeoPointRepository _geoPointRepository;

        public GetGeoPointByIdHandler(IGeoPointRepository geoPointRepository)
        {
            _geoPointRepository = geoPointRepository;
        }

        public async Task<GeoPointDto> Handle(GetGeoPointByIdQuery query, CancellationToken cancellationToken)
        {
            var entity = await _geoPointRepository.GetByIdAsync(query.Id, cancellationToken);
            if (entity == null)
                throw new NotFoundException(ErrorMessages.GeoPointNotFound, ErrorCode.GeoPointNotFound);

            return entity.ToDto();
        }
    }
}
