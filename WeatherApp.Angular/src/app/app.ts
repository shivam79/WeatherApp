import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { firstValueFrom } from 'rxjs';

interface WeatherEntry {
  date: string;
  minTemperature: number | null;
  maxTemperature: number | null;
  precipitation: number | null;
  status: string;
  errorMessage: string | null;
}

type SortColumn =
  | 'date'
  | 'minTemperature'
  | 'maxTemperature'
  | 'precipitation'
  | 'status';
type SortDirection = 'asc' | 'desc';
type StatusFilter = 'all' | 'success' | 'error';

@Component({
  imports: [FormsModule],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  private readonly http = inject(HttpClient);

  protected readonly weather = signal<WeatherEntry[]>([]);
  protected readonly loading = signal(true);
  protected readonly error = signal('');
  protected readonly sortColumn = signal<SortColumn>('date');
  protected readonly sortDirection = signal<SortDirection>('asc');
  protected readonly startDate = signal('');
  protected readonly endDate = signal('');
  protected readonly minimumTemperature = signal('');
  protected readonly statusFilter = signal<StatusFilter>('all');
  protected readonly selected = signal<WeatherEntry | null>(null);

  protected readonly visibleWeather = computed(() => {
    const start = this.startDate();
    const end = this.endDate();
    const temperature = this.minimumTemperature();
    const threshold = temperature === '' ? null : Number(temperature);
    const status = this.statusFilter();
    const column = this.sortColumn();
    const direction = this.sortDirection();

    return this.weather()
      .filter((entry) => {
        if (status !== 'all' && entry.status.toLowerCase() !== status) {
          return false;
        }

        const hasIsoDate = /^\d{4}-\d{2}-\d{2}$/.test(entry.date);
        if (hasIsoDate && ((start && entry.date < start) || (end && entry.date > end))) {
          return false;
        }

        if (
          threshold !== null &&
          entry.status !== 'Error' &&
          (entry.minTemperature === null || entry.minTemperature < threshold)
        ) {
          return false;
        }

        return true;
      })
      .sort((left, right) => this.compare(left, right, column, direction));
  });

  constructor() {
    void this.loadWeather();
  }

  protected sortBy(column: SortColumn): void {
    if (this.sortColumn() === column) {
      this.sortDirection.update((direction) => direction === 'asc' ? 'desc' : 'asc');
      return;
    }

    this.sortColumn.set(column);
    this.sortDirection.set('asc');
  }

  protected setStartDate(date: string, input: HTMLInputElement): void {
    const end = this.endDate();
    if (date && end && date > end) {
      input.value = this.startDate();
      return;
    }
    this.startDate.set(date);
  }

  protected setEndDate(date: string, input: HTMLInputElement): void {
    const start = this.startDate();
    if (date && start && date < start) {
      input.value = this.endDate();
      return;
    }
    this.endDate.set(date);
  }

  protected setStatusFilter(status: string): void {
    if (status === 'all' || status === 'success' || status === 'error') {
      this.statusFilter.set(status);
    }
  }

  protected sortIndicator(column: SortColumn): string {
    if (this.sortColumn() !== column) {
      return '↕';
    }
    return this.sortDirection() === 'asc' ? '↑' : '↓';
  }

  protected formatTemperature(value: number | null): string {
    return value === null ? '-' : `${value.toFixed(1)} °C`;
  }

  protected formatPrecipitation(value: number | null): string {
    return value === null ? '-' : `${value.toFixed(1)} mm`;
  }

  private async loadWeather(): Promise<void> {
    try {
      this.weather.set(await firstValueFrom(this.http.get<WeatherEntry[]>('/api/weather')));
    } catch (error: unknown) {
      if (error instanceof HttpErrorResponse) {
        this.error.set(
          error.status === 0
            ? 'Could not connect to the weather API. Make sure the backend is running.'
            : `Weather API request failed (HTTP ${error.status}).`,
        );
      } else if (error instanceof Error) {
        this.error.set(error.message);
      } else {
        this.error.set('Unable to load weather data.');
      }
    } finally {
      this.loading.set(false);
    }
  }

  private compare(
    left: WeatherEntry,
    right: WeatherEntry,
    column: SortColumn,
    direction: SortDirection,
  ): number {
    let result: number;
    if (column === 'date' || column === 'status') {
      result = left[column].localeCompare(right[column]);
    } else {
      result = (left[column] ?? Number.NEGATIVE_INFINITY) -
        (right[column] ?? Number.NEGATIVE_INFINITY);
    }

    return direction === 'asc' ? result : -result;
  }
}
