import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../../core/auth/auth.service';

@Component({
  selector: 'app-login-page',
  standalone: true,
  imports: [FormsModule, RouterLink],
  template: `
    <div class="min-h-screen flex items-center justify-center bg-slate-50 p-4">
      <div class="w-full max-w-md rounded-xl border border-slate-200 bg-white p-6 shadow-sm space-y-5">
        <div>
          <h1 class="text-2xl font-bold text-slate-900">Sign in to SelfGrid</h1>
          <p class="text-sm text-slate-500 mt-1">Personal operating system for goals, plans, and progress.</p>
        </div>

        @if (error()) {
          <div class="rounded-lg bg-rose-50 border border-rose-200 p-3 text-sm text-rose-700" role="alert">
            {{ error() }}
          </div>
        }

        <form (ngSubmit)="submit()" class="space-y-4">
          <div>
            <label class="block text-sm font-medium text-slate-700">Email</label>
            <input
              type="email"
              [(ngModel)]="email"
              name="email"
              required
              class="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-slate-900"
            />
          </div>
          <div>
            <label class="block text-sm font-medium text-slate-700">Password</label>
            <input
              type="password"
              [(ngModel)]="password"
              name="password"
              required
              class="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-slate-900"
            />
          </div>
          <button
            type="submit"
            [disabled]="loading()"
            class="w-full rounded-lg bg-slate-900 py-2.5 text-sm font-medium text-white hover:bg-slate-800 disabled:opacity-50"
          >
            {{ loading() ? 'Signing in...' : 'Sign in' }}
          </button>
        </form>

        <p class="text-sm text-center text-slate-600">
          New to SelfGrid?
          <a routerLink="/auth/register" class="font-medium text-slate-900 underline">Create an account</a>
        </p>
      </div>
    </div>
  `,
})
export class LoginPage {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  email = '';
  password = '';
  readonly loading = signal(false);
  readonly error = signal<string | null>(null);

  submit(): void {
    this.loading.set(true);
    this.error.set(null);
    this.auth.login({ email: this.email, password: this.password }).subscribe({
      next: () => {
        this.loading.set(false);
        void this.router.navigate(['/profile']);
      },
      error: (err) => {
        this.loading.set(false);
        this.error.set(err?.error?.detail ?? 'Sign in failed.');
      },
    });
  }
}
