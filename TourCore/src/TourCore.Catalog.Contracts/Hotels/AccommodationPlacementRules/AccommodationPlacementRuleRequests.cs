namespace TourCore.Contracts.Hotels.AccommodationPlacementRules;

public class CreateAccommodationPlacementRuleRequest
{
    public short AdultsCount { get; set; }
    public short ChildrenCount { get; set; }
    public bool ChildrenAreInfants { get; set; }
}

public sealed class UpdateAccommodationPlacementRuleRequest : CreateAccommodationPlacementRuleRequest
{
    public long Revision { get; set; }
}
