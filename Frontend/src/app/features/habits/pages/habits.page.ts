import { HttpClient } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { API_BASE_URL } from '../../../core/config/api.config';

interface HabitDto {
  id: string;
  name: string;
  currentStreak: number;
  longestStreak: number;
}

@Component({
  selector: 'app-habits-page',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './habits.page.html',
  styleUrl: './habits.page.scss',
})
export class HabitsPage implements OnInit {
  private readonly http = inject(HttpClient);
  readonly habits = signal<HabitDto[]>([]);
  newName = '';

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.http.get<HabitDto[]>(`${API_BASE_URL}/habits`).subscribe((res) => this.habits.set(res));
  }

  create(): void {
    if (!this.newName.trim()) return;
    this.http.post<HabitDto>(`${API_BASE_URL}/habits`, { name: this.newName.trim() }).subscribe((h) => {
      this.habits.update((list) => [...list, h]);
      this.newName = '';
    });
  }

  logToday(h: HabitDto): void {
    const today = new Date().toISOString().slice(0, 10);
    this.http
      .post(`${API_BASE_URL}/habits/${h.id}/logs`, { localDate: today, value: 1 })
      .subscribe(() => this.load());
  }
}
