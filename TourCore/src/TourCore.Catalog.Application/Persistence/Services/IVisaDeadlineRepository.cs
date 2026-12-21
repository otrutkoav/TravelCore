using TourCore.Application.Common.Data;
using TourCore.Domain.Services.Entities;

namespace TourCore.Application.Abstractions.Persistence.Services;

public interface IVisaDeadlineRepository : IRepository<VisaDeadline>
{
    Task<VisaDeadline> GetByIdAsync(int id, CancellationToken cancellationToken);

    void Add(VisaDeadline entity);
}
