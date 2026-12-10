namespace TourCore.Contracts.Avia.AirClasses
{
    public class AirClassListItemDto
    {
        public int Id { get; set; }

        public long Revision { get; set; }

        public string Code { get; set; }

        public string Name { get; set; }

        public string NameEn { get; set; }

        public string Group { get; set; }

        public int SortOrder { get; set; }
    }
}
