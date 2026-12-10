namespace TourCore.Application.Seating.SeatingCells.Commands
{
    public class UpdateSeatingCellCommand : CreateSeatingCellCommand
    {
        public int Id { get; set; }

        public long ExpectedRevision { get; set; }
    }
}
