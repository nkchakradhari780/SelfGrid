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
  template: `
    <div class="max-w-2xl space-y-6">
      <h1 class="text-2xl font-bold">Profile &amp; Availability</h1>

      @if (loading()) {
        <p class="text-sm text-slate-500">Loading profile...</p>
      } @else if (profile(); as p) {
        <form (ngSubmit)="save(p)" class="space-y-4 rounded-xl border border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900 p-6">
          <div class="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <div>
              <label class="block text-sm font-medium">Display Name</label>
              <input [(ngModel)]="p.displayName" name="displayName" class="mt-1 w-full rounded-lg border px-3 py-2 text-sm bg-transparent" />
            </div>
            <div>
              <label class="block text-sm font-medium">Timezone (IANA)</label>
              <input [(ngModel)]="p.timezoneId" name="timezoneId" class="mt-1 w-full rounded-lg border px-3 py-2 text-sm bg-transparent" />
            </div>
            <div>
              <label class="block text-sm font-medium">Work Start</label>
              <input type="time" [(ngModel)]="p.workStartTime" name="workStartTime" class="mt-1 w-full rounded-lg border px-3 py-2 text-sm bg-transparent" />
            </div>
            <div>
              <label class="block text-sm font-medium">Work End</label>
              <input type="time" [(ngModel)]="p.workEndTime" name="workEndTime" class="mt-1 w-full rounded-lg border px-3 py-2 text-sm bg-transparent" />
            </div>
            <div>
              <label class="block text-sm font-medium">Commute (minutes)</label>
              <input type="number" [(ngModel)]="p.commuteMinutes" name="commuteMinutes" class="mt-1 w-full rounded-lg border px-3 py-2 text-sm bg-transparent" />
            </div>
            <div>
              <label class="block text-sm font-medium">Daily Study Target (minutes)</label>
              <input type="number" [(ngModel)]="p.dailyStudyMinutes" name="dailyStudyMinutes" class="mt-1 w-full rounded-lg border px-3 py-2 text-sm bg-transparent" />
            </div>
          </div>

          <div class="flex items-center gap-3 pt-2">
            <button type="submit" class="rounded-lg bg-slate-900 dark:bg-slate-100 dark:text-slate-900 text-white px-4 py-2 text-sm font-medium">
              Save Changes
            </button>
            @if (saved()) {
              <span class="text-sm text-emerald-600">Saved!</span>
            }
          </div>
        </form>
      }
    </div>
  `,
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
