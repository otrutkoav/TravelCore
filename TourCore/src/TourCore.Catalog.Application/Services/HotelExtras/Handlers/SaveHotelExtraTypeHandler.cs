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

public sealed class SaveHotelExtraTypeHandler :
    ICommandHandler<CreateHotelExtraTypeCommand, HotelExtraTypeDto>,
    ICommandHandler<UpdateHotelExtraTypeCommand, HotelExtraTypeDto>
{
    private readonly IHotelExtraTypeRepository _hotelExtraTypeRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly HotelExtraValidator _hotelExtraValidator;

    public SaveHotelExtraTypeHandler(
        IHotelExtraTypeRepository hotelExtraTypeRepository,
        IUnitOfWork unitOfWork,
        IDateTimeProvider dateTimeProvider,
        HotelExtraValidator hotelExtraValidator)
    {
        _hotelExtraTypeRepository = hotelExtraTypeRepository;
        _unitOfWork = unitOfWork;
        _dateTimeProvider = dateTimeProvider;
        _hotelExtraValidator = hotelExtraValidator;
    }

    public Task<HotelExtraTypeDto> Handle(CreateHotelExtraTypeCommand command, CancellationToken cancellationToken)
    {
        return SaveAsync(command.Fields, null, null, cancellationToken);
    }

    public Task<HotelExtraTypeDto> Handle(UpdateHotelExtraTypeCommand command, CancellationToken cancellationToken)
    {
        return SaveAsync(command.Fields, command.Id, command.ExpectedRevision, cancellationToken);
    }

    private async Task<HotelExtraTypeDto> SaveAsync(
        HotelExtraTypeFields fields, int? recordId, long? expectedRevision, CancellationToken cancellationToken)
    {
        _hotelExtraValidator.Validate(fields, recordId, expectedRevision);
        var disabled = fields.IsDisabled ?? false;
        HotelExtraType entity;
        if (recordId is int id)
        {
            entity = await _hotelExtraTypeRepository.GetByIdAsync(id, cancellationToken)
                ?? throw new NotFoundException(ErrorMessages.HotelExtraTypeNotFound, ErrorCode.HotelExtraTypeNotFound);
            if (entity.Revision != expectedRevision)
                throw new ConflictException(ErrorMessages.HotelExtraTypeRevisionConflict, ErrorCode.HotelExtraTypeRevisionConflict);
            entity.Update(fields.Name, fields.NameEn, fields.Code, disabled, _dateTimeProvider.UtcNow);
        }
        else
        {
            entity = new HotelExtraType(fields.Name, fields.NameEn, fields.Code, disabled, _dateTimeProvider.UtcNow);
            _hotelExtraTypeRepository.Add(entity);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return HotelExtraTypeMappings.ToDto(entity);
    }
}
