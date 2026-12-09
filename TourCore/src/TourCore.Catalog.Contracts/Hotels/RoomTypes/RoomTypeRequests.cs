namespace TourCore.Contracts.Hotels.RoomTypes;

public class CreateRoomTypeRequest
{
    public string Code { get; set; }
    public string Name { get; set; }
    public string NameEn { get; set; }
    public short? Places { get; set; }
    public short? ExtraPlaces { get; set; }
    public int SortOrder { get; set; }
    public string Description { get; set; }
}

public sealed class UpdateRoomTypeRequest : CreateRoomTypeRequest
{
    public long Revision { get; set; }
}
