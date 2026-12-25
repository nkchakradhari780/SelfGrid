import { HttpClient } from '@angular/common/http';
import { Component, DestroyRef, OnInit, computed, effect, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { API_BASE_URL } from '../../../core/config/api.config';
import { RefreshBusService } from '../../../core/state/refresh-bus.service';
import { SelectedDateService } from '../../../core/state/selected-date.service';
import { ContributionHeatmapComponent } from '../../analytics/components/contribution-heatmap/contribution-heatmap.component';
import {
  AnalyticsService,
  DashboardHabitDto,
  DashboardSummaryDto,
  DashboardTaskDto,
} from '../../analytics/data-access/analytics.service';

@Component({
  selector: 'app-dashboard-page',
  standalone: true,
  imports: [FormsModule, RouterLink, ContributionHeatmapComponent],
  templateUrl: './dashboard.page.html',
  styleUrl: './dashboard.page.scss',
})
export class DashboardPage implements OnInit {
  private readonly analytics = inject(AnalyticsService);
  private readonly http = inject(HttpClient);
  private readonly refreshBus = inject(RefreshBusService);
  private readonly destroyRef = inject(DestroyRef);
  readonly selectedDate = inject(SelectedDateService);

  readonly loading = signal(true);
  readonly error = signal<string | null>(null);
  readonly dashboard = signal<DashboardSummaryDto | null>(null);

  readonly studyPercent = computed(() => {
    const d = this.dashboard();
    if (!d || d.dailyStudyMinutesTarget <= 0) return 0;
    return Math.min(100, Math.round((d.studyMinutesActual / d.dailyStudyMinutesTarget) * 100));
  });

  readonly completedHabitsCount = computed(
    () => this.dashboard()?.habits.filter((h) => h.isCompleted).length ?? 0
  );

  constructor() {
    effect(() => {
      const date = this.selectedDate.date();
      this.load(date);
    });
  }

  ngOnInit(): void {
    this.refreshBus.activityChanged$
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(() => this.load(this.selectedDate.date()));
  }

  load(date: string): void {
    this.loading.set(true);
    this.error.set(null);
    this.analytics.getDashboard(date).subscribe({
      next: (res) => {
        this.dashboard.set(res);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Failed to load Today workspace.');
        this.loading.set(false);
      },
    });
  }

  updateTaskStatus(t: DashboardTaskDto, status: string): void {
    this.http
      .patch(`${API_BASE_URL}/tasks/${t.id}/status?status=${status}&expectedVersion=${t.version}`, {})
      .subscribe(() => this.load(this.selectedDate.date()));
  }

  logHabit(h: DashboardHabitDto, isRestDay = false): void {
    this.http
      .post(`${API_BASE_URL}/habits/${h.id}/logs`, {
        localDate: this.selectedDate.date(),
        value: isRestDay ? 0 : h.targetValue,
        isRestDay,
      })
      .subscribe(() => this.load(this.selectedDate.date()));
  }

  formatTime(t: string): string {
    return t ? t.slice(0, 5) : '';
  }
}
