using TourCore.Application.Abstractions;
using TourCore.Application.Abstractions.Persistence;
using TourCore.Application.Abstractions.Persistence.Services;
using TourCore.Application.Abstractions.Services;
using TourCore.Application.Common.Errors;
using TourCore.Application.Common.Exceptions;
using TourCore.Application.Services.Visas.Commands;
using TourCore.Application.Services.Visas.Validators;
using TourCore.Contracts.Services.Visas;
using TourCore.Domain.Services.Entities;

namespace TourCore.Application.Services.Visas.Handlers;

public sealed class SaveVisaDocumentHandler : ICommandHandler<SaveVisaDocumentCommand, VisaDocumentDto>
{
    private readonly IVisaDocumentRepository _repository;
    private readonly IUnitOfWork _unit;
    private readonly IDateTimeProvider _clock;
    private readonly VisaCommandValidator _validator;

    public SaveVisaDocumentHandler(
        IVisaDocumentRepository repository,
        IUnitOfWork unit,
        IDateTimeProvider clock,
        VisaCommandValidator validator)
    {
        _repository = repository;
        _unit = unit;
        _clock = clock;
        _validator = validator;
    }

    public async Task<VisaDocumentDto> Handle(SaveVisaDocumentCommand command, CancellationToken cancellationToken)
    {
        _validator.Validate(command);
        var request = command.Request;
        var disabled = request.IsDisabled ?? false;
        var countries = await _repository.GetCountriesAsync(request.CountryIds, cancellationToken);
        if (countries.Length != request.CountryIds.Length)
            throw new ValidationException(new Dictionary<string, string[]>
            {
                ["CountryIds"] = [ErrorCode.VisaInvalidCountries]
            });

        VisaDocument entity;
        if (command.Id is int id)
        {
            entity = await _repository.GetByIdAsync(id, cancellationToken)
                ?? throw new NotFoundException(ErrorMessages.VisaDocumentNotFound, ErrorCode.VisaDocumentNotFound);
            if (entity.Revision != request.Revision)
                throw new ConflictException(ErrorMessages.VisaDocumentRevisionConflict, ErrorCode.VisaDocumentRevisionConflict);
            entity.Update(request.Name, request.Description, countries, disabled, _clock.UtcNow);
        }
        else
        {
            entity = new VisaDocument(request.Name, request.Description, countries, disabled, _clock.UtcNow);
            _repository.Add(entity);
        }

        await _unit.SaveChangesAsync(cancellationToken);
        return GetVisaDocumentsHandler.ToDto(entity);
    }
}
