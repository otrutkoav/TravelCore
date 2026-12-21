using TourCore.Application.Abstractions;
using TourCore.Application.Abstractions.Persistence;
using TourCore.Application.Abstractions.Persistence.Finance;
using TourCore.Application.Abstractions.Persistence.Services;
using TourCore.Application.Abstractions.Services;
using TourCore.Application.Common.Errors;
using TourCore.Application.Common.Exceptions;
using TourCore.Application.Services.ServiceOptions.Commands;
using TourCore.Application.Services.ServiceOptions.Mappings;
using TourCore.Application.Services.ServiceOptions.Validators;
using TourCore.Contracts.Services.ServiceOptions;
using TourCore.Domain.Services.Enums;

namespace TourCore.Application.Services.ServiceOptions.Handlers;

public sealed class SaveInsuranceCoverageHandler : ICommandHandler<SaveInsuranceCoverageCommand, VariantResultDto>
{
    private readonly IServiceOptionsRepository _repository;
    private readonly IRateRepository _rates;
    private readonly IUnitOfWork _unit;
    private readonly IDateTimeProvider _clock;
    private readonly InsuranceCoverageValidator _validator;

    public SaveInsuranceCoverageHandler(
        IServiceOptionsRepository repository,
        IRateRepository rates,
        IUnitOfWork unit,
        IDateTimeProvider clock,
        InsuranceCoverageValidator validator)
    {
        _repository = repository;
        _rates = rates;
        _unit = unit;
        _clock = clock;
        _validator = validator;
    }

    public Task<VariantResultDto> Handle(SaveInsuranceCoverageCommand command, CancellationToken cancellationToken)
    {
        var details = _validator.Validate(command.Request);
        return _repository.WithLocksAsync((int)ServiceTypeEnum.Insurance, command.ServiceItemId, async (_, item) =>
        {
            if (item.Revision != command.Request.Revision)
                throw new ConflictException(ErrorMessages.ServiceItemRevisionConflict, ErrorCode.ServiceItemRevisionConflict);
            if (item.IsDisabled)
                throw new ConflictException(ErrorMessages.ServiceItemDisabled, ErrorCode.ServiceItemDisabled);
            var variant = await _repository.GetVariantAsync(item.Id, command.VariantId, cancellationToken)
                ?? throw new NotFoundException(ErrorMessages.ServiceVariantNotFound, ErrorCode.ServiceVariantNotFound);
            if (variant.IsDisabled)
                throw new ConflictException(ErrorMessages.ServiceVariantDisabled, ErrorCode.ServiceVariantDisabled);
            if (details.RateId is int rateId && await _rates.GetByIdAsync(rateId, cancellationToken) == null)
                throw new NotFoundException(ErrorMessages.RateNotFound, ErrorCode.RateNotFound);

            item.SetInsuranceCoverage(variant, details, _clock.UtcNow);
            await _unit.SaveChangesAsync(cancellationToken);
            return variant.ToResult(item);
        }, cancellationToken);
    }
}
