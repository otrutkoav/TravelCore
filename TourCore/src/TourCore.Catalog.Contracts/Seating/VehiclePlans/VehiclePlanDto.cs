using System;

namespace TourCore.Contracts.Seating.VehiclePlans
{
    public class VehiclePlanDto
    {
        public int Id { get; set; }

        public long Revision { get; set; }

        public int TransportId { get; set; }

        public int RowsCount { get; set; }
        public int ColumnsCount { get; set; }
        public int AreaNumber { get; set; }

        public string Name { get; set; }

        public bool PlanOrientation { get; set; }
        public bool IsAircraft { get; set; }

        public string Dates { get; set; }
        public string Comment { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
