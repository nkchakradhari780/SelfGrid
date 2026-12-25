import { HttpClient } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { API_BASE_URL } from '../../../core/config/api.config';

interface GoalDto {
  id: string;
  title: string;
  lifeArea: string;
  horizon: string;
  status: string;
  progressPercent: number;
}

@Component({
  selector: 'app-goals-page',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './goals.page.html',
  styleUrl: './goals.page.scss',
})
export class GoalsPage implements OnInit {
  private readonly http = inject(HttpClient);
  readonly goals = signal<GoalDto[]>([]);
  newTitle = '';

  ngOnInit(): void {
    this.http.get<GoalDto[]>(`${API_BASE_URL}/goals`).subscribe((res) => this.goals.set(res));
  }

  create(): void {
    if (!this.newTitle.trim()) return;
    this.http.post<GoalDto>(`${API_BASE_URL}/goals`, { title: this.newTitle.trim() }).subscribe((g) => {
      this.goals.update((list) => [g, ...list]);
      this.newTitle = '';
    });
  }

  updateStatus(g: GoalDto, status: string): void {
    this.http
      .patch<GoalDto>(`${API_BASE_URL}/goals/${g.id}/status?status=${status}`, {})
      .subscribe((updated) => {
        this.goals.update((list) => list.map((x) => (x.id === updated.id ? updated : x)));
      });
  }
}
