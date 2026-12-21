using TourCore.Application.Abstractions;
using TourCore.Application.Abstractions.Persistence;
using TourCore.Application.Abstractions.Persistence.Services;
using TourCore.Application.Abstractions.Services;
using TourCore.Application.Common.Errors;
using TourCore.Application.Common.Exceptions;
using TourCore.Application.Common.Queries;
using TourCore.Application.Services.ServiceOptions.Commands;
using TourCore.Application.Services.ServiceOptions.Mappings;
using TourCore.Application.Services.ServiceOptions.Queries;
using TourCore.Contracts.Common;
using TourCore.Contracts.Services.ServiceOptions;
using TourCore.Domain.Services.Entities;

namespace TourCore.Application.Services.ServiceOptions.Handlers;

public sealed class ServiceVariantsHandler :
    IQueryHandler<GetServiceVariantsQuery, PagedResponseDto<ServiceVariantDto>>,
    ICommandHandler<ResolveVariantCommand, VariantResultDto>,
    ICommandHandler<SetVariantStateCommand, VariantResultDto>
{
    private readonly IServiceOptionsRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDateTimeProvider _clock;
    private readonly PagedQueryExecutor _executor;

    public ServiceVariantsHandler(
        IServiceOptionsRepository repository, IUnitOfWork unitOfWork, IDateTimeProvider clock, PagedQueryExecutor executor)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _clock = clock;
        _executor = executor;
    }

    public async Task<PagedResponseDto<ServiceVariantDto>> Handle(GetServiceVariantsQuery query, CancellationToken cancellationToken)
    {
        var records = QuerySpecification.For(_repository).Where(x => x.ServiceItemId == query.ServiceItemId);
        if (query.Filter?.IsDisabled is bool disabled)
            records = records.Where(x => x.IsDisabled == disabled);
        if (query.Filter?.ValueId is int valueId)
            records = records.Where(x => x.Values.Any(v => v.ValueId == valueId));
        var selection = records.ApplySorting(query, ServiceVariantSortDefinition.Instance)
            .ThenBy(x => x.Id).Select(ServiceOptionMappings.Variant);
        var page = await _executor.ExecuteAsync(selection, query, cancellationToken);
        return new PagedResponseDto<ServiceVariantDto>(page.Items, page.Page, page.PageSize, page.TotalCount);
    }

    public Task<VariantResultDto> Handle(ResolveVariantCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;
        ValidateOwner(request.ServiceTypeId, request.Revision);
        if (request.Values == null || request.Values.Any(x => x == null))
            throw InvalidSelection();
        var choices = request.Values.Select(v => new VariantChoice(v.ParameterId, v.ValueId)).ToArray();

        return _repository.WithLocksAsync(request.ServiceTypeId, command.ServiceItemId, async (type, item) =>
        {
            if (item.IsDisabled)
                throw new ConflictException(ErrorMessages.ServiceItemDisabled, ErrorCode.ServiceItemDisabled);
            if (!ServiceVariant.Accepts(type, choices))
                throw InvalidSelection();

            var ids = choices.Select(x => x.ValueId).Order().ToArray();
            var match = await _repository.MatchAsync(item.Id, ids, cancellationToken);
            if (match != null)
            {
                if (match.IsDisabled)
                    throw new ConflictException(ErrorMessages.ServiceVariantDisabled, ErrorCode.ServiceVariantDisabled);
                return match.ToResult(item);
            }

            CheckRevision(item, request.Revision);
            var variant = item.AddVariant(type, choices, _clock.UtcNow);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return variant.ToResult(item);
        }, cancellationToken);
    }

    public Task<VariantResultDto> Handle(SetVariantStateCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;
        ValidateOwner(request.ServiceTypeId, request.Revision);
        if (!request.IsDisabled.HasValue)
            throw new ValidationException(new Dictionary<string, string[]> { ["IsDisabled"] = [ErrorCode.Required] });

        return _repository.WithLocksAsync(request.ServiceTypeId, command.ServiceItemId, async (type, item) =>
        {
            CheckRevision(item, request.Revision);
            var variant = await _repository.GetVariantAsync(item.Id, command.VariantId, cancellationToken)
                ?? throw new NotFoundException(ErrorMessages.ServiceVariantNotFound, ErrorCode.ServiceVariantNotFound);
            if (!request.IsDisabled.Value)
            {
                if (item.IsDisabled)
                    throw new ConflictException(ErrorMessages.ServiceItemDisabled, ErrorCode.ServiceItemDisabled);
                if (!ServiceVariant.Accepts(type, variant.Choices()))
                    throw InvalidSelection();
            }

            item.SetVariantDisabled(variant, type, request.IsDisabled.Value, _clock.UtcNow);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return variant.ToResult(item);
        }, cancellationToken);
    }

    private static void ValidateOwner(int typeId, long revision)
    {
        var errors = new Dictionary<string, string[]>();
        if (typeId <= 0)
            errors["ServiceTypeId"] = [ErrorCode.GreaterThanZero];
        if (revision <= 0)
            errors["Revision"] = [ErrorCode.GreaterThanZero];
        if (errors.Count > 0)
            throw new ValidationException(errors);
    }

    private static void CheckRevision(ServiceItem item, long revision)
    {
        if (item.Revision != revision)
            throw new ConflictException(ErrorMessages.ServiceItemRevisionConflict, ErrorCode.ServiceItemRevisionConflict);
    }

    private static ValidationException InvalidSelection()
    {
        return new ValidationException(new Dictionary<string, string[]> { ["Values"] = [ErrorCode.ServiceVariantInvalid] });
    }
}
