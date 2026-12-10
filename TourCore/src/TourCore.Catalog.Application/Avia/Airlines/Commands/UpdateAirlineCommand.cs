namespace TourCore.Application.Avia.Airlines.Commands
{
    public class UpdateAirlineCommand
    {
        public int Id { get; set; }
        public long ExpectedRevision { get; set; }

        public string Code { get; set; }
        public string Name { get; set; }
        public string NameEn { get; set; }
        public string IcaoCode { get; set; }
    }
}
