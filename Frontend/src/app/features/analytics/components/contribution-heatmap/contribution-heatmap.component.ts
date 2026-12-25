import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import {
  ActivityDto,
  AnalyticsService,
  ContributionDayDto,
  ContributionGraphResponse,
} from '../../data-access/analytics.service';

@Component({
  selector: 'app-contribution-heatmap',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './contribution-heatmap.component.html',
  styleUrl: './contribution-heatmap.component.scss',
})
export class ContributionHeatmapComponent implements OnInit {
  private readonly analytics = inject(AnalyticsService);
  protected readonly Math = Math;

  dimensionType = 'overall';
  metric = 'count';

  readonly loading = signal(true);
  readonly error = signal<string | null>(null);
  readonly graph = signal<ContributionGraphResponse | null>(null);
  readonly selectedDate = signal<string | null>(null);
  readonly dayActivities = signal<ActivityDto[]>([]);

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.error.set(null);
    const dimId = this.dimensionType === 'module' ? 'tasks' : undefined;
    this.analytics.getContributions(this.dimensionType, dimId, this.metric).subscribe({
      next: (res) => {
        this.graph.set(res);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Could not load contribution graph.');
        this.loading.set(false);
      },
    });
  }

  selectDay(day: ContributionDayDto): void {
    if (day.state === 'future') return;
    this.selectedDate.set(day.date);
    const dimId = this.dimensionType === 'module' ? 'tasks' : undefined;
    this.analytics.getDayActivities(day.date, this.dimensionType, dimId).subscribe({
      next: (items) => this.dayActivities.set(items),
    });
  }

  cellClass(day: ContributionDayDto): string {
    if (day.state === 'future') return 'bg-transparent border border-dashed border-slate-200 dark:border-slate-800';
    return switchLevel(day.level);
  }
}

function switchLevel(level: number): string {
  switch (level) {
    case 1:
      return 'bg-emerald-200 dark:bg-emerald-900';
    case 2:
      return 'bg-emerald-400 dark:bg-emerald-700';
    case 3:
      return 'bg-emerald-600 dark:bg-emerald-500';
    case 4:
      return 'bg-emerald-800 dark:bg-emerald-300';
    default:
      return 'bg-slate-100 dark:bg-slate-800';
  }
}
