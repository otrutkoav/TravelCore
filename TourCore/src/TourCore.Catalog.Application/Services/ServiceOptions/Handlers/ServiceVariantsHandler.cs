using TourCore.Application.Abstractions.Persistence.Services;
using TourCore.Application.Abstractions.Persistence;
using TourCore.Application.Abstractions.Services;
using TourCore.Application.Abstractions;
using TourCore.Application.Common.Errors;
using TourCore.Application.Common.Exceptions;
using TourCore.Application.Common.Queries;
using TourCore.Application.Services.ServiceOptions.Commands;
using TourCore.Application.Services.ServiceOptions.Mappings;
using TourCore.Application.Services.ServiceOptions.Queries;
using TourCore.Application.Services.ServiceOptions.Validators;
using TourCore.Contracts.Common;
using TourCore.Contracts.Services.ServiceOptions;
using TourCore.Domain.Services.Entities;
using TourCore.Domain.Services.Enums;

namespace TourCore.Application.Services.ServiceOptions.Handlers;

public sealed class ServiceVariantsHandler :
    IQueryHandler<GetServiceVariantsQuery, PagedResponseDto<ServiceVariantDto>>,
    IQueryHandler<GetServiceVariantQuery, ServiceVariantDto>,
    ICommandHandler<ResolveVariantCommand, ResolveVariantResult>,
    ICommandHandler<SetVariantStateCommand, VariantResultDto>
{
    private readonly IServiceOptionsRepository _serviceOptionsRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly PagedQueryExecutor _pagedQueryExecutor;

    public ServiceVariantsHandler(
        IServiceOptionsRepository serviceOptionsRepository, IUnitOfWork unitOfWork, IDateTimeProvider dateTimeProvider, PagedQueryExecutor pagedQueryExecutor)
    {
        _serviceOptionsRepository = serviceOptionsRepository;
        _unitOfWork = unitOfWork;
        _dateTimeProvider = dateTimeProvider;
        _pagedQueryExecutor = pagedQueryExecutor;
    }

    public async Task<PagedResponseDto<ServiceVariantDto>> Handle(GetServiceVariantsQuery query, CancellationToken cancellationToken)
    {
        var records = QuerySpecification.For(_serviceOptionsRepository).Where(x => x.ServiceItemId == query.ServiceItemId);
        if (query.Filter?.IsDisabled is bool disabled)
            records = records.Where(x => x.IsDisabled == disabled);
        if (query.Filter?.ValueId is int valueId)
            records = records.Where(x => x.Values.Any(v => v.ValueId == valueId));
        var selection = records.ApplySorting(query, ServiceVariantSortDefinition.Instance)
            .ThenBy(x => x.Id).Select(ServiceOptionMappings.Variant);
        var page = await _pagedQueryExecutor.ExecuteAsync(selection, query, cancellationToken);
        return new PagedResponseDto<ServiceVariantDto>(page.Items, page.Page, page.PageSize, page.TotalCount);
    }

    public async Task<ServiceVariantDto> Handle(GetServiceVariantQuery query, CancellationToken cancellationToken)
    {
        var variant = await _serviceOptionsRepository.GetVariantAsync(query.ServiceItemId, query.VariantId, cancellationToken)
            ?? throw new NotFoundException(ErrorMessages.ServiceVariantNotFound, ErrorCode.ServiceVariantNotFound);
        return ServiceOptionMappings.ToDto(variant);
    }

    public Task<ResolveVariantResult> Handle(ResolveVariantCommand command, CancellationToken cancellationToken)
    {
        var choices = ServiceOptionValidator.Validate(command);
        return _serviceOptionsRepository.WithLocksAsync(command.ServiceTypeId, command.ServiceItemId, async (type, item) =>
        {
            if (item.IsDisabled)
                throw new ConflictException(ErrorMessages.ServiceItemDisabled, ErrorCode.ServiceItemDisabled);
            // A match must not grant a fresh write revision to a stale insurance editor.
            if (item.ServiceTypeId == (int)ServiceTypeEnum.Insurance)
                CheckRevision(item, command.ExpectedRevision);
            if (!ServiceVariant.Accepts(type, choices))
                throw InvalidSelection();

            var ids = choices.Select(x => x.ValueId).Order().ToArray();
            var match = await _serviceOptionsRepository.MatchAsync(item.Id, ids, cancellationToken);
            if (match != null)
            {
                if (match.IsDisabled)
                    throw new ConflictException(ErrorMessages.ServiceVariantDisabled, ErrorCode.ServiceVariantDisabled);
                return new ResolveVariantResult(match.ToResult(item), false);
            }

            CheckRevision(item, command.ExpectedRevision);
            var variant = item.AddVariant(type, choices, _dateTimeProvider.UtcNow);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return new ResolveVariantResult(variant.ToResult(item), true);
        }, cancellationToken);
    }

    public Task<VariantResultDto> Handle(SetVariantStateCommand command, CancellationToken cancellationToken)
    {
        ServiceOptionValidator.Validate(command);
        return _serviceOptionsRepository.WithLocksAsync(command.ServiceTypeId, command.ServiceItemId, async (type, item) =>
        {
            CheckRevision(item, command.ExpectedRevision);
            var variant = await _serviceOptionsRepository.GetVariantAsync(item.Id, command.VariantId, cancellationToken)
                ?? throw new NotFoundException(ErrorMessages.ServiceVariantNotFound, ErrorCode.ServiceVariantNotFound);
            if (!command.IsDisabled.Value)
            {
                if (item.IsDisabled)
                    throw new ConflictException(ErrorMessages.ServiceItemDisabled, ErrorCode.ServiceItemDisabled);
                if (!ServiceVariant.Accepts(type, variant.Choices()))
                    throw InvalidSelection();
            }

            item.SetVariantDisabled(variant, type, command.IsDisabled.Value, _dateTimeProvider.UtcNow);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return variant.ToResult(item);
        }, cancellationToken);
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
