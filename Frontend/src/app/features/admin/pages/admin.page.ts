import { HttpClient } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../../core/auth/auth.service';
import { API_BASE_URL } from '../../../core/config/api.config';

interface AuditLogDto {
  id: string;
  action: string;
  resourceType: string;
  occurredAtUtc: string;
}

interface SessionDto {
  id: string;
  deviceName: string;
  ipAddress?: string | null;
  isRevoked: boolean;
  expiresAtUtc: string;
  createdAtUtc: string;
}

interface FeatureFlagDto {
  id: string;
  key: string;
  isEnabled: boolean;
  description?: string | null;
  updatedAtUtc: string;
}

@Component({
  selector: 'app-admin-page',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './admin.page.html',
  styleUrl: './admin.page.scss',
})
export class AdminPage implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly auth = inject(AuthService);

  readonly logs = signal<AuditLogDto[]>([]);
  readonly sessions = signal<SessionDto[]>([]);
  readonly flags = signal<FeatureFlagDto[]>([]);
  readonly activeTab = signal<'security' | 'flags' | 'audit'>('security');
  readonly statusMsg = signal('');
  readonly error = signal('');

  currentPassword = '';
  newPassword = '';
  confirmNewPassword = '';

  flagKey = '';
  flagDescription = '';
  flagEnabled = true;

  deleteConfirmText = '';

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.http.get<SessionDto[]>(`${API_BASE_URL}/auth/sessions`).subscribe((res) => this.sessions.set(res));
    this.http.get<FeatureFlagDto[]>(`${API_BASE_URL}/admin/feature-flags`).subscribe((res) => this.flags.set(res));
    this.http.get<AuditLogDto[]>(`${API_BASE_URL}/admin/audit-logs`).subscribe((res) => this.logs.set(res));
  }

  revokeSession(sessionId: string): void {
    this.error.set('');
    this.statusMsg.set('');
    this.http.delete(`${API_BASE_URL}/auth/sessions/${sessionId}`).subscribe({
      next: () => {
        this.statusMsg.set('Session revoked.');
        this.load();
      },
      error: (err) => this.error.set(err?.error?.detail ?? 'Failed to revoke session.'),
    });
  }

  changePassword(): void {
    this.error.set('');
    this.statusMsg.set('');
    if (!this.currentPassword || this.newPassword.length < 8) {
      this.error.set('New password must be at least 8 characters.');
      return;
    }
    if (this.newPassword !== this.confirmNewPassword) {
      this.error.set('New passwords do not match.');
      return;
    }
    this.http
      .post(`${API_BASE_URL}/auth/change-password`, {
        currentPassword: this.currentPassword,
        newPassword: this.newPassword,
      })
      .subscribe({
        next: () => {
          this.currentPassword = '';
          this.newPassword = '';
          this.confirmNewPassword = '';
          this.statusMsg.set('Password updated successfully.');
        },
        error: (err) => this.error.set(err?.error?.detail ?? 'Password change failed.'),
      });
  }

  toggleFlag(flag: FeatureFlagDto): void {
    this.error.set('');
    this.http
      .post(`${API_BASE_URL}/admin/feature-flags`, {
        key: flag.key,
        isEnabled: !flag.isEnabled,
        description: flag.description ?? null,
      })
      .subscribe({
        next: () => this.load(),
        error: (err) => this.error.set(err?.error?.detail ?? 'Failed to update feature flag.'),
      });
  }

  upsertFlag(): void {
    if (!this.flagKey.trim()) return;
    this.error.set('');
    this.http
      .post(`${API_BASE_URL}/admin/feature-flags`, {
        key: this.flagKey.trim(),
        isEnabled: this.flagEnabled,
        description: this.flagDescription.trim() || null,
      })
      .subscribe({
        next: () => {
          this.flagKey = '';
          this.flagDescription = '';
          this.flagEnabled = true;
          this.load();
        },
        error: (err) => this.error.set(err?.error?.detail ?? 'Failed to save feature flag.'),
      });
  }

  requestExport(): void {
    this.error.set('');
    this.statusMsg.set('');
    this.http.post(`${API_BASE_URL}/admin/exports`, {}).subscribe({
      next: () => {
        this.statusMsg.set('Data export requested.');
        this.load();
      },
      error: (err) => this.error.set(err?.error?.detail ?? 'Export request failed.'),
    });
  }

  deleteAccount(): void {
    if (this.deleteConfirmText.trim() !== 'DELETE') {
      this.error.set('Type DELETE in uppercase to confirm account deletion.');
      return;
    }
    this.error.set('');
    this.http.delete(`${API_BASE_URL}/auth/account`).subscribe({
      next: () => this.auth.clearSession(),
      error: (err) => this.error.set(err?.error?.detail ?? 'Failed to delete account.'),
    });
  }
}
