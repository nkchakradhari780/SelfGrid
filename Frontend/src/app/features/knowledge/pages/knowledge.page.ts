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
  template: `
    <div class="max-w-3xl space-y-6">
      <h1 class="text-2xl font-bold">Knowledge &amp; Reading</h1>
      <form (ngSubmit)="addBook()" class="flex gap-2">
        <input [(ngModel)]="title" name="title" placeholder="Book title..." required class="flex-1 rounded-lg border px-3 py-2 text-sm bg-transparent" />
        <input type="number" [(ngModel)]="totalPages" name="totalPages" class="w-28 rounded-lg border px-3 py-2 text-sm bg-transparent" />
        <button type="submit" class="rounded-lg bg-slate-900 dark:bg-slate-100 dark:text-slate-900 text-white px-4 py-2 text-sm">Add</button>
      </form>
      <ul class="space-y-2">
        @for (b of books(); track b.id) {
          <li class="flex items-center justify-between rounded-lg border border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900 px-4 py-3 text-sm">
            <span class="font-medium">{{ b.title }}</span>
            <span class="text-xs text-slate-500">{{ b.pagesRead }} / {{ b.totalPages }} pages</span>
          </li>
        }
      </ul>
    </div>
  `,
})
export class KnowledgePage implements OnInit {
  private readonly http = inject(HttpClient);
  readonly books = signal<BookDto[]>([]);
  title = '';
  totalPages = 250;

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.http.get<BookDto[]>(`${API_BASE_URL}/knowledge/books`).subscribe((res) => this.books.set(res));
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
}
