import { HttpClient } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { API_BASE_URL } from '../../../core/config/api.config';

interface PeriodReview {
  id: string;
  periodType: string;
  periodStart: string;
  periodEnd: string;
  status: string;
  reviewVersion: number;
  metricsSnapshotJson: string;
}

@Component({
  selector: 'app-reviews-page',
  standalone: true,
  template: `
    <div class="max-w-4xl space-y-6">
      <div class="flex items-center justify-between">
        <h1 class="text-2xl font-bold">Period Reviews</h1>
        <button (click)="createWeeklyDraft()" class="rounded-lg bg-slate-900 dark:bg-slate-100 dark:text-slate-900 text-white px-4 py-2 text-sm">
          New Weekly Draft
        </button>
      </div>
      <ul class="space-y-3">
        @for (r of reviews(); track r.id) {
          <li class="rounded-xl border border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900 p-4 space-y-2 text-sm">
            <div class="flex items-center justify-between">
              <span class="font-semibold">{{ r.periodType }} ({{ r.periodStart }} → {{ r.periodEnd }}) · v{{ r.reviewVersion }}</span>
              <span class="text-xs px-2 py-0.5 rounded bg-slate-100 dark:bg-slate-800">{{ r.status }}</span>
            </div>
            <pre class="text-xs bg-slate-50 dark:bg-slate-800/60 p-2 rounded overflow-x-auto">{{ r.metricsSnapshotJson }}</pre>
            @if (r.status === 'draft') {
              <button (click)="finalize(r.id)" class="rounded bg-emerald-600 text-white px-3 py-1 text-xs">Finalize Snapshot</button>
            }
          </li>
        }
      </ul>
    </div>
  `,
})
export class ReviewsPage implements OnInit {
  private readonly http = inject(HttpClient);
  readonly reviews = signal<PeriodReview[]>([]);

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.http.get<PeriodReview[]>(`${API_BASE_URL}/reviews`).subscribe((res) => this.reviews.set(res));
  }

  createWeeklyDraft(): void {
    const end = new Date();
    const start = new Date();
    start.setDate(end.getDate() - 6);
    this.http
      .post(`${API_BASE_URL}/reviews`, {
        periodType: 'weekly',
        periodStart: start.toISOString().slice(0, 10),
        periodEnd: end.toISOString().slice(0, 10),
      })
      .subscribe(() => this.load());
  }

  finalize(id: string): void {
    this.http.post(`${API_BASE_URL}/reviews/${id}/finalize`, {}).subscribe(() => this.load());
  }
}
