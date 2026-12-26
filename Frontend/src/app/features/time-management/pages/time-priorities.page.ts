import { HttpClient } from '@angular/common/http';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { API_BASE_URL } from '../../../core/config/api.config';
import { TmNavComponent } from '../components/tm-nav/tm-nav.component';

interface CanonicalTaskDto {
  id: string;
  title: string;
  lifeArea: string;
  priority: 'low' | 'medium' | 'high';
  status: string;
  dueDate?: string | null;
  estimatedMinutes?: number | null;
  version: number;
}

@Component({
  selector: 'app-time-priorities-page',
  standalone: true,
  imports: [FormsModule, RouterLink, TmNavComponent],
  templateUrl: './time-priorities.page.html',
  styleUrl: './time-priorities.page.scss',
})
export class TimePrioritiesPage implements OnInit {
  private readonly http = inject(HttpClient);
  readonly tasks = signal<CanonicalTaskDto[]>([]);
  readonly statusMsg = signal('');
  readonly today = new Date().toISOString().slice(0, 10);

  readonly openTasks = computed(() =>
    this.tasks().filter((t) => t.status !== 'completed' && t.status !== 'archived')
  );

  readonly topPriorities = computed(() =>
    this.openTasks()
      .filter((t) => t.priority === 'high' || t.dueDate === this.today)
      .slice(0, 3)
  );

  readonly quadrantDoNow = computed(() =>
    this.openTasks().filter((t) => t.priority === 'high' && t.dueDate && t.dueDate <= this.today)
  );

  readonly quadrantSchedule = computed(() =>
    this.openTasks().filter((t) => t.priority === 'high' && (!t.dueDate || t.dueDate > this.today))
  );

  readonly quadrantBatch = computed(() =>
    this.openTasks().filter((t) => t.priority !== 'high' && t.dueDate && t.dueDate <= this.today)
  );

  readonly quadrantBacklog = computed(() =>
    this.openTasks().filter((t) => t.priority !== 'high' && (!t.dueDate || t.dueDate > this.today))
  );

  readonly totalPlannedEffortMinutes = computed(() =>
    this.topPriorities().reduce((acc, t) => acc + (t.estimatedMinutes ?? 0), 0)
  );

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.http.get<CanonicalTaskDto[]>(`${API_BASE_URL}/tasks`).subscribe((res) => this.tasks.set(res));
  }

  updatePriority(task: CanonicalTaskDto, priority: string): void {
    this.http
      .patch(`${API_BASE_URL}/tasks/${task.id}`, { priority, expectedVersion: task.version })
      .subscribe(() => {
        this.statusMsg.set(`Updated priority for "${task.title}".`);
        this.load();
      });
  }

  updateEstimate(task: CanonicalTaskDto, estimatedMinutes: number): void {
    if (!estimatedMinutes || estimatedMinutes < 1) return;
    this.http
      .patch(`${API_BASE_URL}/tasks/${task.id}`, { estimatedMinutes, expectedVersion: task.version })
      .subscribe(() => {
        this.statusMsg.set(`Updated estimate for "${task.title}" to ${estimatedMinutes}m.`);
        this.load();
      });
  }

  completeTask(task: CanonicalTaskDto): void {
    this.http
      .post(`${API_BASE_URL}/tasks/${task.id}/complete?expectedVersion=${task.version}`, {})
      .subscribe(() => {
        this.statusMsg.set(`Completed "${task.title}".`);
        this.load();
      });
  }
}
