using TourCore.Application.Abstractions;
using TourCore.Application.Abstractions.Persistence;
using TourCore.Application.Abstractions.Persistence.Geography;
using TourCore.Application.Abstractions.Persistence.Services;
using TourCore.Application.Abstractions.Services;
using TourCore.Application.Common.Errors;
using TourCore.Application.Common.Exceptions;
using TourCore.Application.Services.Visas.Commands;
using TourCore.Application.Services.Visas.Validators;
using TourCore.Contracts.Services.Visas;
using TourCore.Domain.Services.Entities;
using TourCore.Domain.Services.Enums;

namespace TourCore.Application.Services.Visas.Handlers;

public sealed class SaveVisaDeadlineHandler : ICommandHandler<SaveVisaDeadlineCommand, VisaDeadlineDto>
{
    private readonly IVisaDeadlineRepository _repository;
    private readonly IServiceItemRepository _items;
    private readonly ICityRepository _cities;
    private readonly IUnitOfWork _unit;
    private readonly IDateTimeProvider _clock;
    private readonly VisaCommandValidator _validator;

    public SaveVisaDeadlineHandler(
        IVisaDeadlineRepository repository,
        IServiceItemRepository items,
        ICityRepository cities,
        IUnitOfWork unit,
        IDateTimeProvider clock,
        VisaCommandValidator validator)
    {
        _repository = repository;
        _items = items;
        _cities = cities;
        _unit = unit;
        _clock = clock;
        _validator = validator;
    }

    public async Task<VisaDeadlineDto> Handle(SaveVisaDeadlineCommand command, CancellationToken cancellationToken)
    {
        _validator.Validate(command);
        var request = command.Request;
        var disabled = request.IsDisabled ?? false;
        var visa = await _items.GetByIdAsync(request.ServiceItemId, cancellationToken)
            ?? throw new NotFoundException(ErrorMessages.ServiceItemNotFound, ErrorCode.ServiceItemNotFound);
        if (visa.ServiceTypeId != (int)ServiceTypeEnum.Visa || !visa.CountryId.HasValue)
            throw new ValidationException(new Dictionary<string, string[]>
            {
                ["ServiceItemId"] = [ErrorCode.VisaInvalidService]
            });
        if (visa.IsDisabled && (!command.Id.HasValue || !disabled))
            throw new ConflictException(ErrorMessages.ServiceItemDisabled, ErrorCode.ServiceItemDisabled);
        var city = await _cities.GetByIdAsync(request.CityId, cancellationToken)
            ?? throw new NotFoundException(ErrorMessages.CityNotFound, ErrorCode.CityNotFound);

        VisaDeadline entity;
        if (command.Id is int id)
        {
            entity = await _repository.GetByIdAsync(id, cancellationToken)
                ?? throw new NotFoundException(ErrorMessages.VisaDeadlineNotFound, ErrorCode.VisaDeadlineNotFound);
            if (entity.ServiceItemId != visa.Id)
                throw new ConflictException(ErrorMessages.VisaInvalidService, ErrorCode.VisaInvalidService);
            if (entity.Revision != request.Revision)
                throw new ConflictException(ErrorMessages.VisaDeadlineRevisionConflict, ErrorCode.VisaDeadlineRevisionConflict);
            entity.Update(city, request.ArrivalDate, request.SubmissionDate, disabled, _clock.UtcNow);
        }
        else
        {
            entity = new VisaDeadline(visa, city, request.ArrivalDate, request.SubmissionDate, disabled, _clock.UtcNow);
            _repository.Add(entity);
        }

        await _unit.SaveChangesAsync(cancellationToken);
        return GetVisaDeadlinesHandler.ToDto(entity);
    }
}
