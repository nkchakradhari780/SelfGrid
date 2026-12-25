import { HttpClient, HttpParams } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { API_BASE_URL } from '../../../core/config/api.config';

interface PeriodReview {
  id: string;
  periodType: string;
  periodStart: string;
  periodEnd: string;
  status: string;
  reviewVersion: number;
  version: number;
  metricsSnapshotJson: string;
  userReflection?: string | null;
}

interface ImprovementActionDto {
  id: string;
  reviewId: string;
  lifeArea: string;
  problemSummary: string;
  baselineMetric?: string | null;
  targetMetric?: string | null;
  dueDate?: string | null;
  status: string;
  outcomeNotes?: string | null;
}

interface ParsedSnapshot {
  totalActivities: number;
  totalMinutes: number;
  byArea: { area: string; count: number }[];
}

@Component({
  selector: 'app-reviews-page',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './reviews.page.html',
  styleUrl: './reviews.page.scss',
})
export class ReviewsPage implements OnInit {
  private readonly http = inject(HttpClient);
  readonly reviews = signal<PeriodReview[]>([]);
  readonly actions = signal<ImprovementActionDto[]>([]);
  readonly statusMsg = signal('');
  readonly error = signal('');

  filterPeriod = '';
  newPeriodType: 'daily' | 'weekly' | 'monthly' = 'weekly';
  newPeriodStart = '';
  newPeriodEnd = '';

  readonly reflectionDrafts: Record<string, string> = {};
  readonly outcomeDrafts: Record<string, string> = {};

  actionReviewId = '';
  actionLifeArea = 'learning';
  actionProblem = '';
  actionBaseline = '';
  actionTarget = '';
  actionDueDate = '';
  actionStatusFilter = '';

  ngOnInit(): void {
    this.setPeriodRange('weekly');
    this.load();
  }

  setPeriodRange(period: 'daily' | 'weekly' | 'monthly'): void {
    this.newPeriodType = period;
    const end = new Date();
    const start = new Date(end);
    if (period === 'weekly') {
      start.setDate(end.getDate() - 6);
    } else if (period === 'monthly') {
      start.setDate(1);
    }
    this.newPeriodStart = start.toISOString().slice(0, 10);
    this.newPeriodEnd = end.toISOString().slice(0, 10);
  }

  load(): void {
    let reviewParams = new HttpParams();
    if (this.filterPeriod) reviewParams = reviewParams.set('periodType', this.filterPeriod);

    this.http.get<PeriodReview[]>(`${API_BASE_URL}/reviews`, { params: reviewParams }).subscribe((res) => {
      this.reviews.set(res);
      for (const r of res) {
        this.reflectionDrafts[r.id] = r.userReflection ?? '';
      }
      if (res.length > 0 && !this.actionReviewId) {
        this.actionReviewId = res[0].id;
      }
    });

    let actionParams = new HttpParams();
    if (this.actionStatusFilter) actionParams = actionParams.set('status', this.actionStatusFilter);
    this.http
      .get<ImprovementActionDto[]>(`${API_BASE_URL}/improvement-actions`, { params: actionParams })
      .subscribe((res) => {
        this.actions.set(res);
        for (const a of res) {
          this.outcomeDrafts[a.id] = a.outcomeNotes ?? '';
        }
      });
  }

  parseMetrics(json: string): ParsedSnapshot {
    try {
      const parsed = JSON.parse(json) as {
        totalActivities?: number;
        totalMinutes?: number;
        byArea?: Record<string, number>;
      };
      const byArea = Object.entries(parsed.byArea ?? {}).map(([area, count]) => ({ area, count }));
      return {
        totalActivities: parsed.totalActivities ?? 0,
        totalMinutes: parsed.totalMinutes ?? 0,
        byArea,
      };
    } catch {
      return { totalActivities: 0, totalMinutes: 0, byArea: [] };
    }
  }

  createDraft(): void {
    this.error.set('');
    this.statusMsg.set('');
    this.http
      .post(`${API_BASE_URL}/reviews`, {
        periodType: this.newPeriodType,
        periodStart: this.newPeriodStart,
        periodEnd: this.newPeriodEnd,
      })
      .subscribe({
        next: () => {
          this.statusMsg.set(`Created ${this.newPeriodType} review draft.`);
          this.load();
        },
        error: (err) => this.error.set(err?.error?.detail ?? 'Failed to create review draft.'),
      });
  }

  saveReflection(review: PeriodReview): void {
    this.error.set('');
    this.statusMsg.set('');
    this.http
      .patch(`${API_BASE_URL}/reviews/${review.id}`, {
        userReflection: this.reflectionDrafts[review.id] ?? '',
        expectedVersion: review.version,
      })
      .subscribe({
        next: () => {
          this.statusMsg.set('Reflection saved.');
          this.load();
        },
        error: (err) => this.error.set(err?.error?.detail ?? 'Failed to save reflection.'),
      });
  }

  finalize(id: string): void {
    this.error.set('');
    this.http.post(`${API_BASE_URL}/reviews/${id}/finalize`, {}).subscribe({
      next: () => {
        this.statusMsg.set('Snapshot finalized.');
        this.load();
      },
      error: (err) => this.error.set(err?.error?.detail ?? 'Failed to finalize review.'),
    });
  }

  revise(id: string): void {
    this.error.set('');
    this.http.post(`${API_BASE_URL}/reviews/${id}/revise`, {}).subscribe({
      next: () => {
        this.statusMsg.set('Revised snapshot created.');
        this.load();
      },
      error: (err) => this.error.set(err?.error?.detail ?? 'Failed to create revision.'),
    });
  }

  createAction(): void {
    if (!this.actionReviewId || !this.actionProblem.trim()) return;
    this.error.set('');
    this.http
      .post(`${API_BASE_URL}/improvement-actions`, {
        reviewId: this.actionReviewId,
        lifeArea: this.actionLifeArea,
        problemSummary: this.actionProblem.trim(),
        baselineMetric: this.actionBaseline.trim() || null,
        targetMetric: this.actionTarget.trim() || null,
        dueDate: this.actionDueDate || null,
      })
      .subscribe({
        next: () => {
          this.actionProblem = '';
          this.actionBaseline = '';
          this.actionTarget = '';
          this.actionDueDate = '';
          this.statusMsg.set('Improvement action added.');
          this.load();
        },
        error: (err) => this.error.set(err?.error?.detail ?? 'Failed to create improvement action.'),
      });
  }

  updateActionStatus(action: ImprovementActionDto, status: string): void {
    this.error.set('');
    this.http
      .patch(`${API_BASE_URL}/improvement-actions/${action.id}`, {
        status,
        outcomeNotes: this.outcomeDrafts[action.id]?.trim() || null,
      })
      .subscribe({
        next: () => {
          this.statusMsg.set(`Action marked ${status}.`);
          this.load();
        },
        error: (err) => this.error.set(err?.error?.detail ?? 'Failed to update action.'),
      });
  }
}
