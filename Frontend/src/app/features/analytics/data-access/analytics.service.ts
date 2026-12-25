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
}

export interface ContributionGraphResponse {
  timezone: string;
  metric: string;
  unit: string;
  ruleVersion: string;
  generatedAt: string;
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

export interface DashboardSummaryDto {
  todayLocalDate: string;
  totalXp: number;
  level: number;
  openTasksCount: number;
  completedTasksToday: number;
  activeGoalsCount: number;
  activeProjectsCount: number;
  todayActivityCount: number;
  recentActivities: ActivityDto[];
}

@Injectable({ providedIn: 'root' })
export class AnalyticsService {
  private readonly http = inject(HttpClient);

  getDashboard(): Observable<DashboardSummaryDto> {
    return this.http.get<DashboardSummaryDto>(`${API_BASE_URL}/analytics/dashboard`);
  }

  getContributions(
    dimensionType = 'overall',
    dimensionId?: string,
    metric = 'count'
  ): Observable<ContributionGraphResponse> {
    let params = new HttpParams()
      .set('dimensionType', dimensionType)
      .set('metric', metric);
    if (dimensionId) params = params.set('dimensionId', dimensionId);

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
