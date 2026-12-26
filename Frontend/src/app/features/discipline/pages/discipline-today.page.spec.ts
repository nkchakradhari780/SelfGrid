import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { DisciplineTodayPage } from './discipline-today.page';

describe('DisciplineTodayPage', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DisciplineTodayPage],
      providers: [provideHttpClient(), provideHttpClientTesting(), provideRouter([])],
    }).compileComponents();
  });

  it('displays Gross/Applied/Net XP and TO DO / TO AVOID dual checklist columns', () => {
    const fixture = TestBed.createComponent(DisciplineTodayPage);
    const httpMock = TestBed.inject(HttpTestingController);
    fixture.detectChanges();

    const req = httpMock.expectOne((r) => r.url.includes('/api/v1/discipline/today'));
    req.flush({
      date: '2026-12-26',
      timezone: 'Asia/Kolkata',
      grossEarnedXp: 150,
      rawCandidateXp: 20,
      appliedDeductionXp: 20,
      dailyCapXp: 40,
      netXp: 130,
      impactEnabled: true,
      avoidableDisruptionCount: 1,
      neutralDisruptionCount: 1,
      uncertainDisruptionCount: 0,
      toDoTasks: [{ id: 't1', title: 'Finish Scheduling Spec', status: 'completed', priority: 'high' }],
      toDoHabits: [],
      toDoBlocks: [],
      toAvoidOccurrences: [
        {
          occurrenceId: 'occ-1',
          ruleId: 'r-1',
          title: 'Limit social media <= 30m',
          ruleType: 'DurationUpperLimit',
          targetMinutes: 30,
          status: 'Pending',
          penaltyEnabled: true,
        },
      ],
    });

    fixture.detectChanges();
    const html = fixture.nativeElement as HTMLElement;
    expect(html.textContent).toContain('+150');
    expect(html.textContent).toContain('-20');
    expect(html.textContent).toContain('130');
    expect(html.textContent).toContain('Finish Scheduling Spec');
    expect(html.textContent).toContain('Limit social media <= 30m');
  });
});
