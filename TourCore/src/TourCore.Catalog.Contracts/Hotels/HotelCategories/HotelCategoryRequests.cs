namespace TourCore.Contracts.Hotels.HotelCategories;

public class CreateHotelCategoryRequest
{
    public string Name { get; set; }
    public string NameEn { get; set; }
    public int? PrintOrder { get; set; }
    public string GlobalCode { get; set; }
    public string Description { get; set; }
}

public sealed class UpdateHotelCategoryRequest : CreateHotelCategoryRequest
{
    public long Revision { get; set; }
}
