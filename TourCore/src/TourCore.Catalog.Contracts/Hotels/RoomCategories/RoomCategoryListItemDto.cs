namespace TourCore.Contracts.Hotels.RoomCategories
{
    public class RoomCategoryListItemDto
    {
        public int Id { get; set; }
        public long Revision { get; set; }

        public string Code { get; set; }

        public string Name { get; set; }

        public string NameEn { get; set; }

        public int SortOrder { get; set; }

        public string Description { get; set; }
    }
}
