import { HttpClient } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { API_BASE_URL } from '../../../core/config/api.config';

interface PracticeSessionDto {
  id: string;
  practiceType: string;
  topic: string;
  durationMinutes: number;
}

@Component({
  selector: 'app-pro-dev-page',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './pro-dev.page.html',
  styleUrl: './pro-dev.page.scss',
})
export class ProDevPage implements OnInit {
  private readonly http = inject(HttpClient);
  readonly sessions = signal<PracticeSessionDto[]>([]);
  practiceType = 'communication';
  topic = '';
  durationMinutes = 30;

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.http
      .get<PracticeSessionDto[]>(`${API_BASE_URL}/professional-development/sessions`)
      .subscribe((res) => this.sessions.set(res));
  }

  log(): void {
    if (!this.topic.trim()) return;
    this.http
      .post(`${API_BASE_URL}/professional-development/sessions`, {
        practiceType: this.practiceType,
        topic: this.topic.trim(),
        durationMinutes: this.durationMinutes,
      })
      .subscribe(() => {
        this.topic = '';
        this.load();
      });
  }
}
