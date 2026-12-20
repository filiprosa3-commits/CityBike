using System.Globalization;
using CsvHelper;

namespace CityBike;

public static class DataLoader
{
    public static IEnumerable<CsvRide> ReadFile(string path)
    {
        using var reader = new StreamReader(path);
        using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
        foreach (var row in csv.GetRecords<CsvRide>())
            yield return row;
    }

    public static IEnumerable<CsvRide> ReadFolder(string folder) =>
        Directory.EnumerateFiles(folder, "*.csv").SelectMany(ReadFile);

    public static bool IsValid(CsvRide r) =>
        r.EndedAt > r.StartedAt
        && (r.EndedAt - r.StartedAt).TotalHours < 24
        && !string.IsNullOrEmpty(r.StartStationId)
        && !string.IsNullOrEmpty(r.EndStationId);

    public static Ride ToRide(CsvRide r) => new(
        r.RideableType == "electric_bike" ? BikeType.Electric : BikeType.Classic,
        r.StartedAt,
        r.EndedAt,
        r.StartStationId!,
        r.EndStationId!,
        r.MemberCasual == "member" ? RiderType.Member : RiderType.Casual);

    public static List<Ride> LoadRides(string folder) =>
        ReadFolder(folder)
            .Where(IsValid)
            .Select(ToRide)
            .ToList();

    public static Dictionary<string, Station> LoadStations(string folder) =>
        ReadFolder(folder)
            .SelectMany(r => new[]
            {
                (Id: r.StartStationId, Name: r.StartStationName, Lat: r.StartLat, Lng: r.StartLng),
                (Id: r.EndStationId, Name: r.EndStationName, Lat: r.EndLat, Lng: r.EndLng)
            })
            .Where(s => !string.IsNullOrEmpty(s.Id) && !string.IsNullOrEmpty(s.Name) && s.Lat != null && s.Lng != null)
            .DistinctBy(s => s.Id)
            .ToDictionary(s => s.Id!, s => new Station(s.Id!, s.Name!, s.Lat!.Value, s.Lng!.Value));

    public static List<Weather> LoadWeather(string path)
    {
        using var reader = new StreamReader(path);
        using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
        return csv.GetRecords<CsvWeather>()
            .Select(w => new Weather(w.Date, w.TempMean, w.TempMax, w.Rain, w.Wind))
            .ToList();
    }
}