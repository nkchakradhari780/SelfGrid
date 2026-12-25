import { HttpClient } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { API_BASE_URL } from '../../../core/config/api.config';

@Component({
  selector: 'app-health-page',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './health.page.html',
  styleUrl: './health.page.scss',
})
export class HealthPage {
  private readonly http = inject(HttpClient);
  workoutType = '';
  durationMinutes = 30;
  sleepHours = 7.5;
  mealDescription = '';
  waterMl = 500;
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

  logSleep(): void {
    const end = new Date();
    const start = new Date(end.getTime() - this.sleepHours * 3600 * 1000);
    this.http
      .post(`${API_BASE_URL}/health/sleep`, { sleepStartUtc: start.toISOString(), sleepEndUtc: end.toISOString() })
      .subscribe(() => this.message.set('Sleep logged!'));
  }

  logMeal(): void {
    if (!this.mealDescription.trim()) return;
    this.http
      .post(`${API_BASE_URL}/health/meals`, { mealType: 'meal', description: this.mealDescription.trim() })
      .subscribe(() => {
        this.mealDescription = '';
        this.message.set('Meal logged!');
      });
  }

  logWater(): void {
    this.http
      .post(`${API_BASE_URL}/health/water`, { milliliters: this.waterMl, localDate: new Date().toISOString().slice(0, 10) })
      .subscribe(() => this.message.set('Water logged!'));
  }
}
