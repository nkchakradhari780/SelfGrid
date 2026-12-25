import { HttpClient } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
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
  imports: [FormsModule, RouterLink],
  templateUrl: './projects.page.html',
  styleUrl: './projects.page.scss',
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
