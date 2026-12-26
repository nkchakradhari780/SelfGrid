import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ContributionHeatmapComponent } from '../../analytics/components/contribution-heatmap/contribution-heatmap.component';
import { DisciplineNavComponent } from '../components/discipline-nav/discipline-nav.component';
import { DisciplineService, ImpactAnalyticsDto } from '../data-access/discipline.service';

@Component({
  selector: 'app-impact-analytics-page',
  standalone: true,
  imports: [FormsModule, DisciplineNavComponent, ContributionHeatmapComponent],
  templateUrl: './impact-analytics.page.html',
  styleUrl: './impact-analytics.page.scss',
})
export class ImpactAnalyticsPage implements OnInit {
  private readonly discipline = inject(DisciplineService);

  readonly loading = signal(true);
  readonly error = signal<string | null>(null);
  readonly analytics = signal<ImpactAnalyticsDto | null>(null);

  period = 'weekly';

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.discipline.getImpactAnalytics(this.period).subscribe({
      next: (res) => {
        this.analytics.set(res);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Could not load impact analytics.');
        this.loading.set(false);
      },
    });
  }
}
