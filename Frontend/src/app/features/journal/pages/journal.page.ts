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
  templateUrl: './journal.page.html',
  styleUrl: './journal.page.scss',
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
