import { HttpClient } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { API_BASE_URL } from '../../../core/config/api.config';

@Component({
  selector: 'app-health-page',
  standalone: true,
  imports: [FormsModule],
  template: `
    <div class="max-w-2xl space-y-6">
      <h1 class="text-2xl font-bold">Health</h1>
      <form (ngSubmit)="logWorkout()" class="rounded-xl border border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900 p-4 space-y-3">
        <h2 class="font-semibold text-sm">Log Workout</h2>
        <div class="flex gap-2">
          <input [(ngModel)]="workoutType" name="workoutType" placeholder="Running, Strength..." required class="flex-1 rounded-lg border px-3 py-2 text-sm bg-transparent" />
          <input type="number" [(ngModel)]="durationMinutes" name="durationMinutes" class="w-24 rounded-lg border px-3 py-2 text-sm bg-transparent" />
          <button type="submit" class="rounded-lg bg-slate-900 dark:bg-slate-100 dark:text-slate-900 text-white px-4 py-2 text-sm">Log</button>
        </div>
        @if (message()) {
          <p class="text-xs text-emerald-600">{{ message() }}</p>
        }
      </form>
    </div>
  `,
})
export class HealthPage {
  private readonly http = inject(HttpClient);
  workoutType = '';
  durationMinutes = 30;
  readonly message = signal<string | null>(null);

  logWorkout(): void {
    if (!this.workoutType.trim()) return;
    this.http
      .post(`${API_BASE_URL}/health/workouts`, { workoutType: this.workoutType.trim(), durationMinutes: this.durationMinutes })
      .subscribe(() => {
        this.workoutType = '';
        this.message.set('Workout logged!');
      });
  }
}
