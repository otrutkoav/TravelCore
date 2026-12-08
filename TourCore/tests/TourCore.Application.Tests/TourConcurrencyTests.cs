using Microsoft.VisualStudio.TestTools.UnitTesting;
using TourCore.Application.Common.Exceptions;
using TourCore.Application.Tours;

namespace TourCore.Application.Tests;

[TestClass]
public sealed class TourConcurrencyTests
{
    [TestMethod]
    public void Update_requires_positive_revision()
    {
        var command = ValidUpdateCommand();
        command.ExpectedRevision = 0;

        var exception = Assert.ThrowsException<ValidationException>(() =>
            new TourCommandValidator().ValidateAndThrow(command, true));

        Assert.IsTrue(
            exception.Errors.Values
                .SelectMany(errors => errors)
                .Any(error => error.Message == "Revision must be greater than zero.")
        );
    }

    [TestMethod]
    public void Update_accepts_positive_revision()
    {
        var command = ValidUpdateCommand();

        new TourCommandValidator().ValidateAndThrow(command, true);
    }

    private static UpdateTourCommand ValidUpdateCommand() => new()
    {
        Id = 100000001,
        ExpectedRevision = 5,
        Name = "Тур",
        Status = 1,
        CurrencyId = 1,
        DateMode = 1,
        AvailableDateFrom = new DateTime(2026, 12, 10),
        AvailableDateTo = new DateTime(2026, 12, 20)
    };
}
