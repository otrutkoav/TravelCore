namespace TourCore.Application.Services.ServiceTypes.Commands
{
    public class DeleteServiceTypeCommand
    {
        public DeleteServiceTypeCommand(int id, long? expectedRevision = null)
        {
            Id = id;
            ExpectedRevision = expectedRevision;
        }

        public long? ExpectedRevision { get; }
        public int Id { get; }
    }
}
