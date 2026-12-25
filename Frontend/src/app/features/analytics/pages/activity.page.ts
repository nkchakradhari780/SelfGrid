import { HttpClient, HttpParams } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { API_BASE_URL } from '../../../core/config/api.config';
import { ActivityDto } from '../data-access/analytics.service';

@Component({
  selector: 'app-activity-page',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './activity.page.html',
  styleUrl: './activity.page.scss',
})
export class ActivityPage implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly route = inject(ActivatedRoute);

  readonly activities = signal<ActivityDto[]>([]);
  readonly loading = signal(true);
  readonly loadingMore = signal(false);
  readonly hasMore = signal(false);
  readonly error = signal<string | null>(null);

  from = '';
  to = '';
  source = '';
  area = '';
  status = '';
  searchQuery = '';

  private readonly pageSize = 50;
  private offset = 0;

  ngOnInit(): void {
    this.route.queryParamMap.subscribe((params) => {
      this.searchQuery = params.get('q') ?? '';
      this.load(false);
    });
  }

  load(append = false): void {
    if (append) {
      this.loadingMore.set(true);
      this.offset += this.pageSize;
    } else {
      this.loading.set(true);
      this.offset = 0;
    }
    this.error.set(null);

    let params = new HttpParams()
      .set('limit', String(this.pageSize))
      .set('offset', String(this.offset));
    if (this.from) params = params.set('from', this.from);
    if (this.to) params = params.set('to', this.to);
    if (this.source) params = params.set('source', this.source);
    if (this.area) params = params.set('area', this.area);
    if (this.status) params = params.set('status', this.status);

    this.http.get<ActivityDto[]>(`${API_BASE_URL}/activities`, { params }).subscribe({
      next: (items) => {
        this.hasMore.set(items.length === this.pageSize);
        const q = this.searchQuery.trim().toLowerCase();
        const filtered = q
          ? items.filter((i) => i.title.toLowerCase().includes(q) || i.sourceModule.toLowerCase().includes(q))
          : items;
        this.activities.set(append ? [...this.activities(), ...filtered] : filtered);
        this.loading.set(false);
        this.loadingMore.set(false);
      },
      error: () => {
        this.error.set('Could not load activity timeline.');
        this.loading.set(false);
        this.loadingMore.set(false);
      },
    });
  }

  sourceRoute(act: ActivityDto): string {
    switch (act.sourceModule) {
      case 'goals':
        return act.sourceType === 'goal' ? `/goals/${act.sourceId}` : '/goals';
      case 'projects':
        return act.sourceType === 'project' ? `/projects/${act.sourceId}` : '/projects';
      case 'tasks':
        return '/tasks';
      case 'habits':
        return '/habits';
      case 'learning':
        return '/learning';
      case 'focus':
        return '/focus';
      case 'finance':
        return '/finance';
      case 'health':
        return '/health';
      case 'knowledge':
        return '/knowledge';
      case 'pro_dev':
      case 'professional_development':
        return '/pro-dev';
      case 'journal':
        return '/journal';
      default:
        return '/dashboard';
    }
  }

  exportJson(): void {
    const blob = new Blob([JSON.stringify(this.activities(), null, 2)], { type: 'application/json' });
    this.downloadBlob(blob, `selfgrid-activities-${new Date().toISOString().slice(0, 10)}.json`);
  }

  exportCsv(): void {
    const rows = [
      ['Date', 'Module', 'LifeArea', 'Kind', 'Title', 'Status', 'DurationMinutes'].join(','),
      ...this.activities().map((a) =>
        [
          a.localDate,
          a.sourceModule,
          a.lifeArea,
          a.activityKind,
          `"${(a.title ?? '').replace(/"/g, '""')}"`,
          a.status,
          a.durationSeconds ? Math.round(a.durationSeconds / 60) : 0,
        ].join(',')
      ),
    ].join('\n');
    const blob = new Blob([rows], { type: 'text/csv;charset=utf-8' });
    this.downloadBlob(blob, `selfgrid-activities-${new Date().toISOString().slice(0, 10)}.csv`);
  }

  private downloadBlob(blob: Blob, filename: string): void {
    const url = URL.createObjectURL(blob);
    const link = document.createElement('a');
    link.href = url;
    link.download = filename;
    link.click();
    URL.revokeObjectURL(url);
  }
}
