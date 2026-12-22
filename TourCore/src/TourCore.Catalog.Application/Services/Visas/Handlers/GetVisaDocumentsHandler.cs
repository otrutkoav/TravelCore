using TourCore.Application.Abstractions.Persistence.Services;
using TourCore.Application.Abstractions;
using TourCore.Application.Common.Errors;
using TourCore.Application.Common.Exceptions;
using TourCore.Application.Common.Queries;
using TourCore.Application.Services.Visas.Mappings;
using TourCore.Application.Services.Visas.Queries;
using TourCore.Contracts.Common;
using TourCore.Contracts.Services.Visas;

namespace TourCore.Application.Services.Visas.Handlers;

public sealed class GetVisaDocumentsHandler :
    IQueryHandler<GetVisaDocumentsQuery, PagedResponseDto<VisaDocumentDto>>,
    IQueryHandler<GetVisaDocumentQuery, VisaDocumentDto>
{
    private readonly IVisaDocumentRepository _visaDocumentRepository;
    private readonly PagedQueryExecutor _pagedQueryExecutor;

    public GetVisaDocumentsHandler(IVisaDocumentRepository visaDocumentRepository, PagedQueryExecutor pagedQueryExecutor)
    {
        _visaDocumentRepository = visaDocumentRepository;
        _pagedQueryExecutor = pagedQueryExecutor;
    }

    public async Task<VisaDocumentDto> Handle(GetVisaDocumentQuery query, CancellationToken cancellationToken)
    {
        var entity = await _visaDocumentRepository.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new NotFoundException(ErrorMessages.VisaDocumentNotFound, ErrorCode.VisaDocumentNotFound);
        return VisaDocumentMappings.ToDto(entity);
    }

    public async Task<PagedResponseDto<VisaDocumentDto>> Handle(
        GetVisaDocumentsQuery query, CancellationToken cancellationToken)
    {
        var filter = query.Filter ?? new VisaDocumentFilter();
        var records = QuerySpecification.For(_visaDocumentRepository);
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
            .Select(VisaDocumentMappings.Projection);
        var page = await _pagedQueryExecutor.ExecuteAsync(projection, query, cancellationToken);
        return new PagedResponseDto<VisaDocumentDto>(page.Items, page.Page, page.PageSize, page.TotalCount);
    }
}
