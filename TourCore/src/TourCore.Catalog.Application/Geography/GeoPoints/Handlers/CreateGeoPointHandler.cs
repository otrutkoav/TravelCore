using System.Threading;
using System.Threading.Tasks;
using TourCore.Application.Abstractions;
using TourCore.Application.Abstractions.Persistence;
using TourCore.Application.Abstractions.Persistence.Geography;
using TourCore.Application.Abstractions.Services;
using TourCore.Application.Common.Errors;
using TourCore.Application.Common.Exceptions;
using TourCore.Application.Geography.GeoPoints.Commands;
using TourCore.Application.Geography.GeoPoints.Mappings;
using TourCore.Application.Geography.GeoPoints.Validators;
using TourCore.Contracts.Geography.GeoPoints;
using TourCore.Domain.Geography.Entities;

namespace TourCore.Application.Geography.GeoPoints.Handlers
{
    public class CreateGeoPointHandler : ICommandHandler<CreateGeoPointCommand, GeoPointDto>
    {
        private readonly IGeoPointRepository _geoPointRepository;
        private readonly ICityRepository _cityRepository;
        private readonly IGeoPointClassRepository _geoPointClassRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly CreateGeoPointCommandValidator _validator;

        public CreateGeoPointHandler(
            IGeoPointRepository geoPointRepository,
            ICityRepository cityRepository,
            IGeoPointClassRepository geoPointClassRepository,
            IUnitOfWork unitOfWork,
            IDateTimeProvider dateTimeProvider,
            CreateGeoPointCommandValidator validator)
        {
            _geoPointRepository = geoPointRepository;
            _cityRepository = cityRepository;
            _geoPointClassRepository = geoPointClassRepository;
            _unitOfWork = unitOfWork;
            _dateTimeProvider = dateTimeProvider;
            _validator = validator;
        }

        public async Task<GeoPointDto> Handle(CreateGeoPointCommand command, CancellationToken cancellationToken)
        {
            _validator.ValidateAndThrow(command);

            if (!await _cityRepository.ExistsAsync(command.CityId, cancellationToken))
                throw new NotFoundException(ErrorMessages.CityNotFound, ErrorCode.CityNotFound);

            if (!await _geoPointClassRepository.ExistsAsync(command.ClassId, cancellationToken))
                throw new NotFoundException(ErrorMessages.GeoPointClassNotFound, ErrorCode.GeoPointClassNotFound);

            var normalizedName = command.Name.Trim();

            if (await _geoPointRepository.ExistsByNameAsync(null, command.ClassId, command.CityId, normalizedName, cancellationToken))
                throw new ConflictException(ErrorMessages.GeoPointNameExists, ErrorCode.GeoPointNameExists);

            var entity = new GeoPoint(
                command.ClassId,
                command.CityId,
                command.Name,
                _dateTimeProvider.UtcNow,
                command.NameEn);

            await _geoPointRepository.AddAsync(entity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return entity.ToDto();
        }
    }
}
