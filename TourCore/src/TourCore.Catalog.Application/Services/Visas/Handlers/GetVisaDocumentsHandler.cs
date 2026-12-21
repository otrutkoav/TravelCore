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

public sealed class GetVisaDocumentsHandler :
    IQueryHandler<GetVisaDocumentsQuery, PagedResponseDto<VisaDocumentDto>>,
    IQueryHandler<GetVisaDocumentQuery, VisaDocumentDto>
{
    private readonly IVisaDocumentRepository _repository;
    private readonly PagedQueryExecutor _executor;

    public GetVisaDocumentsHandler(IVisaDocumentRepository repository, PagedQueryExecutor executor)
    {
        _repository = repository;
        _executor = executor;
    }

    private static readonly Expression<Func<VisaDocument, VisaDocumentDto>> Projection =
        x => new VisaDocumentDto
        {
            Id = x.Id,
            Revision = x.Revision,
            Name = x.Name,
            Description = x.Description,
            CountryIds = x.Countries.OrderBy(c => c.Id).Select(c => c.Id).ToArray(),
            IsDisabled = x.IsDisabled,
            CountryNames = x.Countries.OrderBy(c => c.Id).Select(c => c.Name).ToArray()
        };

    internal static readonly Func<VisaDocument, VisaDocumentDto> ToDto = Projection.Compile();

    public async Task<VisaDocumentDto> Handle(GetVisaDocumentQuery query, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new NotFoundException(ErrorMessages.VisaDocumentNotFound, ErrorCode.VisaDocumentNotFound);
        return ToDto(entity);
    }

    public async Task<PagedResponseDto<VisaDocumentDto>> Handle(
        GetVisaDocumentsQuery query, CancellationToken cancellationToken)
    {
        var filter = query.Filter ?? new VisaDocumentFilter();
        var records = QuerySpecification.For(_repository);
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.Trim().ToUpperInvariant();
            records = records.Where(x => x.Name.ToUpper().Contains(search));
        }
        if (filter.CountryId.HasValue)
            records = records.Where(x => x.Countries.Any(c => c.Id == filter.CountryId.Value));
        if (filter.IsDisabled.HasValue)
            records = records.Where(x => x.IsDisabled == filter.IsDisabled.Value);

        var projection = records.ApplySorting(query, VisaDocumentSortDefinition.Instance)
            .ThenBy(x => x.Id)
            .Select(Projection);
        var page = await _executor.ExecuteAsync(projection, query, cancellationToken);
        return new PagedResponseDto<VisaDocumentDto>(page.Items, page.Page, page.PageSize, page.TotalCount);
    }
}
