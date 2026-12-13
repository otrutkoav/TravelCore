using TourCore.Identity.Contracts;

namespace TourCore.Identity.Application;

public interface IPasswordService
{
    Task ChangeAsync(string subject, ChangePassword request, CancellationToken cancellationToken);
    Task<RecoveryCode> IssueAsync(string actor, string id, string currentPassword, CancellationToken cancellationToken);
    Task ResetAsync(ResetPassword request, CancellationToken cancellationToken);
}
