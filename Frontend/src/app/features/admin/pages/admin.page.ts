import { HttpClient } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { API_BASE_URL } from '../../../core/config/api.config';

interface AuditLogDto {
  id: string;
  action: string;
  resourceType: string;
  occurredAtUtc: string;
}

@Component({
  selector: 'app-admin-page',
  standalone: true,
  template: `
    <div class="max-w-3xl space-y-6">
      <div class="flex items-center justify-between">
        <h1 class="text-2xl font-bold">Account &amp; Audit</h1>
        <button (click)="requestExport()" class="rounded-lg bg-slate-900 dark:bg-slate-100 dark:text-slate-900 text-white px-4 py-2 text-sm">
          Request Data Export
        </button>
      </div>
      <ul class="space-y-2 text-sm">
        @for (a of logs(); track a.id) {
          <li class="flex items-center justify-between rounded-lg border border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900 px-4 py-2.5">
            <span>{{ a.action }} ({{ a.resourceType }})</span>
            <span class="text-xs text-slate-500">{{ a.occurredAtUtc }}</span>
          </li>
        }
      </ul>
    </div>
  `,
})
export class AdminPage implements OnInit {
  private readonly http = inject(HttpClient);
  readonly logs = signal<AuditLogDto[]>([]);

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.http.get<AuditLogDto[]>(`${API_BASE_URL}/admin/audit-logs`).subscribe((res) => this.logs.set(res));
  }

  requestExport(): void {
    this.http.post(`${API_BASE_URL}/admin/exports`, {}).subscribe(() => this.load());
  }
}
