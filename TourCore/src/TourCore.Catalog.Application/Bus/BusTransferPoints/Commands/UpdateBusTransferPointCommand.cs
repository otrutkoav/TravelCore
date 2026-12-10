using System;

namespace TourCore.Application.Bus.BusTransferPoints.Commands
{
    public class UpdateBusTransferPointCommand
    {
        public int Id { get; set; }

        public long ExpectedRevision { get; set; }

        public int BusTransferId { get; set; }

        public int CountryFromId { get; set; }
        public int CityFromId { get; set; }

        public int CountryToId { get; set; }
        public int CityToId { get; set; }

        public DateTime? TimeFrom { get; set; }
        public DateTime? TimeTo { get; set; }

        public short? DayFrom { get; set; }
        public short? DayTo { get; set; }
    }
}
