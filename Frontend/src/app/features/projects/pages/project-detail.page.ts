import { HttpClient } from '@angular/common/http';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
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

interface LinkedTaskDto {
  id: string;
  projectId?: string | null;
  title: string;
  priority: string;
  status: string;
  dueDate?: string | null;
  estimatedMinutes?: number | null;
  version: number;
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
  readonly linkedTasks = signal<LinkedTaskDto[]>([]);
  readonly activeTab = signal<'overview' | 'tasks' | 'milestones' | 'logs' | 'delivery'>('overview');
  readonly milestoneProgress = computed(() => {
    const d = this.detail();
    if (!d || d.milestones.length === 0) return 0;
    const accepted = d.milestones.filter((m) => m.isAccepted).length;
    return Math.round((accepted / d.milestones.length) * 100);
  });

  taskTitle = '';
  taskPriority = 'medium';
  taskDueDate = '';
  taskMinutes = 30;

  milestoneTitle = '';
  milestoneDate = '';
  workSummary = '';
  workMinutes = 45;
  workTaskId = '';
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
    this.http.get<LinkedTaskDto[]>(`${API_BASE_URL}/tasks`).subscribe((tasks) => {
      this.linkedTasks.set(tasks.filter((t) => t.projectId === id));
    });
  }

  addLinkedTask(): void {
    const d = this.detail();
    if (!d || !this.taskTitle.trim()) return;
    this.http
      .post(`${API_BASE_URL}/tasks`, {
        title: this.taskTitle.trim(),
        projectId: d.project.id,
        lifeArea: 'work',
        priority: this.taskPriority,
        dueDate: this.taskDueDate || null,
        estimatedMinutes: this.taskMinutes || 30,
      })
      .subscribe(() => {
        this.taskTitle = '';
        this.taskDueDate = '';
        this.load(d.project.id);
      });
  }

  toggleTaskComplete(task: LinkedTaskDto): void {
    const d = this.detail();
    if (!d) return;
    const endpoint = task.status === 'completed' ? 'reopen' : 'complete';
    this.http
      .post(`${API_BASE_URL}/tasks/${task.id}/${endpoint}?expectedVersion=${task.version}`, {})
      .subscribe(() => this.load(d.project.id));
  }

  addMilestone(): void {
    const d = this.detail();
    if (!d || !this.milestoneTitle.trim()) return;
    this.http
      .post(`${API_BASE_URL}/projects/${d.project.id}/milestones`, {
        title: this.milestoneTitle.trim(),
        targetDate: this.milestoneDate || null,
      })
      .subscribe(() => {
        this.milestoneTitle = '';
        this.milestoneDate = '';
        this.load(d.project.id);
      });
  }

  acceptMilestone(milestoneId: string): void {
    const d = this.detail();
    if (!d) return;
    this.http
      .post(`${API_BASE_URL}/projects/${d.project.id}/milestones/${milestoneId}/accept`, {})
      .subscribe(() => this.load(d.project.id));
  }

  logWork(): void {
    const d = this.detail();
    if (!d || !this.workSummary.trim()) return;
    this.http
      .post(`${API_BASE_URL}/projects/${d.project.id}/work-sessions`, {
        summary: this.workSummary.trim(),
        durationMinutes: this.workMinutes,
        linkedTaskId: this.workTaskId || null,
      })
      .subscribe(() => {
        this.workSummary = '';
        this.workTaskId = '';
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
