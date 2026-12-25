import { HttpClient, HttpParams } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { API_BASE_URL } from '../../../core/config/api.config';
import { ActivityDto } from '../data-access/analytics.service';

@Component({
  selector: 'app-activity-page',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './activity.page.html',
  styleUrl: './activity.page.scss',
})
export class ActivityPage implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly route = inject(ActivatedRoute);

  readonly activities = signal<ActivityDto[]>([]);
  readonly loading = signal(true);
  readonly error = signal<string | null>(null);

  from = '';
  to = '';
  source = '';
  area = '';
  searchQuery = '';

  ngOnInit(): void {
    this.route.queryParamMap.subscribe((params) => {
      this.searchQuery = params.get('q') ?? '';
      this.load();
    });
  }

  load(): void {
    this.loading.set(true);
    this.error.set(null);
    let params = new HttpParams().set('limit', '100');
    if (this.from) params = params.set('from', this.from);
    if (this.to) params = params.set('to', this.to);
    if (this.source) params = params.set('source', this.source);
    if (this.area) params = params.set('area', this.area);

    this.http.get<ActivityDto[]>(`${API_BASE_URL}/activities`, { params }).subscribe({
      next: (items) => {
        const q = this.searchQuery.trim().toLowerCase();
        this.activities.set(
          q ? items.filter((i) => i.title.toLowerCase().includes(q) || i.sourceModule.toLowerCase().includes(q)) : items
        );
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Could not load activity timeline.');
        this.loading.set(false);
      },
    });
  }
}
