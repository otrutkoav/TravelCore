namespace TourCore.Contracts.Hotels.MealTypes;

public class CreateMealTypeRequest
{
    public string Name { get; set; }
    public string NameEn { get; set; }
    public string Code { get; set; }
    public string GlobalCode { get; set; }
    public int SortOrder { get; set; }
    public string Description { get; set; }
}

public sealed class UpdateMealTypeRequest : CreateMealTypeRequest
{
    public long Revision { get; set; }
}
