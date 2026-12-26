import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { API_BASE_URL } from '../../../core/config/api.config';

export interface AvoidanceRuleDto {
  id: string;
  title: string;
  purpose?: string;
  lifeArea: string;
  ruleType: string;
  targetMinutes?: number;
  targetCount?: number;
  windowStartTime?: string;
  windowEndTime?: string;
  weekdaysCsv: string;
  effectiveFrom: string;
  effectiveTo?: string;
  replacementAction?: string;
  penaltyEnabled: boolean;
  penaltyMode: string;
  ruleVersion: number;
  status: string;
  version: number;
}

export interface AvoidanceRuleViewDto {
  rule: AvoidanceRuleDto;
  hasOverlapWarning: boolean;
  observedDaysCount: number;
  adheredCount: number;
  breachCount: number;
}

export interface AvoidanceOccurrenceDto {
  id: string;
  ruleId: string;
  ruleVersion: number;
  occurrenceKey: string;
  localDate: string;
  status: string;
  observedMinutes?: number;
  observedCount?: number;
  notes?: string;
  checkedInAtUtc?: string;
  version: number;
}

export interface DisruptionIncidentDto {
  id: string;
  localDate: string;
  precisionMode: string;
  startUtc?: string;
  endUtc?: string;
  durationMinutes?: number;
  title: string;
  category: string;
  description?: string;
  triggerNotes?: string;
  classification: string;
  reviewStatus: string;
  ruleId?: string;
  evidenceType: string;
  version: number;
  createdAtUtc: string;
}

export interface ImpactLinkDto {
  id: string;
  incidentId: string;
  targetType: string;
  targetId: string;
  affectedDate: string;
  outcome: string;
  confirmedMinutes?: number;
  estimatedMinutes?: number;
  evidenceType: string;
  notes?: string;
}

export interface BreachAssessmentDto {
  id: string;
  chargeGroupKey: string;
  primaryIncidentId?: string;
  ruleId: string;
  ruleVersion: number;
  localDate: string;
  evidenceHash: string;
  rawCandidateXp: number;
  appliedXp: number;
  status: string;
  penaltyStatus: string;
  policyVersion: number;
  calculationRevision: number;
  version: number;
}

export interface IncidentDetailDto {
  incident: DisruptionIncidentDto;
  links: ImpactLinkDto[];
  assessments: BreachAssessmentDto[];
}

export interface EvaluateIncidentDto {
  incidentId: string;
  assessments: BreachAssessmentDto[];
  dailyGrossXp: number;
  dailyCapXp: number;
  estimatedAdditionalAppliedXp: number;
  impactPolicyEnabled: boolean;
  message?: string;
}

export interface ConfirmAssessmentResultDto {
  assessment: BreachAssessmentDto;
  dayGrossEarnedXp: number;
  dayCapXp: number;
  dayAppliedDeductionXp: number;
  dayNetXp: number;
}

export interface DailyChecklistDto {
  date: string;
  timezone: string;
  grossEarnedXp: number;
  rawCandidateXp: number;
  appliedDeductionXp: number;
  dailyCapXp: number;
  netXp: number;
  impactEnabled: boolean;
  avoidableDisruptionCount: number;
  neutralDisruptionCount: number;
  uncertainDisruptionCount: number;
  toDoTasks: { id: string; title: string; status: string; priority: string; estimatedMinutes?: number }[];
  toDoHabits: { id: string; name: string; status: string; value: number; targetValue: number; unit: string }[];
  toDoBlocks: { id: string; title: string; blockKind: string; status: string; startTime: string; endTime: string }[];
  toAvoidOccurrences: {
    occurrenceId: string;
    ruleId: string;
    title: string;
    ruleType: string;
    targetMinutes?: number;
    status: string;
    observedMinutes?: number;
    penaltyEnabled: boolean;
    replacementAction?: string;
  }[];
}

export interface ImpactAnalyticsDto {
  from: string;
  to: string;
  period: string;
  eligibleElapsedOccurrences: number;
  observedOccurrences: number;
  coveragePercent: number;
  observedAdherencePercent?: number;
  confirmedBreachCount: number;
  avoidableIncidentCount: number;
  neutralIncidentCount: number;
  uncertainIncidentCount: number;
  distinctAffectedCommitmentsCount: number;
  confirmedImpactedMinutes: number;
  reportedEstimatedImpactMinutes: number;
  grossEarnedXp: number;
  rawCandidateXp: number;
  appliedDeductionXp: number;
  netXp: number;
  byRule: { ruleId: string; title: string; breachCount: number; rawCandidateXp: number; appliedXp: number }[];
  incidents: DisruptionIncidentDto[];
}

export interface XpImpactPolicyDto {
  id: string;
  policyVersion: number;
  isEnabled: boolean;
  maxDailyDeductionXp: number;
  maxDailyFractionPercent: number;
  maxGroupDeductionXp: number;
  effectiveFrom: string;
  effectiveTo?: string;
  consentedAtUtc?: string;
}

export interface XpEntryDto {
  id: string;
  sourceModule: string;
  entryType: string;
  amount: number;
  reason: string;
  attributedLocalDate: string;
  chargeGroupKey?: string;
  ruleVersion?: number;
  policyVersion?: number;
  calculationRevision?: number;
  occurredAtUtc: string;
}

export interface XpLedgerPageDto {
  totalGrossXp: number;
  totalImpactDeductionXp: number;
  totalNetXp: number;
  entries: XpEntryDto[];
}

@Injectable({ providedIn: 'root' })
export class DisciplineService {
  private readonly http = inject(HttpClient);

