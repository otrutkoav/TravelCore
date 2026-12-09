using TourCore.Application.Hotels.AccommodationPlacementRules.Commands;
using TourCore.Application.Hotels.AccommodationTypes.Commands;
using TourCore.Application.Hotels.HotelCategories.Commands;
using TourCore.Application.Hotels.MealTypes.Commands;
using TourCore.Application.Hotels.RoomCategories.Commands;
using TourCore.Application.Hotels.RoomTypes.Commands;
using TourCore.Contracts.Hotels.AccommodationPlacementRules;
using TourCore.Contracts.Hotels.AccommodationTypes;
using TourCore.Contracts.Hotels.HotelCategories;
using TourCore.Contracts.Hotels.MealTypes;
using TourCore.Contracts.Hotels.RoomCategories;
using TourCore.Contracts.Hotels.RoomTypes;

namespace TourCore.Admin.Api.Controllers;

internal static class HotelCatalogRequestMappings
{
    public static CreateHotelCategoryCommand ToCommand(this CreateHotelCategoryRequest x) => new()
    {
        Name = x.Name, NameEn = x.NameEn, PrintOrder = x.PrintOrder,
        GlobalCode = x.GlobalCode, Description = x.Description
    };
    public static UpdateHotelCategoryCommand ToCommand(this UpdateHotelCategoryRequest x, int id) => new()
    {
        Id = id, ExpectedRevision = x.Revision, Name = x.Name, NameEn = x.NameEn,
        PrintOrder = x.PrintOrder, GlobalCode = x.GlobalCode, Description = x.Description
    };
    public static CreateRoomCategoryCommand ToCommand(this CreateRoomCategoryRequest x) => new()
    {
        Code = x.Code, Name = x.Name, NameEn = x.NameEn,
        SortOrder = x.SortOrder, Description = x.Description
    };
    public static UpdateRoomCategoryCommand ToCommand(this UpdateRoomCategoryRequest x, int id) => new()
    {
        Id = id, ExpectedRevision = x.Revision, Code = x.Code, Name = x.Name,
        NameEn = x.NameEn, SortOrder = x.SortOrder, Description = x.Description
    };
    public static CreateRoomTypeCommand ToCommand(this CreateRoomTypeRequest x) => new()
    {
        Code = x.Code, Name = x.Name, NameEn = x.NameEn, Places = x.Places,
        ExtraPlaces = x.ExtraPlaces, SortOrder = x.SortOrder, Description = x.Description
    };
    public static UpdateRoomTypeCommand ToCommand(this UpdateRoomTypeRequest x, int id) => new()
    {
        Id = id, ExpectedRevision = x.Revision, Code = x.Code, Name = x.Name,
        NameEn = x.NameEn, Places = x.Places, ExtraPlaces = x.ExtraPlaces,
        SortOrder = x.SortOrder, Description = x.Description
    };
    public static CreateMealTypeCommand ToCommand(this CreateMealTypeRequest x) => new()
    {
        Name = x.Name, NameEn = x.NameEn, Code = x.Code,
        GlobalCode = x.GlobalCode, SortOrder = x.SortOrder, Description = x.Description
    };
    public static UpdateMealTypeCommand ToCommand(this UpdateMealTypeRequest x, int id) => new()
    {
        Id = id, ExpectedRevision = x.Revision, Name = x.Name, NameEn = x.NameEn,
        Code = x.Code, GlobalCode = x.GlobalCode, SortOrder = x.SortOrder,
        Description = x.Description
    };
    public static CreateAccommodationTypeCommand ToCommand(this CreateAccommodationTypeRequest x) => new()
    {
        Code = x.Code, Name = x.Name, NameEn = x.NameEn, IsMain = x.IsMain,
        AgeFrom = x.AgeFrom, AgeTo = x.AgeTo, PerRoom = x.PerRoom,
        SortOrder = x.SortOrder, Description = x.Description,
        MainPlacementRuleId = x.MainPlacementRuleId, ExtraPlacementRuleId = x.ExtraPlacementRuleId
    };
    public static UpdateAccommodationTypeCommand ToCommand(this UpdateAccommodationTypeRequest x, int id) => new()
    {
        Id = id, ExpectedRevision = x.Revision, Code = x.Code, Name = x.Name,
        NameEn = x.NameEn, IsMain = x.IsMain, AgeFrom = x.AgeFrom, AgeTo = x.AgeTo,
        PerRoom = x.PerRoom, SortOrder = x.SortOrder, Description = x.Description,
        MainPlacementRuleId = x.MainPlacementRuleId, ExtraPlacementRuleId = x.ExtraPlacementRuleId
    };
    public static CreateAccommodationPlacementRuleCommand ToCommand(this CreateAccommodationPlacementRuleRequest x) => new()
    {
        AdultsCount = x.AdultsCount, ChildrenCount = x.ChildrenCount,
        ChildrenAreInfants = x.ChildrenAreInfants
    };
    public static UpdateAccommodationPlacementRuleCommand ToCommand(this UpdateAccommodationPlacementRuleRequest x, int id) => new()
    {
        Id = id, ExpectedRevision = x.Revision, AdultsCount = x.AdultsCount,
        ChildrenCount = x.ChildrenCount, ChildrenAreInfants = x.ChildrenAreInfants
    };
}
