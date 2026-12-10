namespace TourCore.Application.Transportation.Transports.Commands
{
    public class UpdateTransportCommand : CreateTransportCommand
    {
        public int Id { get; set; }

        public long ExpectedRevision { get; set; }
    }
}