  getTodayChecklist(date?: string): Observable<DailyChecklistDto> {
    let params = new HttpParams();
    if (date) params = params.set('date', date);
    return this.http.get<DailyChecklistDto>(`${API_BASE_URL}/discipline/today`, { params });
  }

  listRules(includeArchived = false): Observable<AvoidanceRuleViewDto[]> {
    return this.http.get<AvoidanceRuleViewDto[]>(`${API_BASE_URL}/avoidance/rules`, {
      params: new HttpParams().set('includeArchived', includeArchived),
    });
  }

  createRule(body: {
    title: string;
    purpose?: string;
    lifeArea: string;
    ruleType: string;
    targetMinutes?: number;
    windowStartTime?: string;
    windowEndTime?: string;
    weekdaysCsv: string;
    effectiveFrom?: string;
    replacementAction?: string;
    penaltyEnabled: boolean;
    penaltyMode: string;
  }): Observable<AvoidanceRuleDto> {
    return this.http.post<AvoidanceRuleDto>(`${API_BASE_URL}/avoidance/rules`, body);
  }

  updateRule(
    ruleId: string,
    body: { status?: string; penaltyEnabled?: boolean; expectedVersion?: number }
  ): Observable<AvoidanceRuleDto> {
    return this.http.patch<AvoidanceRuleDto>(`${API_BASE_URL}/avoidance/rules/${ruleId}`, body);
  }

  checkInOccurrence(
    occurrenceId: string,
    body: {
      status: string;
      observedMinutes?: number;
      observedCount?: number;
      notes?: string;
      logIncidentOnBreach?: boolean;
    }
  ): Observable<AvoidanceOccurrenceDto> {
    return this.http.post<AvoidanceOccurrenceDto>(
      `${API_BASE_URL}/avoidance/occurrences/${occurrenceId}/check-in`,
      body
    );
  }

  listIncidents(filters?: {
    from?: string;
    to?: string;
    classification?: string;
    category?: string;
  }): Observable<DisruptionIncidentDto[]> {
    let params = new HttpParams();
    if (filters?.from) params = params.set('from', filters.from);
    if (filters?.to) params = params.set('to', filters.to);
    if (filters?.classification) params = params.set('classification', filters.classification);
    if (filters?.category) params = params.set('category', filters.category);
    return this.http.get<DisruptionIncidentDto[]>(`${API_BASE_URL}/impact/incidents`, { params });
  }

  getIncidentDetail(id: string): Observable<IncidentDetailDto> {
    return this.http.get<IncidentDetailDto>(`${API_BASE_URL}/impact/incidents/${id}`);
  }

  createIncident(body: {
    title: string;
    localDate?: string;
    precisionMode: string;
    durationMinutes?: number;
    category: string;
    description?: string;
    triggerNotes?: string;
    classification: string;
    ruleId?: string;
    evidenceType?: string;
  }): Observable<IncidentDetailDto> {
    return this.http.post<IncidentDetailDto>(`${API_BASE_URL}/impact/incidents`, body);
  }

  voidIncident(id: string, reason = 'Voided by user'): Observable<void> {
    return this.http.delete<void>(`${API_BASE_URL}/impact/incidents/${id}`, {
      params: new HttpParams().set('reason', reason),
    });
  }

  evaluateIncident(id: string): Observable<EvaluateIncidentDto> {
    return this.http.post<EvaluateIncidentDto>(`${API_BASE_URL}/impact/incidents/${id}/evaluate`, {});
  }

  confirmAssessment(
    assessmentId: string,
    body: { expectedVersion: number; evidenceHash: string; idempotencyKey?: string }
  ): Observable<ConfirmAssessmentResultDto> {
    return this.http.post<ConfirmAssessmentResultDto>(
      `${API_BASE_URL}/impact/assessments/${assessmentId}/confirm`,
      body
    );
  }

  dismissAssessment(
    assessmentId: string,
    body: { expectedVersion: number; reason: string }
  ): Observable<BreachAssessmentDto> {
    return this.http.post<BreachAssessmentDto>(
      `${API_BASE_URL}/impact/assessments/${assessmentId}/dismiss`,
      body
    );
  }

  getImpactAnalytics(period = 'weekly', from?: string, to?: string): Observable<ImpactAnalyticsDto> {
    let params = new HttpParams().set('period', period);
    if (from) params = params.set('from', from);
    if (to) params = params.set('to', to);
    return this.http.get<ImpactAnalyticsDto>(`${API_BASE_URL}/impact/analytics`, { params });
  }

  getImpactPolicy(): Observable<{ activeOrDefaultPolicy: XpImpactPolicyDto; history: XpImpactPolicyDto[] }> {
    return this.http.get<{ activeOrDefaultPolicy: XpImpactPolicyDto; history: XpImpactPolicyDto[] }>(
      `${API_BASE_URL}/gamification/impact-policy`
    );
  }

  updateImpactPolicy(body: {
    isEnabled: boolean;
    maxDailyDeductionXp: number;
    maxDailyFractionPercent: number;
    maxGroupDeductionXp: number;
    effectiveFrom?: string;
  }): Observable<XpImpactPolicyDto> {
    return this.http.post<XpImpactPolicyDto>(`${API_BASE_URL}/gamification/impact-policy`, body);
  }

  getLedger(entryType?: string): Observable<XpLedgerPageDto> {
    let params = new HttpParams().set('limit', '100');
    if (entryType) params = params.set('entryType', entryType);
    return this.http.get<XpLedgerPageDto>(`${API_BASE_URL}/gamification/ledger`, { params });
  }
}
