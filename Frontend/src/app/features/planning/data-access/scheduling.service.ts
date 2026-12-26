import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { API_BASE_URL } from '../../../core/config/api.config';

export interface SchedulePlanDto {
  id: string;
  title: string;
  horizon: string;
  startDate: string;
  endDate: string;
  status: string;
  predecessorPlanId?: string;
  activeVersionNumber: number;
  version: number;
}

export interface ScheduleBlockViewDto {
  id: string;
  planId: string;
  logicalBlockId: string;
  isDraft: boolean;
  title: string;
  lifeArea: string;
  blockKind: string;
  status: string;
  statusReason?: string;
  date: string;
  startTime: string;
  endTime: string;
  plannedDurationMinutes: number;
  matchedActualMinutes: number;
  categoryId?: string;
  taskId?: string;
  habitId?: string;
  projectId?: string;
  skillId?: string;
  goalId?: string;
  rescheduledFromBlockId?: string;
  version: number;
}

export interface ScheduleDayCapacityDto {
  date: string;
  grossMinutes: number;
  protectedWorkAndCommuteMinutes: number;
  protectedSleepMinutes: number;
  netFlexibleMinutes: number;
  plannedFlexibleMinutes: number;
  unallocatedFlexibleMinutes: number;
  isOverbooked: boolean;
}

export interface ScheduleConflictDto {
  date: string;
  severity: 'hard' | 'soft';
  message: string;
  blockIds: string[];
}

export interface DailyPriorityLinkDto {
  id: string;
  date: string;
  taskId?: string;
  goalId?: string;
  title: string;
  rank: number;
}

export interface ScheduleDayColumnDto {
  date: string;
  dayLabel: string;
  capacity: ScheduleDayCapacityDto;
  publishedBlocks: ScheduleBlockViewDto[];
  draftBlocks: ScheduleBlockViewDto[];
  priorities: DailyPriorityLinkDto[];
}

export interface UnscheduledTaskItemDto {
  id: string;
  title: string;
  priority: string;
  lifeArea: string;
  dueDate?: string;
  estimatedMinutes: number;
  goalId?: string;
  projectId?: string;
}

export interface MissionDto {
  id: string;
  title: string;
  startDate: string;
  endDate: string;
  status: string;
}

export interface WeeklyScheduleDto {
  weekStart: string;
  weekEnd: string;
  timezone: string;
  activePublishedPlan?: SchedulePlanDto;
  activeDraftPlan?: SchedulePlanDto;
  totalNetFlexibleMinutes: number;
  totalPlannedFlexibleMinutes: number;
  totalMatchedActualMinutes: number;
  totalUnscheduledDemandMinutes: number;
  days: ScheduleDayColumnDto[];
  conflicts: ScheduleConflictDto[];
  unscheduledTasks: UnscheduledTaskItemDto[];
  activeMissions: MissionDto[];
}

export interface DailyScheduleDto {
  date: string;
  timezone: string;
  protectedWorkStart: string;
  protectedWorkEnd: string;
  protectedCommuteMinutes: number;
  capacity: ScheduleDayCapacityDto;
  publishedBlocks: ScheduleBlockViewDto[];
  draftBlocks: ScheduleBlockViewDto[];
  priorities: DailyPriorityLinkDto[];
  conflicts: ScheduleConflictDto[];
  unscheduledTasks: UnscheduledTaskItemDto[];
}

export interface ScheduleTemplateDto {
  id: string;
  name: string;
  description?: string;
  status: string;
  isDefault: boolean;
  effectiveFrom: string;
  effectiveTo?: string;
  version: number;
}

export interface TemplateRuleDto {
  id: string;
  templateId: string;
  title: string;
  lifeArea: string;
  blockKind: string;
  weekdaysCsv: string;
  startTime: string;
  endTime: string;
}

export interface ScheduleTemplateDetailDto {
  template: ScheduleTemplateDto;
  rules: TemplateRuleDto[];
}

export interface DraftDiffItemDto {
  changeType: string;
  date: string;
  startTime: string;
  endTime: string;
  title: string;
  logicalBlockId: string;
}

export interface DraftPreviewDto {
  planId: string;
  planVersion: number;
  diffHash: string;
  canPublish: boolean;
  hardConflicts: ScheduleConflictDto[];
  warnings: ScheduleConflictDto[];
  diffs: DraftDiffItemDto[];
}

export interface ReplanResultDto {
  movedCount: number;
  unplacedCount: number;
  draftPlanId?: string;
  updatedBlocks: ScheduleBlockViewDto[];
  unplacedTitles: string[];
}

@Injectable({ providedIn: 'root' })
export class SchedulingService {
  private readonly http = inject(HttpClient);
  private readonly base = `${API_BASE_URL}/schedule`;

