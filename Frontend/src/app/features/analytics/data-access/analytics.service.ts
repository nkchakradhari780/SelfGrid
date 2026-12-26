import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { API_BASE_URL } from '../../../core/config/api.config';

export interface ContributionDayDto {
  date: string;
  value: number;
  count: number;
  level: number;
  state: 'observed' | 'missing' | 'future' | 'rest';
  durationMinutes: number;
  summary?: string | null;
}

export interface ContributionGraphResponse {
  timezone: string;
  metric: string;
  unit: string;
  ruleVersion: string;
  generatedAt: string;
  selectedYear: number;
  accountCreatedYear: number;
  availableYears: number[];
  totals: number;
  activeDays: number;
  currentStreak: number;
  longestStreak: number;
  days: ContributionDayDto[];
}

export interface ActivityDto {
  id: string;
  sourceModule: string;
  sourceType: string;
  sourceId: string;
  activityKind: string;
  lifeArea: string;
  title: string;
  occurredAtUtc: string;
  localDate: string;
  durationSeconds?: number;
  status: string;
}

export interface DashboardScheduleBlockDto {
  id: string;
  title: string;
  lifeArea: string;
  startTime: string;
  endTime: string;
}

export interface DashboardTaskDto {
  id: string;
  title: string;
  priority: string;
  status: string;
  dueDate?: string;
  estimatedMinutes?: number;
  version: number;
}

export interface DashboardHabitDto {
  id: string;
  name: string;
  targetValue: number;
  unit: string;
  currentStreak: number;
  loggedValue: number;
  isRestDay: boolean;
  isCompleted: boolean;
}

export interface DashboardSummaryDto {
  todayLocalDate: string;
  timezoneId: string;
  asOfUtc: string;
  workStartTime: string;
  workEndTime: string;
  commuteMinutes: number;
  dailyStudyMinutesTarget: number;
  studyMinutesActual: number;
  totalXp: number;
  level: number;
  openTasksCount: number;
  completedTasksToday: number;
  activeGoalsCount: number;
  activeProjectsCount: number;
  todayActivityCount: number;
  scheduleBlocks: DashboardScheduleBlockDto[];
  tasks: DashboardTaskDto[];
  habits: DashboardHabitDto[];
  recentActivities: ActivityDto[];
}

@Injectable({ providedIn: 'root' })
export class AnalyticsService {
  private readonly http = inject(HttpClient);

  getDashboard(date?: string): Observable<DashboardSummaryDto> {
    let params = new HttpParams();
    if (date) params = params.set('date', date);
    return this.http.get<DashboardSummaryDto>(`${API_BASE_URL}/analytics/dashboard`, { params });
  }

  getContributions(
    dimensionType = 'overall',
    dimensionId?: string,
    metric = 'count',
    year?: number
  ): Observable<ContributionGraphResponse> {
    let params = new HttpParams()
      .set('dimensionType', dimensionType)
      .set('metric', metric);
    if (dimensionId) params = params.set('dimensionId', dimensionId);
    if (year) params = params.set('year', String(year));

    return this.http.get<ContributionGraphResponse>(`${API_BASE_URL}/analytics/contributions`, {
      params,
    });
  }

  getDayActivities(
    date: string,
    dimensionType = 'overall',
    dimensionId?: string
  ): Observable<ActivityDto[]> {
    let params = new HttpParams().set('dimensionType', dimensionType);
    if (dimensionId) params = params.set('dimensionId', dimensionId);

    return this.http.get<ActivityDto[]>(
      `${API_BASE_URL}/analytics/contributions/${date}/activities`,
      { params }
    );
  }
}
