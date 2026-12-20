using System.Threading;
using System.Threading.Tasks;
using TourCore.Application.Abstractions;
using TourCore.Application.Abstractions.Persistence.Geography;
using TourCore.Application.Common.Errors;
using TourCore.Application.Common.Exceptions;
using TourCore.Application.Geography.GeoPointClasses.Mappings;
using TourCore.Application.Geography.GeoPointClasses.Queries;
using TourCore.Contracts.Geography.GeoPointClasses;

namespace TourCore.Application.Geography.GeoPointClasses.Handlers
{
    public class GetGeoPointClassByIdHandler : IQueryHandler<GetGeoPointClassByIdQuery, GeoPointClassDto>
    {
        private readonly IGeoPointClassRepository _geoPointClassRepository;

        public GetGeoPointClassByIdHandler(IGeoPointClassRepository geoPointClassRepository)
        {
            _geoPointClassRepository = geoPointClassRepository;
        }

        public async Task<GeoPointClassDto> Handle(GetGeoPointClassByIdQuery query, CancellationToken cancellationToken)
        {
            var entity = await _geoPointClassRepository.GetByIdAsync(query.Id, cancellationToken);
            if (entity == null)
                throw new NotFoundException(ErrorMessages.GeoPointClassNotFound, ErrorCode.GeoPointClassNotFound);

            return entity.ToDto();
        }
    }
}
