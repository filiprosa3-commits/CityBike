namespace CityBike;

public static class Queries
{
    // kwerenda 1: srednia predkosc w zaleznosci od pogody posortowane malejaco
    public static List<(string Pogoda, double SredniaPredkosc)> PredkoscAPogoda(
        List<Ride> rides, Dictionary<string, Station> stations, List<Weather> weather)
    {
        return rides
            .Where(r => r.StartStationId != r.EndStationId
                        && stations.ContainsKey(r.StartStationId)
                        && stations.ContainsKey(r.EndStationId))
            .Join(
                weather,
                r => r.Data,
                w => w.Date,
                (r, w) =>
                {
                    var stacjaStart = stations[r.StartStationId];
                    var stacjaKoniec = stations[r.EndStationId];

                    double dystans = Station.DystansKm(stacjaStart, stacjaKoniec);
                    double predkosc = dystans / (r.CzasMinuty / 60.0);

                    string kategoria;
                    if (w.Rain >= 10) kategoria = "Ulewa (>= 10 mm)";
                    else if (w.Rain > 0) kategoria = "Lekki deszcz";
                    else if (w.Wind >= 14) kategoria = "bez deszczu ale wietrznie";
                    else kategoria = "bez deszczu i bez wiatru";

                    return (Kategoria: kategoria, Predkosc: predkosc);
                })
            .GroupBy(x => x.Kategoria)
            .Select(g => (
                Pogoda: g.Key,
                SredniaPredkosc: g.Average(x => x.Predkosc)
            ))
            .OrderByDescending(x => x.SredniaPredkosc)
            .ToList();
    }
    // kwerenda 2: dla kazdego dnia tygodnia sprawdza o której godzinie jest największy tłok na rowerach i ile średnio przejazdów wtedy startuje
    public static List<(DayOfWeek Dzien, int GodzinaSzczytu, double SrednioPrzejazdow)> SzczytWDniachTygodnia(
        List<Ride> rides)
    {
        return rides
            .GroupBy(r => r.StartedAt.DayOfWeek)
            .Select(g =>
            {
                int liczbaDni = g.Select(r => r.Data).Distinct().Count();

                var szczyt = g
                    .GroupBy(r => r.Godzina)
                    .OrderByDescending(h => h.Count())
                    .First();

                return (
                    Dzien: g.Key,
                    GodzinaSzczytu: szczyt.Key,
                    SrednioPrzejazdow: (double)szczyt.Count() / liczbaDni
                );
            })
            .OrderBy(x => x.Dzien == DayOfWeek.Sunday ? 7 : (int)x.Dzien)
            .ToList();
    }
    //kwerenda3: top5 najpopularniejszych stacji startowych z liczba przejazdow
    public static List<(string Stacja, int Przejazdy)> Top5StacjiStartowych(
        List<Ride> rides, Dictionary<string, Station> stations)
    {
        return rides
            .Where(r => stations.ContainsKey(r.StartStationId))
            .GroupBy(r => r.StartStationId)
            .OrderByDescending(g => g.Count())
            .Take(5)
            .Select(g => (
                Stacja: stations[g.Key].Name,
                Przejazdy: g.Count()
            ))
            .ToList();
    }
    //kwerenda4: top10 najdluzszych czasowo przejazdow
    public static List<(string Trasa, double CzasMinuty, double DystansKm, BikeType Rower, RiderType Uzytkownik)> Top10NajdluzszychCzasowo(
        List<Ride> rides, Dictionary<string, Station> stations)
    {
        return rides
            .Where(r => stations.ContainsKey(r.StartStationId)
                        && stations.ContainsKey(r.EndStationId))
            .OrderByDescending(r => r.CzasMinuty)
            .Take(10)
            .Select(r =>
            {
                var start = stations[r.StartStationId];
                var koniec = stations[r.EndStationId];
                double dystans = r.StartStationId == r.EndStationId
                    ? 0
                    : Station.DystansKm(start, koniec);

                return (
                    Trasa: $"{start.Name} -> {koniec.Name}",
                    CzasMinuty: r.CzasMinuty,
                    DystansKm: dystans,
                    Rower: r.BikeType,
                    Uzytkownik: r.RiderType
                );
            })
            .ToList();
    }
    
}
