import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { API_BASE_URL } from '../../../../core/config/api.config';
import { ContributionHeatmapComponent } from './contribution-heatmap.component';

describe('ContributionHeatmapComponent', () => {
  it('aligns top month labels and left year buttons from account creation year', async () => {
    await TestBed.configureTestingModule({
      imports: [ContributionHeatmapComponent],
      providers: [provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();

    const httpMock = TestBed.inject(HttpTestingController);
    const fixture = TestBed.createComponent(ContributionHeatmapComponent);
    const cmp = fixture.componentInstance;
    fixture.detectChanges();

    const days = [];
    for (let d = 1; d <= 31; d++) {
      days.push({
        date: `2026-01-${String(d).padStart(2, '0')}`,
        value: d === 1 ? 2 : 0,
        count: d === 1 ? 2 : 0,
        level: d === 1 ? 1 : 0,
        state: 'observed',
        durationMinutes: d === 1 ? 45 : 0,
        summary: d === 1 ? 'tasks: 2' : null,
      });
    }
    for (let d = 1; d <= 14; d++) {
      days.push({
        date: `2026-02-${String(d).padStart(2, '0')}`,
        value: d === 1 ? 1 : 0,
        count: d === 1 ? 1 : 0,
        level: d === 1 ? 1 : 0,
        state: 'observed',
        durationMinutes: d === 1 ? 20 : 0,
        summary: d === 1 ? 'learning: 1' : null,
      });
    }

    const req = httpMock.expectOne(`${API_BASE_URL}/analytics/contributions?dimensionType=overall&metric=count`);
    req.flush({
      timezone: 'Asia/Kolkata',
      metric: 'count',
      unit: 'contributions',
      ruleVersion: 'v1',
      generatedAt: '2026-12-25T15:00:00Z',
      selectedYear: 2026,
      accountCreatedYear: 2025,
      availableYears: [2025, 2026],
      totals: 3,
      activeDays: 2,
      currentStreak: 1,
      longestStreak: 1,
      days,
    });

    const grid = cmp.calendarGrid();
    expect(cmp.graph()?.availableYears).toEqual([2025, 2026]);
    expect(grid.monthLabels.some((m) => m === 'Jan')).toBe(true);
    expect(grid.monthLabels.some((m) => m === 'Feb')).toBe(true);
    expect(cmp.formatDate('2026-12-25')).toContain('2026');
  });
});
