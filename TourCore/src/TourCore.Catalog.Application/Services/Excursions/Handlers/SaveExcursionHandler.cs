using TourCore.Application.Abstractions.Persistence.Geography;
using TourCore.Application.Abstractions.Persistence.Services;
using TourCore.Application.Abstractions.Persistence;
using TourCore.Application.Abstractions.Services;
using TourCore.Application.Abstractions;
using TourCore.Application.Common.Errors;
using TourCore.Application.Common.Exceptions;
using TourCore.Application.Services.Excursions.Commands;
using TourCore.Application.Services.Excursions.Mappings;
using TourCore.Application.Services.Excursions.Validators;
using TourCore.Contracts.Services.Excursions;
using TourCore.Domain.Geography.Entities;
using TourCore.Domain.Services.Entities;

namespace TourCore.Application.Services.Excursions.Handlers;

public sealed class SaveExcursionHandler :
    ICommandHandler<CreateExcursionCommand, ExcursionDto>,
    ICommandHandler<UpdateExcursionCommand, ExcursionDto>
{
    private readonly IExcursionRepository _excursionRepository;
    private readonly ICityRepository _cityRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly ExcursionCommandValidator _excursionCommandValidator;

    public SaveExcursionHandler(
        IExcursionRepository excursionRepository,
        ICityRepository cityRepository,
        IUnitOfWork unitOfWork,
        IDateTimeProvider dateTimeProvider,
        ExcursionCommandValidator excursionCommandValidator)
    {
        _excursionRepository = excursionRepository;
        _cityRepository = cityRepository;
        _unitOfWork = unitOfWork;
        _dateTimeProvider = dateTimeProvider;
        _excursionCommandValidator = excursionCommandValidator;
    }

    public async Task<ExcursionDto> Handle(CreateExcursionCommand command, CancellationToken cancellationToken)
    {
        var details = _excursionCommandValidator.Validate(command);
        var city = await CheckReferencesAsync(details, command.CountryId, cancellationToken);
        var entity = new Excursion(details, _dateTimeProvider.UtcNow);
        await _excursionRepository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return entity.ToDto(city);
    }

    public async Task<ExcursionDto> Handle(UpdateExcursionCommand command, CancellationToken cancellationToken)
    {
        var details = _excursionCommandValidator.Validate(command);
        var entity = await _excursionRepository.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(ErrorMessages.ExcursionNotFound, ErrorCode.ExcursionNotFound);

        if (entity.Revision != command.ExpectedRevision)
            throw new ConflictException(ErrorMessages.ExcursionRevisionConflict, ErrorCode.ExcursionRevisionConflict);

        var city = await CheckReferencesAsync(details, command.CountryId, cancellationToken);
        entity.Update(details, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return entity.ToDto(city);
    }

    private async Task<City> CheckReferencesAsync(ExcursionDetails details, int? countryId, CancellationToken cancellationToken)
    {
        var city = await _cityRepository.GetByIdAsync(details.CityId, cancellationToken)
            ?? throw new NotFoundException(ErrorMessages.CityNotFound, ErrorCode.CityNotFound);
        if (countryId.HasValue && countryId != city.CountryId)
            throw new ValidationException(new Dictionary<string, string[]> { ["CityId"] = [ErrorCode.ServiceItemCityMismatch] });
        if (!await _excursionRepository.AllHotelsExistAsync(details.StartHotelIds, cancellationToken))
            throw new NotFoundException(ErrorMessages.HotelNotFound, ErrorCode.HotelNotFound);
        if (!await _excursionRepository.AllTransportsExistAsync(details.TransportIds, cancellationToken))
            throw new NotFoundException(ErrorMessages.TransportNotFound, ErrorCode.TransportNotFound);
        return city;
    }
}
