import { HttpClient, HttpParams } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { API_BASE_URL } from '../../../core/config/api.config';

interface JournalEntry {
  id: string;
  localDate: string;
  periodType: string;
  content: string;
  moodScore?: number | null;
  energyScore?: number | null;
  isPrivate: boolean;
}

@Component({
  selector: 'app-journal-page',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './journal.page.html',
  styleUrl: './journal.page.scss',
})
export class JournalPage implements OnInit {
  private readonly http = inject(HttpClient);
  readonly entries = signal<JournalEntry[]>([]);
  readonly error = signal('');

  localDate = new Date().toISOString().slice(0, 10);
  periodType = 'daily';
  moodScore: number | null = 4;
  energyScore: number | null = 4;
  isPrivate = true;

  wins = '';
  challenges = '';
  gratitude = '';
  content = '';

  filterFrom = '';
  filterTo = '';
  filterPeriod = '';
  filterQuery = '';

  readonly scale = [1, 2, 3, 4, 5];

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    let params = new HttpParams();
    if (this.filterFrom) params = params.set('from', this.filterFrom);
    if (this.filterTo) params = params.set('to', this.filterTo);
    if (this.filterPeriod) params = params.set('periodType', this.filterPeriod);
    if (this.filterQuery.trim()) params = params.set('q', this.filterQuery.trim());

    this.http
      .get<JournalEntry[]>(`${API_BASE_URL}/journal/entries`, { params })
      .subscribe((res) => this.entries.set(res));
  }

  clearFilters(): void {
    this.filterFrom = '';
    this.filterTo = '';
    this.filterPeriod = '';
    this.filterQuery = '';
    this.load();
  }

  save(): void {
    const sections: string[] = [];
    if (this.wins.trim()) sections.push(`Wins:\n${this.wins.trim()}`);
    if (this.challenges.trim()) sections.push(`Challenges:\n${this.challenges.trim()}`);
    if (this.gratitude.trim()) sections.push(`Gratitude:\n${this.gratitude.trim()}`);
    if (this.content.trim()) sections.push(this.content.trim());

    const combined = sections.join('\n\n').trim();
    if (!combined) {
      this.error.set('Write a reflection or fill at least one prompt before saving.');
      return;
    }

    this.error.set('');
    this.http
      .post(`${API_BASE_URL}/journal/entries`, {
        periodType: this.periodType,
        localDate: this.localDate,
        content: combined,
        moodScore: this.moodScore,
        energyScore: this.energyScore,
        isPrivate: this.isPrivate,
      })
      .subscribe({
        next: () => {
          this.wins = '';
          this.challenges = '';
          this.gratitude = '';
          this.content = '';
          this.load();
        },
        error: (err) => this.error.set(err?.error?.detail ?? 'Failed to save entry.'),
      });
  }
}
