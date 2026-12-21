using TourCore.Application.Abstractions;
using TourCore.Application.Abstractions.Persistence;
using TourCore.Application.Abstractions.Persistence.Services;
using TourCore.Application.Abstractions.Services;
using TourCore.Application.Common.Errors;
using TourCore.Application.Common.Exceptions;
using TourCore.Application.Services.ServiceOptions.Commands;
using TourCore.Application.Services.ServiceOptions.Mappings;
using TourCore.Application.Services.ServiceOptions.Queries;
using TourCore.Contracts.Services.ServiceOptions;
using TourCore.Domain.Services.Entities;
using TourCore.Domain.Services.Enums;

namespace TourCore.Application.Services.ServiceOptions.Handlers;

public sealed class ServiceParametersHandler :
    IQueryHandler<GetParametersQuery, ServiceParametersDto>,
    ICommandHandler<SaveParametersCommand, ServiceParametersDto>
{
    private readonly IServiceOptionsRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDateTimeProvider _clock;

    public ServiceParametersHandler(IServiceOptionsRepository repository, IUnitOfWork unitOfWork, IDateTimeProvider clock)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _clock = clock;
    }

    public async Task<ServiceParametersDto> Handle(GetParametersQuery query, CancellationToken cancellationToken)
    {
        var type = await _repository.GetDefinitionAsync(query.ServiceTypeId, cancellationToken)
            ?? throw new NotFoundException(ErrorMessages.ServiceTypeNotFound, ErrorCode.ServiceTypeNotFound);
        EnsureCommon(type);
        return type.ToParametersDto();
    }

    public Task<ServiceParametersDto> Handle(SaveParametersCommand command, CancellationToken cancellationToken)
    {
        var definition = command.Definition;
        if (definition?.Revision is null or <= 0)
            throw Invalid("Revision", ErrorCode.GreaterThanZero);
        if (definition.Parameters == null || definition.Parameters.Any(p => p?.Values == null || p.Values.Any(v => v == null)))
            throw Invalid("Parameters", ErrorCode.ServiceParametersInvalid);

        var parameters = definition.Parameters.Select(p => new ParameterDefinition(
            p.Id, p.Code, p.Name, p.NameEn, p.SortOrder, p.IsDisabled, p.IsRequired,
            p.Values.Select(v => new ParameterValueDefinition(
                v.Id, v.Code, v.Name, v.NameEn, v.SortOrder, v.IsDisabled)).ToArray())).ToArray();

        return _repository.WithLocksAsync(command.ServiceTypeId, null, async (type, _) =>
        {
            EnsureCommon(type);
            if (type.Revision != definition.Revision)
                throw new ConflictException(ErrorMessages.ServiceTypeRevisionConflict, ErrorCode.ServiceTypeRevisionConflict);
            if (!ServiceParameter.CanApply(type.Parameters, parameters))
                throw Invalid("Parameters", ErrorCode.ServiceParametersInvalid);

            var active = parameters.Where(p => !p.IsDisabled).ToArray();
            var required = active.Where(p => p.IsRequired).Select(p => p.Id).ToArray();
            var allowed = active.SelectMany(p => p.Values).Where(v => !v.IsDisabled && v.Id > 0)
                .Select(v => v.Id).ToArray();
            var affected = await _repository.FindAffectedAsync(type.Id, required, allowed, cancellationToken);
            if (affected.Length != 0)
                throw new ConflictException($"{ErrorMessages.ServiceParametersInUse} — {string.Join(", ", affected)}.",
                    ErrorCode.ServiceParametersInUse);

            type.SetParameters(parameters, _clock.UtcNow);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return type.ToParametersDto();
        }, cancellationToken);
    }

    private static void EnsureCommon(ServiceType type)
    {
        if (type.StorageKind != ServiceStorageKind.ServiceItems)
            throw Invalid("ServiceTypeId", ErrorCode.ServiceItemInvalidClass);
    }

    private static ValidationException Invalid(string field, string code)
    {
        return new ValidationException(new Dictionary<string, string[]> { [field] = [code] });
    }
}
