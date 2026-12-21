using System.Text.Json;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TourCore.Admin.Api.Controllers;
using TourCore.Contracts.Services.ServiceTypes;

namespace TourCore.Admin.Api.Tests;

[TestClass]
public sealed class ServiceTypeRequestMappingsTests
{
    [TestMethod]
    public void Minimal_create_does_not_accept_system_settings()
    {
        var request = JsonSerializer.Deserialize<CreateServiceTypeRequest>(
            """{"Name":"Custom","IsSystem":true,"StorageKind":1}""")!;
        var command = request.ToCommand();

        Assert.AreEqual("Custom", command.Name);
        Assert.IsNull(command.IsRoute);
        Assert.IsNull(command.RoutePointMode);
        Assert.IsFalse(command.IsDuration);
    }

    [TestMethod]
    public void Update_preserves_the_difference_between_legacy_flag_and_explicit_mode()
    {
        var legacy = JsonSerializer.Deserialize<UpdateServiceTypeRequest>(
            """{"Name":"Legacy","Revision":4,"IsRoute":true}""")!.ToCommand(12);
        var current = JsonSerializer.Deserialize<UpdateServiceTypeRequest>(
            """{"Name":"Current","Revision":5,"RoutePointMode":2}""")!.ToCommand(16);

        Assert.AreEqual(true, legacy.IsRoute);
        Assert.IsNull(legacy.RoutePointMode);
        Assert.AreEqual(4L, legacy.ExpectedRevision);
        Assert.IsNull(current.IsRoute);
        Assert.AreEqual(RoutePointMode.Explicit, current.RoutePointMode);
        Assert.AreEqual(16, current.Id);
        Assert.AreEqual(5L, current.ExpectedRevision);
    }
}
