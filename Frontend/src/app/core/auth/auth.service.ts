import { HttpClient } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';
import { API_BASE_URL } from '../config/api.config';
import {
  AuthTokensResponse,
  LoginRequest,
  RegisterRequest,
  RegisterResponse,
} from './auth.models';

const REFRESH_KEY = 'selfgrid_refresh_token';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);

  private readonly _accessToken = signal<string | null>(null);
  private readonly _userId = signal<string | null>(null);

  readonly accessToken = this._accessToken.asReadonly();
  readonly userId = this._userId.asReadonly();
  readonly isAuthenticated = computed(() => this._accessToken() !== null);

  register(req: RegisterRequest): Observable<RegisterResponse> {
    return this.http.post<RegisterResponse>(`${API_BASE_URL}/auth/register`, req);
  }

  verifyEmail(email: string, token: string): Observable<void> {
    return this.http.post<void>(`${API_BASE_URL}/auth/verify-email`, { email, token });
  }

  login(req: LoginRequest): Observable<AuthTokensResponse> {
    return this.http
      .post<AuthTokensResponse>(`${API_BASE_URL}/auth/login`, req)
      .pipe(tap((res) => this.setSession(res)));
  }

  refresh(): Observable<AuthTokensResponse> {
    const refreshToken = sessionStorage.getItem(REFRESH_KEY);
    return this.http
      .post<AuthTokensResponse>(`${API_BASE_URL}/auth/refresh`, { refreshToken })
      .pipe(tap((res) => this.setSession(res)));
  }

  logout(): void {
    this.http.post<void>(`${API_BASE_URL}/auth/logout`, {}).subscribe({
      complete: () => this.clearSession(),
      error: () => this.clearSession(),
    });
  }

  hasStoredRefreshToken(): boolean {
    return !!sessionStorage.getItem(REFRESH_KEY);
  }

  private setSession(res: AuthTokensResponse): void {
    this._accessToken.set(res.accessToken);
    this._userId.set(res.userId);
    sessionStorage.setItem(REFRESH_KEY, res.refreshToken);
  }

  clearSession(): void {
    this._accessToken.set(null);
    this._userId.set(null);
    sessionStorage.removeItem(REFRESH_KEY);
    void this.router.navigate(['/auth/login']);
  }
}
