using System;

namespace TourCore.Contracts.Bus.BusSchedules
{
    public class BusScheduleListItemDto
    {
        public int Id { get; set; }

        public long Revision { get; set; }

        public int BusTransferId { get; set; }

        public DateTime? DateFrom { get; set; }

        public DateTime? DateTo { get; set; }

        public DateTime? TimeFrom { get; set; }

        public DateTime? TimeTo { get; set; }

        public string DaysOfWeek { get; set; }

        public short? DaysOnRoad { get; set; }
    }
}
