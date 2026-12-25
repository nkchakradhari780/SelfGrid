import { HttpClient, HttpParams } from '@angular/common/http';
import { Component, OnDestroy, OnInit, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { API_BASE_URL } from '../../../core/config/api.config';

interface PracticeSessionDto {
  id: string;
  practiceType: string;
  topic: string;
  durationMinutes: number;
  selfRating?: number | null;
  notes?: string | null;
  occurredAtUtc: string;
}

interface ProDevSummaryDto {
  date: string;
  todayMinutes: number;
  weeklyMinutes: number;
  configuredDailyTargetMinutes?: number | null;
  averageSelfRating?: number | null;
  totalSessions: number;
}

interface VocabCardDto {
  id: string;
  title: string;
  content: string;
  tagsCsv?: string;
}

@Component({
  selector: 'app-pro-dev-page',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './pro-dev.page.html',
  styleUrl: './pro-dev.page.scss',
})
export class ProDevPage implements OnInit, OnDestroy {
  private readonly http = inject(HttpClient);
  readonly sessions = signal<PracticeSessionDto[]>([]);
  readonly summary = signal<ProDevSummaryDto | null>(null);
  readonly vocabCards = signal<VocabCardDto[]>([]);
  readonly revealedIds = signal<Record<string, boolean>>({});
  readonly activeTab = signal<'practice' | 'interview' | 'vocabulary'>('practice');
  readonly statusMsg = signal('');
  readonly error = signal('');

  readonly scale = [1, 2, 3, 4, 5];

  practiceType = 'communication';
  topic = '';
  durationMinutes = 30;
  selfRating: number | null = 4;
  notes = '';
  filterType = '';

  dailyTargetInput = 30;

  readonly interviewPrompts = [
    'Walk through a challenging production bug you debugged end-to-end (situation, root cause, fix, prevention).',
    'Explain how you design an idempotent API for high-traffic writes and handle retries safely.',
    'Describe a technical disagreement with a teammate and how you reached an objective decision.',
    'Summarize a recent architecture decision in 2 minutes for a non-technical stakeholder.',
  ];
  selectedPrompt = this.interviewPrompts[0];
  interviewAnswer = '';
  interviewRating: number | null = 4;
  readonly timerRunning = signal(false);
  readonly timerSeconds = signal(0);
  private timerHandle: ReturnType<typeof setInterval> | null = null;

  vocabTerm = '';
  vocabMeaning = '';

  readonly dailyProgressPercent = computed(() => {
    const s = this.summary();
    if (!s) return 0;
    const target = s.configuredDailyTargetMinutes ?? 30;
    return target > 0 ? Math.min(100, Math.round((s.todayMinutes / target) * 100)) : 0;
  });

  ngOnInit(): void {
    this.load();
  }

  ngOnDestroy(): void {
    this.stopTimer();
  }

  load(): void {
    const today = new Date().toISOString().slice(0, 10);
    let params = new HttpParams();
    if (this.filterType) params = params.set('practiceType', this.filterType);

    this.http
      .get<PracticeSessionDto[]>(`${API_BASE_URL}/professional-development/sessions`, { params })
      .subscribe((res) => this.sessions.set(res));

    this.http
      .get<ProDevSummaryDto>(`${API_BASE_URL}/professional-development/summary?date=${today}`)
      .subscribe((res) => {
        this.summary.set(res);
        if (res.configuredDailyTargetMinutes) {
          this.dailyTargetInput = res.configuredDailyTargetMinutes;
        }
      });

    this.http
      .get<VocabCardDto[]>(`${API_BASE_URL}/knowledge/notes?q=vocabulary`)
      .subscribe((res) => this.vocabCards.set(res));
  }

  saveDailyTarget(): void {
    if (this.dailyTargetInput < 1) return;
    this.error.set('');
    this.http
      .post(`${API_BASE_URL}/targets`, {
        lifeArea: 'communication',
        metricKey: 'daily_practice_minutes',
        targetValue: this.dailyTargetInput,
        unit: 'minutes',
        effectiveFrom: new Date().toISOString().slice(0, 10),
      })
      .subscribe({
        next: () => {
          this.statusMsg.set(`Daily practice target set to ${this.dailyTargetInput} min.`);
          this.load();
        },
        error: (err) => this.error.set(err?.error?.detail ?? 'Failed to save target.'),
      });
  }

  log(): void {
    if (!this.topic.trim() || this.durationMinutes < 1) return;
    this.error.set('');
    this.statusMsg.set('');
    this.http
      .post(`${API_BASE_URL}/professional-development/sessions`, {
        practiceType: this.practiceType,
        topic: this.topic.trim(),
        durationMinutes: this.durationMinutes,
        selfRating: this.selfRating,
        notes: this.notes.trim() || null,
      })
      .subscribe({
        next: () => {
          this.topic = '';
          this.notes = '';
          this.statusMsg.set('Practice session logged (+20 XP).');
          this.load();
        },
        error: (err) => this.error.set(err?.error?.detail ?? 'Failed to log practice.'),
      });
  }

  startTimer(): void {
    if (this.timerRunning()) return;
    this.timerRunning.set(true);
    this.timerHandle = setInterval(() => this.timerSeconds.update((s) => s + 1), 1000);
  }

  stopTimer(): void {
    if (this.timerHandle) {
      clearInterval(this.timerHandle);
      this.timerHandle = null;
    }
    this.timerRunning.set(false);
  }

  formatTimer(totalSec: number): string {
    const m = String(Math.floor(totalSec / 60)).padStart(2, '0');
    const s = String(totalSec % 60).padStart(2, '0');
    return `${m}:${s}`;
  }

  submitMockInterview(): void {
    if (!this.interviewAnswer.trim()) return;
    this.stopTimer();
    const mins = Math.max(5, Math.round(this.timerSeconds() / 60));
    this.http
      .post(`${API_BASE_URL}/professional-development/sessions`, {
        practiceType: 'mock_interview',
        topic: this.selectedPrompt.slice(0, 180),
        durationMinutes: mins,
        selfRating: this.interviewRating,
        notes: this.interviewAnswer.trim(),
      })
      .subscribe({
        next: () => {
          this.interviewAnswer = '';
          this.timerSeconds.set(0);
          this.statusMsg.set(`Mock interview response saved (${mins} min).`);
          this.load();
        },
        error: (err) => this.error.set(err?.error?.detail ?? 'Failed to save mock interview.'),
      });
  }

  addVocabCard(): void {
    if (!this.vocabTerm.trim() || !this.vocabMeaning.trim()) return;
    this.http
      .post(`${API_BASE_URL}/knowledge/notes`, {
        title: this.vocabTerm.trim(),
        content: this.vocabMeaning.trim(),
        tagsCsv: 'vocabulary',
      })
      .subscribe({
        next: () => {
          this.vocabTerm = '';
          this.vocabMeaning = '';
          this.load();
        },
        error: (err) => this.error.set(err?.error?.detail ?? 'Failed to add vocabulary word.'),
      });
  }

  toggleReveal(id: string): void {
    this.revealedIds.update((map) => ({ ...map, [id]: !map[id] }));
  }

  recordRecall(card: VocabCardDto, recalled: boolean): void {
    this.http
      .post(`${API_BASE_URL}/professional-development/sessions`, {
        practiceType: 'vocabulary',
        topic: `Recall: ${card.title}`,
        durationMinutes: 5,
        selfRating: recalled ? 5 : 2,
        notes: recalled ? 'Recalled cleanly.' : 'Needs another review cycle.',
      })
      .subscribe(() => {
        this.statusMsg.set(recalled ? `Marked "${card.title}" recalled (+5m).` : `Queued "${card.title}" for review (+5m).`);
        this.load();
      });
  }
}
