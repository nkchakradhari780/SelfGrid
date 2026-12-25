import { HttpClient } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { API_BASE_URL } from '../../../core/config/api.config';

interface NotificationDto {
  id: string;
  title: string;
  body: string;
  isRead: boolean;
}

@Component({
  selector: 'app-notifications-page',
  standalone: true,
  templateUrl: './notifications.page.html',
  styleUrl: './notifications.page.scss',
})
export class NotificationsPage implements OnInit {
  private readonly http = inject(HttpClient);
  readonly items = signal<NotificationDto[]>([]);

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.http.get<NotificationDto[]>(`${API_BASE_URL}/notifications`).subscribe((res) => this.items.set(res));
  }

  markRead(id: string): void {
    this.http.post(`${API_BASE_URL}/notifications/${id}/read`, {}).subscribe(() => this.load());
  }
}
