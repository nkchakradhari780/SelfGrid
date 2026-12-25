import { HttpClient } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { API_BASE_URL } from '../../../core/config/api.config';

interface JournalEntry {
  id: string;
  localDate: string;
  periodType: string;
  content: string;
}

@Component({
  selector: 'app-journal-page',
  standalone: true,
  imports: [FormsModule],
  template: `
    <div class="max-w-3xl space-y-6">
      <h1 class="text-2xl font-bold">Private Journal</h1>
      <form (ngSubmit)="save()" class="space-y-3">
        <textarea [(ngModel)]="content" name="content" rows="4" placeholder="Write your daily reflection (private by default)..." required class="w-full rounded-lg border px-3 py-2 text-sm bg-transparent"></textarea>
        <button type="submit" class="rounded-lg bg-slate-900 dark:bg-slate-100 dark:text-slate-900 text-white px-4 py-2 text-sm">Save Entry</button>
      </form>
      <ul class="space-y-2">
        @for (e of entries(); track e.id) {
          <li class="rounded-lg border border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900 p-4 text-sm space-y-1">
            <p class="text-xs text-slate-500">{{ e.localDate }} · {{ e.periodType }}</p>
            <p>{{ e.content }}</p>
          </li>
        }
      </ul>
    </div>
  `,
})
export class JournalPage implements OnInit {
  private readonly http = inject(HttpClient);
  readonly entries = signal<JournalEntry[]>([]);
  content = '';

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.http.get<JournalEntry[]>(`${API_BASE_URL}/journal/entries`).subscribe((res) => this.entries.set(res));
  }

  save(): void {
    if (!this.content.trim()) return;
    const today = new Date().toISOString().slice(0, 10);
    this.http
      .post(`${API_BASE_URL}/journal/entries`, { periodType: 'daily', localDate: today, content: this.content.trim(), isPrivate: true })
      .subscribe(() => {
        this.content = '';
        this.load();
      });
  }
}
