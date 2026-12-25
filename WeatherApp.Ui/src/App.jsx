import { useEffect, useMemo, useState } from 'react'
import './App.css'

function App() {
  const [weather, setWeather] = useState([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')
  const [sortBy, setSortBy] = useState('date')
  const [minimumTemperature, setMinimumTemperature] = useState('')
  const [selected, setSelected] = useState(null)

  useEffect(() => {
    const loadWeather = async () => {
      try {
        setLoading(true)
        setError('')
        const response = await fetch('/api/weather')
        if (!response.ok) throw new Error(`Weather API returned ${response.status}`)
        setWeather(await response.json())
      } catch (err) {
        setError(err instanceof Error ? err.message : 'Unable to load weather data.')
      } finally {
        setLoading(false)
      }
    }
    loadWeather()
  }, [])

  const visibleWeather = useMemo(() => {
    const threshold = minimumTemperature === '' ? null : Number(minimumTemperature)
    return [...weather]
      .filter((entry) => threshold === null || entry.status === 'Error' ||
        (entry.minTemperature !== null && entry.minTemperature >= threshold))
      .sort((a, b) => {
        if (sortBy === 'min') return (a.minTemperature ?? -Infinity) - (b.minTemperature ?? -Infinity)
        if (sortBy === 'max') return (a.maxTemperature ?? -Infinity) - (b.maxTemperature ?? -Infinity)
        return a.date.localeCompare(b.date)
      })
  }, [weather, sortBy, minimumTemperature])

  const formatTemperature = (value) =>
    value === null || value === undefined ? '-' : `${value.toFixed(1)} °C`

  return (
    <main className="weather-app">
      <header>
        <p className="eyebrow">Dallas, Texas</p>
        <h1>Historical weather</h1>
      </header>

      <section className="controls" aria-label="Weather controls">
        <label>
          Sort by
          <select value={sortBy} onChange={(event) => setSortBy(event.target.value)}>
            <option value="date">Date</option>
            <option value="min">Minimum temperature</option>
            <option value="max">Maximum temperature</option>
          </select>
        </label>
        <label>
          Minimum temperature (°C)
          <input
            type="number"
            value={minimumTemperature}
            onChange={(event) => setMinimumTemperature(event.target.value)}
            placeholder="Any"
          />
        </label>
      </section>

      {loading && <div className="state" role="status">Loading weather data...</div>}
      {!loading && error && <div className="state error" role="alert">Error: {error}</div>}

      {!loading && !error && (
        <>
          <div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th>Date</th><th>Min temp</th><th>Max temp</th>
                  <th>Precipitation</th><th>Status</th>
                </tr>
              </thead>
              <tbody>
                {visibleWeather.map((entry) => (
                  <tr
                    key={entry.date}
                    className={selected?.date === entry.date ? 'selected' : ''}
                    onClick={() => setSelected(entry)}
                  >
                    <td>{entry.date}</td>
                    <td>{formatTemperature(entry.minTemperature)}</td>
                    <td>{formatTemperature(entry.maxTemperature)}</td>
                    <td>{entry.precipitation == null ? '-' : `${entry.precipitation.toFixed(1)} mm`}</td>
                    <td><span className={`badge ${entry.status === 'Error' ? 'bad' : 'ok'}`}>{entry.status}</span></td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
          {visibleWeather.length === 0 && <div className="state">No entries match the current filter.</div>}
          {selected && (
            <aside className="details" aria-live="polite">
              <div>
                <p className="eyebrow">Selected date</p>
                <h2>{selected.date}</h2>
              </div>
              {selected.errorMessage
                ? <p className="detail-error">{selected.errorMessage}</p>
                : <p>Daily high and low temperatures, plus total precipitation, from Open-Meteo.</p>}
              <button type="button" onClick={() => setSelected(null)}>Close</button>
            </aside>
          )}
        </>
      )}
    </main>
  )
}

export default App
