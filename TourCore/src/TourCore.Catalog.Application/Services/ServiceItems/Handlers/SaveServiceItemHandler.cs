using TourCore.Application.Abstractions;
using TourCore.Application.Abstractions.Persistence;
using TourCore.Application.Abstractions.Persistence.Geography;
using TourCore.Application.Abstractions.Persistence.Services;
using TourCore.Application.Abstractions.Services;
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
    private readonly IServiceItemRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly IServiceOptionsRepository _options;
    private readonly ICityRepository _cities;
    private readonly ICountryRepository _countries;
    private readonly ServiceItemCommandValidator _validator;

    public SaveServiceItemHandler(
        IServiceItemRepository repository,
        IUnitOfWork unitOfWork,
        IDateTimeProvider dateTimeProvider,
        IServiceOptionsRepository options,
        ICityRepository cities,
        ICountryRepository countries,
        ServiceItemCommandValidator validator)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _dateTimeProvider = dateTimeProvider;
        _options = options;
        _cities = cities;
        _countries = countries;
        _validator = validator;
    }

    public async Task<ServiceItemDto> Handle(CreateServiceItemCommand command, CancellationToken cancellationToken)
    {
        var details = _validator.Validate(command);
        var (city, country) = await ResolveLocationAsync(details, cancellationToken);
        return await _options.WithLocksAsync(command.ServiceTypeId, null, async (type, _) =>
        {
            if (type.StorageKind != ServiceStorageKind.ServiceItems)
                throw InvalidClass();

            var createBase = !type.Parameters.Any(x => !x.IsDisabled);
            var entity = new ServiceItem(type.Id, details, city, _dateTimeProvider.UtcNow, createBase);
            await _repository.AddAsync(entity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Describe(entity, country);
        }, cancellationToken);
    }

    public async Task<ServiceItemDto> Handle(UpdateServiceItemCommand command, CancellationToken cancellationToken)
    {
        var details = _validator.Validate(command);
        var entity = await _repository.GetByIdAsync(command.Id, cancellationToken);
        if (entity == null)
            throw new NotFoundException(ErrorMessages.ServiceItemNotFound, ErrorCode.ServiceItemNotFound);

        if (entity.Revision != command.ExpectedRevision)
            throw new ConflictException(ErrorMessages.ServiceItemRevisionConflict, ErrorCode.ServiceItemRevisionConflict);

        if (entity.ServiceTypeId != command.ServiceTypeId)
            throw InvalidClass();

        var (city, country) = await ResolveLocationAsync(details, cancellationToken);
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
            city = await _cities.GetByIdAsync(cityId, cancellationToken)
                ?? throw new NotFoundException(ErrorMessages.CityNotFound, ErrorCode.CityNotFound);
            if (details.CountryId.HasValue && details.CountryId != city.CountryId)
                throw new ValidationException(new Dictionary<string, string[]>
                {
                    ["CityId"] = [ErrorCode.ServiceItemCityMismatch]
                });
        }

        if ((city?.CountryId ?? details.CountryId) is not int countryId)
            return (null, null);
        var country = await _countries.GetByIdAsync(countryId, cancellationToken)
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
