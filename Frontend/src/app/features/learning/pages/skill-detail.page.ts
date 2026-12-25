import { HttpClient } from '@angular/common/http';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { API_BASE_URL } from '../../../core/config/api.config';

interface SkillDto {
  id: string;
  name: string;
  category: string;
  targetHours: number;
  totalMinutesLogged: number;
}

interface TopicDto {
  id: string;
  title: string;
  orderIndex: number;
  status: string;
}

interface SessionDto {
  id: string;
  topic: string;
  durationMinutes: number;
  occurredAtUtc: string;
}

interface AssessmentDto {
  id: string;
  title: string;
  scorePercent: number;
  assessedAtUtc: string;
}

interface SkillDetailDto {
  skill: SkillDto;
  topics: TopicDto[];
  sessions: SessionDto[];
  assessments: AssessmentDto[];
}

@Component({
  selector: 'app-skill-detail-page',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './skill-detail.page.html',
  styleUrl: './skill-detail.page.scss',
})
export class SkillDetailPage implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly route = inject(ActivatedRoute);

  readonly detail = signal<SkillDetailDto | null>(null);
  readonly activeTab = signal<'roadmap' | 'sessions' | 'assessments'>('roadmap');
  readonly error = signal('');

  readonly topicMasteryPercent = computed(() => {
    const d = this.detail();
    if (!d || d.topics.length === 0) return 0;
    const mastered = d.topics.filter((t) => t.status === 'mastered').length;
    return Math.round((mastered / d.topics.length) * 100);
  });

  readonly timePercent = computed(() => {
    const d = this.detail();
    if (!d || d.skill.targetHours <= 0) return 0;
    return Math.min(100, Math.round((d.skill.totalMinutesLogged / 60 / d.skill.targetHours) * 100));
  });

  readonly statuses = ['pending', 'in_progress', 'practicing', 'mastered', 'revision'];

  topicTitle = '';
  topicOrder = 1;

  sessionTopic = '';
  sessionMinutes = 45;

  assessmentTitle = '';
  assessmentScore = 80;

  ngOnInit(): void {
    this.route.paramMap.subscribe((params) => {
      const id = params.get('skillId');
      if (id) this.load(id);
    });
  }

  load(skillId: string): void {
    this.http.get<SkillDetailDto>(`${API_BASE_URL}/learning/skills/${skillId}`).subscribe({
      next: (res) => {
        this.detail.set(res);
        this.topicOrder = res.topics.length + 1;
      },
      error: () => this.error.set('Could not load skill workspace.'),
    });
  }

  addTopic(): void {
    const d = this.detail();
    if (!d || !this.topicTitle.trim()) return;
    this.error.set('');
    this.http
      .post(`${API_BASE_URL}/learning/skills/${d.skill.id}/topics`, {
        title: this.topicTitle.trim(),
        orderIndex: this.topicOrder,
      })
      .subscribe({
        next: () => {
          this.topicTitle = '';
          this.load(d.skill.id);
        },
        error: (err) => this.error.set(err?.error?.detail ?? 'Failed to add topic.'),
      });
  }

  setTopicStatus(topicId: string, status: string): void {
    const d = this.detail();
    if (!d) return;
    this.http
      .patch(`${API_BASE_URL}/learning/skills/${d.skill.id}/topics/${topicId}`, { status })
      .subscribe({
        next: () => this.load(d.skill.id),
        error: (err) => this.error.set(err?.error?.detail ?? 'Failed to update topic status.'),
      });
  }

  logSession(): void {
    const d = this.detail();
    if (!d || !this.sessionTopic.trim() || this.sessionMinutes < 1) return;
    this.error.set('');
    this.http
      .post(`${API_BASE_URL}/learning/skills/${d.skill.id}/sessions`, {
        topic: this.sessionTopic.trim(),
        durationMinutes: this.sessionMinutes,
      })
      .subscribe({
        next: () => {
          this.sessionTopic = '';
          this.load(d.skill.id);
        },
        error: (err) => this.error.set(err?.error?.detail ?? 'Failed to log session.'),
      });
  }

  addAssessment(): void {
    const d = this.detail();
    if (!d || !this.assessmentTitle.trim()) return;
    this.error.set('');
    this.http
      .post(`${API_BASE_URL}/learning/skills/${d.skill.id}/assessments`, {
        title: this.assessmentTitle.trim(),
        scorePercent: this.assessmentScore,
      })
      .subscribe({
        next: () => {
          this.assessmentTitle = '';
          this.load(d.skill.id);
        },
        error: (err) => this.error.set(err?.error?.detail ?? 'Failed to log assessment.'),
      });
  }
}
