import { HttpClient } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { API_BASE_URL } from '../../../core/config/api.config';

interface ProfileDto {
  userId: string;
  displayName: string;
  timezoneId: string;
  currencyCode: string;
  workStartTime: string;
  workEndTime: string;
  commuteMinutes: number;
  sleepTargetMinutes: number;
  dailyStudyMinutes: number;
  version: number;
}

@Component({
  selector: 'app-profile-page',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './profile.page.html',
  styleUrl: './profile.page.scss',
})
export class ProfilePage implements OnInit {
  private readonly http = inject(HttpClient);
  readonly profile = signal<ProfileDto | null>(null);
  readonly loading = signal(true);
  readonly saved = signal(false);

  ngOnInit(): void {
    this.http.get<ProfileDto>(`${API_BASE_URL}/users/me`).subscribe({
      next: (p) => {
        this.profile.set(p);
        this.loading.set(false);
      },
      error: () => this.loading.set(false),
    });
  }

  save(p: ProfileDto): void {
    this.saved.set(false);
    this.http
      .patch<ProfileDto>(`${API_BASE_URL}/users/me`, {
        displayName: p.displayName,
        timezoneId: p.timezoneId,
        workStartTime: p.workStartTime,
        workEndTime: p.workEndTime,
        commuteMinutes: p.commuteMinutes,
        dailyStudyMinutes: p.dailyStudyMinutes,
        expectedVersion: p.version,
      })
      .subscribe({
        next: (updated) => {
          this.profile.set(updated);
          this.saved.set(true);
        },
      });
  }
}
