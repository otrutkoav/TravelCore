namespace TourCore.Application.Hotels.AccommodationPlacementRules.Commands
{
    public class UpdateAccommodationPlacementRuleCommand : CreateAccommodationPlacementRuleCommand
    {
        public int Id { get; set; }
        public long ExpectedRevision { get; set; }
    }
}
