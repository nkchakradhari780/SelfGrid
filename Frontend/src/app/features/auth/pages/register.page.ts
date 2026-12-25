import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../../core/auth/auth.service';

@Component({
  selector: 'app-register-page',
  standalone: true,
  imports: [FormsModule, RouterLink],
  template: `
    <div class="min-h-screen flex items-center justify-center bg-slate-50 p-4">
      <div class="w-full max-w-md rounded-xl border border-slate-200 bg-white p-6 shadow-sm space-y-5">
        <div>
          <h1 class="text-2xl font-bold text-slate-900">Create your SelfGrid account</h1>
          <p class="text-sm text-slate-500 mt-1">Start tracking goals, habits, projects, and progress.</p>
        </div>

        @if (error()) {
          <div class="rounded-lg bg-rose-50 border border-rose-200 p-3 text-sm text-rose-700" role="alert">
            {{ error() }}
          </div>
        }

        @if (verified()) {
          <div class="rounded-lg bg-emerald-50 border border-emerald-200 p-3 text-sm text-emerald-800">
            Account created and verified! You can now sign in.
          </div>
        }

        <form (ngSubmit)="submit()" class="space-y-4">
          <div>
            <label class="block text-sm font-medium text-slate-700">Display Name</label>
            <input
              type="text"
              [(ngModel)]="displayName"
              name="displayName"
              class="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2 text-sm"
            />
          </div>
          <div>
            <label class="block text-sm font-medium text-slate-700">Email</label>
            <input
              type="email"
              [(ngModel)]="email"
              name="email"
              required
              class="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2 text-sm"
            />
          </div>
          <div>
            <label class="block text-sm font-medium text-slate-700">Password (min 8 chars)</label>
            <input
              type="password"
              [(ngModel)]="password"
              name="password"
              minlength="8"
              required
              class="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2 text-sm"
            />
          </div>
          <button
            type="submit"
            [disabled]="loading()"
            class="w-full rounded-lg bg-slate-900 py-2.5 text-sm font-medium text-white hover:bg-slate-800 disabled:opacity-50"
          >
            {{ loading() ? 'Creating...' : 'Register' }}
          </button>
        </form>

        <p class="text-sm text-center text-slate-600">
          Already have an account?
          <a routerLink="/auth/login" class="font-medium text-slate-900 underline">Sign in</a>
        </p>
      </div>
    </div>
  `,
})
export class RegisterPage {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  displayName = '';
  email = '';
  password = '';
  readonly loading = signal(false);
  readonly error = signal<string | null>(null);
  readonly verified = signal(false);

  submit(): void {
    this.loading.set(true);
    this.error.set(null);
    this.auth
      .register({ email: this.email, password: this.password, displayName: this.displayName })
      .subscribe({
        next: (res) => {
          if (res.verificationToken) {
            this.auth.verifyEmail(this.email, res.verificationToken).subscribe({
              next: () => {
                this.loading.set(false);
                this.verified.set(true);
                setTimeout(() => void this.router.navigate(['/auth/login']), 1200);
              },
              error: () => {
                this.loading.set(false);
              },
            });
          } else {
            this.loading.set(false);
            this.verified.set(true);
          }
        },
        error: (err) => {
          this.loading.set(false);
          this.error.set(err?.error?.detail ?? 'Registration failed.');
        },
      });
  }
}
