import { HttpClient } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { API_BASE_URL } from '../../../core/config/api.config';

interface ProjectDetailDto {
  project: {
    id: string;
    name: string;
    description?: string;
    status: string;
    dailyTargetMinutes: number;
    weeklyTargetMinutes: number;
  };
  milestones: { id: string; title: string; targetDate?: string; isAccepted: boolean }[];
  workSessions: { id: string; summary: string; durationMinutes: number; occurredAtUtc: string }[];
  deliverables: { id: string; title: string; status: string }[];
  releases: { id: string; versionTag: string; notes?: string; releasedAtUtc: string }[];
  risks: { id: string; description: string; severity: string; status: string }[];
  totalMinutesLogged: number;
}

@Component({
  selector: 'app-project-detail-page',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './project-detail.page.html',
  styleUrl: './project-detail.page.scss',
})
export class ProjectDetailPage implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly route = inject(ActivatedRoute);

  readonly detail = signal<ProjectDetailDto | null>(null);
  readonly activeTab = signal<'overview' | 'milestones' | 'logs' | 'delivery'>('overview');

  milestoneTitle = '';
  workSummary = '';
  workMinutes = 45;
  deliverableTitle = '';
  releaseVersion = '';
  riskDescription = '';

  ngOnInit(): void {
    this.route.paramMap.subscribe((p) => {
      const id = p.get('projectId');
      if (id) this.load(id);
    });
  }

  load(id: string): void {
    this.http.get<ProjectDetailDto>(`${API_BASE_URL}/projects/${id}`).subscribe((res) => this.detail.set(res));
  }

  addMilestone(): void {
    const d = this.detail();
    if (!d || !this.milestoneTitle.trim()) return;
    this.http
      .post(`${API_BASE_URL}/projects/${d.project.id}/milestones`, { title: this.milestoneTitle.trim() })
      .subscribe(() => {
        this.milestoneTitle = '';
        this.load(d.project.id);
      });
  }

  logWork(): void {
    const d = this.detail();
    if (!d || !this.workSummary.trim()) return;
    this.http
      .post(`${API_BASE_URL}/projects/${d.project.id}/work-sessions`, {
        summary: this.workSummary.trim(),
        durationMinutes: this.workMinutes,
      })
      .subscribe(() => {
        this.workSummary = '';
        this.load(d.project.id);
      });
  }

  addDeliverable(): void {
    const d = this.detail();
    if (!d || !this.deliverableTitle.trim()) return;
    this.http
      .post(`${API_BASE_URL}/projects/${d.project.id}/deliverables`, { title: this.deliverableTitle.trim() })
      .subscribe(() => {
        this.deliverableTitle = '';
        this.load(d.project.id);
      });
  }

  addRelease(): void {
    const d = this.detail();
    if (!d || !this.releaseVersion.trim()) return;
    this.http
      .post(`${API_BASE_URL}/projects/${d.project.id}/releases`, { versionTag: this.releaseVersion.trim() })
      .subscribe(() => {
        this.releaseVersion = '';
        this.load(d.project.id);
      });
  }

  addRisk(): void {
    const d = this.detail();
    if (!d || !this.riskDescription.trim()) return;
    this.http
      .post(`${API_BASE_URL}/projects/${d.project.id}/risks`, { description: this.riskDescription.trim() })
      .subscribe(() => {
        this.riskDescription = '';
        this.load(d.project.id);
      });
  }
}
