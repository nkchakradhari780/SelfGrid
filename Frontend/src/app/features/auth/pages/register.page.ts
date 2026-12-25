import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../../core/auth/auth.service';

@Component({
  selector: 'app-register-page',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './register.page.html',
  styleUrl: './register.page.scss',
})
export class RegisterPage {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  displayName = '';
  readonly email = signal('');
  readonly password = signal('');
  readonly confirmPassword = signal('');

  readonly showPassword = signal(false);
  readonly showConfirmPassword = signal(false);
  readonly loading = signal(false);
  readonly error = signal<string | null>(null);
  readonly verified = signal(false);

  readonly isEmailValid = computed(() =>
    /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(this.email().trim())
  );

  readonly hasMinLength = computed(() => this.password().length >= 8);
  readonly hasLower = computed(() => /[a-z]/.test(this.password()));
  readonly hasUpper = computed(() => /[A-Z]/.test(this.password()));
  readonly hasNumber = computed(() => /[0-9]/.test(this.password()));
  readonly hasSpecial = computed(() => /[^A-Za-z0-9]/.test(this.password()));

  readonly strengthScore = computed(() => {
    let score = 0;
    if (this.hasMinLength()) score++;
    if (this.hasLower()) score++;
    if (this.hasUpper()) score++;
    if (this.hasNumber()) score++;
    if (this.hasSpecial()) score++;
    return score;
  });

  readonly strengthLabel = computed(() => {
    const s = this.strengthScore();
    if (s <= 2) return 'Weak';
    if (s === 3) return 'Fair';
    if (s === 4) return 'Good';
    return 'Strong';
  });

  readonly strengthColor = computed(() => {
    const s = this.strengthScore();
    if (s <= 2) return 'bg-rose-500';
    if (s === 3) return 'bg-amber-500';
    if (s === 4) return 'bg-sky-500';
    return 'bg-emerald-500';
  });

  readonly passwordsMatch = computed(
    () => this.password().length > 0 && this.password() === this.confirmPassword()
  );

  readonly canSubmit = computed(
    () => this.isEmailValid() && this.strengthScore() === 5 && this.passwordsMatch()
  );

  submit(): void {
    if (!this.canSubmit()) return;
    this.loading.set(true);
    this.error.set(null);

    this.auth
      .register({
        email: this.email().trim(),
        password: this.password(),
        displayName: this.displayName,
      })
      .subscribe({
        next: (res) => {
          if (res.verificationToken) {
            this.auth.verifyEmail(this.email().trim(), res.verificationToken).subscribe({
              next: () => {
                this.loading.set(false);
                this.verified.set(true);
                setTimeout(() => void this.router.navigate(['/auth/login']), 1200);
              },
              error: () => this.loading.set(false),
            });
          } else {
            this.loading.set(false);
            this.verified.set(true);
          }
        },
        error: (err) => {
          this.loading.set(false);
          if (err?.status === 0) {
            this.error.set('Something went wrong please try again later.');
          } else {
            this.error.set(err?.error?.detail ?? err?.error?.title ?? 'Registration failed.');
          }
        },
      });
  }
}
