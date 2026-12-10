namespace TourCore.Application.Transfers.TransferDirections.Commands
{
    public class UpdateTransferDirectionCommand : CreateTransferDirectionCommand
    {
        public int Id { get; set; }

        public long ExpectedRevision { get; set; }
    }
}
