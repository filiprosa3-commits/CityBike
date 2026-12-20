namespace CityBike;

public enum BikeType : byte
{
    Classic,
    Electric
}

public enum RiderType : byte
{
    Member,
    Casual
}

public record Ride(
    BikeType BikeType,
    DateTime StartedAt,
    DateTime EndedAt,
    string StartStationId,
    string EndStationId,
    RiderType RiderType)
{
    public double CzasMinuty => (EndedAt - StartedAt).TotalMinutes;
    public DateOnly Data => DateOnly.FromDateTime(StartedAt);
    public int Godzina => StartedAt.Hour;
    public bool CzyWeekend => StartedAt.DayOfWeek == DayOfWeek.Saturday
                              || StartedAt.DayOfWeek == DayOfWeek.Sunday;
}