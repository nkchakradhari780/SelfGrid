import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { ContributionHeatmapComponent } from '../../analytics/components/contribution-heatmap/contribution-heatmap.component';
import { TmNavComponent } from '../components/tm-nav/tm-nav.component';
import {
  TimeCategoryDto,
  TimeManagementService,
  TimeOverviewResponseDto,
} from '../data-access/time-management.service';

@Component({
  selector: 'app-time-overview-page',
  standalone: true,
  imports: [FormsModule, RouterLink, TmNavComponent, ContributionHeatmapComponent],
  templateUrl: './time-overview.page.html',
  styleUrl: './time-overview.page.scss',
})
export class TimeOverviewPage implements OnInit {
  readonly tm = inject(TimeManagementService);

  readonly overview = signal<TimeOverviewResponseDto | null>(null);
  readonly categories = signal<TimeCategoryDto[]>([]);
  readonly loading = signal(true);
  readonly showQuickLog = signal(false);
  readonly statusMsg = signal('');
  readonly error = signal('');

  selectedDate = new Date().toISOString().slice(0, 10);

  logTitle = '';
  logMode: 'Interval' | 'DurationOnly' = 'Interval';
  logStartTime = '09:00';
  logEndTime = '10:00';
  logDurationMinutes = 30;
  logCategoryId = '';
  logNotes = '';

  readonly segmentsPercent = computed(() => {
    const o = this.overview();
    if (!o || o.dayLengthMinutes <= 0) {
      return { accounted: 0, unknown: 0, future: 100 };
    }
    const accounted = Math.round((o.accountedElapsedMinutes / o.dayLengthMinutes) * 100);
    const unknown = Math.round((o.unknownElapsedMinutes / o.dayLengthMinutes) * 100);
    const future = Math.max(0, 100 - accounted - unknown);
    return { accounted, unknown, future };
  });

  ngOnInit(): void {
    this.tm.listCategories().subscribe((cats) => {
      this.categories.set(cats);
      if (cats.length > 0 && !this.logCategoryId) {
        this.logCategoryId = cats.find((c) => c.slug === 'technical_learning')?.id ?? cats[0].id;
      }
    });
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.error.set('');
    this.tm.getOverview(this.selectedDate).subscribe({
      next: (res) => {
        this.overview.set(res);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Could not load Time Management overview.');
        this.loading.set(false);
      },
    });
  }

  submitQuickLog(): void {
    if (!this.logTitle.trim()) return;
    this.error.set('');
    this.statusMsg.set('');

    if (this.logMode === 'Interval') {
      const start = new Date(`${this.selectedDate}T${this.logStartTime}:00`);
      const end = new Date(`${this.selectedDate}T${this.logEndTime}:00`);
      if (isNaN(start.getTime()) || isNaN(end.getTime()) || end <= start) {
        this.error.set('End time must be after start time.');
        return;
      }
      this.tm
        .createLog({
          title: this.logTitle.trim(),
          precisionMode: 'Interval',
          startUtc: start.toISOString(),
          endUtc: end.toISOString(),
          primaryCategoryId: this.logCategoryId || null,
          notes: this.logNotes.trim() || null,
          clientId: crypto.randomUUID(),
        })
        .subscribe({
          next: (res) => {
            this.logTitle = '';
            this.logNotes = '';
            this.showQuickLog.set(false);
            this.statusMsg.set(
              res.overlapDetected
                ? 'Interval logged (overlap detected — review in Day Audit).'
                : 'Time interval logged.'
            );
            this.load();
          },
          error: (err) => this.error.set(err?.error?.detail ?? 'Failed to save time log.'),
        });
    } else {
      this.tm
        .createLog({
          title: this.logTitle.trim(),
          precisionMode: 'DurationOnly',
          localDate: this.selectedDate,
          durationMinutes: this.logDurationMinutes,
          primaryCategoryId: this.logCategoryId || null,
          notes: this.logNotes.trim() || null,
          clientId: crypto.randomUUID(),
        })
        .subscribe({
          next: () => {
            this.logTitle = '';
            this.logNotes = '';
            this.showQuickLog.set(false);
            this.statusMsg.set('Untimed duration log saved.');
            this.load();
          },
          error: (err) => this.error.set(err?.error?.detail ?? 'Failed to save duration log.'),
        });
    }
  }
}
