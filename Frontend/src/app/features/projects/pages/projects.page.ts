import { HttpClient, HttpParams } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { API_BASE_URL } from '../../../core/config/api.config';

interface ProjectDto {
  id: string;
  name: string;
  description?: string | null;
  status: string;
  dailyTargetMinutes: number;
  weeklyTargetMinutes: number;
}

interface ProjectIdeaDto {
  id: string;
  title: string;
  notes?: string | null;
  promotedProjectId?: string | null;
}

@Component({
  selector: 'app-projects-page',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './projects.page.html',
  styleUrl: './projects.page.scss',
})
export class ProjectsPage implements OnInit {
  private readonly http = inject(HttpClient);
  readonly projects = signal<ProjectDto[]>([]);
  readonly ideas = signal<ProjectIdeaDto[]>([]);
  readonly statusFilter = signal('');
  readonly error = signal('');

  newName = '';
  newDescription = '';
  newDailyTarget = 60;

  ideaTitle = '';
  ideaNotes = '';

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    let params = new HttpParams();
    if (this.statusFilter()) params = params.set('status', this.statusFilter());
    this.http.get<ProjectDto[]>(`${API_BASE_URL}/projects`, { params }).subscribe((res) => this.projects.set(res));
    this.http.get<ProjectIdeaDto[]>(`${API_BASE_URL}/projects/ideas`).subscribe((res) => this.ideas.set(res));
  }

  create(): void {
    if (!this.newName.trim()) return;
    this.error.set('');
    this.http
      .post<ProjectDto>(`${API_BASE_URL}/projects`, {
        name: this.newName.trim(),
        description: this.newDescription.trim() || null,
        dailyTargetMinutes: this.newDailyTarget,
        weeklyTargetMinutes: this.newDailyTarget * 5,
      })
      .subscribe({
        next: () => {
          this.newName = '';
          this.newDescription = '';
          this.load();
        },
        error: (err) => this.error.set(err?.error?.detail ?? 'Failed to create project.'),
      });
  }

  updateStatus(projectId: string, status: string): void {
    this.http.patch(`${API_BASE_URL}/projects/${projectId}/status?status=${status}`, {}).subscribe(() => this.load());
  }

  logWork(p: ProjectDto): void {
    this.http
      .post(`${API_BASE_URL}/projects/${p.id}/work-sessions`, {
        summary: 'Focused project work',
        durationMinutes: 30,
      })
      .subscribe(() => this.load());
  }

  addIdea(): void {
    if (!this.ideaTitle.trim()) return;
    this.error.set('');
    this.http
      .post(`${API_BASE_URL}/projects/ideas`, {
        title: this.ideaTitle.trim(),
        notes: this.ideaNotes.trim() || null,
      })
      .subscribe({
        next: () => {
          this.ideaTitle = '';
          this.ideaNotes = '';
          this.load();
        },
        error: (err) => this.error.set(err?.error?.detail ?? 'Failed to save idea.'),
      });
  }

  promoteIdea(ideaId: string): void {
    this.error.set('');
    this.http.post(`${API_BASE_URL}/projects/ideas/${ideaId}/promote`, {}).subscribe({
      next: () => this.load(),
      error: (err) => this.error.set(err?.error?.detail ?? 'Failed to promote idea.'),
    });
  }
}
