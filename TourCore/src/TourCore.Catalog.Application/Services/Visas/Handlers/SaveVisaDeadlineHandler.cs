using TourCore.Application.Abstractions.Persistence.Geography;
using TourCore.Application.Abstractions.Persistence.Services;
using TourCore.Application.Abstractions.Persistence;
using TourCore.Application.Abstractions.Services;
using TourCore.Application.Abstractions;
using TourCore.Application.Common.Errors;
using TourCore.Application.Common.Exceptions;
using TourCore.Application.Services.Visas.Commands;
using TourCore.Application.Services.Visas.Mappings;
using TourCore.Application.Services.Visas.Validators;
using TourCore.Contracts.Services.Visas;
using TourCore.Domain.Services.Entities;
using TourCore.Domain.Services.Enums;

namespace TourCore.Application.Services.Visas.Handlers;

public sealed class SaveVisaDeadlineHandler :
    ICommandHandler<CreateVisaDeadlineCommand, VisaDeadlineDto>,
    ICommandHandler<UpdateVisaDeadlineCommand, VisaDeadlineDto>
{
    private readonly IVisaDeadlineRepository _visaDeadlineRepository;
    private readonly IServiceItemRepository _serviceItemRepository;
    private readonly ICityRepository _cityRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly VisaCommandValidator _visaCommandValidator;

    public SaveVisaDeadlineHandler(
        IVisaDeadlineRepository visaDeadlineRepository,
        IServiceItemRepository serviceItemRepository,
        ICityRepository cityRepository,
        IUnitOfWork unitOfWork,
        IDateTimeProvider dateTimeProvider,
        VisaCommandValidator visaCommandValidator)
    {
        _visaDeadlineRepository = visaDeadlineRepository;
        _serviceItemRepository = serviceItemRepository;
        _cityRepository = cityRepository;
        _unitOfWork = unitOfWork;
        _dateTimeProvider = dateTimeProvider;
        _visaCommandValidator = visaCommandValidator;
    }

    public Task<VisaDeadlineDto> Handle(CreateVisaDeadlineCommand command, CancellationToken cancellationToken)
    {
        return SaveAsync(command.Fields, null, null, cancellationToken);
    }

    public Task<VisaDeadlineDto> Handle(UpdateVisaDeadlineCommand command, CancellationToken cancellationToken)
    {
        return SaveAsync(command.Fields, command.Id, command.ExpectedRevision, cancellationToken);
    }

    private Task<VisaDeadlineDto> SaveAsync(
        VisaDeadlineFields fields, int? recordId, long? expectedRevision, CancellationToken cancellationToken)
    {
        _visaCommandValidator.Validate(fields, recordId, expectedRevision);
        var disabled = fields.IsDisabled ?? false;
        return _serviceItemRepository.WithLockedAsync(fields.ServiceItemId, async visa =>
        {
            if (visa == null)
                throw new NotFoundException(ErrorMessages.ServiceItemNotFound, ErrorCode.ServiceItemNotFound);
            if (visa.ServiceTypeId != (int)ServiceTypeEnum.Visa || !visa.CountryId.HasValue)
                throw new ValidationException(new Dictionary<string, string[]>
                {
                    ["ServiceItemId"] = [ErrorCode.VisaInvalidService]
                });
            if (visa.IsDisabled && (!recordId.HasValue || !disabled))
                throw new ConflictException(ErrorMessages.ServiceItemDisabled, ErrorCode.ServiceItemDisabled);
            var city = await _cityRepository.GetByIdAsync(fields.CityId, cancellationToken)
                ?? throw new NotFoundException(ErrorMessages.CityNotFound, ErrorCode.CityNotFound);

            VisaDeadline entity;
            if (recordId is int id)
            {
                entity = await _visaDeadlineRepository.GetByIdAsync(id, cancellationToken)
                    ?? throw new NotFoundException(ErrorMessages.VisaDeadlineNotFound, ErrorCode.VisaDeadlineNotFound);
                if (entity.ServiceItemId != visa.Id)
                    throw new ConflictException(ErrorMessages.VisaInvalidService, ErrorCode.VisaInvalidService);
                if (entity.Revision != expectedRevision)
                    throw new ConflictException(ErrorMessages.VisaDeadlineRevisionConflict, ErrorCode.VisaDeadlineRevisionConflict);
                entity.Update(city, fields.ArrivalDate, fields.SubmissionDate, disabled, _dateTimeProvider.UtcNow);
            }
            else
            {
                entity = new VisaDeadline(visa, city, fields.ArrivalDate, fields.SubmissionDate, disabled, _dateTimeProvider.UtcNow);
                _visaDeadlineRepository.Add(entity);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return VisaDeadlineMappings.ToDto(entity);
        }, cancellationToken);
    }
}
