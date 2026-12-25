import { HttpClient } from '@angular/common/http';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { API_BASE_URL } from '../../../core/config/api.config';
import { RefreshBusService } from '../../../core/state/refresh-bus.service';
import { SelectedDateService } from '../../../core/state/selected-date.service';

interface TaskDto {
  id: string;
  goalId?: string;
  projectId?: string;
  title: string;
  description?: string;
  lifeArea: string;
  priority: string;
  status: string;
  dueDate?: string;
  estimatedMinutes?: number;
  isRecurring?: boolean;
  recurrenceRule?: string;
  version: number;
}

interface ChecklistItemDto {
  id: string;
  text: string;
  isDone: boolean;
  orderIndex: number;
}

interface TaskDetailDto {
  task: TaskDto;
  checklist: ChecklistItemDto[];
}

@Component({
  selector: 'app-tasks-page',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './tasks.page.html',
  styleUrl: './tasks.page.scss',
})
export class TasksPage implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);
  private readonly refreshBus = inject(RefreshBusService);
  private readonly selectedDate = inject(SelectedDateService);

  readonly tasks = signal<TaskDto[]>([]);
  readonly goals = signal<{ id: string; title: string }[]>([]);
  readonly projects = signal<{ id: string; name: string }[]>([]);
  readonly loading = signal(true);
  readonly error = signal<string | null>(null);

  readonly viewMode = signal<'list' | 'board'>('list');
  readonly searchQuery = signal('');
  readonly priorityFilter = signal('');

  readonly selectedDetail = signal<TaskDetailDto | null>(null);
  readonly drawerSaving = signal(false);

  newTitle = '';
  newPriority = 'medium';
  newDueDate = this.selectedDate.date();
  newEstimatedMinutes: number | null = 30;
  newGoalId = '';
  newRecurrenceRule = '';
  newChecklistText = '';

  editTitle = '';
  editDescription = '';
  editPriority = 'medium';
  editDueDate = '';
  editEstimatedMinutes: number | null = null;
  editLifeArea = 'productivity';
  editGoalId = '';
  editProjectId = '';

  readonly filteredTasks = computed(() => {
    const q = this.searchQuery().trim().toLowerCase();
    const prio = this.priorityFilter();
    return this.tasks().filter((t) => {
      if (prio && t.priority !== prio) return false;
      if (q && !t.title.toLowerCase().includes(q)) return false;
      return true;
    });
  });

  readonly overdueTasks = computed(() => {
    const today = this.selectedDate.date();
    return this.filteredTasks().filter(
      (t) => t.status !== 'completed' && !!t.dueDate && t.dueDate < today
    );
  });

  readonly todayTasks = computed(() => {
    const today = this.selectedDate.date();
    return this.filteredTasks().filter(
      (t) => t.status !== 'completed' && t.dueDate === today
    );
  });

  readonly upcomingTasks = computed(() => {
    const today = this.selectedDate.date();
    return this.filteredTasks().filter(
      (t) => t.status !== 'completed' && !!t.dueDate && t.dueDate > today
    );
  });

  readonly undatedTasks = computed(() =>
    this.filteredTasks().filter((t) => t.status !== 'completed' && !t.dueDate)
  );

  readonly completedTasks = computed(() =>
    this.filteredTasks().filter((t) => t.status === 'completed')
  );

  readonly todoColumn = computed(() =>
    this.filteredTasks().filter((t) => t.status === 'todo')
  );

  readonly inProgressColumn = computed(() =>
    this.filteredTasks().filter((t) => t.status === 'in_progress')
  );

  ngOnInit(): void {
    this.load();
    this.http.get<{ id: string; title: string }[]>(`${API_BASE_URL}/goals`).subscribe({
      next: (g) => this.goals.set(g),
    });
    this.http.get<{ id: string; name: string }[]>(`${API_BASE_URL}/projects`).subscribe({
      next: (p) => this.projects.set(p),
    });
  }

  load(): void {
    this.loading.set(true);
    this.error.set(null);
    this.http.get<TaskDto[]>(`${API_BASE_URL}/tasks`).subscribe({
      next: (res) => {
        this.tasks.set(res);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Could not load tasks.');
        this.loading.set(false);
      },
    });
  }

  create(): void {
    if (!this.newTitle.trim()) return;
    this.http
      .post<TaskDto>(`${API_BASE_URL}/tasks`, {
        title: this.newTitle.trim(),
        priority: this.newPriority,
        dueDate: this.newDueDate || null,
        estimatedMinutes: this.newEstimatedMinutes,
        goalId: this.newGoalId || null,
        isRecurring: !!this.newRecurrenceRule,
        recurrenceRule: this.newRecurrenceRule || null,
      })
      .subscribe((created) => {
        this.tasks.update((list) => [created, ...list]);
        this.newTitle = '';
        this.newRecurrenceRule = '';
        this.refreshBus.notifyActivityChanged();
      });
  }

  updateStatus(t: TaskDto, status: string): void {
    this.http
      .patch<TaskDto>(`${API_BASE_URL}/tasks/${t.id}/status?status=${status}&expectedVersion=${t.version}`, {})
      .subscribe({
        next: (updated) => {
          this.load();
          const detail = this.selectedDetail();
          if (detail && detail.task.id === updated.id) {
            this.selectedDetail.set({ ...detail, task: updated });
          }
          this.refreshBus.notifyActivityChanged();
        },
        error: () => this.load(),
      });
  }

  openDetail(t: TaskDto): void {
    this.http.get<TaskDetailDto>(`${API_BASE_URL}/tasks/${t.id}`).subscribe((detail) => {
      this.selectedDetail.set(detail);
      this.editTitle = detail.task.title;
      this.editDescription = detail.task.description ?? '';
      this.editPriority = detail.task.priority;
      this.editDueDate = detail.task.dueDate ?? '';
      this.editEstimatedMinutes = detail.task.estimatedMinutes ?? null;
      this.editLifeArea = detail.task.lifeArea;
      this.editGoalId = detail.task.goalId ?? '';
      this.editProjectId = detail.task.projectId ?? '';
    });
  }

  saveDetail(): void {
    const detail = this.selectedDetail();
    if (!detail || !this.editTitle.trim()) return;
    this.drawerSaving.set(true);

    this.http
      .patch<TaskDto>(`${API_BASE_URL}/tasks/${detail.task.id}`, {
        title: this.editTitle.trim(),
        description: this.editDescription.trim(),
        priority: this.editPriority,
        dueDate: this.editDueDate || null,
        clearDueDate: !this.editDueDate,
        estimatedMinutes: this.editEstimatedMinutes,
        lifeArea: this.editLifeArea,
        goalId: this.editGoalId || null,
        projectId: this.editProjectId || null,
        expectedVersion: detail.task.version,
      })
      .subscribe({
        next: (updated) => {
          this.drawerSaving.set(false);
          this.tasks.update((list) => list.map((x) => (x.id === updated.id ? updated : x)));
          this.selectedDetail.set({ ...detail, task: updated });
          this.refreshBus.notifyActivityChanged();
        },
        error: () => {
          this.drawerSaving.set(false);
          this.load();
        },
      });
  }

  addChecklistItem(): void {
    const detail = this.selectedDetail();
    if (!detail || !this.newChecklistText.trim()) return;
    this.http
      .post<ChecklistItemDto>(`${API_BASE_URL}/tasks/${detail.task.id}/checklist`, {
        text: this.newChecklistText.trim(),
      })
      .subscribe((item) => {
        this.newChecklistText = '';
        this.selectedDetail.set({ ...detail, checklist: [...detail.checklist, item] });
      });
  }

  toggleChecklistItem(item: ChecklistItemDto): void {
    const detail = this.selectedDetail();
    if (!detail) return;
    this.http
      .patch<ChecklistItemDto>(
        `${API_BASE_URL}/tasks/${detail.task.id}/checklist/${item.id}/toggle`,
        {}
      )
      .subscribe((updated) => {
        this.selectedDetail.set({
          ...detail,
          checklist: detail.checklist.map((c) => (c.id === updated.id ? updated : c)),
        });
      });
  }

  startFocusForTask(t: TaskDto): void {
    this.http
      .post(`${API_BASE_URL}/focus/sessions`, { title: t.title, lifeArea: t.lifeArea })
      .subscribe(() => void this.router.navigate(['/focus']));
  }
}
