import { Component, OnInit, inject, signal } from '@angular/core';
import { ContributionHeatmapComponent } from '../../analytics/components/contribution-heatmap/contribution-heatmap.component';
import { AnalyticsService, DashboardSummaryDto } from '../../analytics/data-access/analytics.service';

@Component({
  selector: 'app-dashboard-page',
  standalone: true,
  imports: [ContributionHeatmapComponent],
  template: `
    <div class="max-w-6xl space-y-6">
      <div class="flex items-center justify-between">
        <div>
          <h1 class="text-2xl font-bold">Today</h1>
          @if (dashboard(); as d) {
            <p class="text-sm text-slate-500">{{ d.todayLocalDate }}</p>
          }
        </div>
      </div>

      @if (loading()) {
        <p class="text-sm text-slate-500">Loading dashboard...</p>
      } @else if (dashboard(); as d) {
        <div class="grid grid-cols-2 md:grid-cols-4 gap-4">
          <div class="rounded-xl border border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900 p-4">
            <p class="text-xs text-slate-500">Level &amp; XP</p>
            <p class="text-2xl font-bold mt-1">Lv {{ d.level }}</p>
            <p class="text-xs text-slate-500">{{ d.totalXp }} XP</p>
          </div>
          <div class="rounded-xl border border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900 p-4">
            <p class="text-xs text-slate-500">Tasks</p>
            <p class="text-2xl font-bold mt-1">{{ d.completedTasksToday }} done</p>
            <p class="text-xs text-slate-500">{{ d.openTasksCount }} open</p>
          </div>
          <div class="rounded-xl border border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900 p-4">
            <p class="text-xs text-slate-500">Active Goals &amp; Projects</p>
            <p class="text-2xl font-bold mt-1">{{ d.activeGoalsCount + d.activeProjectsCount }}</p>
            <p class="text-xs text-slate-500">{{ d.activeGoalsCount }} goals · {{ d.activeProjectsCount }} projects</p>
          </div>
          <div class="rounded-xl border border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900 p-4">
            <p class="text-xs text-slate-500">Today's Activities</p>
            <p class="text-2xl font-bold mt-1">{{ d.todayActivityCount }}</p>
            <p class="text-xs text-slate-500">Canonical events</p>
          </div>
        </div>

        <app-contribution-heatmap />

        <section class="rounded-xl border border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900 p-5 space-y-3">
          <h2 class="text-lg font-semibold">Recent Activity Timeline</h2>
          @if (d.recentActivities.length === 0) {
            <p class="text-sm text-slate-500">No activities recorded yet.</p>
          } @else {
            <ul class="divide-y divide-slate-100 dark:divide-slate-800 text-sm">
              @for (act of d.recentActivities; track act.id) {
                <li class="py-2.5 flex items-center justify-between">
                  <div>
                    <span class="font-medium">{{ act.title }}</span>
                    <span class="ml-2 text-xs text-slate-500">{{ act.sourceModule }} · {{ act.lifeArea }}</span>
                  </div>
                  <span class="text-xs text-slate-500">{{ act.localDate }}</span>
                </li>
              }
            </ul>
          }
        </section>
      }
    </div>
  `,
})
export class DashboardPage implements OnInit {
  private readonly analytics = inject(AnalyticsService);
  readonly loading = signal(true);
  readonly dashboard = signal<DashboardSummaryDto | null>(null);

  ngOnInit(): void {
    this.analytics.getDashboard().subscribe({
      next: (res) => {
        this.dashboard.set(res);
        this.loading.set(false);
      },
      error: () => this.loading.set(false),
    });
  }
}
