using TourCore.Application.Common.Data;
using TourCore.Domain.Services.Entities;
using TourCore.Domain.Geography.Entities;

namespace TourCore.Application.Abstractions.Persistence.Services;

public interface IVisaDocumentRepository : IRepository<VisaDocument>
{
    Task<VisaDocument> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<Country[]> GetCountriesAsync(int[] ids, CancellationToken cancellationToken);

    void Add(VisaDocument entity);
}