  getWeek(weekStart: string, zone?: string): Observable<WeeklyScheduleDto> {
    let params = new HttpParams();
    if (zone) params = params.set('zone', zone);
    return this.http.get<WeeklyScheduleDto>(`${this.base}/weeks/${weekStart}`, { params });
  }

  getDay(date: string, zone?: string): Observable<DailyScheduleDto> {
    let params = new HttpParams();
    if (zone) params = params.set('zone', zone);
    return this.http.get<DailyScheduleDto>(`${this.base}/days/${date}`, { params });
  }

  listTemplates(includeArchived = false): Observable<ScheduleTemplateDetailDto[]> {
    return this.http.get<ScheduleTemplateDetailDto[]>(`${this.base}/templates`, {
      params: new HttpParams().set('includeArchived', includeArchived),
    });
  }

  createTemplate(body: {
    name: string;
    description?: string;
    isDefault?: boolean;
    effectiveFrom?: string;
  }): Observable<ScheduleTemplateDto> {
    return this.http.post<ScheduleTemplateDto>(`${this.base}/templates`, body);
  }

  addTemplateRule(
    templateId: string,
    body: {
      title: string;
      lifeArea: string;
      blockKind: string;
      weekdaysCsv: string;
      startTime: string;
      endTime: string;
    }
  ): Observable<TemplateRuleDto> {
    return this.http.post<TemplateRuleDto>(`${this.base}/templates/${templateId}/rules`, body);
  }

  setTemplateStatus(templateId: string, status: string): Observable<ScheduleTemplateDto> {
    return this.http.patch<ScheduleTemplateDto>(
      `${this.base}/templates/${templateId}/status`,
      {},
      { params: new HttpParams().set('status', status) }
    );
  }

  upsertOverride(body: {
    templateRuleId: string;
    occurrenceDate: string;
    overrideType: 'Modified' | 'Skipped';
    startTime?: string;
    endTime?: string;
    title?: string;
    reason?: string;
  }): Observable<unknown> {
    return this.http.post(`${this.base}/overrides`, body);
  }

  createDraft(body: {
    title?: string;
    startDate: string;
    endDate: string;
    horizon?: string;
    templateId?: string;
    copyFromPlanId?: string;
  }): Observable<SchedulePlanDto> {
    return this.http.post<SchedulePlanDto>(`${this.base}/drafts`, body);
  }

  addDraftBlock(
    planId: string,
    body: {
      title: string;
      lifeArea: string;
      blockKind: string;
      date: string;
      startTime: string;
      endTime: string;
      taskId?: string;
      goalId?: string;
      projectId?: string;
    }
  ): Observable<ScheduleBlockViewDto> {
    return this.http.post<ScheduleBlockViewDto>(`${this.base}/drafts/${planId}/blocks`, body);
  }

  deleteDraftBlock(planId: string, blockId: string): Observable<void> {
    return this.http.delete<void>(`${this.base}/drafts/${planId}/blocks/${blockId}`);
  }

  splitBlock(
    planId: string,
    blockId: string,
    body: {
      firstDurationMinutes: number;
      secondDate: string;
      secondStartTime: string;
      expectedVersion?: number;
    }
  ): Observable<ScheduleBlockViewDto[]> {
    return this.http.post<ScheduleBlockViewDto[]>(
      `${this.base}/drafts/${planId}/blocks/${blockId}/split`,
      body
    );
  }

  previewDraft(planId: string): Observable<DraftPreviewDto> {
    return this.http.post<DraftPreviewDto>(`${this.base}/drafts/${planId}/preview`, {});
  }

  publishDraft(
    planId: string,
    body: { expectedVersion: number; diffHash?: string }
  ): Observable<SchedulePlanDto> {
    return this.http.post<SchedulePlanDto>(`${this.base}/drafts/${planId}/publish`, body);
  }

  setBlockOutcome(
    blockId: string,
    body: { status: string; reason?: string; expectedVersion?: number }
  ): Observable<ScheduleBlockViewDto> {
    return this.http.post<ScheduleBlockViewDto>(`${this.base}/blocks/${blockId}/outcome`, body);
  }

  setDailyPriorities(
    date: string,
    items: { taskId?: string; goalId?: string; title: string; rank: number }[]
  ): Observable<DailyPriorityLinkDto[]> {
    return this.http.put<DailyPriorityLinkDto[]>(`${this.base}/priorities/${date}`, { items });
  }

  replan(body: {
    fromDate: string;
    targetDate?: string;
    blockIds?: string[];
    action: 'Move' | 'Defer' | 'Excuse' | 'Cancel';
    reason?: string;
    createAsDraft?: boolean;
  }): Observable<ReplanResultDto> {
    return this.http.post<ReplanResultDto>(`${this.base}/replans`, body);
  }
}
