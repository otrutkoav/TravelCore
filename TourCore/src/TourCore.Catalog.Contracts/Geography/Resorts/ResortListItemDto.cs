namespace TourCore.Contracts.Geography.Resorts
{
    public class ResortListItemDto
    {
        public int Id { get; set; }
        public long Revision { get; set; }

        public int CountryId { get; set; }

        public string Name { get; set; }

        public string NameEn { get; set; }
    }
}
