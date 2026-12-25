import { HttpClient } from '@angular/common/http';
import { Component, OnDestroy, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { API_BASE_URL } from '../../../core/config/api.config';
import { RefreshBusService } from '../../../core/state/refresh-bus.service';

interface FocusSession {
  id: string;
  title: string;
  mode: string;
  status: string;
  startedAtUtc: string;
  lastResumedAtUtc?: string;
  accumulatedActiveSeconds: number;
}

@Component({
  selector: 'app-focus-page',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './focus.page.html',
  styleUrl: './focus.page.scss',
})
export class FocusPage implements OnInit, OnDestroy {
  private readonly http = inject(HttpClient);
  private readonly refreshBus = inject(RefreshBusService);
  private timerHandle: ReturnType<typeof setInterval> | null = null;

  readonly sessions = signal<FocusSession[]>([]);
  readonly tasks = signal<{ id: string; title: string }[]>([]);
  readonly projects = signal<{ id: string; name: string }[]>([]);
  readonly skills = signal<{ id: string; name: string }[]>([]);
  readonly nowMs = signal(Date.now());

  title = '';
  taskId = '';
  projectId = '';
  skillId = '';

  ngOnInit(): void {
    this.load();
    this.http.get<{ id: string; title: string }[]>(`${API_BASE_URL}/tasks`).subscribe((t) => this.tasks.set(t));
    this.http.get<{ id: string; name: string }[]>(`${API_BASE_URL}/projects`).subscribe((p) => this.projects.set(p));
    this.http.get<{ id: string; name: string }[]>(`${API_BASE_URL}/learning/skills`).subscribe((s) => this.skills.set(s));

    this.timerHandle = setInterval(() => this.nowMs.set(Date.now()), 1000);
  }

  ngOnDestroy(): void {
    if (this.timerHandle) clearInterval(this.timerHandle);
  }

  load(): void {
    this.http.get<FocusSession[]>(`${API_BASE_URL}/focus/sessions`).subscribe((res) => this.sessions.set(res));
  }

  start(): void {
    if (!this.title.trim()) return;
    this.http
      .post(`${API_BASE_URL}/focus/sessions`, {
        title: this.title.trim(),
        taskId: this.taskId || null,
        projectId: this.projectId || null,
        skillId: this.skillId || null,
      })
      .subscribe(() => {
        this.title = '';
        this.load();
      });
  }

  action(id: string, op: 'pause' | 'resume' | 'complete'): void {
    this.http.post(`${API_BASE_URL}/focus/sessions/${id}/${op}`, {}).subscribe(() => {
      this.load();
      if (op === 'complete') this.refreshBus.notifyActivityChanged();
    });
  }

  liveElapsedFormatted(s: FocusSession): string {
    let total = s.accumulatedActiveSeconds;
    if (s.status === 'running' && s.lastResumedAtUtc) {
      const delta = Math.max(0, Math.floor((this.nowMs() - Date.parse(s.lastResumedAtUtc)) / 1000));
      total += delta;
    }
    const mins = Math.floor(total / 60);
    const secs = total % 60;
    return `${String(mins).padStart(2, '0')}:${String(secs).padStart(2, '0')}`;
  }
}
