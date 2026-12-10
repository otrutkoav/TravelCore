namespace TourCore.Application.Bus.BusTransfers.Commands
{
    public class UpdateBusTransferCommand
    {
        public int Id { get; set; }

        public long ExpectedRevision { get; set; }

        public string Name { get; set; }

        public int CountryFromId { get; set; }

        public int CityFromId { get; set; }

        public int CountryToId { get; set; }

        public int CityToId { get; set; }
    }
}
