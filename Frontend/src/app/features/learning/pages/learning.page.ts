import { HttpClient } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { API_BASE_URL } from '../../../core/config/api.config';

interface SkillDto {
  id: string;
  name: string;
  category: string;
  targetHours: number;
  totalMinutesLogged: number;
}

interface SessionDraft {
  topic: string;
  durationMinutes: number;
}

@Component({
  selector: 'app-learning-page',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './learning.page.html',
  styleUrl: './learning.page.scss',
})
export class LearningPage implements OnInit {
  private readonly http = inject(HttpClient);
  readonly skills = signal<SkillDto[]>([]);
  readonly activeLogSkillId = signal<string | null>(null);
  readonly statusMsg = signal('');
  readonly sessionDrafts: Record<string, SessionDraft> = {};

  newSkill = '';
  newCategory = 'technical';
  newTargetHours = 50;

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.http.get<SkillDto[]>(`${API_BASE_URL}/learning/skills`).subscribe((res) => {
      this.skills.set(res);
      for (const s of res) {
        this.sessionDrafts[s.id] ??= { topic: 'Practice', durationMinutes: 45 };
      }
    });
  }

  createSkill(): void {
    if (!this.newSkill.trim()) return;
    this.http
      .post<SkillDto>(`${API_BASE_URL}/learning/skills`, {
        name: this.newSkill.trim(),
        category: this.newCategory,
        targetHours: this.newTargetHours || 50,
      })
      .subscribe(() => {
        this.newSkill = '';
        this.load();
      });
  }

  toggleLog(skillId: string): void {
    this.sessionDrafts[skillId] ??= { topic: 'Practice', durationMinutes: 45 };
    this.activeLogSkillId.set(this.activeLogSkillId() === skillId ? null : skillId);
  }

  logSession(s: SkillDto): void {
    const draft = this.sessionDrafts[s.id];
    if (!draft || !draft.topic.trim() || draft.durationMinutes < 1) return;
    this.http
      .post(`${API_BASE_URL}/learning/skills/${s.id}/sessions`, {
        topic: draft.topic.trim(),
        durationMinutes: draft.durationMinutes,
      })
      .subscribe(() => {
        this.activeLogSkillId.set(null);
        this.statusMsg.set(`Logged ${draft.durationMinutes}m for ${s.name}.`);
        this.load();
      });
  }

  progressPercent(s: SkillDto): number {
    if (s.targetHours <= 0) return 0;
    return Math.min(100, Math.round((s.totalMinutesLogged / 60 / s.targetHours) * 100));
  }
}
