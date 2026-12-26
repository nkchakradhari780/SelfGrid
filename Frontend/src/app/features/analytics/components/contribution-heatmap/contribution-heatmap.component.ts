import {
  Component,
  ElementRef,
  OnInit,
  computed,
  inject,
  signal,
  viewChild,
} from '@angular/core';
import { FormsModule } from '@angular/forms';
import {
  ActivityDto,
  AnalyticsService,
  ContributionDayDto,
  ContributionGraphResponse,
} from '../../data-access/analytics.service';

type GridSlot =
  | { kind: 'spacer'; key: string }
  | { kind: 'day'; key: string; day: ContributionDayDto };

const MONTH_NAMES = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'];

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

  readonly graphHost = viewChild<ElementRef<HTMLElement>>('graphHost');

  dimensionFilter = 'overall';
  metric = 'count';

  readonly loading = signal(true);
  readonly error = signal<string | null>(null);
  readonly graph = signal<ContributionGraphResponse | null>(null);
  readonly selectedYear = signal<number | undefined>(undefined);
  readonly selectedDate = signal<string | null>(null);
  readonly dayActivities = signal<ActivityDto[]>([]);
  readonly hovered = signal<{ day: ContributionDayDto; x: number; y: number } | null>(null);

  readonly calendarGrid = computed(() => {
    const g = this.graph();
    if (!g || g.days.length === 0) {
      return { weeks: [] as GridSlot[][], monthLabels: [] as (string | null)[], colCount: 0 };
    }

    const first = this.parseLocalDate(g.days[0].date);
    const leadingSpacers = first.getDay(); // 0 (Sun) .. 6 (Sat)
    const slots: GridSlot[] = [];

    for (let i = 0; i < leadingSpacers; i++) {
      slots.push({ kind: 'spacer', key: `lead-${i}` });
    }
    for (const day of g.days) {
      slots.push({ kind: 'day', key: day.date, day });
    }
    while (slots.length % 7 !== 0) {
      slots.push({ kind: 'spacer', key: `trail-${slots.length}` });
    }

    const weeks: GridSlot[][] = [];
    for (let i = 0; i < slots.length; i += 7) {
      weeks.push(slots.slice(i, i + 7));
    }

    const monthLabels: (string | null)[] = weeks.map((week, colIdx) => {
      const firstOfMonth = week.find(
        (s): s is Extract<GridSlot, { kind: 'day' }> =>
          s.kind === 'day' && s.day.date.endsWith('-01')
      );
      if (firstOfMonth) {
        const mIdx = Number(firstOfMonth.day.date.slice(5, 7)) - 1;
        return MONTH_NAMES[mIdx] ?? null;
      }
      if (colIdx === 0) {
        const firstDay = week.find((s): s is Extract<GridSlot, { kind: 'day' }> => s.kind === 'day');
        if (firstDay) {
          const mIdx = Number(firstDay.day.date.slice(5, 7)) - 1;
          return MONTH_NAMES[mIdx] ?? null;
        }
      }
      return null;
    });

    return { weeks, monthLabels, colCount: weeks.length };
  });

  ngOnInit(): void {
    this.load();
  }

  private parseFilter(): { dimensionType: string; dimensionId?: string } {
    if (this.dimensionFilter.startsWith('module:')) {
      return { dimensionType: 'module', dimensionId: this.dimensionFilter.slice('module:'.length) };
    }
    return { dimensionType: 'overall' };
  }

  load(): void {
    this.loading.set(true);
    this.error.set(null);
    this.hovered.set(null);
    const { dimensionType, dimensionId } = this.parseFilter();
    this.analytics
      .getContributions(dimensionType, dimensionId, this.metric, this.selectedYear())
      .subscribe({
        next: (res) => {
          this.graph.set(res);
          this.selectedYear.set(res.selectedYear);
          this.loading.set(false);
        },
        error: () => {
          this.error.set('Could not load contribution graph.');
          this.loading.set(false);
        },
      });
  }

  selectYear(year: number): void {
    if (this.selectedYear() === year) return;
    this.selectedYear.set(year);
    this.selectedDate.set(null);
    this.dayActivities.set([]);
    this.load();
  }

  selectDay(day: ContributionDayDto): void {
    if (day.state === 'future') return;
    this.selectedDate.set(day.date);
    const { dimensionType, dimensionId } = this.parseFilter();
    this.analytics.getDayActivities(day.date, dimensionType, dimensionId).subscribe({
      next: (items) => this.dayActivities.set(items),
    });
  }

  onHoverDay(day: ContributionDayDto, event: MouseEvent | FocusEvent): void {
    const hostEl = this.graphHost()?.nativeElement;
    const cellEl = event.currentTarget as HTMLElement | null;
    if (!hostEl || !cellEl) return;

    const hostRect = hostEl.getBoundingClientRect();
    const cellRect = cellEl.getBoundingClientRect();
    const rawX = cellRect.left - hostRect.left + cellRect.width / 2;
    const clampedX = Math.max(105, Math.min(Math.max(105, hostRect.width - 105), rawX));
    const y = cellRect.top - hostRect.top;

    this.hovered.set({ day, x: clampedX, y });
  }

  clearHover(): void {
    this.hovered.set(null);
  }

  formatDate(dateStr: string): string {
    const d = this.parseLocalDate(dateStr);
    return new Intl.DateTimeFormat(undefined, {
      weekday: 'short',
      month: 'short',
      day: 'numeric',
      year: 'numeric',
    }).format(d);
  }

  private parseLocalDate(dateStr: string): Date {
    const [y, m, d] = dateStr.split('-').map(Number);
    return new Date(y, (m || 1) - 1, d || 1);
  }

  cellClass(day: ContributionDayDto): string {
    const isSelected = this.selectedDate() === day.date;
    const ring = isSelected ? ' ring-2 ring-slate-900 dark:ring-white' : '';
    if (day.state === 'future') {
      return 'bg-slate-50/70 dark:bg-slate-900/40 border border-dashed border-slate-200/80 dark:border-slate-800/80 cursor-default';
    }
    if (this.metric === 'impact') {
      return switchImpactLevel(day.level) + ring;
    }
    return switchLevel(day.level) + ring;
  }
}

function switchImpactLevel(level: number): string {
  switch (level) {
    case 1:
      return 'bg-amber-200 dark:bg-amber-900/80 border border-amber-300/60 dark:border-amber-800';
    case 2:
      return 'bg-amber-300 dark:bg-amber-700 border border-amber-400/60 dark:border-amber-600';
    case 3:
      return 'bg-amber-500 dark:bg-amber-600 border border-amber-600/50 dark:border-amber-500';
    case 4:
      return 'bg-rose-500 dark:bg-rose-500 border border-rose-600/60 dark:border-rose-400';
    default:
      return 'bg-slate-100 dark:bg-slate-800/90 border border-slate-200/70 dark:border-slate-700/60';
  }
}

function switchLevel(level: number): string {
  switch (level) {
    case 1:
      return 'bg-emerald-200 dark:bg-emerald-900/80 border border-emerald-300/60 dark:border-emerald-800';
    case 2:
      return 'bg-emerald-400 dark:bg-emerald-700 border border-emerald-500/50 dark:border-emerald-600';
    case 3:
      return 'bg-emerald-500 dark:bg-emerald-500 border border-emerald-600/50 dark:border-emerald-400';
    case 4:
      return 'bg-emerald-700 dark:bg-emerald-300 border border-emerald-800/60 dark:border-emerald-200';
    default:
      return 'bg-slate-100 dark:bg-slate-800/90 border border-slate-200/70 dark:border-slate-700/60';
  }
}
