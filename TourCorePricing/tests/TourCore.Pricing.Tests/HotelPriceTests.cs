using Microsoft.VisualStudio.TestTools.UnitTesting;
using TourCore.Pricing.Domain.Common;
using TourCore.Pricing.Domain.HotelPrices;

namespace TourCore.Pricing.Tests;

[TestClass]
public sealed class HotelPriceTests
{
    private static readonly DateTime Now = new(2026, 11, 24, 10, 0, 0, DateTimeKind.Utc);

    [TestMethod]
    public void Fixed_accommodation_requires_accommodation_type()
    {
        Assert.ThrowsException<DomainException>(() => CreateRule(HotelPriceModel.FixedAccommodation, null, 100m));
    }

    [TestMethod]
    public void Base_occupancy_rule_keeps_base_amount_and_audit()
    {
        var rule = CreateRule(HotelPriceModel.BaseOccupancy, 5, 100m);

        Assert.AreEqual(100m, rule.NettoAmount);
        Assert.AreEqual(PriceApplicationObject.Room, rule.ApplicationObject);
        Assert.AreEqual(PriceApplicationPeriod.Night, rule.ApplicationPeriod);
        Assert.AreEqual("user", rule.CreatedByUserId);
        Assert.AreEqual(Now, rule.CreatedAt);
    }

    [TestMethod]
    public void Removed_whole_unit_model_is_rejected()
    {
        Assert.ThrowsException<DomainException>(() => CreateRule((HotelPriceModel)4, null, 100m));
    }

    [TestMethod]
    public void Per_person_rule_rejects_base_amount()
    {
        Assert.ThrowsException<DomainException>(() => new HotelPriceRule(
            1, 2, 3, 4, null, null, HotelPriceModel.PerPerson, 0,
            new DateOnly(2027, 1, 1), new DateOnly(2027, 12, 31), null, null,
            (byte)PriceDaysOfWeek.All, null, null, AgeCalculationDate.CheckIn,
            PriceApplicationObject.Person, PriceApplicationPeriod.Night,
            100m, null, null, "user", Now));
    }

    [TestMethod]
    public void Per_person_component_requires_guest_and_complete_age_range()
    {
        Assert.ThrowsException<DomainException>(() => new HotelPriceComponent(
            1, HotelPriceComponentType.GuestPrice, PriceGuestType.Adult,
            PricePlacementType.MainPlace, null, null, PriceOperation.SetAmount,
            PriceApplicationObject.Person, PriceApplicationPeriod.Night,
            100m, null, null, null, "user", Now));
    }

    [TestMethod]
    public void Percentage_component_requires_percentage_base_and_no_amount()
    {
        Assert.ThrowsException<DomainException>(() => new HotelPriceComponent(
            1, HotelPriceComponentType.GuestDiscount, PriceGuestType.Child,
            PricePlacementType.Any, 2, 11, PriceOperation.SubtractPercent,
            PriceApplicationObject.Person, PriceApplicationPeriod.Night, 10m, null, 20m,
            PercentageBase.AdultMainPlacePrice, "user", Now));
    }

    [TestMethod]
    public void Meal_upgrade_cannot_point_to_the_same_meal_type()
    {
        Assert.ThrowsException<DomainException>(() => new HotelMealPriceRule(
            1, 2, null, null, null, 3, 3,
            new DateOnly(2027, 1, 1), new DateOnly(2027, 12, 31), null, null,
            (byte)PriceDaysOfWeek.All, null, PricePlacementType.Any, null, null,
            PriceApplicationObject.Person, PriceApplicationPeriod.Night, PriceOperation.AddAmount,
            10m, null, null, null, null, 0, "user", Now));
    }

    private static HotelPriceRule CreateRule(HotelPriceModel model, int? accommodationTypeId, decimal? netAmount) =>
        new(1, 2, 3, 4, accommodationTypeId, null, model, 0,
            new DateOnly(2027, 1, 1), new DateOnly(2027, 12, 31), null, null,
            (byte)PriceDaysOfWeek.All, null, null, AgeCalculationDate.CheckIn,
            PriceApplicationObject.Room, PriceApplicationPeriod.Night,
            netAmount, null, null, "user", Now);
}
