# CityBike – analiza danych przejazdów w Nowym Jorku

Aplikacja konsolowa w C#, która wczytuje rzeczywiste dane o przejazdach Citi Bike z Nowego Jorku (wrzesień 2026), łączy je z historycznymi danymi pogodowymi i wykonuje 6 zapytań analitycznych w LINQ. Wyniki zapisywane są w formie tabel do pliku `wyniki.md`.

Autor: Filip Rosa

## Dane

| Dane | Źródło |
|---|---|
| Przejazdy Citi Bike (wrzesień 2026) | [citibikenyc.com/system-data](https://citibikenyc.com/system-data), archiwum plików: [s3.amazonaws.com/tripdata](https://s3.amazonaws.com/tripdata/index.html) |
| Pogoda dzienna dla Nowego Jorku | [Open-Meteo Historical Weather API](https://open-meteo.com/en/docs/historical-weather-api) |

### Przejazdy
1. Pobierz z archiwum pliki dla września 2026 (`202609-citibike-tripdata`).
2. Rozpakuj pobrane archiwa.
3. Wszystkie pliki CSV umieść w jednym, osobnym folderze poza repozytorium.

### Pogoda
1. Pobierz plik CSV z dziennymi danymi pogodowymi dla września 2026:

   `https://archive-api.open-meteo.com/v1/archive?latitude=40.71&longitude=-74.01&start_date=2026-09-01&end_date=2026-09-30&daily=temperature_2m_mean,temperature_2m_max,precipitation_sum,wind_speed_10m_max&timezone=America/New_York&format=csv`

2. Usuń 3 górne linijki z metadanymi.
3. Zamień nagłówek na `date,temp_mean,temp_max,rain,wind`.
4. Zapisz plik poza folderem z przejazdami (np. jako `weather.csv`).

## Wymagania i uruchomienie

Wymagany jest .NET SDK oraz pakiet NuGet `CsvHelper`.

Program przyjmuje dwa argumenty z linii poleceń: ścieżkę do **folderu** z plikami CSV z przejazdami oraz ścieżkę do pliku CSV z pogodą:

```bash
dotnet run --project CityBike -c Release -- <folder_z_przejazdami> <plik_pogody.csv>
```

Wyniki analizy trafiają do pliku `wyniki.md` w katalogu roboczym, z którego uruchomiono program.

## Jak to działa

1. `DataLoader` strumieniowo wczytuje pliki CSV z przejazdami (wiersz po wierszu przez `CsvHelper`) i mapuje je na tymczasowe modele `CsvRide` oraz `CsvWeather`.
2. Przejazdy przechodzą walidację (odrzucane są rekordy z niepoprawnym czasem, czasem równym lub dłuższym niż 24 h oraz brakiem ID stacji), a następnie trafiają do lekkich modeli `Ride`, słownika unikalnych stacji `Dictionary<string, Station>` oraz listy `Weather`.
3. Na wczytanych danych uruchamianych jest 6 zapytań LINQ z klasy `Queries`, a rezultaty zapisywane są do `wyniki.md`.

## Zapytania LINQ

1. **Średnia prędkość w zależności od pogody**: łączy przejazdy z pogodą po dacie, wylicza dystans między stacjami wzorem Haversine oraz prędkość (z pominięciem pętli), a następnie grupuje wyniki w 4 kategorie pogodowe (*Ulewa*, *Lekki deszcz*, *Wietrznie*, *Bez deszczu i bez wiatru*).
2. **Godzina szczytu w poszczególnych dniach tygodnia**: dla każdego dnia tygodnia (od poniedziałku do niedzieli) wyznacza godzinę z największą liczbą wyjazdów oraz średnią liczbę przejazdów w tej godzinie.
3. **Top 5 najpopularniejszych stacji startowych**: grupuje przejazdy po stacji początkowej i zwraca 5 najczęściej wybieranych stacji wraz z ich nazwami i liczbą przejazdów.
4. **Top 10 najdłuższych wypożyczeń czasowo**: zwraca 10 najdłuższych przejazdów (poniżej 24 h) wraz z trasą (`Start -> Koniec`), czasem trwania w minutach, typem roweru i rodzajem użytkownika.
5. **Udział rowerów elektrycznych w dniach tygodnia**: oblicza procentowy udział przejazdów na rowerach elektrycznych w każdym dniu tygodnia.
6. **Porównanie stylu jazdy Member vs Casual**: zestawia abonamentowców z użytkownikami okazjonalnymi pod kątem liczby przejazdów, średniego czasu, średniego dystansu oraz procentowego udziału rowerów elektrycznych.