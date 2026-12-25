import { HttpClient } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { API_BASE_URL } from '../../../core/config/api.config';

interface FocusSession {
  id: string;
  title: string;
  status: string;
  accumulatedActiveSeconds: number;
}

@Component({
  selector: 'app-focus-page',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './focus.page.html',
  styleUrl: './focus.page.scss',
})
export class FocusPage implements OnInit {
  private readonly http = inject(HttpClient);
  readonly sessions = signal<FocusSession[]>([]);
  title = '';

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.http.get<FocusSession[]>(`${API_BASE_URL}/focus/sessions`).subscribe((res) => this.sessions.set(res));
  }

  start(): void {
    if (!this.title.trim()) return;
    this.http.post(`${API_BASE_URL}/focus/sessions`, { title: this.title.trim() }).subscribe(() => {
      this.title = '';
      this.load();
    });
  }

  action(id: string, op: 'pause' | 'resume' | 'complete'): void {
    this.http.post(`${API_BASE_URL}/focus/sessions/${id}/${op}`, {}).subscribe(() => this.load());
  }
}
