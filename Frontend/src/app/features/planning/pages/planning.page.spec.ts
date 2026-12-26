import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { PlanningPage } from './planning.page';

describe('PlanningPage', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [PlanningPage],
      providers: [provideHttpClient(), provideHttpClientTesting(), provideRouter([])],
    }).compileComponents();
  });

  it('renders weekly capacity and schedule blocks from /api/v1/schedule/weeks', () => {
    const fixture = TestBed.createComponent(PlanningPage);
    const httpMock = TestBed.inject(HttpTestingController);
    fixture.detectChanges();

    const tplReq = httpMock.expectOne((r) => r.url.includes('/api/v1/schedule/templates'));
    tplReq.flush([]);

    const weekReq = httpMock.expectOne((r) => r.url.includes('/api/v1/schedule/weeks/'));
    weekReq.flush({
      weekStart: '2026-12-21',
      weekEnd: '2026-12-27',
      timezone: 'Asia/Kolkata',
      totalNetFlexibleMinutes: 1200,
      totalPlannedFlexibleMinutes: 180,
      totalMatchedActualMinutes: 60,
      totalUnscheduledDemandMinutes: 45,
      days: [
        {
          date: '2026-12-21',
          dayLabel: 'Mon',
          capacity: {
            date: '2026-12-21',
            grossMinutes: 1440,
            protectedWorkAndCommuteMinutes: 600,
            protectedSleepMinutes: 480,
            netFlexibleMinutes: 360,
            plannedFlexibleMinutes: 60,
            unallocatedFlexibleMinutes: 300,
            isOverbooked: false,
          },
          publishedBlocks: [
            {
              id: 'b1',
              planId: 'p1',
              logicalBlockId: 'b1',
              isDraft: false,
              title: 'Deep Study Block',
              lifeArea: 'learning',
              blockKind: 'Flexible',
              status: 'Scheduled',
              date: '2026-12-21',
              startTime: '19:00:00',
              endTime: '20:00:00',
              plannedDurationMinutes: 60,
              matchedActualMinutes: 0,
              version: 1,
            },
          ],
          draftBlocks: [],
          priorities: [],
        },
      ],
      conflicts: [],
      unscheduledTasks: [],
      activeMissions: [],
    });

    fixture.detectChanges();
    const html = fixture.nativeElement as HTMLElement;
    expect(html.textContent).toContain('Deep Study Block');
    expect(html.textContent).toContain('20.0h');
  });
});
