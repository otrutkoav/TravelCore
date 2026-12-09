namespace TourCore.Contracts.Hotels.RoomCategories;

public class CreateRoomCategoryRequest
{
    public string Code { get; set; }
    public string Name { get; set; }
    public string NameEn { get; set; }
    public int SortOrder { get; set; }
    public string Description { get; set; }
}

public sealed class UpdateRoomCategoryRequest : CreateRoomCategoryRequest
{
    public long Revision { get; set; }
}
