namespace TourCore.Application.Hotels.AccommodationTypes.Commands
{
    public class UpdateAccommodationTypeCommand : CreateAccommodationTypeCommand
    {
        public int Id { get; set; }
        public long ExpectedRevision { get; set; }
    }
}
