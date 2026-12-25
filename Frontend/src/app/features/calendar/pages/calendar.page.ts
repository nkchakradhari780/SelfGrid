import { HttpClient } from '@angular/common/http';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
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
  readonly viewMode = signal<'week' | 'agenda'>('week');

  title = '';
  date = this.selectedDate.date();
  startTime = '09:00';
  endTime = '10:00';

  readonly weekDays = computed(() => {
    const base = new Date(`${this.selectedDate.date()}T00:00:00`);
    const day = base.getDay();
    const diff = day === 0 ? -6 : 1 - day; // Monday start
    const monday = new Date(base);
    monday.setDate(base.getDate() + diff);
    return Array.from({ length: 7 }, (_, i) => {
      const d = new Date(monday);
      d.setDate(monday.getDate() + i);
      return d.toISOString().slice(0, 10);
    });
  });

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    const days = this.weekDays();
    const from = days[0];
    const to = days[days.length - 1];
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

  badgeClass(sourceType: string): string {
    if (sourceType === 'schedule_block') return 'bg-indigo-50 text-indigo-700 dark:bg-indigo-950/60 dark:text-indigo-300';
    if (sourceType === 'task_due') return 'bg-amber-50 text-amber-700 dark:bg-amber-950/60 dark:text-amber-300';
    return 'bg-emerald-50 text-emerald-700 dark:bg-emerald-950/60 dark:text-emerald-300';
  }
}
