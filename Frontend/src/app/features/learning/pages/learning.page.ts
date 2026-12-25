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
  templateUrl: './learning.page.html',
  styleUrl: './learning.page.scss',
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
