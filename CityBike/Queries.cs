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
}