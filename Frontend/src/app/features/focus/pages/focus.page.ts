import { HttpClient } from '@angular/common/http';
import { Component, OnDestroy, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { API_BASE_URL } from '../../../core/config/api.config';
import { RefreshBusService } from '../../../core/state/refresh-bus.service';
import { TmNavComponent } from '../../time-management/components/tm-nav/tm-nav.component';
import {
  FocusSessionDetailDto,
  FocusSessionDto,
  TimeCategoryDto,
  TimeManagementService,
} from '../../time-management/data-access/time-management.service';

@Component({
  selector: 'app-focus-page',
  standalone: true,
  imports: [FormsModule, TmNavComponent],
  templateUrl: './focus.page.html',
  styleUrl: './focus.page.scss',
})
export class FocusPage implements OnInit, OnDestroy {
  private readonly http = inject(HttpClient);
  private readonly refreshBus = inject(RefreshBusService);
  private readonly tm = inject(TimeManagementService);
  private timerHandle: ReturnType<typeof setInterval> | null = null;

  readonly sessions = signal<FocusSessionDto[]>([]);
  readonly activeDetail = signal<FocusSessionDetailDto | null>(null);
  readonly categories = signal<TimeCategoryDto[]>([]);
  readonly tasks = signal<{ id: string; title: string }[]>([]);
  readonly projects = signal<{ id: string; name: string }[]>([]);
  readonly skills = signal<{ id: string; name: string }[]>([]);
  readonly nowMs = signal(Date.now());
  readonly error = signal('');
  readonly statusMsg = signal('');

  title = '';
  mode: 'pomodoro' | 'countdown' | 'stopwatch' | 'deep_work' = 'pomodoro';
  targetDurationMinutes: number | null = 25;
  primaryCategoryId = '';
  taskId = '';
  projectId = '';
  skillId = '';

  completeNotes = '';
  adjustedMinutes: number | null = null;
  interruptionTrigger = '';

  ngOnInit(): void {
    this.load();
    this.tm.listCategories().subscribe((c) => {
      this.categories.set(c);
      if (c.length > 0 && !this.primaryCategoryId) {
        this.primaryCategoryId = c.find((x) => x.slug === 'personal_projects')?.id ?? c[0].id;
      }
    });
    this.http.get<{ id: string; title: string }[]>(`${API_BASE_URL}/tasks`).subscribe((t) => this.tasks.set(t));
    this.http.get<{ id: string; name: string }[]>(`${API_BASE_URL}/projects`).subscribe((p) => this.projects.set(p));
    this.http.get<{ id: string; name: string }[]>(`${API_BASE_URL}/learning/skills`).subscribe((s) => this.skills.set(s));

    this.timerHandle = setInterval(() => this.nowMs.set(Date.now()), 1000);
  }

  ngOnDestroy(): void {
    if (this.timerHandle) clearInterval(this.timerHandle);
  }

  onModeChange(): void {
    if (this.mode === 'pomodoro') this.targetDurationMinutes = 25;
    else if (this.mode === 'countdown') this.targetDurationMinutes = 45;
    else if (this.mode === 'deep_work') this.targetDurationMinutes = 90;
    else this.targetDurationMinutes = null;
  }

  load(): void {
    this.tm.getActiveFocus().subscribe((detail) => this.activeDetail.set(detail));
    this.http.get<FocusSessionDto[]>(`${API_BASE_URL}/focus/sessions`).subscribe((res) => this.sessions.set(res));
  }

  start(): void {
    if (!this.title.trim()) return;
    this.error.set('');
    this.statusMsg.set('');
    this.http
      .post(`${API_BASE_URL}/focus/sessions`, {
        title: this.title.trim(),
        mode: this.mode,
        primaryCategoryId: this.primaryCategoryId || null,
        taskId: this.taskId || null,
        projectId: this.projectId || null,
        skillId: this.skillId || null,
        targetDurationMinutes: this.targetDurationMinutes,
      })
      .subscribe({
        next: () => {
          this.title = '';
          this.adjustedMinutes = null;
          this.completeNotes = '';
          this.load();
        },
        error: (err) => this.error.set(err?.error?.detail ?? 'Could not start focus session.'),
      });
  }

  action(id: string, op: 'pause' | 'resume' | 'discard'): void {
    this.error.set('');
    this.http.post(`${API_BASE_URL}/focus/sessions/${id}/${op}`, {}).subscribe({
      next: () => {
        if (op === 'discard') this.statusMsg.set('Session discarded without logging.');
        this.load();
      },
      error: (err) => this.error.set(err?.error?.detail ?? `Failed to ${op} session.`),
    });
  }

  complete(id: string): void {
    this.error.set('');
    this.http
      .post(`${API_BASE_URL}/focus/sessions/${id}/complete`, {
        adjustedMinutes: this.adjustedMinutes,
        notes: this.completeNotes.trim() || null,
        confirmLongSession: true,
      })
      .subscribe({
        next: () => {
          this.adjustedMinutes = null;
          this.completeNotes = '';
          this.statusMsg.set('Focus session completed and synced to Time Accounting!');
          this.load();
          this.refreshBus.notifyActivityChanged();
        },
        error: (err) => this.error.set(err?.error?.detail ?? 'Failed to complete session.'),
      });
  }

  logQuickInterruption(sessionId: string): void {
    if (!this.interruptionTrigger.trim()) return;
    this.tm
      .logDistraction({
        trigger: this.interruptionTrigger.trim(),
        category: 'interruption',
        focusSessionId: sessionId,
      })
      .subscribe(() => {
        this.interruptionTrigger = '';
        this.statusMsg.set('Interruption recorded.');
      });
  }

  liveElapsedSeconds(s: FocusSessionDto): number {
    let total = s.accumulatedActiveSeconds;
    if (s.status === 'running' && s.lastResumedAtUtc) {
      total += Math.max(0, Math.floor((this.nowMs() - Date.parse(s.lastResumedAtUtc)) / 1000));
    }
    return total;
  }

  liveElapsedFormatted(s: FocusSessionDto): string {
    const total = this.liveElapsedSeconds(s);
    const hrs = Math.floor(total / 3600);
    const mins = Math.floor((total % 3600) / 60);
    const secs = total % 60;
    return hrs > 0
      ? `${String(hrs).padStart(2, '0')}:${String(mins).padStart(2, '0')}:${String(secs).padStart(2, '0')}`
      : `${String(mins).padStart(2, '0')}:${String(secs).padStart(2, '0')}`;
  }

  remainingFormatted(s: FocusSessionDto): string | null {
    if (!s.targetDurationMinutes) return null;
    const rem = Math.max(0, s.targetDurationMinutes * 60 - this.liveElapsedSeconds(s));
    const mins = Math.floor(rem / 60);
    const secs = rem % 60;
    return `${String(mins).padStart(2, '0')}:${String(secs).padStart(2, '0')}`;
  }
}
