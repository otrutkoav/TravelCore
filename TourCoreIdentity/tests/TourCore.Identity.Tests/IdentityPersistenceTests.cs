using System.Security.Cryptography;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TourCore.Identity.Infrastructure.Persistence;
using Account = TourCore.Identity.Infrastructure.Persistence.IdentityUser;

namespace TourCore.Identity.Api.Tests;

[TestClass]
public sealed class IdentityPersistenceTests
{
    [TestMethod]
    public void Identity_requires_its_own_database_and_role()
    {
        Assert.IsFalse(IdentityDatabaseOptions.IsDedicatedDatabase("Host=localhost;Database=TourCoreDb;Username=tourcore_identity"));
        Assert.IsFalse(IdentityDatabaseOptions.IsDedicatedDatabase("Host=localhost;Database=TourCoreIdentityDb;Username=postgres"));
        Assert.IsTrue(IdentityDatabaseOptions.IsDedicatedDatabase("Host=localhost;Database=TourCoreIdentityDb;Username=tourcore_identity"));
    }

    [TestMethod]
    public void Local_recovery_is_limited_to_the_dedicated_loopback_database()
    {
        const string settings = "Database=TourCoreIdentityDb;Username=tourcore_identity";
        Assert.IsTrue(IdentityDatabaseOptions.IsLocal($"Host=localhost;{settings}"));
        Assert.IsTrue(IdentityDatabaseOptions.IsLocal($"Host=127.0.0.1;{settings}"));
        Assert.IsFalse(IdentityDatabaseOptions.IsLocal($"Host=remote.example.org;{settings}"));
        Assert.IsFalse(IdentityDatabaseOptions.IsLocal("Host=localhost;Database=TourCoreDb;Username=tourcore_identity"));
        Assert.IsFalse(IdentityDatabaseOptions.IsLocal(null));
    }

    [TestMethod]
    public void Identity_schema_has_a_current_migration()
    {
        using var db = new IdentityDesignTimeFactory().CreateDbContext([]);
        Assert.IsTrue(db.Database.GetMigrations().Any());
        Assert.IsFalse(db.Database.HasPendingModelChanges());
    }

    [TestMethod]
    public void Missing_database_fails_validation_and_lockout_is_enabled()
    {
        var services = new ServiceCollection();
        services.AddIdentityPersistence(new ConfigurationBuilder().Build());
        using var provider = services.BuildServiceProvider();
        var database = provider.GetRequiredService<IOptions<IdentityDatabaseOptions>>();
        Assert.ThrowsException<OptionsValidationException>(() => _ = database.Value);

        var identity = provider.GetRequiredService<IOptions<IdentityOptions>>().Value;
        Assert.IsTrue(identity.Lockout.AllowedForNewUsers);
        Assert.AreEqual(5, identity.Lockout.MaxFailedAccessAttempts);
        Assert.AreEqual(TimeSpan.FromMinutes(15), identity.Lockout.DefaultLockoutTimeSpan);
        Assert.AreEqual("TourCore.PasswordRecovery", identity.Tokens.PasswordResetTokenProvider);
        Assert.AreEqual(TimeSpan.FromMinutes(15), TourCore.Identity.Infrastructure.PasswordService.Lifetime);
    }

    [TestMethod]
    public void Imported_password_is_rehashed_once_and_malformed_hashes_are_rejected()
    {
        var account = new Account();
        var hasher = new DevelopmentPasswordHasher(new Pbkdf2PasswordVerifier());
        var password = Guid.NewGuid().ToString();
        var salt = RandomNumberGenerator.GetBytes(16);
        var digest = Rfc2898DeriveBytes.Pbkdf2(password, salt, 100000, HashAlgorithmName.SHA256, 32);
        var imported = $"pbkdf2-sha256$100000${Convert.ToBase64String(salt)}${Convert.ToBase64String(digest)}";

        Assert.AreEqual(PasswordVerificationResult.Failed, hasher.VerifyHashedPassword(account, imported, "wrong"));
        Assert.AreEqual(PasswordVerificationResult.Failed, hasher.VerifyHashedPassword(account, "pbkdf2-sha256$100000$$", password));
        Assert.AreEqual(PasswordVerificationResult.SuccessRehashNeeded, hasher.VerifyHashedPassword(account, imported, password));
        var current = hasher.HashPassword(account, password);
        Assert.AreEqual(PasswordVerificationResult.Success, hasher.VerifyHashedPassword(account, current, password));
    }
}
