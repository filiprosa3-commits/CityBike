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

// 2. Godzina szczytu w poszczegolnych dniach tygodnia
writer.WriteLine("## 2. Godzina szczytu w poszczegolnych dniach tygodnia");
writer.WriteLine();
writer.WriteLine("| Dzien tygodnia | Godzina szczytu | Srednio przejazdow w tej godzinie |");
writer.WriteLine("|---|---|---|");
foreach (var d in Queries.SzczytWDniachTygodnia(rides))
    writer.WriteLine($"| {d.Dzien} | {d.GodzinaSzczytu:00}:00 | {d.SrednioPrzejazdow:F0} |");
writer.WriteLine();


// 3. Top 5 najpopularniejszych stacji startowych
writer.WriteLine("## 3. Top 5 najpopularniejszych stacji startowych");
writer.WriteLine();
writer.WriteLine("| Stacja | liczba przejazdow |");
writer.WriteLine("|---|---|");
foreach (var s in Queries.Top5StacjiStartowych(rides, stations))
    writer.WriteLine($"| {s.Stacja} | {s.Przejazdy:N0} |");
writer.WriteLine();
// 4. Top 10 najdluzszych wypozyczen czasowo
writer.WriteLine("## 4. Top 10 najdluzszych wypozyczen czasowo");
writer.WriteLine();
writer.WriteLine("| Trasa | Czas [min] | typ roweru | jaki rodzaj uzytkownika |");
writer.WriteLine("|---|---|---|---|");
foreach (var t in Queries.Top10NajdluzszychCzasowo(rides, stations))
    writer.WriteLine($"| {t.Trasa} | {t.CzasMinuty:F1} | {t.Rower} | {t.Uzytkownik} |");
writer.WriteLine();
// 5. Udzial rowerow elektrycznych w poszczegolnych dniach tygodnia procentowo
writer.WriteLine("## 5. Udzial rowerow elektrycznych w dniach tygodnia procentowo");
writer.WriteLine();
writer.WriteLine("| Dzien tygodnia | Udzial elektrykow [%] |");
writer.WriteLine("|---|---|");
foreach (var u in Queries.UdzialElektrykowWDniach(rides))
    writer.WriteLine($"| {u.Dzien} | {u.UdzialElektrykow:F1}% |");
writer.WriteLine();
// 6. Porownanie stylu jazdy Member vs Casual
writer.WriteLine("## 6. Porownanie stylu jazdy Member vs Casual");
writer.WriteLine();
writer.WriteLine("| Uzytkownik | Przejazdy | Sredni czas [min] | Sredni dystans [km] | Udzial elektrykow [%] |");
writer.WriteLine("|---|---|---|---|---|");
foreach (var m in Queries.MemberVsCasual(rides, stations))
    writer.WriteLine($"| {m.Uzytkownik} | {m.Przejazdy:N0} | {m.SredniCzas:F1} | {m.SredniDystans:F2} | {m.UdzialElektrykow:F1}% |");
writer.WriteLine();

Console.WriteLine($"Gotowe w {sw.Elapsed.TotalSeconds:F1} s. Wyniki zapisano do wyniki.md");