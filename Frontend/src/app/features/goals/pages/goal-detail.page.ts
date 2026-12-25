import { HttpClient } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { API_BASE_URL } from '../../../core/config/api.config';
import { RefreshBusService } from '../../../core/state/refresh-bus.service';
import { SelectedDateService } from '../../../core/state/selected-date.service';

interface MilestoneDto {
  id: string;
  goalId: string;
  title: string;
  dueDate?: string;
  isCompleted: boolean;
}

interface SubGoalDto {
  id: string;
  title: string;
  status: string;
  progressPercent: number;
}

interface LinkedTaskDto {
  id: string;
  title: string;
  priority: string;
  status: string;
  dueDate?: string;
  isRecurring: boolean;
  recurrenceRule?: string;
  version: number;
}

interface LinkedHabitDto {
  id: string;
  name: string;
  targetValue: number;
  unit: string;
  currentStreak: number;
  loggedValue: number;
  isRestDay: boolean;
  status: string;
}

interface GoalDetailDto {
  goal: {
    id: string;
    parentGoalId?: string;
    title: string;
    description?: string;
    lifeArea: string;
    horizon: string;
    status: string;
    targetDate?: string;
    progressPercent: number;
  };
  milestones: MilestoneDto[];
  subGoals: SubGoalDto[];
  linkedTasks: LinkedTaskDto[];
  linkedHabits: LinkedHabitDto[];
}

@Component({
  selector: 'app-goal-detail-page',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './goal-detail.page.html',
  styleUrl: './goal-detail.page.scss',
})
export class GoalDetailPage implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly route = inject(ActivatedRoute);
  private readonly refreshBus = inject(RefreshBusService);
  readonly selectedDate = inject(SelectedDateService);

  readonly detail = signal<GoalDetailDto | null>(null);

  milestoneTitle = '';
  milestoneDueDate = '';

  subGoalTitle = '';

  taskTitle = '';
  taskPriority = 'medium';
  taskDueDate = this.selectedDate.date();
  taskRecurrence = '';

  habitName = '';

  ngOnInit(): void {
    this.route.paramMap.subscribe((p) => {
      const id = p.get('goalId');
      if (id) this.load(id);
    });
  }

  load(id: string): void {
    this.http.get<GoalDetailDto>(`${API_BASE_URL}/goals/${id}`).subscribe((res) => this.detail.set(res));
  }

  addMilestone(): void {
    const d = this.detail();
    if (!d || !this.milestoneTitle.trim()) return;
    this.http
      .post(`${API_BASE_URL}/goals/${d.goal.id}/milestones`, {
        title: this.milestoneTitle.trim(),
        dueDate: this.milestoneDueDate || null,
      })
      .subscribe(() => {
        this.milestoneTitle = '';
        this.milestoneDueDate = '';
        this.load(d.goal.id);
      });
  }

  toggleMilestone(m: MilestoneDto): void {
    this.http
      .post(`${API_BASE_URL}/goals/${m.goalId}/milestones/${m.id}/toggle`, {})
      .subscribe(() => this.load(m.goalId));
  }

  addSubGoal(): void {
    const d = this.detail();
    if (!d || !this.subGoalTitle.trim()) return;
    this.http
      .post(`${API_BASE_URL}/goals`, {
        title: this.subGoalTitle.trim(),
        lifeArea: d.goal.lifeArea,
        horizon: 'quarterly',
        parentGoalId: d.goal.id,
      })
      .subscribe(() => {
        this.subGoalTitle = '';
        this.load(d.goal.id);
      });
  }

  addLinkedTask(): void {
    const d = this.detail();
    if (!d || !this.taskTitle.trim()) return;
    this.http
      .post(`${API_BASE_URL}/tasks`, {
        title: this.taskTitle.trim(),
        priority: this.taskPriority,
        dueDate: this.taskDueDate || null,
        lifeArea: d.goal.lifeArea,
        goalId: d.goal.id,
        isRecurring: !!this.taskRecurrence,
        recurrenceRule: this.taskRecurrence || null,
      })
      .subscribe(() => {
        this.taskTitle = '';
        this.taskRecurrence = '';
        this.refreshBus.notifyActivityChanged();
        this.load(d.goal.id);
      });
  }

  updateTaskStatus(t: LinkedTaskDto, status: string): void {
    const d = this.detail();
    if (!d) return;
    this.http
      .patch(`${API_BASE_URL}/tasks/${t.id}/status?status=${status}&expectedVersion=${t.version}`, {})
      .subscribe(() => {
        this.refreshBus.notifyActivityChanged();
        this.load(d.goal.id);
      });
  }

  addLinkedHabit(): void {
    const d = this.detail();
    if (!d || !this.habitName.trim()) return;
    this.http
      .post(`${API_BASE_URL}/habits`, {
        name: this.habitName.trim(),
        lifeArea: d.goal.lifeArea,
        goalId: d.goal.id,
      })
      .subscribe(() => {
        this.habitName = '';
        this.load(d.goal.id);
      });
  }

  checkInHabit(h: LinkedHabitDto, isRestDay = false): void {
    const d = this.detail();
    if (!d) return;
    this.http
      .post(`${API_BASE_URL}/habits/${h.id}/logs`, {
        localDate: this.selectedDate.date(),
        value: isRestDay ? 0 : h.targetValue,
        isRestDay,
      })
      .subscribe(() => {
        this.refreshBus.notifyActivityChanged();
        this.load(d.goal.id);
      });
  }

  completedMilestonesCount(milestones: MilestoneDto[]): number {
    return milestones.filter((m) => m.isCompleted).length;
  }
}
