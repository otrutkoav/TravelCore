namespace TourCore.Application.Geography.GeoPoints.Queries
{
    public class GetGeoPointByIdQuery
    {
        public GetGeoPointByIdQuery(int id)
        {
            Id = id;
        }

        public int Id { get; private set; }
    }
}
