import { HttpClient } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { API_BASE_URL } from '../../../core/config/api.config';

interface ProjectDto {
  id: string;
  name: string;
  status: string;
  dailyTargetMinutes: number;
}

@Component({
  selector: 'app-projects-page',
  standalone: true,
  imports: [FormsModule],
  template: `
    <div class="max-w-3xl space-y-6">
      <h1 class="text-2xl font-bold">Personal Projects</h1>

      <form (ngSubmit)="create()" class="flex gap-2">
        <input
          [(ngModel)]="newName"
          name="newName"
          placeholder="New project name..."
          required
          class="flex-1 rounded-lg border border-slate-300 dark:border-slate-700 bg-transparent px-3 py-2 text-sm"
        />
        <button type="submit" class="rounded-lg bg-slate-900 dark:bg-slate-100 dark:text-slate-900 text-white px-4 py-2 text-sm font-medium">
          Create
        </button>
      </form>

      <ul class="space-y-2">
        @for (p of projects(); track p.id) {
          <li class="rounded-lg border border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900 px-4 py-3 text-sm flex items-center justify-between">
            <div>
              <span class="font-medium">{{ p.name }}</span>
              <span class="ml-2 text-xs text-slate-500">{{ p.status }} · Target {{ p.dailyTargetMinutes }}m/day</span>
            </div>
            <button (click)="logWork(p)" class="rounded border border-slate-300 dark:border-slate-700 px-2.5 py-1 text-xs">
              +30m Work
            </button>
          </li>
        }
      </ul>
    </div>
  `,
})
export class ProjectsPage implements OnInit {
  private readonly http = inject(HttpClient);
  readonly projects = signal<ProjectDto[]>([]);
  newName = '';

  ngOnInit(): void {
    this.http.get<ProjectDto[]>(`${API_BASE_URL}/projects`).subscribe((res) => this.projects.set(res));
  }

  create(): void {
    if (!this.newName.trim()) return;
    this.http.post<ProjectDto>(`${API_BASE_URL}/projects`, { name: this.newName.trim() }).subscribe((p) => {
      this.projects.update((list) => [p, ...list]);
      this.newName = '';
    });
  }

  logWork(p: ProjectDto): void {
    this.http
      .post(`${API_BASE_URL}/projects/${p.id}/work-sessions`, {
        summary: 'Focused project work',
        durationMinutes: 30,
      })
      .subscribe();
  }
}
