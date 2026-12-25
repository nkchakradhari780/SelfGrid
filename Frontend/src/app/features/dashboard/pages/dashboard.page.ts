import { Component, OnInit, inject, signal } from '@angular/core';
import { ContributionHeatmapComponent } from '../../analytics/components/contribution-heatmap/contribution-heatmap.component';
import { AnalyticsService, DashboardSummaryDto } from '../../analytics/data-access/analytics.service';

@Component({
  selector: 'app-dashboard-page',
  standalone: true,
  imports: [ContributionHeatmapComponent],
  templateUrl: './dashboard.page.html',
  styleUrl: './dashboard.page.scss',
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
