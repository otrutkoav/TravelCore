using Microsoft.VisualStudio.TestTools.UnitTesting;
using TourCore.Application.Common.Errors;
using TourCore.Application.Services.ServiceTypes.Commands;
using TourCore.Application.Services.ServiceTypes.Validators;
using TourCore.Contracts.Services.ServiceTypes;

namespace TourCore.Catalog.UnitTests;

[TestClass]
public sealed class ServiceTypeCommandValidatorTests
{
    [TestMethod]
    [DataRow(RoutePointMode.Automatic, true)]
    [DataRow(RoutePointMode.Pending, true)]
    [DataRow((RoutePointMode)99, true)]
    [DataRow(RoutePointMode.Explicit, false)]
    [DataRow(RoutePointMode.None, true)]
    public void Create_rejects_reserved_or_inconsistent_modes(RoutePointMode mode, bool isRoute)
    {
        var errors = new CreateServiceTypeCommandValidator().Validate(new CreateServiceTypeCommand
        {
            Name = "Custom",
            RoutePointMode = mode,
            IsRoute = isRoute
        });

        CollectionAssert.AreEqual(new[] { ErrorCode.ServiceTypeInvalidRouteMode }, errors["RoutePointMode"]);
    }

    [TestMethod]
    public void Create_returns_field_codes_for_invalid_values()
    {
        var command = new CreateServiceTypeCommand
        {
            Name = " ",
            NameEn = new string('a', 51),
            Code = new string('b', 11)
        };

        var errors = new CreateServiceTypeCommandValidator().Validate(command);

        CollectionAssert.AreEqual(new[] { ErrorCode.Required }, errors["Name"]);
        CollectionAssert.AreEqual(new[] { ErrorCode.MaxLength }, errors["NameEn"]);
        CollectionAssert.AreEqual(new[] { ErrorCode.MaxLength }, errors["Code"]);
    }

    [TestMethod]
    public void Create_accepts_boundary_lengths()
    {
        var command = new CreateServiceTypeCommand
        {
            Name = new string('a', 50),
            NameEn = new string('b', 50),
            Code = new string('c', 10)
        };

        var errors = new CreateServiceTypeCommandValidator().Validate(command);

        Assert.AreEqual(0, errors.Count);
    }

    [TestMethod]
    public void Update_returns_typed_codes_for_identity_revision_and_fields()
    {
        var command = new UpdateServiceTypeCommand
        {
            Id = 0,
            ExpectedRevision = 0,
            Name = string.Empty,
            NameEn = new string('a', 51),
            Code = new string('b', 11)
        };

        var errors = new UpdateServiceTypeCommandValidator().Validate(command);

        CollectionAssert.AreEqual(new[] { ErrorCode.GreaterThanZero }, errors["Id"]);
        CollectionAssert.AreEqual(new[] { ErrorCode.GreaterThanZero }, errors["Revision"]);
        CollectionAssert.AreEqual(new[] { ErrorCode.Required }, errors["Name"]);
        CollectionAssert.AreEqual(new[] { ErrorCode.MaxLength }, errors["NameEn"]);
        CollectionAssert.AreEqual(new[] { ErrorCode.MaxLength }, errors["Code"]);
    }

    [TestMethod]
    public void Validators_report_null_command_as_general_required()
    {
        var createErrors = new CreateServiceTypeCommandValidator().Validate(null!);
        var updateErrors = new UpdateServiceTypeCommandValidator().Validate(null!);

        CollectionAssert.AreEqual(new[] { ErrorCode.Required }, createErrors["General"]);
        CollectionAssert.AreEqual(new[] { ErrorCode.Required }, updateErrors["General"]);
    }
}
