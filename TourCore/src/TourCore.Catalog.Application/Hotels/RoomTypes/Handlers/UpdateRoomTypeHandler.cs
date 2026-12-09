using System.Threading;
using System.Threading.Tasks;
using TourCore.Application.Abstractions;
using TourCore.Application.Abstractions.Persistence;
using TourCore.Application.Abstractions.Services;
using TourCore.Application.Common.Exceptions;
using TourCore.Contracts.Hotels.RoomCategories;
using TourCore.Contracts.Hotels.RoomTypes;
using TourCore.Application.Abstractions.Persistence.Hotels;
using TourCore.Application.Hotels.RoomTypes.Commands;
using TourCore.Application.Hotels.RoomTypes.Mappings;
using TourCore.Application.Hotels.RoomTypes.Validators;
using TourCore.Application.Common.Errors;

namespace TourCore.Application.Hotels.RoomTypes.Handlers
{
    public class UpdateRoomTypeHandler : ICommandHandler<UpdateRoomTypeCommand, RoomTypeDto>
    {
        private readonly IRoomTypeRepository _roomTypeRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly UpdateRoomTypeCommandValidator _validator;

        public UpdateRoomTypeHandler(
            IRoomTypeRepository roomTypeRepository,
            IUnitOfWork unitOfWork,
            IDateTimeProvider dateTimeProvider,
            UpdateRoomTypeCommandValidator validator)
        {
            _roomTypeRepository = roomTypeRepository;
            _unitOfWork = unitOfWork;
            _dateTimeProvider = dateTimeProvider;
            _validator = validator;
        }

        public async Task<RoomTypeDto> Handle(UpdateRoomTypeCommand command, CancellationToken cancellationToken)
        {
            _validator.ValidateAndThrow(command);

            var entity = await _roomTypeRepository.GetByIdAsync(command.Id, cancellationToken);
            if (entity == null)
                throw new NotFoundException(ErrorMessages.RoomTypeNotFound, ErrorCode.RoomTypeNotFound);

            if (entity.Revision != command.ExpectedRevision)
                throw new ConflictException(ErrorMessages.RoomTypeRevisionConflict, ErrorCode.RoomTypeRevisionConflict);

            var normalizedCode = command.Code.Trim().ToUpperInvariant();

            if (await _roomTypeRepository.ExistsByCodeAsync(normalizedCode, command.Id, cancellationToken))
                throw new ConflictException(ErrorMessages.RoomTypeCodeExists, ErrorCode.RoomTypeCodeExists);

            entity.Update(
                command.Name,
                _dateTimeProvider.UtcNow,
                normalizedCode,
                command.NameEn,
                command.Places,
                command.ExtraPlaces,
                command.SortOrder,
                command.Description);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return entity.ToDto();
        }
    }
}
