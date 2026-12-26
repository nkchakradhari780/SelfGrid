import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { API_BASE_URL } from '../../../core/config/api.config';

export interface TimeCategoryDto {
  id: string;
  parentId?: string | null;
  slug: string;
  name: string;
  lifeArea: string;
  displayColor: string;
  isSystem: boolean;
  isArchived: boolean;
  isPrivate: boolean;
  sortOrder: number;
  version: number;
}

export interface TimeCapacitySummaryDto {
  grossPeriodMinutes: number;
  reservedWorkAndCommuteMinutes: number;
  reservedSleepMinutes: number;
  netFlexibleMinutes: number;
  allocatedFlexibleTargetMinutes: number;
  isOverallocated: boolean;
}

export interface TimeBudgetDto {
  id: string;
  categoryId: string;
  categoryName: string;
  categoryColor: string;
  periodType: string;
  kind: 'target' | 'limit';
  minutes: number;
  effectiveFrom: string;
  effectiveTo?: string | null;
  countsDurationOnly: boolean;
  version: number;
}

export interface TimeBudgetsResponseDto {
  periodType: string;
  anchorDate: string;
  capacity: TimeCapacitySummaryDto;
  budgets: TimeBudgetDto[];
}

export interface TimeLogDto {
  id: string;
  title: string;
  precisionMode: 'Interval' | 'DurationOnly';
  startUtc?: string | null;
  endUtc?: string | null;
  localDate: string;
  timezoneAtOccurrence: string;
  durationSeconds: number;
  primaryCategoryId?: string | null;
  lifeArea: string;
  source: string;
  taskId?: string | null;
  projectId?: string | null;
  skillId?: string | null;
  scheduleBlockId?: string | null;
  clientId?: string | null;
  notes?: string | null;
  isOverlapResolved: boolean;
  version: number;
}

export interface TimeLogResultDto {
  log: TimeLogDto;
  overlapDetected: boolean;
  overlappingLogIds: string[];
}

export interface CategoryAllocationDto {
  categoryId?: string | null;
  categorySlug: string;
  categoryName: string;
  color: string;
  minutes: number;
  percentOfAccounted: number;
}

export interface BudgetTargetStatusDto {
  budgetId: string;
  categoryId: string;
  categoryName: string;
  categoryColor: string;
  kind: string;
  targetMinutes: number;
  actualMinutes?: number | null;
  status: string;
  countsDurationOnly: boolean;
}

export interface TimeOverviewResponseDto {
  date: string;
  timezone: string;
  minuteUnit: string;
  dayLengthMinutes: number;
  elapsedDayMinutes: number;
  accountedElapsedMinutes: number;
  unknownElapsedMinutes: number;
  futureMinutes: number;
  untimedReportedMinutes: number;
  coverage?: number | null;
  plannedMinutes: number;
  netFlexibleCapacityMinutes: number;
  primaryAllocation: CategoryAllocationDto[];
  targets: BudgetTargetStatusDto[];
  isProvisional: boolean;
  provisionalActiveMinutes: number;
  projectionAsOfUtc: string;
}

export interface DayPlannedBlockDto {
  sourceId?: string | null;
  title: string;
  lifeArea: string;
  startUtc: string;
  endUtc: string;
  localStartTime: string;
  localEndTime: string;
  durationMinutes: number;
  matchedActualMinutes: number;
  isProtected: boolean;
  status: string;
}

export interface DayActualIntervalDto {
  sourceId: string;
  sourceType: string;
  title: string;
  categoryId?: string | null;
  categoryName: string;
  categoryColor: string;
  startUtc: string;
  endUtc: string;
  localStartTime: string;
  localEndTime: string;
  durationMinutes: number;
  taskId?: string | null;
  projectId?: string | null;
  skillId?: string | null;
  scheduleBlockId?: string | null;
  hasOverlap: boolean;
  version: number;
}

export interface UnknownGapDto {
  startUtc: string;
  endUtc: string;
  localStartTime: string;
  localEndTime: string;
  durationMinutes: number;
}

export interface TimeOverlapDto {
  startUtc: string;
  endUtc: string;
  overlapMinutes: number;
  sourceIds: string[];
}

export interface UntimedReportDto {
  sourceId: string;
  sourceType: string;
  title: string;
  categoryId?: string | null;
  categoryName: string;
  durationMinutes: number;
  lifeArea: string;
}

export interface FocusSegmentDto {
  id: string;
  segmentType: string;
  startUtc: string;
  endUtc?: string | null;
}

