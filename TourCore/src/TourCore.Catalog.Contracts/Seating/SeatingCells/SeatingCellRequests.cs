using TourCore.Contracts.Seating.Enum;
namespace TourCore.Contracts.Seating.SeatingCells;
public class CreateSeatingCellRequest
{
    public int VehiclePlanId { get; set; }
    public string Number { get; set; }
    public SeatType? Type { get; set; }
    public short? SeatsCount { get; set; }
    public int Index { get; set; }
    public string Border { get; set; }
}
public sealed class UpdateSeatingCellRequest : CreateSeatingCellRequest
{
    public long Revision { get; set; }
}
