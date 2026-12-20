using System.Diagnostics;
using CityBike;

if (args.Length < 2)
{
    Console.WriteLine("Uzycie: dotnet run --project CityBike -- <folder_przejazdow> <plik_pogody.csv>");
    return;
}

var folder = args[0];
var weatherPath = args[1];
var sw = Stopwatch.StartNew();

var rides = DataLoader.LoadRides(folder);
var stations = DataLoader.LoadStations(folder);
var weather = DataLoader.LoadWeather(weatherPath);
var loadTime = sw.Elapsed.TotalSeconds;

using var writer = new StreamWriter("wyniki.md");

writer.WriteLine("# CityBike - wyniki analizy (wrzesien 2026)");
writer.WriteLine();
writer.WriteLine($"- Przejazdy po walidacji: {rides.Count:N0}");
writer.WriteLine($"- Stacje: {stations.Count:N0}");
writer.WriteLine($"- Dni pogody: {weather.Count}");
writer.WriteLine($"- Czas wczytywania: {loadTime:F1} s");
writer.WriteLine();

// 1. Srednia predkosc w zaleznosci od pogody
writer.WriteLine("## 1. Srednia predkosc w zaleznosci od pogody");
writer.WriteLine();
writer.WriteLine("| Pogoda | Srednia predkosc |");
writer.WriteLine("|---|---|");
foreach (var p in Queries.PredkoscAPogoda(rides, stations, weather))
    writer.WriteLine($"| {p.Pogoda} | {p.SredniaPredkosc:F2} km/h |");
writer.WriteLine();

Console.WriteLine($"Gotowe w {sw.Elapsed.TotalSeconds:F1} s. Wyniki zapisano do wyniki.md");