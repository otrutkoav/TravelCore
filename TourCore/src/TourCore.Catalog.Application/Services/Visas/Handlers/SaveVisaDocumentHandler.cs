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

namespace TourCore.Application.Services.Visas.Handlers;

public sealed class SaveVisaDocumentHandler :
    ICommandHandler<CreateVisaDocumentCommand, VisaDocumentDto>,
    ICommandHandler<UpdateVisaDocumentCommand, VisaDocumentDto>
{
    private readonly IVisaDocumentRepository _visaDocumentRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly VisaCommandValidator _visaCommandValidator;

    public SaveVisaDocumentHandler(
        IVisaDocumentRepository visaDocumentRepository,
        IUnitOfWork unitOfWork,
        IDateTimeProvider dateTimeProvider,
        VisaCommandValidator visaCommandValidator)
    {
        _visaDocumentRepository = visaDocumentRepository;
        _unitOfWork = unitOfWork;
        _dateTimeProvider = dateTimeProvider;
        _visaCommandValidator = visaCommandValidator;
    }

    public Task<VisaDocumentDto> Handle(CreateVisaDocumentCommand command, CancellationToken cancellationToken)
    {
        return SaveAsync(command.Fields, null, null, cancellationToken);
    }

    public Task<VisaDocumentDto> Handle(UpdateVisaDocumentCommand command, CancellationToken cancellationToken)
    {
        return SaveAsync(command.Fields, command.Id, command.ExpectedRevision, cancellationToken);
    }

    private async Task<VisaDocumentDto> SaveAsync(
        VisaDocumentFields fields, int? recordId, long? expectedRevision, CancellationToken cancellationToken)
    {
        _visaCommandValidator.Validate(fields, recordId, expectedRevision);
        var disabled = fields.IsDisabled ?? false;
        var countries = await _visaDocumentRepository.GetCountriesAsync(fields.CountryIds, cancellationToken);
        if (countries.Length != fields.CountryIds.Length)
            throw new ValidationException(new Dictionary<string, string[]>
            {
                ["CountryIds"] = [ErrorCode.VisaInvalidCountries]
            });

        VisaDocument entity;
        if (recordId is int id)
        {
            entity = await _visaDocumentRepository.GetByIdAsync(id, cancellationToken)
                ?? throw new NotFoundException(ErrorMessages.VisaDocumentNotFound, ErrorCode.VisaDocumentNotFound);
            if (entity.Revision != expectedRevision)
                throw new ConflictException(ErrorMessages.VisaDocumentRevisionConflict, ErrorCode.VisaDocumentRevisionConflict);
            entity.Update(fields.Name, fields.Description, countries, disabled, _dateTimeProvider.UtcNow);
        }
        else
        {
            entity = new VisaDocument(fields.Name, fields.Description, countries, disabled, _dateTimeProvider.UtcNow);
            _visaDocumentRepository.Add(entity);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return VisaDocumentMappings.ToDto(entity);
    }
}
