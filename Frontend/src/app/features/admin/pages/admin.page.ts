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
  templateUrl: './admin.page.html',
  styleUrl: './admin.page.scss',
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
