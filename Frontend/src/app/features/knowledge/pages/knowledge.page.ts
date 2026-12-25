import { HttpClient } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { API_BASE_URL } from '../../../core/config/api.config';

interface BookDto {
  id: string;
  title: string;
  pagesRead: number;
  totalPages: number;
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
  readonly notes = signal<{ id: string; title: string; content: string }[]>([]);
  title = '';
  totalPages = 250;
  noteTitle = '';
  noteContent = '';

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.http.get<BookDto[]>(`${API_BASE_URL}/knowledge/books`).subscribe((res) => this.books.set(res));
    this.http.get<{ id: string; title: string; content: string }[]>(`${API_BASE_URL}/knowledge/notes`).subscribe((res) => this.notes.set(res));
  }

  addBook(): void {
    if (!this.title.trim()) return;
    this.http
      .post(`${API_BASE_URL}/knowledge/books`, { title: this.title.trim(), totalPages: this.totalPages })
      .subscribe(() => {
        this.title = '';
        this.load();
      });
  }

  addNote(): void {
    if (!this.noteTitle.trim() || !this.noteContent.trim()) return;
    this.http
      .post(`${API_BASE_URL}/knowledge/notes`, { title: this.noteTitle.trim(), content: this.noteContent.trim() })
      .subscribe(() => {
        this.noteTitle = '';
        this.noteContent = '';
        this.load();
      });
  }
}
