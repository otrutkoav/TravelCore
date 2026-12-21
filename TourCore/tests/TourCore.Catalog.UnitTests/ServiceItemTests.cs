using Microsoft.VisualStudio.TestTools.UnitTesting;
using TourCore.Application.Common.Exceptions;
using TourCore.Application.Services.ServiceItems.Commands;
using TourCore.Application.Services.ServiceItems.Validators;
using TourCore.Domain.Services.Entities;

namespace TourCore.Catalog.UnitTests;

[TestClass]
public sealed class ServiceItemTests
{
    [TestMethod]
    public void Simple_service_retains_its_only_variant_and_unknown_time()
    {
        var command = new CreateServiceItemCommand { ServiceTypeId = 20, Name = " Visit ", Code = " " };
        var details = new ServiceItemCommandValidator().Validate(command);
        var item = new ServiceItem(command.ServiceTypeId, details, null, DateTime.UtcNow);
        var variant = item.Variants.Single();
        Assert.AreEqual("Visit", item.Name);
        Assert.IsNull(item.Code);
        Assert.IsNull(item.TimeFrom);
        Assert.IsNull(item.EndDayOffset);
        item.Update(details with { IsDisabled = true }, null, DateTime.UtcNow);
        Assert.AreSame(variant, item.Variants.Single());
    }

    [TestMethod]
    public void Overnight_duration_requires_positive_day_offset()
    {
        var command = new CreateServiceItemCommand
        {
            Name = "Night visit",
            ServiceTypeId = 20,
            TimeFrom = new TimeOnly(23, 0),
            TimeTo = new TimeOnly(1, 0)
        };
        var validator = new ServiceItemCommandValidator();
        foreach (var offset in new int?[] { null, -1, 0 })
        {
            command.EndDayOffset = offset;
            var error = Assert.ThrowsExactly<ValidationException>(() => validator.Validate(command));
            Assert.IsTrue(error.Errors.ContainsKey("EndDayOffset"));
        }
        command.EndDayOffset = 1;
        Assert.AreEqual(1, validator.Validate(command).EndDayOffset);
    }
}
