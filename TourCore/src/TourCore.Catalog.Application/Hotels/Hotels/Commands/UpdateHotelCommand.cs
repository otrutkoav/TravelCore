namespace TourCore.Application.Hotels.Hotels.Commands
{
    public class UpdateHotelCommand : CreateHotelCommand
    {
        public int Id { get; set; }
        public long ExpectedRevision { get; set; }
    }
}
