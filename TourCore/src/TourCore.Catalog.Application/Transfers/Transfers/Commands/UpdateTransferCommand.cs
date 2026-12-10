namespace TourCore.Application.Transfers.Transfers.Commands
{
    public class UpdateTransferCommand : CreateTransferCommand
    {
        public int Id { get; set; }

        public long ExpectedRevision { get; set; }
    }
}
