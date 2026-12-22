using TourCore.Application.Abstractions.Persistence.Geography;
using TourCore.Application.Abstractions.Persistence.Services;
using TourCore.Application.Abstractions.Persistence;
using TourCore.Application.Abstractions.Services;
using TourCore.Application.Abstractions;
using TourCore.Application.Common.Errors;
using TourCore.Application.Common.Exceptions;
using TourCore.Application.Services.ServiceItems.Commands;
using TourCore.Application.Services.ServiceItems.Mappings;
using TourCore.Application.Services.ServiceItems.Validators;
using TourCore.Contracts.Services.ServiceItems;
using TourCore.Domain.Geography.Entities;
using TourCore.Domain.Services.Entities;
using TourCore.Domain.Services.Enums;

namespace TourCore.Application.Services.ServiceItems.Handlers;

public sealed class SaveServiceItemHandler :
    ICommandHandler<CreateServiceItemCommand, ServiceItemDto>,
    ICommandHandler<UpdateServiceItemCommand, ServiceItemDto>
{
    private readonly IServiceItemRepository _serviceItemRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly IServiceOptionsRepository _serviceOptionsRepository;
    private readonly ICityRepository _cityRepository;
    private readonly ICountryRepository _countryRepository;
    private readonly ServiceItemCommandValidator _serviceItemCommandValidator;

    public SaveServiceItemHandler(
        IServiceItemRepository serviceItemRepository,
        IUnitOfWork unitOfWork,
        IDateTimeProvider dateTimeProvider,
        IServiceOptionsRepository serviceOptionsRepository,
        ICityRepository cityRepository,
        ICountryRepository countryRepository,
        ServiceItemCommandValidator serviceItemCommandValidator)
    {
        _serviceItemRepository = serviceItemRepository;
        _unitOfWork = unitOfWork;
        _dateTimeProvider = dateTimeProvider;
        _serviceOptionsRepository = serviceOptionsRepository;
        _cityRepository = cityRepository;
        _countryRepository = countryRepository;
        _serviceItemCommandValidator = serviceItemCommandValidator;
    }

    public async Task<ServiceItemDto> Handle(CreateServiceItemCommand command, CancellationToken cancellationToken)
    {
        var details = _serviceItemCommandValidator.Validate(command);
        var (city, country) = await ResolveLocationAsync(details, cancellationToken);
        return await _serviceOptionsRepository.WithLocksAsync(command.ServiceTypeId, null, async (type, _) =>
        {
            if (type.StorageKind != ServiceStorageKind.ServiceItems)
                throw InvalidClass();

            var createBase = !type.Parameters.Any(x => !x.IsDisabled);
            var entity = new ServiceItem(type.Id, details, city, _dateTimeProvider.UtcNow, createBase);
            await _serviceItemRepository.AddAsync(entity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Describe(entity, country);
        }, cancellationToken);
    }

    public async Task<ServiceItemDto> Handle(UpdateServiceItemCommand command, CancellationToken cancellationToken)
    {
        var details = _serviceItemCommandValidator.Validate(command);
        if (command.ServiceTypeId == (int)ServiceTypeEnum.Visa)
            return await _serviceItemRepository.WithLockedAsync(command.Id,
                visa => UpdateAsync(visa, command, details, cancellationToken), cancellationToken);

        var entity = await _serviceItemRepository.GetByIdAsync(command.Id, cancellationToken);
        return await UpdateAsync(entity, command, details, cancellationToken);
    }

    private async Task<ServiceItemDto> UpdateAsync(
        ServiceItem entity, UpdateServiceItemCommand command, ServiceItemDetails details, CancellationToken cancellationToken)
    {
        if (entity == null)
            throw new NotFoundException(ErrorMessages.ServiceItemNotFound, ErrorCode.ServiceItemNotFound);

        if (entity.Revision != command.ExpectedRevision)
            throw new ConflictException(ErrorMessages.ServiceItemRevisionConflict, ErrorCode.ServiceItemRevisionConflict);

        if (entity.ServiceTypeId != command.ServiceTypeId)
            throw InvalidClass();

        var (city, country) = await ResolveLocationAsync(details, cancellationToken);
        if (entity.ServiceTypeId == (int)ServiceTypeEnum.Visa && entity.CountryId != details.CountryId
            && await _serviceItemRepository.HasVisaDeadlinesAsync(entity.Id, cancellationToken))
            throw new ConflictException(ErrorMessages.VisaCountryInUse, ErrorCode.VisaCountryInUse);

        entity.Update(details, city, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Describe(entity, country);
    }

    private static ServiceItemDto Describe(ServiceItem entity, Country country)
    {
        var dto = entity.ToDto();
        dto.CountryName = country?.Name;
        return dto;
    }

    private async Task<(City City, Country Country)> ResolveLocationAsync(
        ServiceItemDetails details,
        CancellationToken cancellationToken)
    {
        City city = null;
        if (details.CityId is int cityId)
        {
            city = await _cityRepository.GetByIdAsync(cityId, cancellationToken)
                ?? throw new NotFoundException(ErrorMessages.CityNotFound, ErrorCode.CityNotFound);
            if (details.CountryId.HasValue && details.CountryId != city.CountryId)
                throw new ValidationException(new Dictionary<string, string[]>
                {
                    ["CityId"] = [ErrorCode.ServiceItemCityMismatch]
                });
        }

        if ((city?.CountryId ?? details.CountryId) is not int countryId)
            return (null, null);
        var country = await _countryRepository.GetByIdAsync(countryId, cancellationToken)
            ?? throw new NotFoundException(ErrorMessages.CountryNotFound, ErrorCode.CountryNotFound);
        return (city, country);
    }

    private static ValidationException InvalidClass()
    {
        return new ValidationException(new Dictionary<string, string[]>
        {
            ["ServiceTypeId"] = [ErrorCode.ServiceItemInvalidClass]
        });
    }
}
