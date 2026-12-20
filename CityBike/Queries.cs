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
    // kwerenda 4: top 10 najdluzszych wypozyczen czasowo
    public static List<(string Trasa, double CzasMinuty, BikeType Rower, RiderType Uzytkownik)> Top10NajdluzszychCzasowo(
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

                return (
                    Trasa: $"{start.Name} -> {koniec.Name}",
                    CzasMinuty: r.CzasMinuty,
                    Rower: r.BikeType,
                    Uzytkownik: r.RiderType
                );
            })
            .ToList();
    }
    // kwerenda 5: udzial rowerow elektrycznych w dniach tygodnia (%)
    public static List<(DayOfWeek Dzien, double UdzialElektrykow)> UdzialElektrykowWDniach(
        List<Ride> rides)
    {
        return rides
            .GroupBy(r => r.StartedAt.DayOfWeek)
            .Select(g =>
            {
                int razem = g.Count();
                int elektryki = g.Count(r => r.BikeType != BikeType.Classic);
                double udzial = razem == 0 ? 0 : (double)elektryki / razem * 100.0;

                return (
                    Dzien: g.Key,
                    UdzialElektrykow: udzial
                );
            })
            .OrderBy(x => x.Dzien == DayOfWeek.Sunday ? 7 : (int)x.Dzien)
            .ToList();
    }
    // kwerenda 6: porownanie stylu jazdy Member vs Casual
    public static List<(RiderType Uzytkownik, int Przejazdy, double SredniCzas, double SredniDystans, double UdzialElektrykow)> MemberVsCasual(
        List<Ride> rides, Dictionary<string, Station> stations)
    {
        return rides
            .Where(r => stations.ContainsKey(r.StartStationId)
                        && stations.ContainsKey(r.EndStationId))
            .GroupBy(r => r.RiderType)
            .Select(g =>
            {
                int razem = g.Count();
                int elektryki = g.Count(r => r.BikeType != BikeType.Classic);

                double sredniDystans = g.Average(r =>
                    r.StartStationId == r.EndStationId
                        ? 0
                        : Station.DystansKm(stations[r.StartStationId], stations[r.EndStationId]));

                return (
                    Uzytkownik: g.Key,
                    Przejazdy: razem,
                    SredniCzas: g.Average(r => r.CzasMinuty),
                    SredniDystans: sredniDystans,
                    UdzialElektrykow: razem == 0 ? 0 : (double)elektryki / razem * 100.0
                );
            }).ToList();
    }
    
}
