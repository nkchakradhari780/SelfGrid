import { HttpClient } from '@angular/common/http';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { API_BASE_URL } from '../../../core/config/api.config';
import { TmNavComponent } from '../components/tm-nav/tm-nav.component';
import {
  DistractionLogDto,
  ScreenTimeLogDto,
  TimeManagementService,
} from '../data-access/time-management.service';

interface ExperimentActionDto {
  id: string;
  lifeArea: string;
  problemSummary: string;
  baselineMetric?: string | null;
  targetMetric?: string | null;
  status: string;
  outcomeNotes?: string | null;
}

@Component({
  selector: 'app-time-distractions-page',
  standalone: true,
  imports: [FormsModule, TmNavComponent],
  templateUrl: './time-distractions.page.html',
  styleUrl: './time-distractions.page.scss',
})
export class TimeDistractionsPage implements OnInit {
  private readonly http = inject(HttpClient);
  readonly tm = inject(TimeManagementService);

  readonly distractions = signal<DistractionLogDto[]>([]);
  readonly screenLogs = signal<ScreenTimeLogDto[]>([]);
  readonly experiments = signal<ExperimentActionDto[]>([]);
  readonly reviewId = signal<string | null>(null);
  readonly statusMsg = signal('');
  readonly error = signal('');

  screenApp = '';
  screenMinutes = 25;
  screenDate = new Date().toISOString().slice(0, 10);
  screenIntentional = false;
  screenNotes = '';

  trigger = '';
  distractionCategory = 'interruption';
  distractionMinutes: number | null = 10;
  distractionNotes = '';

  expProblem = '';
  expBaselineMins: number | null = 60;
  expTargetMins: number | null = 30;
  readonly outcomeDrafts: Record<string, string> = {};

  readonly totalScreenMinutes = computed(() =>
    this.screenLogs().reduce((acc, item) => acc + item.minutes, 0)
  );
  readonly unwantedScreenMinutes = computed(() =>
    this.screenLogs()
      .filter((s) => !s.isIntentional)
      .reduce((acc, item) => acc + item.minutes, 0)
  );

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.tm.listScreenTime().subscribe((res) => this.screenLogs.set(res));
    this.tm.listDistractions().subscribe((res) => this.distractions.set(res));
    this.http
      .get<ExperimentActionDto[]>(`${API_BASE_URL}/improvement-actions?lifeArea=digital`)
      .subscribe((res) => {
        const filtered = res.filter((a) => a.lifeArea === 'digital' || a.lifeArea === 'focus');
        this.experiments.set(filtered);
        for (const e of filtered) {
          this.outcomeDrafts[e.id] = e.outcomeNotes ?? '';
        }
      });
    this.http.get<{ id: string }[]>(`${API_BASE_URL}/reviews`).subscribe((revs) => {
      if (revs.length > 0) this.reviewId.set(revs[0].id);
    });
  }

  addScreenTime(): void {
    if (!this.screenApp.trim() || this.screenMinutes < 1) return;
    this.error.set('');
    this.tm
      .logScreenTime({
        appOrCategory: this.screenApp.trim(),
        minutes: this.screenMinutes,
        localDate: this.screenDate,
        isIntentional: this.screenIntentional,
        notes: this.screenNotes.trim() || null,
      })
      .subscribe({
        next: () => {
          this.screenApp = '';
          this.screenNotes = '';
          this.statusMsg.set('Manual screen-time observation saved.');
          this.load();
        },
        error: (err) => this.error.set(err?.error?.detail ?? 'Failed to save screen-time entry.'),
      });
  }

  addDistraction(): void {
    if (!this.trigger.trim()) return;
    this.error.set('');
    this.tm
      .logDistraction({
        trigger: this.trigger.trim(),
        category: this.distractionCategory,
        durationMinutes: this.distractionMinutes,
        localDate: this.screenDate,
        notes: this.distractionNotes.trim() || null,
      })
      .subscribe({
        next: () => {
          this.trigger = '';
          this.distractionNotes = '';
          this.statusMsg.set('Interruption logged.');
          this.load();
        },
        error: (err) => this.error.set(err?.error?.detail ?? 'Failed to log distraction.'),
      });
  }

  createExperiment(): void {
    if (!this.expProblem.trim()) return;
    const ensureReview$ = this.reviewId()
      ? null
      : this.http.post<{ id: string }>(`${API_BASE_URL}/reviews`, {
          periodType: 'weekly',
          periodStart: new Date(Date.now() - 6 * 86400000).toISOString().slice(0, 10),
          periodEnd: new Date().toISOString().slice(0, 10),
        });

    const createForReview = (revId: string) => {
      this.http
        .post(`${API_BASE_URL}/improvement-actions`, {
          reviewId: revId,
          lifeArea: 'digital',
          problemSummary: this.expProblem.trim(),
          baselineMetric: this.expBaselineMins ? `${this.expBaselineMins}m/day` : null,
          targetMetric: this.expTargetMins ? `${this.expTargetMins}m/day` : null,
        })
        .subscribe({
          next: () => {
            this.expProblem = '';
            this.statusMsg.set('Time-saving experiment created.');
            this.load();
          },
          error: (err) => this.error.set(err?.error?.detail ?? 'Failed to create experiment.'),
        });
    };

    if (ensureReview$) {
      ensureReview$.subscribe((rev) => {
        this.reviewId.set(rev.id);
        createForReview(rev.id);
      });
    } else if (this.reviewId()) {
      createForReview(this.reviewId()!);
    }
  }

  updateExperimentStatus(exp: ExperimentActionDto, status: string): void {
    this.http
      .patch(`${API_BASE_URL}/improvement-actions/${exp.id}`, {
        status,
        outcomeNotes: this.outcomeDrafts[exp.id] || null,
      })
      .subscribe(() => {
        this.statusMsg.set(`Experiment marked ${status}.`);
        this.load();
      });
  }
}
