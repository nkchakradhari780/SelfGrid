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
  templateUrl: './reviews.page.html',
  styleUrl: './reviews.page.scss',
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
