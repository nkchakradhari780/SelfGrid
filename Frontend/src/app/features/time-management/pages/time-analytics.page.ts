import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { TmNavComponent } from '../components/tm-nav/tm-nav.component';
import {
  TimeAnalyticsResponseDto,
  TimeCategoryDto,
  TimeManagementService,
} from '../data-access/time-management.service';

@Component({
  selector: 'app-time-analytics-page',
  standalone: true,
  imports: [FormsModule, TmNavComponent],
  templateUrl: './time-analytics.page.html',
  styleUrl: './time-analytics.page.scss',
})
export class TimeAnalyticsPage implements OnInit {
  readonly tm = inject(TimeManagementService);

  readonly analytics = signal<TimeAnalyticsResponseDto | null>(null);
  readonly categories = signal<TimeCategoryDto[]>([]);
  readonly loading = signal(true);
  readonly error = signal('');

  period: 'daily' | 'weekly' | 'monthly' | 'quarterly' | 'yearly' | 'custom' = 'weekly';
  from = '';
  to = '';
  categoryId = '';

  readonly maxDailyMinutes = computed(() => {
    const a = this.analytics();
    if (!a || a.dailySeries.length === 0) return 60;
    const maxVal = Math.max(
      ...a.dailySeries.map((d) => Math.max(d.accountedMinutes, d.plannedMinutes, d.focusMinutes))
    );
    return Math.max(60, maxVal);
  });

  ngOnInit(): void {
    this.tm.listCategories(true).subscribe((cats) => this.categories.set(cats));
    this.load();
  }

  setPeriod(p: 'daily' | 'weekly' | 'monthly' | 'quarterly' | 'yearly' | 'custom'): void {
    this.period = p;
    if (p !== 'custom') {
      this.from = '';
      this.to = '';
      this.load();
    }
  }

  load(): void {
    this.loading.set(true);
    this.error.set('');
    this.tm
      .getAnalytics(
        this.period,
        this.from || undefined,
        this.to || undefined,
        this.categoryId || undefined
      )
      .subscribe({
        next: (res) => {
          this.analytics.set(res);
          this.loading.set(false);
        },
        error: () => {
          this.error.set('Could not load time analytics.');
          this.loading.set(false);
        },
      });
  }
}
