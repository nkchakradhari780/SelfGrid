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
