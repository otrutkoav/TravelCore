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

namespace TourCore.Application.Geography.GeoPointClasses.Handlers
{
    public class UpdateGeoPointClassHandler : ICommandHandler<UpdateGeoPointClassCommand, GeoPointClassDto>
    {
        private readonly IGeoPointClassRepository _geoPointClassRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly UpdateGeoPointClassCommandValidator _validator;

        public UpdateGeoPointClassHandler(
            IGeoPointClassRepository geoPointClassRepository,
            IUnitOfWork unitOfWork,
            IDateTimeProvider dateTimeProvider,
            UpdateGeoPointClassCommandValidator validator)
        {
            _geoPointClassRepository = geoPointClassRepository;
            _unitOfWork = unitOfWork;
            _dateTimeProvider = dateTimeProvider;
            _validator = validator;
        }

        public async Task<GeoPointClassDto> Handle(UpdateGeoPointClassCommand command, CancellationToken cancellationToken)
        {
            _validator.ValidateAndThrow(command);

            var entity = await _geoPointClassRepository.GetByIdAsync(command.Id, cancellationToken);
            if (entity == null)
                throw new NotFoundException(ErrorMessages.GeoPointClassNotFound, ErrorCode.GeoPointClassNotFound);

            if (entity.Revision != command.ExpectedRevision)
                throw new ConflictException(
                    ErrorMessages.GeoPointClassRevisionConflict,
                    ErrorCode.GeoPointClassRevisionConflict);

            var normalizedName = command.Name.Trim();

            if (await _geoPointClassRepository.ExistsByNameAsync(command.Id, normalizedName, cancellationToken))
                throw new ConflictException(ErrorMessages.GeoPointClassNameExists, ErrorCode.GeoPointClassNameExists);

            entity.Update(
                command.Name,
                _dateTimeProvider.UtcNow,
                command.NameEn);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return entity.ToDto();
        }
    }
}
