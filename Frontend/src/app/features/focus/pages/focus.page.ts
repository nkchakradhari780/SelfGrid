import { HttpClient } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { API_BASE_URL } from '../../../core/config/api.config';

interface FocusSession {
  id: string;
  title: string;
  status: string;
  accumulatedActiveSeconds: number;
}

@Component({
  selector: 'app-focus-page',
  standalone: true,
  imports: [FormsModule],
  template: `
    <div class="max-w-3xl space-y-6">
      <h1 class="text-2xl font-bold">Focus Timer</h1>
      <form (ngSubmit)="start()" class="flex gap-2">
        <input [(ngModel)]="title" name="title" placeholder="What are you focusing on?" required class="flex-1 rounded-lg border px-3 py-2 text-sm bg-transparent" />
        <button type="submit" class="rounded-lg bg-slate-900 dark:bg-slate-100 dark:text-slate-900 text-white px-4 py-2 text-sm">Start</button>
      </form>
      <ul class="space-y-2">
        @for (s of sessions(); track s.id) {
          <li class="flex items-center justify-between rounded-lg border border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900 px-4 py-3 text-sm">
            <div>
              <span class="font-medium">{{ s.title }}</span>
              <span class="ml-2 text-xs text-slate-500">{{ s.status }} · {{ s.accumulatedActiveSeconds }}s</span>
            </div>
            <div class="flex gap-1.5">
              @if (s.status === 'running') {
                <button (click)="action(s.id, 'pause')" class="rounded border px-2 py-1 text-xs">Pause</button>
              }
              @if (s.status === 'paused') {
                <button (click)="action(s.id, 'resume')" class="rounded border px-2 py-1 text-xs">Resume</button>
              }
              @if (s.status !== 'completed') {
                <button (click)="action(s.id, 'complete')" class="rounded border border-emerald-600 text-emerald-600 px-2 py-1 text-xs">Complete</button>
              }
            </div>
          </li>
        }
      </ul>
    </div>
  `,
})
export class FocusPage implements OnInit {
  private readonly http = inject(HttpClient);
  readonly sessions = signal<FocusSession[]>([]);
  title = '';

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.http.get<FocusSession[]>(`${API_BASE_URL}/focus/sessions`).subscribe((res) => this.sessions.set(res));
  }

  start(): void {
    if (!this.title.trim()) return;
    this.http.post(`${API_BASE_URL}/focus/sessions`, { title: this.title.trim() }).subscribe(() => {
      this.title = '';
      this.load();
    });
  }

  action(id: string, op: 'pause' | 'resume' | 'complete'): void {
    this.http.post(`${API_BASE_URL}/focus/sessions/${id}/${op}`, {}).subscribe(() => this.load());
  }
}
