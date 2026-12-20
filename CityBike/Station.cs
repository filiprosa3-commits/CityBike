namespace CityBike;

public record Station(string Id, string Name, double Lat, double Lng)
{
    public static double DystansKm(Station a, Station b)
    {
        if (a.Id == b.Id)
            return 0;

        double r = 6371.0;
        double dLat = (b.Lat - a.Lat) * Math.PI / 180.0;
        double dLng = (b.Lng - a.Lng) * Math.PI / 180.0;
        double lat1 = a.Lat * Math.PI / 180.0;
        double lat2 = b.Lat * Math.PI / 180.0;

        double h = Math.Sin(dLat / 2) * Math.Sin(dLat / 2)
                   + Math.Cos(lat1) * Math.Cos(lat2)
                                    * Math.Sin(dLng / 2) * Math.Sin(dLng / 2);

        return 2 * r * Math.Atan2(Math.Sqrt(h), Math.Sqrt(1 - h));
    }
}