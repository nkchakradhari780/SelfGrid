import { HttpClient } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { API_BASE_URL } from '../../../core/config/api.config';

interface WorkoutLogDto {
  id: string;
  workoutType: string;
  durationMinutes: number;
  notes?: string | null;
  occurredAtUtc: string;
}

interface SleepLogDto {
  id: string;
  sleepStartUtc: string;
  sleepEndUtc: string;
  durationMinutes: number;
  qualityRating?: number | null;
}

interface MealLogDto {
  id: string;
  mealType: string;
  description: string;
  calories?: number | null;
  occurredAtUtc: string;
}

interface WaterLogDto {
  id: string;
  milliliters: number;
  localDate: string;
}

interface HealthSummaryDto {
  date: string;
  totalWaterMl: number;
  totalWorkoutMinutes: number;
  totalSleepMinutes: number;
  workouts: WorkoutLogDto[];
  sleepLogs: SleepLogDto[];
  meals: MealLogDto[];
  waterLogs: WaterLogDto[];
}

@Component({
  selector: 'app-health-page',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './health.page.html',
  styleUrl: './health.page.scss',
})
export class HealthPage implements OnInit {
  private readonly http = inject(HttpClient);
  readonly summary = signal<HealthSummaryDto | null>(null);
  readonly message = signal<string | null>(null);
  readonly error = signal<string | null>(null);

  selectedDate = this.formatLocalDate(new Date());

  workoutType = '';
  durationMinutes = 30;
  workoutNotes = '';

  bedDate = this.shiftDate(this.selectedDate, -1);
  bedTime = '23:00';
  wakeDate = this.selectedDate;
  wakeTime = '07:00';
  sleepQuality: number | null = 4;

  mealType = 'lunch';
  mealDescription = '';
  mealCalories: number | null = null;

  waterMl = 500;

  ngOnInit(): void {
    this.load();
  }

  private formatLocalDate(d: Date): string {
    const y = d.getFullYear();
    const m = String(d.getMonth() + 1).padStart(2, '0');
    const day = String(d.getDate()).padStart(2, '0');
    return `${y}-${m}-${day}`;
  }

  private shiftDate(dateStr: string, deltaDays: number): string {
    const d = new Date(`${dateStr}T12:00:00`);
    d.setDate(d.getDate() + deltaDays);
    return this.formatLocalDate(d);
  }

  onDateChange(): void {
    this.wakeDate = this.selectedDate;
    this.bedDate = this.shiftDate(this.selectedDate, -1);
    this.load();
  }

  load(): void {
    this.http
      .get<HealthSummaryDto>(`${API_BASE_URL}/health/summary?date=${this.selectedDate}`)
      .subscribe({
        next: (res) => this.summary.set(res),
        error: () => this.error.set('Could not load health summary.'),
      });
  }

  formatDuration(mins: number): string {
    if (!mins) return '0m';
    const h = Math.floor(mins / 60);
    const m = mins % 60;
    return h > 0 ? `${h}h ${m}m` : `${m}m`;
  }

  formatTime(iso: string): string {
    return new Date(iso).toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' });
  }

  logWorkout(): void {
    if (!this.workoutType.trim()) return;
    this.error.set(null);
    const occurredAtUtc = new Date(`${this.selectedDate}T12:00:00`).toISOString();
    this.http
      .post(`${API_BASE_URL}/health/workouts`, {
        workoutType: this.workoutType.trim(),
        durationMinutes: this.durationMinutes,
        notes: this.workoutNotes.trim() || null,
        occurredAtUtc,
      })
      .subscribe({
        next: () => {
          this.workoutType = '';
          this.workoutNotes = '';
          this.message.set('Workout logged!');
          this.load();
        },
        error: (err) => this.error.set(err?.error?.detail ?? 'Failed to log workout.'),
      });
  }

  logSleep(): void {
    this.error.set(null);
    const start = new Date(`${this.bedDate}T${this.bedTime}:00`);
    const end = new Date(`${this.wakeDate}T${this.wakeTime}:00`);
    if (isNaN(start.getTime()) || isNaN(end.getTime()) || end <= start) {
      this.error.set('Wake time must be after bedtime.');
      return;
    }
    this.http
      .post(`${API_BASE_URL}/health/sleep`, {
        sleepStartUtc: start.toISOString(),
        sleepEndUtc: end.toISOString(),
        qualityRating: this.sleepQuality,
      })
      .subscribe({
        next: () => {
          this.message.set('Sleep logged!');
          this.load();
        },
        error: (err) => this.error.set(err?.error?.detail ?? 'Failed to log sleep.'),
      });
  }

  logMeal(): void {
    if (!this.mealDescription.trim()) return;
    this.error.set(null);
    const occurredAtUtc = new Date(`${this.selectedDate}T12:00:00`).toISOString();
    this.http
      .post(`${API_BASE_URL}/health/meals`, {
        mealType: this.mealType,
        description: this.mealDescription.trim(),
        calories: this.mealCalories,
        occurredAtUtc,
      })
      .subscribe({
        next: () => {
          this.mealDescription = '';
          this.mealCalories = null;
          this.message.set('Meal logged!');
          this.load();
        },
        error: (err) => this.error.set(err?.error?.detail ?? 'Failed to log meal.'),
      });
  }

  logWater(amount?: number): void {
    const ml = amount ?? this.waterMl;
    if (ml < 50) return;
    this.error.set(null);
    this.http
      .post(`${API_BASE_URL}/health/water`, { milliliters: ml, localDate: this.selectedDate })
      .subscribe({
        next: () => {
          this.message.set(`Logged ${ml} ml water!`);
          this.load();
        },
        error: (err) => this.error.set(err?.error?.detail ?? 'Failed to log water.'),
      });
  }
}
