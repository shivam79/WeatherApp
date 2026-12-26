# Angular weather UI

Standalone Angular UI for the WeatherApp API. It provides the same weather table and row details as the React UI, with sortable column headers and date-range, minimum-temperature, and status filters.

## Run

Start the backend first:

```powershell
cd ..\WeatherApp.Api
dotnet run --launch-profile http
```

Then run the Angular app in a second terminal:

```powershell
cd WeatherApp.Angular
npm install
npm start
```

Open `http://localhost:4200`. The Angular dev server proxies `/api` requests to `http://localhost:5249`.

## Build

```powershell
npm run build
```

Click a table header to sort that column; click it again to reverse the order. The active header displays an up or down arrow. The date range is inclusive, and each date input prevents selecting a date outside the other date's bound. Invalid-date error rows remain visible while filtering because they do not have a normalized date.
