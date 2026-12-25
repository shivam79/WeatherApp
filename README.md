# WeatherApp

A .NET 8 and React/Vite application that reads historical Dallas weather dates, fetches Open-Meteo data, caches JSON responses, and displays the results.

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

## Build and test

```powershell
dotnet build WeatherApp.slnx
dotnet test WeatherApp.slnx
npm run build --prefix WeatherApp.Ui
```

## Assumptions

- Dallas coordinates are approximately `32.78, -96.8`.
- Open-Meteo temperatures are returned in Celsius and precipitation in millimeters.
- `dates.txt` is read from the API project's content root.
- Cached entries, including API-error entries, are stored under `WeatherApp.Api/weather-data/<date>.json`.
- The UI minimum-temperature filter is applied in Celsius.
