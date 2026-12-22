using TourCore.Application.Abstractions.Persistence.Finance;
using TourCore.Application.Abstractions.Persistence.Services;
using TourCore.Application.Abstractions.Persistence;
using TourCore.Application.Abstractions.Services;
using TourCore.Application.Abstractions;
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
    private readonly IServiceOptionsRepository _serviceOptionsRepository;
    private readonly IRateRepository _rateRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly InsuranceCoverageValidator _insuranceCoverageValidator;

    public SaveInsuranceCoverageHandler(
        IServiceOptionsRepository serviceOptionsRepository,
        IRateRepository rateRepository,
        IUnitOfWork unitOfWork,
        IDateTimeProvider dateTimeProvider,
        InsuranceCoverageValidator insuranceCoverageValidator)
    {
        _serviceOptionsRepository = serviceOptionsRepository;
        _rateRepository = rateRepository;
        _unitOfWork = unitOfWork;
        _dateTimeProvider = dateTimeProvider;
        _insuranceCoverageValidator = insuranceCoverageValidator;
    }

    public Task<VariantResultDto> Handle(SaveInsuranceCoverageCommand command, CancellationToken cancellationToken)
    {
        var details = _insuranceCoverageValidator.Validate(command);
        return _serviceOptionsRepository.WithLocksAsync((int)ServiceTypeEnum.Insurance, command.ServiceItemId, async (_, item) =>
        {
            if (item.Revision != command.ExpectedRevision)
                throw new ConflictException(ErrorMessages.ServiceItemRevisionConflict, ErrorCode.ServiceItemRevisionConflict);
            if (item.IsDisabled)
                throw new ConflictException(ErrorMessages.ServiceItemDisabled, ErrorCode.ServiceItemDisabled);
            var variant = await _serviceOptionsRepository.GetVariantAsync(item.Id, command.VariantId, cancellationToken)
                ?? throw new NotFoundException(ErrorMessages.ServiceVariantNotFound, ErrorCode.ServiceVariantNotFound);
            if (variant.IsDisabled)
                throw new ConflictException(ErrorMessages.ServiceVariantDisabled, ErrorCode.ServiceVariantDisabled);
            if (details.RateId is int rateId && await _rateRepository.GetByIdAsync(rateId, cancellationToken) == null)
                throw new NotFoundException(ErrorMessages.RateNotFound, ErrorCode.RateNotFound);

            item.SetInsuranceCoverage(variant, details, _dateTimeProvider.UtcNow);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return variant.ToResult(item);
        }, cancellationToken);
    }
}
