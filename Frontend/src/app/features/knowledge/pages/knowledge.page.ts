import { HttpClient } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { API_BASE_URL } from '../../../core/config/api.config';

interface BookDto {
  id: string;
  title: string;
  author?: string | null;
  pagesRead: number;
  totalPages: number;
  status: string;
}

interface NoteDto {
  id: string;
  title: string;
  content: string;
  tagsCsv?: string;
}

interface ReadingDraft {
  pagesRead: number;
  durationMinutes: number;
}

@Component({
  selector: 'app-knowledge-page',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './knowledge.page.html',
  styleUrl: './knowledge.page.scss',
})
export class KnowledgePage implements OnInit {
  private readonly http = inject(HttpClient);
  readonly books = signal<BookDto[]>([]);
  readonly notes = signal<NoteDto[]>([]);
  readonly activeLogBookId = signal<string | null>(null);
  readonly error = signal('');
  readonly statusMsg = signal('');

  title = '';
  author = '';
  totalPages = 250;

  noteTitle = '';
  noteContent = '';
  noteTags = '';
  noteSearch = '';

  readonly logDrafts: Record<string, ReadingDraft> = {};

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.http.get<BookDto[]>(`${API_BASE_URL}/knowledge/books`).subscribe((res) => {
      this.books.set(res);
      for (const b of res) {
        this.logDrafts[b.id] ??= { pagesRead: 15, durationMinutes: 25 };
      }
    });
    this.loadNotes();
  }

  loadNotes(): void {
    const q = this.noteSearch.trim();
    const url = q
      ? `${API_BASE_URL}/knowledge/notes?q=${encodeURIComponent(q)}`
      : `${API_BASE_URL}/knowledge/notes`;
    this.http.get<NoteDto[]>(url).subscribe((res) => this.notes.set(res));
  }

  clearSearch(): void {
    this.noteSearch = '';
    this.loadNotes();
  }

  addBook(): void {
    if (!this.title.trim()) return;
    this.error.set('');
    this.http
      .post(`${API_BASE_URL}/knowledge/books`, {
        title: this.title.trim(),
        author: this.author.trim() || null,
        totalPages: this.totalPages,
      })
      .subscribe({
        next: () => {
          this.title = '';
          this.author = '';
          this.load();
        },
        error: (err) => this.error.set(err?.error?.detail ?? 'Failed to add book.'),
      });
  }

  toggleLogForm(bookId: string): void {
    this.logDrafts[bookId] ??= { pagesRead: 15, durationMinutes: 25 };
    this.activeLogBookId.set(this.activeLogBookId() === bookId ? null : bookId);
  }

  logReading(bookId: string): void {
    const draft = this.logDrafts[bookId];
    if (!draft || draft.pagesRead < 1 || draft.durationMinutes < 1) return;
    this.error.set('');
    this.statusMsg.set('');
    this.http
      .post(`${API_BASE_URL}/knowledge/books/${bookId}/sessions`, {
        pagesRead: draft.pagesRead,
        durationMinutes: draft.durationMinutes,
      })
      .subscribe({
        next: () => {
          this.activeLogBookId.set(null);
          this.statusMsg.set(`Logged ${draft.pagesRead} pages (${draft.durationMinutes} min).`);
          this.load();
        },
        error: (err) => this.error.set(err?.error?.detail ?? 'Failed to log reading session.'),
      });
  }

  progressPercent(book: BookDto): number {
    if (book.totalPages <= 0) return 0;
    return Math.min(100, Math.round((book.pagesRead / book.totalPages) * 100));
  }

  addNote(): void {
    if (!this.noteTitle.trim() || !this.noteContent.trim()) return;
    this.error.set('');
    this.http
      .post(`${API_BASE_URL}/knowledge/notes`, {
        title: this.noteTitle.trim(),
        content: this.noteContent.trim(),
        tagsCsv: this.noteTags.trim() || null,
      })
      .subscribe({
        next: () => {
          this.noteTitle = '';
          this.noteContent = '';
          this.noteTags = '';
          this.loadNotes();
        },
        error: (err) => this.error.set(err?.error?.detail ?? 'Failed to save note.'),
      });
  }
}
