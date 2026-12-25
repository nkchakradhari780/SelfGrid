import { HttpClient } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { API_BASE_URL } from '../../../core/config/api.config';

interface HabitDto {
  id: string;
  name: string;
  currentStreak: number;
  longestStreak: number;
}

@Component({
  selector: 'app-habits-page',
  standalone: true,
  imports: [FormsModule],
  template: `
    <div class="max-w-3xl space-y-6">
      <h1 class="text-2xl font-bold">Habits</h1>

      <form (ngSubmit)="create()" class="flex gap-2">
        <input
          [(ngModel)]="newName"
          name="newName"
          placeholder="New daily habit..."
          required
          class="flex-1 rounded-lg border border-slate-300 dark:border-slate-700 bg-transparent px-3 py-2 text-sm"
        />
        <button type="submit" class="rounded-lg bg-slate-900 dark:bg-slate-100 dark:text-slate-900 text-white px-4 py-2 text-sm font-medium">
          Add
        </button>
      </form>

      <ul class="space-y-2">
        @for (h of habits(); track h.id) {
          <li class="flex items-center justify-between rounded-lg border border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900 px-4 py-3 text-sm">
            <div>
              <span class="font-medium">{{ h.name }}</span>
              <span class="ml-2 text-xs text-slate-500">Streak: {{ h.currentStreak }}d (Best {{ h.longestStreak }}d)</span>
            </div>
            <button (click)="logToday(h)" class="rounded border border-emerald-600 text-emerald-700 dark:text-emerald-400 px-2.5 py-1 text-xs">
              Log Today
            </button>
          </li>
        }
      </ul>
    </div>
  `,
})
export class HabitsPage implements OnInit {
  private readonly http = inject(HttpClient);
  readonly habits = signal<HabitDto[]>([]);
  newName = '';

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.http.get<HabitDto[]>(`${API_BASE_URL}/habits`).subscribe((res) => this.habits.set(res));
  }

  create(): void {
    if (!this.newName.trim()) return;
    this.http.post<HabitDto>(`${API_BASE_URL}/habits`, { name: this.newName.trim() }).subscribe((h) => {
      this.habits.update((list) => [...list, h]);
      this.newName = '';
    });
  }

  logToday(h: HabitDto): void {
    const today = new Date().toISOString().slice(0, 10);
    this.http
      .post(`${API_BASE_URL}/habits/${h.id}/logs`, { localDate: today, value: 1 })
      .subscribe(() => this.load());
  }
}
