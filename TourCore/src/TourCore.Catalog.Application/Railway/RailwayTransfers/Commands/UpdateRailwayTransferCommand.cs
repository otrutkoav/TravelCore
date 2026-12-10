namespace TourCore.Application.Railway.RailwayTransfers.Commands
{
    public class UpdateRailwayTransferCommand : CreateRailwayTransferCommand
    {
        public int Id { get; set; }

        public long ExpectedRevision { get; set; }
    }
}
