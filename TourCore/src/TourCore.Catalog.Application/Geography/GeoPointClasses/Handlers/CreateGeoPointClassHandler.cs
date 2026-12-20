using System.Threading;
using System.Threading.Tasks;
using TourCore.Application.Abstractions;
using TourCore.Application.Abstractions.Persistence;
using TourCore.Application.Abstractions.Persistence.Geography;
using TourCore.Application.Abstractions.Services;
using TourCore.Application.Common.Errors;
using TourCore.Application.Common.Exceptions;
using TourCore.Application.Geography.GeoPointClasses.Commands;
using TourCore.Application.Geography.GeoPointClasses.Mappings;
using TourCore.Application.Geography.GeoPointClasses.Validators;
using TourCore.Contracts.Geography.GeoPointClasses;
using TourCore.Domain.Geography.Entities;

namespace TourCore.Application.Geography.GeoPointClasses.Handlers
{
    public class CreateGeoPointClassHandler : ICommandHandler<CreateGeoPointClassCommand, GeoPointClassDto>
    {
        private readonly IGeoPointClassRepository _geoPointClassRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly CreateGeoPointClassCommandValidator _validator;

        public CreateGeoPointClassHandler(
            IGeoPointClassRepository geoPointClassRepository,
            IUnitOfWork unitOfWork,
            IDateTimeProvider dateTimeProvider,
            CreateGeoPointClassCommandValidator validator)
        {
            _geoPointClassRepository = geoPointClassRepository;
            _unitOfWork = unitOfWork;
            _dateTimeProvider = dateTimeProvider;
            _validator = validator;
        }

        public async Task<GeoPointClassDto> Handle(CreateGeoPointClassCommand command, CancellationToken cancellationToken)
        {
            _validator.ValidateAndThrow(command);

            var normalizedName = command.Name.Trim();

            if (await _geoPointClassRepository.ExistsByNameAsync(null, normalizedName, cancellationToken))
                throw new ConflictException(ErrorMessages.GeoPointClassNameExists, ErrorCode.GeoPointClassNameExists);

            var entity = new GeoPointClass(
                command.Name,
                _dateTimeProvider.UtcNow,
                command.NameEn);

            await _geoPointClassRepository.AddAsync(entity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return entity.ToDto();
        }
    }
}
