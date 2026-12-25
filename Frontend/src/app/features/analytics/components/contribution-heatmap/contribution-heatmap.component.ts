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
  template: `
    <section class="rounded-xl border border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900 p-5 space-y-4">
      <div class="flex flex-wrap items-center justify-between gap-3">
        <div>
          <h2 class="text-lg font-semibold">Contribution Activity</h2>
          @if (graph(); as g) {
            <p class="text-xs text-slate-500">
              {{ g.totals }} {{ g.unit }} · {{ g.activeDays }} active days · Current streak {{ g.currentStreak }}d · Longest {{ g.longestStreak }}d
            </p>
          }
        </div>

        <div class="flex items-center gap-2 text-xs">
          <select
            [(ngModel)]="dimensionType"
            (ngModelChange)="load()"
            class="rounded border border-slate-300 dark:border-slate-700 bg-transparent px-2 py-1"
            aria-label="Dimension filter"
          >
            <option value="overall">Overall</option>
            <option value="module">Module: Tasks</option>
          </select>

          <select
            [(ngModel)]="metric"
            (ngModelChange)="load()"
            class="rounded border border-slate-300 dark:border-slate-700 bg-transparent px-2 py-1"
            aria-label="Metric selector"
          >
            <option value="count">Contributions</option>
            <option value="duration">Duration (min)</option>
          </select>
        </div>
      </div>

      @if (loading()) {
        <p class="text-sm text-slate-500">Loading contribution graph...</p>
      } @else if (error()) {
        <p class="text-sm text-rose-600" role="alert">{{ error() }}</p>
      } @else if (graph(); as g) {
        <div class="overflow-x-auto pb-2">
          <div class="inline-grid grid-flow-col grid-rows-7 gap-1" role="grid" aria-label="Contribution calendar">
            @for (day of g.days; track day.date) {
              <button
                type="button"
                (click)="selectDay(day)"
                [attr.aria-label]="day.date + ': ' + day.count + ' ' + g.unit"
                [title]="day.date + ': ' + day.value + ' ' + g.unit"
                [class]="cellClass(day)"
                class="w-3 h-3 rounded-xs focus:outline-none focus:ring-2 focus:ring-emerald-500"
              ></button>
            }
          </div>
        </div>

        <div class="flex items-center justify-end gap-1.5 text-xs text-slate-500">
          <span>Less</span>
          <span class="w-3 h-3 rounded-xs bg-slate-100 dark:bg-slate-800"></span>
          <span class="w-3 h-3 rounded-xs bg-emerald-200 dark:bg-emerald-900"></span>
          <span class="w-3 h-3 rounded-xs bg-emerald-400 dark:bg-emerald-700"></span>
          <span class="w-3 h-3 rounded-xs bg-emerald-600 dark:bg-emerald-500"></span>
          <span class="w-3 h-3 rounded-xs bg-emerald-800 dark:bg-emerald-300"></span>
          <span>More</span>
        </div>
      }

      @if (selectedDate(); as d) {
        <div class="border-t border-slate-200 dark:border-slate-800 pt-4 space-y-2">
          <div class="flex items-center justify-between">
            <h3 class="text-sm font-semibold">Activities on {{ d }}</h3>
            <button type="button" (click)="selectedDate.set(null)" class="text-xs text-slate-500 hover:underline">
              Close
            </button>
          </div>
          @if (dayActivities().length === 0) {
            <p class="text-xs text-slate-500">No recorded activities on this date.</p>
          } @else {
            <ul class="space-y-1.5 text-sm">
              @for (act of dayActivities(); track act.id) {
                <li class="flex items-center justify-between rounded bg-slate-50 dark:bg-slate-800/60 px-3 py-1.5">
                  <span>
                    <span class="font-medium">{{ act.title }}</span>
                    <span class="ml-2 text-xs text-slate-500">{{ act.sourceModule }} · {{ act.lifeArea }}</span>
                  </span>
                  @if (act.durationSeconds) {
                    <span class="text-xs text-slate-500">{{ Math.round(act.durationSeconds / 60) }}m</span>
                  }
                </li>
              }
            </ul>
          }
        </div>
      }
    </section>
  `,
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
