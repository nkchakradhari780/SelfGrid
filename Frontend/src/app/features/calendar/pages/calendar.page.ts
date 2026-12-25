import { HttpClient } from '@angular/common/http';
import { Component, OnInit, computed, effect, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { API_BASE_URL } from '../../../core/config/api.config';
import { SelectedDateService } from '../../../core/state/selected-date.service';

interface CalendarFeedItemDto {
  id: string;
  sourceType: 'event' | 'schedule_block' | 'task_due';
  title: string;
  lifeArea: string;
  date: string;
  startTime?: string;
  endTime?: string;
  isAllDay: boolean;
  status: string;
}

@Component({
  selector: 'app-calendar-page',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './calendar.page.html',
  styleUrl: './calendar.page.scss',
})
export class CalendarPage implements OnInit {
  private readonly http = inject(HttpClient);
  readonly selectedDate = inject(SelectedDateService);

  readonly feed = signal<CalendarFeedItemDto[]>([]);
  readonly viewMode = signal<'week' | 'month' | 'agenda'>('week');

  title = '';
  date = this.selectedDate.date();
  startTime = '09:00';
  endTime = '10:00';

  readonly weekDays = computed(() => {
    const base = new Date(`${this.selectedDate.date()}T00:00:00`);
    const day = base.getDay();
    const diff = day === 0 ? -6 : 1 - day;
    const monday = new Date(base);
    monday.setDate(base.getDate() + diff);
    return Array.from({ length: 7 }, (_, i) => {
      const d = new Date(monday);
      d.setDate(monday.getDate() + i);
      return toIsoDate(d);
    });
  });

  readonly monthDays = computed(() => {
    const base = new Date(`${this.selectedDate.date()}T00:00:00`);
    const year = base.getFullYear();
    const month = base.getMonth();
    const firstOfMonth = new Date(year, month, 1);
    const lastOfMonth = new Date(year, month + 1, 0);

    const startDay = firstOfMonth.getDay();
    const startOffset = startDay === 0 ? -6 : 1 - startDay;
    const gridStart = new Date(firstOfMonth);
    gridStart.setDate(firstOfMonth.getDate() + startOffset);

    const totalCells = Math.ceil((lastOfMonth.getDate() - startOffset) / 7) * 7;
    return Array.from({ length: totalCells }, (_, i) => {
      const d = new Date(gridStart);
      d.setDate(gridStart.getDate() + i);
      return {
        date: toIsoDate(d),
        dayNumber: d.getDate(),
        inCurrentMonth: d.getMonth() === month,
      };
    });
  });

  readonly monthLabel = computed(() => {
    const d = new Date(`${this.selectedDate.date()}T00:00:00`);
    return d.toLocaleDateString('en-US', { month: 'long', year: 'numeric' });
  });

  constructor() {
    effect(() => {
      const mode = this.viewMode();
      this.selectedDate.date();
      this.load(mode);
    });
  }

  ngOnInit(): void {}

  setView(mode: 'week' | 'month' | 'agenda'): void {
    this.viewMode.set(mode);
  }

  load(mode = this.viewMode()): void {
    const range = mode === 'month'
      ? this.monthDays().map((x) => x.date)
      : this.weekDays();
    const from = range[0];
    const to = range[range.length - 1];
    this.http
      .get<CalendarFeedItemDto[]>(`${API_BASE_URL}/calendar/feed?from=${from}&to=${to}`)
      .subscribe((res) => this.feed.set(res));
  }

  itemsForDay(d: string): CalendarFeedItemDto[] {
    return this.feed().filter((i) => i.date === d);
  }

  create(): void {
    if (!this.title.trim()) return;
    const start = new Date(`${this.date}T${this.startTime}:00Z`).toISOString();
    const end = new Date(`${this.date}T${this.endTime}:00Z`).toISOString();
    this.http
      .post(`${API_BASE_URL}/calendar/events`, {
        title: this.title.trim(),
        lifeArea: 'productivity',
        startsAtUtc: start,
        endsAtUtc: end,
      })
      .subscribe(() => {
        this.title = '';
        this.load();
      });
  }

  badgeClass(item: CalendarFeedItemDto): string {
    switch (item.status) {
      case 'completed':
        return 'bg-emerald-50 text-emerald-700 border border-emerald-200/70 dark:bg-emerald-950/60 dark:text-emerald-300 dark:border-emerald-800/60';
      case 'in_progress':
        return 'bg-amber-50 text-amber-700 border border-amber-200/70 dark:bg-amber-950/60 dark:text-amber-300 dark:border-amber-800/60';
      case 'todo':
        return 'bg-rose-50 text-rose-700 border border-rose-200/70 dark:bg-rose-950/60 dark:text-rose-300 dark:border-rose-800/60';
      case 'planned':
        return 'bg-indigo-50 text-indigo-700 border border-indigo-200/70 dark:bg-indigo-950/60 dark:text-indigo-300 dark:border-indigo-800/60';
      default:
        return 'bg-sky-50 text-sky-700 border border-sky-200/70 dark:bg-sky-950/60 dark:text-sky-300 dark:border-sky-800/60';
    }
  }
}

function toIsoDate(d: Date): string {
  const y = d.getFullYear();
  const m = String(d.getMonth() + 1).padStart(2, '0');
  const day = String(d.getDate()).padStart(2, '0');
  return `${y}-${m}-${day}`;
}
