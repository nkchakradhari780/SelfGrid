import { HttpClient } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { API_BASE_URL } from '../../../core/config/api.config';

interface ProfileDto {
  userId: string;
  displayName: string;
  timezoneId: string;
  currencyCode: string;
  workStartTime: string;
  workEndTime: string;
  commuteMinutes: number;
  sleepTargetMinutes: number;
  dailyStudyMinutes: number;
  version: number;
}

interface ScheduleImpactPreviewResponse {
  currentBusyStart: string;
  currentBusyEnd: string;
  proposedBusyStart: string;
  proposedBusyEnd: string;
  availableMinutesDelta: number;
  requiresPlanReview: boolean;
}

interface TargetDto {
  id: string;
  lifeArea: string;
  metricKey: string;
  targetValue: number;
  unit: string;
  effectiveFrom: string;
}

@Component({
  selector: 'app-profile-page',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './profile.page.html',
  styleUrl: './profile.page.scss',
})
export class ProfilePage implements OnInit {
  private readonly http = inject(HttpClient);
  readonly profile = signal<ProfileDto | null>(null);
  readonly preview = signal<ScheduleImpactPreviewResponse | null>(null);
  readonly targets = signal<TargetDto[]>([]);
  readonly loading = signal(true);
  readonly saved = signal(false);
  readonly error = signal('');

  proposedWorkStartTime = '09:00';
  proposedWorkEndTime = '18:00';
  proposedCommuteMinutes = 30;

  targetLifeArea = 'learning';
  targetMetricKey = 'study_minutes_daily';
  targetValue = 60;
  targetUnit = 'minutes';
  targetEffectiveFrom = new Date().toISOString().slice(0, 10);

  ngOnInit(): void {
    this.http.get<ProfileDto>(`${API_BASE_URL}/users/me`).subscribe({
      next: (p) => {
        this.profile.set(p);
        this.proposedWorkStartTime = p.workStartTime.slice(0, 5);
        this.proposedWorkEndTime = p.workEndTime.slice(0, 5);
        this.proposedCommuteMinutes = p.commuteMinutes;
        this.loading.set(false);
      },
      error: () => this.loading.set(false),
    });
    this.loadTargets();
  }

  private normalizeTime(value: string): string {
    return value.length === 5 ? `${value}:00` : value;
  }

  loadTargets(): void {
    this.http.get<TargetDto[]>(`${API_BASE_URL}/targets`).subscribe((res) => this.targets.set(res));
  }

  save(p: ProfileDto): void {
    this.saved.set(false);
    this.error.set('');
    this.http
      .patch<ProfileDto>(`${API_BASE_URL}/users/me`, {
        displayName: p.displayName,
        timezoneId: p.timezoneId,
        currencyCode: p.currencyCode,
        workStartTime: this.normalizeTime(p.workStartTime),
        workEndTime: this.normalizeTime(p.workEndTime),
        commuteMinutes: p.commuteMinutes,
        sleepTargetMinutes: p.sleepTargetMinutes,
        dailyStudyMinutes: p.dailyStudyMinutes,
        expectedVersion: p.version,
      })
      .subscribe({
        next: (updated) => {
          this.profile.set(updated);
          this.saved.set(true);
        },
        error: (err) => this.error.set(err?.error?.detail ?? 'Failed to save profile.'),
      });
  }

  previewScheduleImpact(): void {
    this.error.set('');
    this.http
      .post<ScheduleImpactPreviewResponse>(`${API_BASE_URL}/users/me/schedule-impact-preview`, {
        proposedWorkStartTime: this.normalizeTime(this.proposedWorkStartTime),
        proposedWorkEndTime: this.normalizeTime(this.proposedWorkEndTime),
        proposedCommuteMinutes: this.proposedCommuteMinutes,
      })
      .subscribe({
        next: (res) => this.preview.set(res),
        error: (err) => this.error.set(err?.error?.detail ?? 'Failed to preview schedule impact.'),
      });
  }

  addTarget(): void {
    if (!this.targetMetricKey.trim() || !this.targetUnit.trim()) return;
    this.error.set('');
    this.http
      .post(`${API_BASE_URL}/targets`, {
        lifeArea: this.targetLifeArea.trim(),
        metricKey: this.targetMetricKey.trim(),
        targetValue: this.targetValue,
        unit: this.targetUnit.trim(),
        effectiveFrom: this.targetEffectiveFrom,
      })
      .subscribe({
        next: () => this.loadTargets(),
        error: (err) => this.error.set(err?.error?.detail ?? 'Failed to add target.'),
      });
  }
}
