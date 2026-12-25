import { HttpClient } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { API_BASE_URL } from '../../../core/config/api.config';

interface TaskDto {
  id: string;
  title: string;
  lifeArea: string;
  priority: string;
  status: string;
  version: number;
}

@Component({
  selector: 'app-tasks-page',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './tasks.page.html',
  styleUrl: './tasks.page.scss',
})
export class TasksPage implements OnInit {
  private readonly http = inject(HttpClient);
  readonly tasks = signal<TaskDto[]>([]);
  newTitle = '';

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.http.get<TaskDto[]>(`${API_BASE_URL}/tasks`).subscribe((res) => this.tasks.set(res));
  }

  create(): void {
    if (!this.newTitle.trim()) return;
    this.http
      .post<TaskDto>(`${API_BASE_URL}/tasks`, { title: this.newTitle.trim() })
      .subscribe((created) => {
        this.tasks.update((list) => [created, ...list]);
        this.newTitle = '';
      });
  }

  complete(t: TaskDto): void {
    this.http
      .post<TaskDto>(`${API_BASE_URL}/tasks/${t.id}/complete?expectedVersion=${t.version}`, {})
      .subscribe((updated) => {
        this.tasks.update((list) => list.map((x) => (x.id === updated.id ? updated : x)));
      });
  }
}
