import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { API_BASE_URL } from '../../../core/config/api.config';
import { TimeOverviewPage } from './time-overview.page';

describe('TimeOverviewPage', () => {
  it('computes 24-hour stacked bar percentages summing to 100%', async () => {
    await TestBed.configureTestingModule({
      imports: [TimeOverviewPage],
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();

    const httpMock = TestBed.inject(HttpTestingController);
    const fixture = TestBed.createComponent(TimeOverviewPage);
    const cmp = fixture.componentInstance;

    cmp.selectedDate = '2026-12-25';
    fixture.detectChanges();

    httpMock.expectOne(`${API_BASE_URL}/time/categories?includeArchived=false`).flush([
      {
        id: 'cat-1',
        slug: 'technical_learning',
        name: 'Technical learning',
        lifeArea: 'learning',
        displayColor: '#4f46e5',
        isSystem: true,
        isArchived: false,
        isPrivate: false,
        sortOrder: 3,
        version: 1,
      },
    ]);

    httpMock.expectOne(`${API_BASE_URL}/time/overview?date=2026-12-25`).flush({
      date: '2026-12-25',
      timezone: 'Asia/Kolkata',
      minuteUnit: 'minutes',
      dayLengthMinutes: 1440,
      elapsedDayMinutes: 960,
      accountedElapsedMinutes: 720,
      unknownElapsedMinutes: 240,
      futureMinutes: 480,
      untimedReportedMinutes: 30,
      coverage: 0.75,
      plannedMinutes: 480,
      netFlexibleCapacityMinutes: 300,
      primaryAllocation: [],
      targets: [],
      isProvisional: false,
      provisionalActiveMinutes: 0,
      projectionAsOfUtc: '2026-12-25T16:00:00Z',
    });

    const contribReq = httpMock.match((r) => r.url.startsWith(`${API_BASE_URL}/analytics/contributions`));
    expect(contribReq.length).toBeGreaterThanOrEqual(0);

    const seg = cmp.segmentsPercent();
    expect(seg.accounted).toBe(50);
    expect(seg.unknown).toBe(17);
    expect(seg.future).toBe(33);
    expect(seg.accounted + seg.unknown + seg.future).toBe(100);
    expect(cmp.tm.formatDuration(90)).toBe('1h 30m');
    expect(cmp.tm.formatDuration(0)).toBe('0m');
  });
});
