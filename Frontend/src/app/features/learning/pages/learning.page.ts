import { HttpClient } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { API_BASE_URL } from '../../../core/config/api.config';

interface SkillDto {
  id: string;
  name: string;
  category: string;
  targetHours: number;
  totalMinutesLogged: number;
}

@Component({
  selector: 'app-learning-page',
  standalone: true,
  imports: [FormsModule],
  template: `
    <div class="max-w-3xl space-y-6">
      <h1 class="text-2xl font-bold">Learning</h1>
      <form (ngSubmit)="createSkill()" class="flex gap-2">
        <input [(ngModel)]="newSkill" name="newSkill" placeholder="Add skill (e.g. System Design)..." required class="flex-1 rounded-lg border px-3 py-2 text-sm bg-transparent" />
        <button type="submit" class="rounded-lg bg-slate-900 dark:bg-slate-100 dark:text-slate-900 text-white px-4 py-2 text-sm">Add</button>
      </form>
      <ul class="space-y-2">
        @for (s of skills(); track s.id) {
          <li class="flex items-center justify-between rounded-lg border border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900 px-4 py-3 text-sm">
            <div>
              <span class="font-medium">{{ s.name }}</span>
              <span class="ml-2 text-xs text-slate-500">{{ (s.totalMinutesLogged / 60).toFixed(1) }}h / {{ s.targetHours }}h</span>
            </div>
            <button (click)="logSession(s)" class="rounded border px-2.5 py-1 text-xs">+60m Session</button>
          </li>
        }
      </ul>
    </div>
  `,
})
export class LearningPage implements OnInit {
  private readonly http = inject(HttpClient);
  readonly skills = signal<SkillDto[]>([]);
  newSkill = '';

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.http.get<SkillDto[]>(`${API_BASE_URL}/learning/skills`).subscribe((res) => this.skills.set(res));
  }

  createSkill(): void {
    if (!this.newSkill.trim()) return;
    this.http.post<SkillDto>(`${API_BASE_URL}/learning/skills`, { name: this.newSkill.trim() }).subscribe(() => {
      this.newSkill = '';
      this.load();
    });
  }

  logSession(s: SkillDto): void {
    this.http
      .post(`${API_BASE_URL}/learning/skills/${s.id}/sessions`, { topic: 'Practice', durationMinutes: 60 })
      .subscribe(() => this.load());
  }
}
