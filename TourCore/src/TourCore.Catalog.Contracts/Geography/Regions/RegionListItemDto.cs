namespace TourCore.Contracts.Geography.Regions
{
    public class RegionListItemDto
    {
        public int Id { get; set; }
        public long Revision { get; set; }

        public int CountryId { get; set; }

        public string Name { get; set; }

        public string NameEn { get; set; }

        public string Code { get; set; }

        public int SortOrder { get; set; }
    }
}
