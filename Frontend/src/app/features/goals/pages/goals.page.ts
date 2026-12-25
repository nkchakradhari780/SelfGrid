import { HttpClient } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { API_BASE_URL } from '../../../core/config/api.config';

interface GoalDto {
  id: string;
  title: string;
  lifeArea: string;
  horizon: string;
  progressPercent: number;
}

@Component({
  selector: 'app-goals-page',
  standalone: true,
  imports: [FormsModule],
  template: `
    <div class="max-w-3xl space-y-6">
      <h1 class="text-2xl font-bold">Goals</h1>

      <form (ngSubmit)="create()" class="flex gap-2">
        <input
          [(ngModel)]="newTitle"
          name="newTitle"
          placeholder="New goal..."
          required
          class="flex-1 rounded-lg border border-slate-300 dark:border-slate-700 bg-transparent px-3 py-2 text-sm"
        />
        <button type="submit" class="rounded-lg bg-slate-900 dark:bg-slate-100 dark:text-slate-900 text-white px-4 py-2 text-sm font-medium">
          Add
        </button>
      </form>

      <ul class="space-y-2">
        @for (g of goals(); track g.id) {
          <li class="rounded-lg border border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900 px-4 py-3 text-sm flex items-center justify-between">
            <div>
              <span class="font-medium">{{ g.title }}</span>
              <span class="ml-2 text-xs text-slate-500">{{ g.horizon }} · {{ g.lifeArea }}</span>
            </div>
            <span class="text-xs font-semibold">{{ g.progressPercent }}%</span>
          </li>
        }
      </ul>
    </div>
  `,
})
export class GoalsPage implements OnInit {
  private readonly http = inject(HttpClient);
  readonly goals = signal<GoalDto[]>([]);
  newTitle = '';

  ngOnInit(): void {
    this.http.get<GoalDto[]>(`${API_BASE_URL}/goals`).subscribe((res) => this.goals.set(res));
  }

  create(): void {
    if (!this.newTitle.trim()) return;
    this.http.post<GoalDto>(`${API_BASE_URL}/goals`, { title: this.newTitle.trim() }).subscribe((g) => {
      this.goals.update((list) => [g, ...list]);
      this.newTitle = '';
    });
  }
}
