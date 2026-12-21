using Microsoft.VisualStudio.TestTools.UnitTesting;
using TourCore.Application.Common.Errors;
using TourCore.Application.Common.Exceptions;
using TourCore.Application.Partners.Commands;
using TourCore.Application.Partners.Validators;
using TourCore.Domain.Partners.Entities;

namespace TourCore.Catalog.UnitTests;

[TestClass]
public sealed class PartnerTests
{
    [TestMethod]
    public void Name_alone_creates_active_partner_without_roles()
    {
        var validator = new PartnerCommandValidator();
        var details = validator.Validate(new CreatePartnerCommand { Name = " Company " });
        var partner = new Partner(details, DateTime.UtcNow);
        Assert.AreEqual("Company", partner.Name);
        Assert.IsFalse(partner.IsDisabled);
        Assert.AreEqual(0, partner.Roles.Count);
        Assert.AreEqual(1L, partner.Revision);
    }

    [TestMethod]
    public void Invalid_card_combines_field_errors()
    {
        var command = new CreatePartnerCommand
        {
            Name = " ",
            FullName = new string('x', 501),
            Code = new string('x', 51),
            CityId = 0,
            GroupId = -1,
            RoleCodes = ["Agent", "Agent"]
        };
        var error = Assert.ThrowsExactly<ValidationException>(() =>
            new PartnerCommandValidator().Validate(command));

        Assert.AreEqual(ErrorCode.Required, error.Errors["Name"].Single().Code);
        Assert.AreEqual(ErrorCode.PartnerRolesInvalid, error.Errors["RoleCodes"].Single().Code);
        Assert.AreEqual(6, error.Errors.Count);
    }
}
