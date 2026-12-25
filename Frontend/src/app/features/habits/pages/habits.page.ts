import { HttpClient } from '@angular/common/http';
import { Component, OnInit, effect, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { API_BASE_URL } from '../../../core/config/api.config';
import { RefreshBusService } from '../../../core/state/refresh-bus.service';
import { SelectedDateService } from '../../../core/state/selected-date.service';

interface HabitTodayDto {
  id: string;
  name: string;
  lifeArea: string;
  metricKind: string;
  targetValue: number;
  unit: string;
  currentStreak: number;
  longestStreak: number;
  loggedValue: number;
  isRestDay: boolean;
  status: string;
}

interface HabitLogDto {
  id: string;
  localDate: string;
  value: number;
  isRestDay: boolean;
  notes?: string;
}

@Component({
  selector: 'app-habits-page',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './habits.page.html',
  styleUrl: './habits.page.scss',
})
export class HabitsPage implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly refreshBus = inject(RefreshBusService);
  readonly selectedDate = inject(SelectedDateService);

  readonly habits = signal<HabitTodayDto[]>([]);
  readonly goals = signal<{ id: string; title: string }[]>([]);
  readonly selectedHabit = signal<HabitTodayDto | null>(null);
  readonly history = signal<HabitLogDto[]>([]);
  readonly loading = signal(true);

  newName = '';
  newMetricKind = 'boolean';
  newTargetValue = 1;
  newUnit = 'count';
  newGoalId = '';

  constructor() {
    effect(() => {
      const date = this.selectedDate.date();
      this.load(date);
    });
  }

  ngOnInit(): void {
    this.http.get<{ id: string; title: string }[]>(`${API_BASE_URL}/goals`).subscribe({
      next: (g) => this.goals.set(g),
    });
  }

  load(date = this.selectedDate.date()): void {
    this.loading.set(true);
    this.http.get<HabitTodayDto[]>(`${API_BASE_URL}/habits/today?date=${date}`).subscribe({
      next: (res) => {
        this.habits.set(res);
        this.loading.set(false);
      },
      error: () => this.loading.set(false),
    });
  }

  create(): void {
    if (!this.newName.trim()) return;
    this.http
      .post(`${API_BASE_URL}/habits`, {
        name: this.newName.trim(),
        metricKind: this.newMetricKind,
        targetValue: this.newMetricKind === 'boolean' ? 1 : this.newTargetValue,
        unit: this.newMetricKind === 'boolean' ? 'count' : this.newUnit.trim() || 'count',
        goalId: this.newGoalId || null,
      })
      .subscribe(() => {
        this.newName = '';
        this.load();
      });
  }

  logValue(h: HabitTodayDto, value: number, isRestDay = false): void {
    this.http
      .post(`${API_BASE_URL}/habits/${h.id}/logs`, {
        localDate: this.selectedDate.date(),
        value,
        isRestDay,
      })
      .subscribe(() => {
        this.refreshBus.notifyActivityChanged();
        this.load();
      });
  }

  increment(h: HabitTodayDto): void {
    this.logValue(h, h.loggedValue + 1, false);
  }

  undo(h: HabitTodayDto): void {
    this.http
      .delete(`${API_BASE_URL}/habits/${h.id}/logs?date=${this.selectedDate.date()}`)
      .subscribe(() => {
        this.refreshBus.notifyActivityChanged();
        this.load();
      });
  }

  openDetail(h: HabitTodayDto): void {
    this.selectedHabit.set(h);
    this.http
      .get<HabitLogDto[]>(`${API_BASE_URL}/habits/${h.id}/history`)
      .subscribe((logs) => this.history.set(logs));
  }

  progressPercent(h: HabitTodayDto): number {
    if (h.targetValue <= 0) return 0;
    return Math.min(100, Math.round((h.loggedValue / h.targetValue) * 100));
  }
}
