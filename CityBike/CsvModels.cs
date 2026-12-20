using CsvHelper.Configuration.Attributes;

namespace CityBike;

public class CsvRide
{
    [Name("rideable_type")] public string RideableType { get; set; } = "";
    [Name("started_at")] public DateTime StartedAt { get; set; }
    [Name("ended_at")] public DateTime EndedAt { get; set; }
    [Name("start_station_name")] public string? StartStationName { get; set; }
    [Name("start_station_id")] public string? StartStationId { get; set; }
    [Name("end_station_name")] public string? EndStationName { get; set; }
    [Name("end_station_id")] public string? EndStationId { get; set; }
    [Name("start_lat")] public double? StartLat { get; set; }
    [Name("start_lng")] public double? StartLng { get; set; }
    [Name("end_lat")] public double? EndLat { get; set; }
    [Name("end_lng")] public double? EndLng { get; set; }
    [Name("member_casual")] public string MemberCasual { get; set; } = "";
}

public class CsvWeather
{
    [Name("date")] public DateOnly Date { get; set; }
    [Name("temp_mean")] public double TempMean { get; set; }
    [Name("temp_max")] public double TempMax { get; set; }
    [Name("rain")] public double Rain { get; set; }
    [Name("wind")] public double Wind { get; set; }
}