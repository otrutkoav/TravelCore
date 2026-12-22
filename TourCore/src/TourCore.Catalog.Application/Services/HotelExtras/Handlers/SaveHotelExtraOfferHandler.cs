using TourCore.Application.Abstractions.Persistence.Hotels;
using TourCore.Application.Abstractions.Persistence.Services;
using TourCore.Application.Abstractions.Persistence;
using TourCore.Application.Abstractions.Services;
using TourCore.Application.Abstractions;
using TourCore.Application.Common.Errors;
using TourCore.Application.Common.Exceptions;
using TourCore.Application.Services.HotelExtras.Commands;
using TourCore.Application.Services.HotelExtras.Mappings;
using TourCore.Application.Services.HotelExtras.Validators;
using TourCore.Contracts.Services.HotelExtras;
using TourCore.Domain.Services.Entities;

namespace TourCore.Application.Services.HotelExtras.Handlers;

public sealed class SaveHotelExtraOfferHandler :
    ICommandHandler<CreateHotelExtraOfferCommand, HotelExtraOfferDto>,
    ICommandHandler<UpdateHotelExtraOfferCommand, HotelExtraOfferDto>
{
    private readonly IHotelExtraOfferRepository _hotelExtraOfferRepository;
    private readonly IHotelRepository _hotelRepository;
    private readonly IHotelExtraTypeRepository _hotelExtraTypeRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly HotelExtraValidator _hotelExtraValidator;

    public SaveHotelExtraOfferHandler(
        IHotelExtraOfferRepository hotelExtraOfferRepository,
        IHotelRepository hotelRepository,
        IHotelExtraTypeRepository hotelExtraTypeRepository,
        IUnitOfWork unitOfWork,
        IDateTimeProvider dateTimeProvider,
        HotelExtraValidator hotelExtraValidator)
    {
        _hotelExtraOfferRepository = hotelExtraOfferRepository;
        _hotelRepository = hotelRepository;
        _hotelExtraTypeRepository = hotelExtraTypeRepository;
        _unitOfWork = unitOfWork;
        _dateTimeProvider = dateTimeProvider;
        _hotelExtraValidator = hotelExtraValidator;
    }

    public Task<HotelExtraOfferDto> Handle(CreateHotelExtraOfferCommand command, CancellationToken cancellationToken)
    {
        return SaveAsync(command.Fields, null, null, cancellationToken);
    }

    public Task<HotelExtraOfferDto> Handle(UpdateHotelExtraOfferCommand command, CancellationToken cancellationToken)
    {
        return SaveAsync(command.Fields, command.Id, command.ExpectedRevision, cancellationToken);
    }

    private Task<HotelExtraOfferDto> SaveAsync(
        HotelExtraOfferFields fields, int? recordId, long? expectedRevision, CancellationToken cancellationToken)
    {
        _hotelExtraValidator.Validate(fields, recordId, expectedRevision);
        var disabled = fields.IsDisabled ?? false;
        return _hotelExtraTypeRepository.WithLockedAsync(fields.ExtraTypeId, async type =>
        {
            if (type == null)
                throw new NotFoundException(ErrorMessages.HotelExtraTypeNotFound, ErrorCode.HotelExtraTypeNotFound);
            HotelExtraOffer entity;
            if (recordId is int id)
            {
                entity = await _hotelExtraOfferRepository.GetByIdAsync(id, cancellationToken)
                    ?? throw new NotFoundException(ErrorMessages.HotelExtraOfferNotFound, ErrorCode.HotelExtraOfferNotFound);
                if (entity.Revision != expectedRevision)
                    throw new ConflictException(ErrorMessages.HotelExtraOfferRevisionConflict, ErrorCode.HotelExtraOfferRevisionConflict);
                if (entity.HotelId != fields.HotelId || entity.ExtraTypeId != fields.ExtraTypeId)
                    throw new ConflictException(ErrorMessages.HotelExtraOfferIdentity, ErrorCode.HotelExtraOfferIdentity);
                if (type.IsDisabled && !disabled)
                    throw new ConflictException(ErrorMessages.HotelExtraTypeDisabled, ErrorCode.HotelExtraTypeDisabled);
                entity.Update(fields.Description, disabled, _dateTimeProvider.UtcNow);
            }
            else
            {
                var hotel = await _hotelRepository.GetByIdAsync(fields.HotelId, cancellationToken)
                    ?? throw new NotFoundException(ErrorMessages.HotelNotFound, ErrorCode.HotelNotFound);
                if (type.IsDisabled)
                    throw new ConflictException(ErrorMessages.HotelExtraTypeDisabled, ErrorCode.HotelExtraTypeDisabled);
                entity = new HotelExtraOffer(hotel, type, fields.Description, disabled, _dateTimeProvider.UtcNow);
                _hotelExtraOfferRepository.Add(entity);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return HotelExtraOfferMappings.ToDto(entity);
        }, cancellationToken);
    }
}
