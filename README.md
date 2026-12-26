# WeatherApp

A .NET 8 API with React/Vite and Angular UIs that reads historical Dallas weather dates, fetches Open-Meteo data, caches JSON responses, and displays the results.

## Prerequisites

- .NET 8 SDK or later
- Node.js 20 or later

## Run the backend

```powershell
cd WeatherApp.Api
dotnet restore
dotnet run
```

The API uses `http://localhost:5249` in the included launch profile. Open `http://localhost:5249/api/weather`.

## Run the UI

```powershell
cd WeatherApp.Ui
npm install
npm run dev
```

Open `http://localhost:5173`. Vite proxies `/api` requests to the backend.

## Run the Angular UI

Start the backend as above, then in a separate terminal:

```powershell
cd WeatherApp.Angular
npm install
npm start
```

Open `http://localhost:4200`. The Angular dev server proxies `/api` requests to the backend. Click a column header to sort by that column; click it again to reverse the sort order. Use the date inputs to filter inclusively by date range; the From date cannot be later than To, and To cannot be earlier than From. The status and minimum-temperature filters and row details are also available.

## Build and test

```powershell
dotnet build WeatherApp.slnx
dotnet test WeatherApp.slnx
npm run build --prefix WeatherApp.Ui
npm run build --prefix WeatherApp.Angular
```

## Assumptions

- Dallas coordinates are approximately `32.78, -96.8`.
- Date input supports ISO (`2021-02-27`, `20210227`), U.S. numeric (`2/27/2021`, `02-27-2021`), unambiguous day-first numeric (`27/02/2021`), and English month-name (`February 27, 2021`, `27 Feb 2021`) formats. Ambiguous numeric dates use U.S. month-first order. Years must have four digits, and blank lines are ignored.
- Open-Meteo temperatures are returned in Celsius and precipitation in millimeters.
- `dates.txt` is read from the API project's content root.
- Cached entries, including API-error entries, are stored under `WeatherApp.Api/weather-data/<date>.json`.
- The UI minimum-temperature filter is applied in Celsius.