export interface FocusSessionDto {
  id: string;
  title: string;
  mode: string;
  lifeArea: string;
  primaryCategoryId?: string | null;
  taskId?: string | null;
  projectId?: string | null;
  skillId?: string | null;
  targetDurationMinutes?: number | null;
  notes?: string | null;
  status: string;
  startedAtUtc: string;
  lastResumedAtUtc?: string | null;
  completedAtUtc?: string | null;
  accumulatedActiveSeconds: number;
}

export interface FocusSessionDetailDto {
  session: FocusSessionDto;
  segments: FocusSegmentDto[];
}

export interface DayAuditResponseDto {
  overview: TimeOverviewResponseDto;
  plannedBlocks: DayPlannedBlockDto[];
  actualIntervals: DayActualIntervalDto[];
  unknownGaps: UnknownGapDto[];
  overlaps: TimeOverlapDto[];
  untimedReports: UntimedReportDto[];
  activeSession?: FocusSessionDetailDto | null;
}

export interface PeriodCategoryBreakdownDto {
  categoryId?: string | null;
  categoryName: string;
  categoryColor: string;
  minutes: number;
  sharePercent: number;
}

export interface PeriodDailyPointDto {
  date: string;
  accountedMinutes: number;
  unknownMinutes: number;
  untimedMinutes: number;
  plannedMinutes: number;
  focusMinutes: number;
  screenMinutes: number;
}

export interface TaskEstimateComparisonDto {
  taskId: string;
  title: string;
  estimatedMinutes: number;
  actualMinutes: number;
  varianceMinutes: number;
}

export interface TimeDistractionSummaryDto {
  interruptionCount: number;
  interruptionMinutes: number;
  observedScreenMinutes: number;
  intentionalScreenMinutes: number;
  unwantedScreenMinutes: number;
}

export interface TimeAnalyticsResponseDto {
  period: string;
  from: string;
  to: string;
  timezone: string;
  totalElapsedMinutes: number;
  totalAccountedMinutes: number;
  totalUnknownMinutes: number;
  coverage?: number | null;
  totalUntimedMinutes: number;
  focusMinutes: number;
  plannedMinutes: number;
  matchedActualMinutes: number;
  unscheduledActualMinutes: number;
  previousPeriodAccountedMinutes?: number | null;
  accountedDeltaMinutes?: number | null;
  categories: PeriodCategoryBreakdownDto[];
  dailySeries: PeriodDailyPointDto[];
  estimateComparisons: TaskEstimateComparisonDto[];
  distractions: TimeDistractionSummaryDto;
}

export interface DistractionLogDto {
  id: string;
  focusSessionId?: string | null;
  localDate: string;
  trigger: string;
  category: string;
  durationMinutes?: number | null;
  occurredAtUtc: string;
  notes?: string | null;
}

export interface ScreenTimeLogDto {
  id: string;
  localDate: string;
  appOrCategory: string;
  minutes: number;
  isIntentional: boolean;
  source: string;
  notes?: string | null;
}

@Injectable({ providedIn: 'root' })
export class TimeManagementService {
  private readonly http = inject(HttpClient);

  getOverview(date?: string): Observable<TimeOverviewResponseDto> {
    let params = new HttpParams();
    if (date) params = params.set('date', date);
    return this.http.get<TimeOverviewResponseDto>(`${API_BASE_URL}/time/overview`, { params });
  }

  getDayAudit(date: string): Observable<DayAuditResponseDto> {
    return this.http.get<DayAuditResponseDto>(`${API_BASE_URL}/time/day/${date}`);
  }

  getAnalytics(period: string, from?: string, to?: string, categoryId?: string): Observable<TimeAnalyticsResponseDto> {
    let params = new HttpParams().set('period', period);
    if (from) params = params.set('from', from);
    if (to) params = params.set('to', to);
    if (categoryId) params = params.set('categoryId', categoryId);
    return this.http.get<TimeAnalyticsResponseDto>(`${API_BASE_URL}/time/analytics`, { params });
  }

  listCategories(includeArchived = false): Observable<TimeCategoryDto[]> {
    return this.http.get<TimeCategoryDto[]>(
      `${API_BASE_URL}/time/categories?includeArchived=${includeArchived}`
    );
  }

  createCategory(req: {
    name: string;
    lifeArea: string;
    parentId?: string | null;
    displayColor: string;
    isPrivate: boolean;
  }): Observable<TimeCategoryDto> {
    return this.http.post<TimeCategoryDto>(`${API_BASE_URL}/time/categories`, req);
  }

  updateCategory(
    id: string,
    req: {
      name?: string;
      lifeArea?: string;
      displayColor?: string;
      isPrivate?: boolean;
      isArchived?: boolean;
      expectedVersion?: number;
    }
  ): Observable<TimeCategoryDto> {
    return this.http.patch<TimeCategoryDto>(`${API_BASE_URL}/time/categories/${id}`, req);
  }

