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
  template: `
    <div class="max-w-3xl space-y-6">
      <h1 class="text-2xl font-bold">Notifications</h1>
      @if (items().length === 0) {
        <p class="text-sm text-slate-500">No notifications.</p>
      } @else {
        <ul class="space-y-2">
          @for (n of items(); track n.id) {
            <li class="flex items-center justify-between rounded-lg border border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900 p-4 text-sm">
              <div>
                <p class="font-medium">{{ n.title }}</p>
                <p class="text-xs text-slate-500">{{ n.body }}</p>
              </div>
              @if (!n.isRead) {
                <button (click)="markRead(n.id)" class="rounded border px-2.5 py-1 text-xs">Mark read</button>
              }
            </li>
          }
        </ul>
      }
    </div>
  `,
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
