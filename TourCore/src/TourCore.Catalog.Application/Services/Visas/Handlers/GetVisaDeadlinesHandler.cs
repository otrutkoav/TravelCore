using System.Linq.Expressions;
using TourCore.Application.Abstractions;
using TourCore.Application.Abstractions.Persistence.Services;
using TourCore.Application.Common.Errors;
using TourCore.Application.Common.Exceptions;
using TourCore.Application.Common.Queries;
using TourCore.Application.Services.Visas.Queries;
using TourCore.Contracts.Common;
using TourCore.Contracts.Services.Visas;
using TourCore.Domain.Services.Entities;

namespace TourCore.Application.Services.Visas.Handlers;

public sealed class GetVisaDeadlinesHandler :
    IQueryHandler<GetVisaDeadlinesQuery, PagedResponseDto<VisaDeadlineDto>>,
    IQueryHandler<GetVisaDeadlineQuery, VisaDeadlineDto>
{
    private readonly IVisaDeadlineRepository _repository;
    private readonly PagedQueryExecutor _executor;

    public GetVisaDeadlinesHandler(IVisaDeadlineRepository repository, PagedQueryExecutor executor)
    {
        _repository = repository;
        _executor = executor;
    }

    private static readonly Expression<Func<VisaDeadline, VisaDeadlineDto>> Projection =
        x => new VisaDeadlineDto
        {
            Id = x.Id,
            Revision = x.Revision,
            ServiceItemId = x.ServiceItemId,
            CityId = x.CityId,
            ArrivalDate = x.ArrivalDate,
            SubmissionDate = x.SubmissionDate,
            IsDisabled = x.IsDisabled,
            CityName = x.City.Name
        };

    internal static readonly Func<VisaDeadline, VisaDeadlineDto> ToDto = Projection.Compile();

    public async Task<VisaDeadlineDto> Handle(GetVisaDeadlineQuery query, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new NotFoundException(ErrorMessages.VisaDeadlineNotFound, ErrorCode.VisaDeadlineNotFound);
        return ToDto(entity);
    }

    public async Task<PagedResponseDto<VisaDeadlineDto>> Handle(
        GetVisaDeadlinesQuery query, CancellationToken cancellationToken)
    {
        var filter = query.Filter ?? new VisaDeadlineFilter();
        var records = QuerySpecification.For(_repository);
        if (filter.ServiceItemId.HasValue)
            records = records.Where(x => x.ServiceItemId == filter.ServiceItemId.Value);
        if (filter.CityId.HasValue)
            records = records.Where(x => x.CityId == filter.CityId.Value);
        if (filter.ArrivalDate.HasValue)
            records = records.Where(x => x.ArrivalDate == filter.ArrivalDate.Value);
        if (filter.SubmissionDate.HasValue)
            records = records.Where(x => x.SubmissionDate == filter.SubmissionDate.Value);
        if (filter.IsDisabled.HasValue)
            records = records.Where(x => x.IsDisabled == filter.IsDisabled.Value);

        var projection = records.ApplySorting(query, VisaDeadlineSortDefinition.Instance)
            .ThenBy(x => x.Id)
            .Select(Projection);
        var page = await _executor.ExecuteAsync(projection, query, cancellationToken);
        return new PagedResponseDto<VisaDeadlineDto>(page.Items, page.Page, page.PageSize, page.TotalCount);
    }
}
