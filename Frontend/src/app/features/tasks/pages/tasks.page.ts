import { HttpClient } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { API_BASE_URL } from '../../../core/config/api.config';

interface TaskDto {
  id: string;
  title: string;
  lifeArea: string;
  priority: string;
  status: string;
  version: number;
}

@Component({
  selector: 'app-tasks-page',
  standalone: true,
  imports: [FormsModule],
  template: `
    <div class="max-w-3xl space-y-6">
      <h1 class="text-2xl font-bold">Tasks</h1>

      <form (ngSubmit)="create()" class="flex gap-2">
        <input
          [(ngModel)]="newTitle"
          name="newTitle"
          placeholder="Add a task..."
          required
          class="flex-1 rounded-lg border border-slate-300 dark:border-slate-700 bg-transparent px-3 py-2 text-sm"
        />
        <button type="submit" class="rounded-lg bg-slate-900 dark:bg-slate-100 dark:text-slate-900 text-white px-4 py-2 text-sm font-medium">
          Add
        </button>
      </form>

      <ul class="space-y-2">
        @for (t of tasks(); track t.id) {
          <li class="flex items-center justify-between rounded-lg border border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900 px-4 py-3 text-sm">
            <div>
              <span [class.line-through]="t.status === 'completed'" class="font-medium">{{ t.title }}</span>
              <span class="ml-2 text-xs text-slate-500">{{ t.priority }} · {{ t.lifeArea }}</span>
            </div>
            @if (t.status !== 'completed') {
              <button (click)="complete(t)" class="rounded border border-emerald-600 text-emerald-700 dark:text-emerald-400 px-2.5 py-1 text-xs hover:bg-emerald-50 dark:hover:bg-emerald-950/40">
                Complete
              </button>
            } @else {
              <span class="text-xs text-emerald-600 font-medium">Done</span>
            }
          </li>
        }
      </ul>
    </div>
  `,
})
export class TasksPage implements OnInit {
  private readonly http = inject(HttpClient);
  readonly tasks = signal<TaskDto[]>([]);
  newTitle = '';

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.http.get<TaskDto[]>(`${API_BASE_URL}/tasks`).subscribe((res) => this.tasks.set(res));
  }

  create(): void {
    if (!this.newTitle.trim()) return;
    this.http
      .post<TaskDto>(`${API_BASE_URL}/tasks`, { title: this.newTitle.trim() })
      .subscribe((created) => {
        this.tasks.update((list) => [created, ...list]);
        this.newTitle = '';
      });
  }

  complete(t: TaskDto): void {
    this.http
      .post<TaskDto>(`${API_BASE_URL}/tasks/${t.id}/complete?expectedVersion=${t.version}`, {})
      .subscribe((updated) => {
        this.tasks.update((list) => list.map((x) => (x.id === updated.id ? updated : x)));
      });
  }
}
