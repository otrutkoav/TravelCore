namespace TourCore.Application.Geography.GeoPointClasses.Queries
{
    public class GetGeoPointClassByIdQuery
    {
        public GetGeoPointClassByIdQuery(int id)
        {
            Id = id;
        }

        public int Id { get; private set; }
    }
}
