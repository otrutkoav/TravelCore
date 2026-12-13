using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using TourCore.Identity.Infrastructure.Persistence;

namespace TourCore.Identity.Api;

public sealed class IdentityDesignTimeFactory : IDesignTimeDbContextFactory<IdentityDbContext>
{
    public IdentityDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .AddUserSecrets<IdentityDesignTimeFactory>(optional: true)
            .AddEnvironmentVariables()
            .Build();
        var connection = configuration.GetConnectionString("IdentityDb");
        if (!string.IsNullOrEmpty(connection) && !IdentityDatabaseOptions.IsDedicatedDatabase(connection))
            throw new InvalidOperationException("Use TourCoreIdentityDb and the tourcore_identity role for migrations.");

        var options = new DbContextOptionsBuilder<IdentityDbContext>()
            .UseNpgsql(connection)
            .UseOpenIddict();
        return new IdentityDbContext(options.Options);
    }
}
