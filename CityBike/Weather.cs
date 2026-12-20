namespace CityBike;

public record Weather(
    DateOnly Date,
    double TempMean,
    double TempMax,
    double Rain,
    double Wind);