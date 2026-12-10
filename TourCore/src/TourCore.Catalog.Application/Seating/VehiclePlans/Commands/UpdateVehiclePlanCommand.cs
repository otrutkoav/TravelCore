namespace TourCore.Application.Seating.VehiclePlans.Commands
{
    public class UpdateVehiclePlanCommand : CreateVehiclePlanCommand
    {
        public int Id { get; set; }

        public long ExpectedRevision { get; set; }
    }
}
