namespace TourCore.Contracts.Tours;

public enum SortDirection
{
    Asc = 0,
    Desc = 1
}

public sealed class GetToursRequest
{
    public string Search { get; set; }
    public int? Status { get; set; }
    public int? CurrencyId { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string SortBy { get; set; }
    public SortDirection SortDirection { get; set; }
}

public sealed class GetTourTypesRequest
{
    public string Search { get; set; }
    public int? ParentId { get; set; }
    public bool? RootOnly { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string SortBy { get; set; }
    public SortDirection SortDirection { get; set; }
}

public sealed class CreateTourTypeRequest
{
    public string Name { get; set; }
    public int? ParentId { get; set; }
}

public sealed class UpdateTourTypeRequest
{
    public string Name { get; set; }
    public int? ParentId { get; set; }
}

public sealed class CreateTourRequest
{
    public string Name { get; set; }
    public int CurrencyId { get; set; }
    public int DateMode { get; set; }
    public DateTime? AvailableDateFrom { get; set; }
    public DateTime? AvailableDateTo { get; set; }
    public ICollection<DateTime> AvailableDates { get; set; } = new List<DateTime>();
    public ICollection<int> TourTypeIds { get; set; } = new List<int>();
    public string DescriptionUrl { get; set; }
    public string DescriptionHtml { get; set; }
    public string BookingConditionsHtml { get; set; }
}

public sealed class UpdateTourRequest
{
    public long Revision { get; set; }
    public string Name { get; set; }
    public int Status { get; set; }
    public int CurrencyId { get; set; }
    public int DateMode { get; set; }
    public DateTime? AvailableDateFrom { get; set; }
    public DateTime? AvailableDateTo { get; set; }
    public ICollection<DateTime> AvailableDates { get; set; } = new List<DateTime>();
    public ICollection<int> TourTypeIds { get; set; } = new List<int>();
    public string DescriptionUrl { get; set; }
    public string DescriptionHtml { get; set; }
    public string BookingConditionsHtml { get; set; }
}
