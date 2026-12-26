import { HttpClient } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { API_BASE_URL } from '../../../core/config/api.config';
import { TmNavComponent } from '../components/tm-nav/tm-nav.component';
import {
  DayActualIntervalDto,
  DayAuditResponseDto,
  TimeCategoryDto,
  TimeManagementService,
  UnknownGapDto,
} from '../data-access/time-management.service';

@Component({
  selector: 'app-time-day-audit-page',
  standalone: true,
  imports: [FormsModule, TmNavComponent],
  templateUrl: './time-day-audit.page.html',
  styleUrl: './time-day-audit.page.scss',
})
export class TimeDayAuditPage implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly route = inject(ActivatedRoute);
  readonly tm = inject(TimeManagementService);

  readonly audit = signal<DayAuditResponseDto | null>(null);
  readonly categories = signal<TimeCategoryDto[]>([]);
  readonly loading = signal(true);
  readonly statusMsg = signal('');
  readonly error = signal('');

  selectedDate = new Date().toISOString().slice(0, 10);

  // Gap-fill / manual interval editor
  gapTitle = '';
  gapStartTime = '';
  gapEndTime = '';
  gapCategoryId = '';
  gapNotes = '';
  readonly showGapForm = signal(false);

  // Inline interval edit
  readonly editingId = signal<string | null>(null);
  editTitle = '';
  editStartTime = '';
  editEndTime = '';
  editCategoryId = '';
  editVersion = 1;

  ngOnInit(): void {
    this.tm.listCategories().subscribe((cats) => {
      this.categories.set(cats);
      if (cats.length > 0 && !this.gapCategoryId) {
        this.gapCategoryId = cats.find((c) => c.slug === 'other')?.id ?? cats[0].id;
      }
    });

    this.route.paramMap.subscribe((params) => {
      const dateParam = params.get('date');
      if (dateParam) this.selectedDate = dateParam;
      this.load();
    });
  }

  shiftDay(delta: number): void {
    const d = new Date(`${this.selectedDate}T12:00:00`);
    d.setDate(d.getDate() + delta);
    this.selectedDate = d.toISOString().slice(0, 10);
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.error.set('');
    this.tm.getDayAudit(this.selectedDate).subscribe({
      next: (res) => {
        this.audit.set(res);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Failed to load Day Audit.');
        this.loading.set(false);
      },
    });
  }

  openFillGap(gap: UnknownGapDto): void {
    this.gapStartTime = gap.localStartTime.slice(0, 5);
    this.gapEndTime = gap.localEndTime.slice(0, 5);
    this.gapTitle = '';
    this.gapNotes = '';
    this.showGapForm.set(true);
  }

  saveGapLog(): void {
    if (!this.gapTitle.trim() || !this.gapStartTime || !this.gapEndTime) return;
    const start = new Date(`${this.selectedDate}T${this.gapStartTime}:00`);
    const end = new Date(`${this.selectedDate}T${this.gapEndTime}:00`);
    if (isNaN(start.getTime()) || isNaN(end.getTime()) || end <= start) {
      this.error.set('End time must be after start time.');
      return;
    }

    this.error.set('');
    this.tm
      .createLog({
        title: this.gapTitle.trim(),
        precisionMode: 'Interval',
        startUtc: start.toISOString(),
        endUtc: end.toISOString(),
        primaryCategoryId: this.gapCategoryId || null,
        source: 'audit_gap',
        notes: this.gapNotes.trim() || null,
        clientId: crypto.randomUUID(),
      })
      .subscribe({
        next: (res) => {
          this.showGapForm.set(false);
          this.statusMsg.set(res.overlapDetected ? 'Saved with overlap warning.' : 'Gap filled.');
          this.load();
        },
        error: (err) => this.error.set(err?.error?.detail ?? 'Failed to fill gap.'),
      });
  }

  startEdit(item: DayActualIntervalDto): void {
    if (item.sourceType !== 'time_log') return;
    this.editingId.set(item.sourceId);
    this.editTitle = item.title;
    this.editStartTime = item.localStartTime.slice(0, 5);
    this.editEndTime = item.localEndTime.slice(0, 5);
    this.editCategoryId = item.categoryId ?? '';
    this.editVersion = item.version;
  }

  saveEdit(item: DayActualIntervalDto): void {
    const start = new Date(`${this.selectedDate}T${this.editStartTime}:00`);
    const end = new Date(`${this.selectedDate}T${this.editEndTime}:00`);
    if (isNaN(start.getTime()) || isNaN(end.getTime()) || end <= start) {
      this.error.set('End time must be after start time.');
      return;
    }
    this.tm
      .updateLog(item.sourceId, {
        title: this.editTitle.trim(),
        startUtc: start.toISOString(),
        endUtc: end.toISOString(),
        primaryCategoryId: this.editCategoryId || null,
        expectedVersion: this.editVersion,
      })
      .subscribe({
        next: () => {
          this.editingId.set(null);
          this.statusMsg.set('Time interval updated.');
          this.load();
        },
        error: (err) => this.error.set(err?.error?.detail ?? 'Failed to update interval.'),
      });
  }

  deleteLog(item: DayActualIntervalDto): void {
    if (item.sourceType !== 'time_log') return;
    this.tm.deleteLog(item.sourceId, item.version).subscribe({
      next: () => {
        this.statusMsg.set('Time log removed.');
        this.load();
      },
      error: (err) => this.error.set(err?.error?.detail ?? 'Failed to delete interval.'),
    });
  }

  finalizeDailyAudit(): void {
    const a = this.audit();
    if (!a) return;
    const cov = a.overview.coverage !== null && a.overview.coverage !== undefined
      ? `${(a.overview.coverage * 100).toFixed(1)}%`
      : 'N/A';
    const summaryNote = `Daily Time Audit (${a.overview.date}): Recorded ${this.tm.formatDuration(a.overview.accountedElapsedMinutes)}, Unknown ${this.tm.formatDuration(a.overview.unknownElapsedMinutes)}, Untimed ${this.tm.formatDuration(a.overview.untimedReportedMinutes)}, Coverage ${cov}.`;

    this.http
      .post<{ id: string }>(`${API_BASE_URL}/reviews`, {
        periodType: 'daily',
        periodStart: this.selectedDate,
        periodEnd: this.selectedDate,
        userReflection: summaryNote,
      })
      .subscribe({
        next: (created) => {
          this.http.post(`${API_BASE_URL}/reviews/${created.id}/finalize`, {}).subscribe({
            next: () => this.statusMsg.set('Daily time audit finalized and saved to Reviews!'),
            error: () => this.error.set('Draft created, but finalize failed.'),
          });
        },
        error: (err) => this.error.set(err?.error?.detail ?? 'Failed to create daily audit review.'),
      });
  }
}
