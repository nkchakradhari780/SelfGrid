import { HttpClient } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { API_BASE_URL } from '../../../core/config/api.config';

interface NotificationDto {
  id: string;
  title: string;
  body: string;
  isRead: boolean;
  createdAtUtc: string;
}

interface NotificationPreferenceDto {
  quietHoursStart: string;
  quietHoursEnd: string;
  inAppEnabled: boolean;
  emailEnabled: boolean;
}

@Component({
  selector: 'app-notifications-page',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './notifications.page.html',
  styleUrl: './notifications.page.scss',
})
export class NotificationsPage implements OnInit {
  private readonly http = inject(HttpClient);
  readonly items = signal<NotificationDto[]>([]);
  readonly unreadOnly = signal(true);
  readonly prefSaved = signal(false);

  quietHoursStart = '22:30';
  quietHoursEnd = '07:00';
  inAppEnabled = true;
  emailEnabled = false;

  ngOnInit(): void {
    this.load();
    this.loadPreferences();
  }

  setFilter(unreadOnly: boolean): void {
    this.unreadOnly.set(unreadOnly);
    this.load();
  }

  load(): void {
    this.http
      .get<NotificationDto[]>(`${API_BASE_URL}/notifications?unreadOnly=${this.unreadOnly()}`)
      .subscribe((res) => this.items.set(res));
  }

  loadPreferences(): void {
    this.http.get<NotificationPreferenceDto>(`${API_BASE_URL}/notifications/preferences`).subscribe((p) => {
      this.quietHoursStart = p.quietHoursStart.slice(0, 5);
      this.quietHoursEnd = p.quietHoursEnd.slice(0, 5);
      this.inAppEnabled = p.inAppEnabled;
      this.emailEnabled = p.emailEnabled;
    });
  }

  markRead(id: string): void {
    this.http.post(`${API_BASE_URL}/notifications/${id}/read`, {}).subscribe(() => this.load());
  }

  markAllRead(): void {
    this.http.post(`${API_BASE_URL}/notifications/read-all`, {}).subscribe(() => this.load());
  }

  checkReminders(): void {
    this.http.post(`${API_BASE_URL}/notifications/check-reminders`, {}).subscribe(() => this.load());
  }

  savePreferences(): void {
    this.prefSaved.set(false);
    const normalize = (t: string) => (t.length === 5 ? `${t}:00` : t);
    this.http
      .patch<NotificationPreferenceDto>(`${API_BASE_URL}/notifications/preferences`, {
        quietHoursStart: normalize(this.quietHoursStart),
        quietHoursEnd: normalize(this.quietHoursEnd),
        inAppEnabled: this.inAppEnabled,
        emailEnabled: this.emailEnabled,
      })
      .subscribe((p) => {
        this.quietHoursStart = p.quietHoursStart.slice(0, 5);
        this.quietHoursEnd = p.quietHoursEnd.slice(0, 5);
        this.inAppEnabled = p.inAppEnabled;
        this.emailEnabled = p.emailEnabled;
        this.prefSaved.set(true);
      });
  }
}