  listBudgets(periodType: string, anchorDate?: string): Observable<TimeBudgetsResponseDto> {
    let params = new HttpParams().set('periodType', periodType);
    if (anchorDate) params = params.set('anchorDate', anchorDate);
    return this.http.get<TimeBudgetsResponseDto>(`${API_BASE_URL}/time/budgets`, { params });
  }

  upsertBudget(req: {
    categoryId: string;
    periodType: string;
    kind: string;
    minutes: number;
    effectiveFrom?: string;
    countsDurationOnly?: boolean;
    expectedVersion?: number;
  }): Observable<unknown> {
    return this.http.post(`${API_BASE_URL}/time/budgets`, req);
  }

  listLogs(filters?: {
    from?: string;
    to?: string;
    categoryId?: string;
    precisionMode?: string;
    limit?: number;
    offset?: number;
  }): Observable<TimeLogDto[]> {
    let params = new HttpParams()
      .set('limit', String(filters?.limit ?? 100))
      .set('offset', String(filters?.offset ?? 0));
    if (filters?.from) params = params.set('from', filters.from);
    if (filters?.to) params = params.set('to', filters.to);
    if (filters?.categoryId) params = params.set('categoryId', filters.categoryId);
    if (filters?.precisionMode) params = params.set('precisionMode', filters.precisionMode);
    return this.http.get<TimeLogDto[]>(`${API_BASE_URL}/time/logs`, { params });
  }

  createLog(req: {
    title: string;
    precisionMode: 'Interval' | 'DurationOnly';
    startUtc?: string;
    endUtc?: string;
    localDate?: string;
    durationMinutes?: number;
    primaryCategoryId?: string | null;
    source?: string;
    taskId?: string | null;
    projectId?: string | null;
    skillId?: string | null;
    clientId?: string;
    notes?: string | null;
  }): Observable<TimeLogResultDto> {
    return this.http.post<TimeLogResultDto>(`${API_BASE_URL}/time/logs`, req);
  }

  updateLog(
    id: string,
    req: {
      title?: string;
      startUtc?: string;
      endUtc?: string;
      localDate?: string;
      durationMinutes?: number;
      primaryCategoryId?: string | null;
      notes?: string | null;
      expectedVersion?: number;
    }
  ): Observable<TimeLogResultDto> {
    return this.http.patch<TimeLogResultDto>(`${API_BASE_URL}/time/logs/${id}`, req);
  }

  deleteLog(id: string, expectedVersion?: number): Observable<void> {
    const suffix = expectedVersion ? `?expectedVersion=${expectedVersion}` : '';
    return this.http.delete<void>(`${API_BASE_URL}/time/logs/${id}${suffix}`);
  }

  listDistractions(from?: string, to?: string): Observable<DistractionLogDto[]> {
    let params = new HttpParams();
    if (from) params = params.set('from', from);
    if (to) params = params.set('to', to);
    return this.http.get<DistractionLogDto[]>(`${API_BASE_URL}/time/distractions`, { params });
  }

  logDistraction(req: {
    trigger: string;
    category: string;
    durationMinutes?: number | null;
    focusSessionId?: string | null;
    localDate?: string;
    notes?: string | null;
  }): Observable<DistractionLogDto> {
    return this.http.post<DistractionLogDto>(`${API_BASE_URL}/time/distractions`, req);
  }

  listScreenTime(from?: string, to?: string): Observable<ScreenTimeLogDto[]> {
    let params = new HttpParams();
    if (from) params = params.set('from', from);
    if (to) params = params.set('to', to);
    return this.http.get<ScreenTimeLogDto[]>(`${API_BASE_URL}/time/screen-time`, { params });
  }

  logScreenTime(req: {
    appOrCategory: string;
    minutes: number;
    localDate: string;
    isIntentional: boolean;
    notes?: string | null;
  }): Observable<ScreenTimeLogDto> {
    return this.http.post<ScreenTimeLogDto>(`${API_BASE_URL}/time/screen-time`, req);
  }

  getActiveFocus(): Observable<FocusSessionDetailDto | null> {
    return this.http.get<FocusSessionDetailDto | null>(`${API_BASE_URL}/focus/sessions/active`);
  }

  formatDuration(minutes: number): string {
    if (!minutes || minutes <= 0) return '0m';
    const h = Math.floor(minutes / 60);
    const m = minutes % 60;
    if (h === 0) return `${m}m`;
    return m === 0 ? `${h}h` : `${h}h ${m}m`;
  }
}
