import { Component, inject, signal } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from '../../core/auth/auth.service';

@Component({
  selector: 'app-shell',
  standalone: true,
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  template: `
    <div [class.dark]="darkMode()" class="min-h-screen flex bg-slate-50 dark:bg-slate-950 text-slate-900 dark:text-slate-100">
      <aside class="w-64 shrink-0 border-r border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900 p-4 flex flex-col justify-between">
        <div class="space-y-6">
          <div class="flex items-center justify-between">
            <span class="text-xl font-bold tracking-tight">SelfGrid</span>
            <button
              type="button"
              (click)="toggleTheme()"
              class="px-2 py-1 text-xs rounded border border-slate-300 dark:border-slate-700 hover:bg-slate-100 dark:hover:bg-slate-800"
              aria-label="Toggle theme"
            >
              {{ darkMode() ? 'Light' : 'Dark' }}
            </button>
          </div>

          <nav class="space-y-4 text-sm" aria-label="Primary">
            <div>
              <p class="px-2 text-xs font-semibold uppercase tracking-wider text-slate-400">Today</p>
              <a routerLink="/dashboard" routerLinkActive="bg-slate-100 dark:bg-slate-800 font-medium"
                 class="mt-1 block px-2 py-1.5 rounded hover:bg-slate-100 dark:hover:bg-slate-800">
                Dashboard &amp; Heatmap
              </a>
              <a routerLink="/tasks" routerLinkActive="bg-slate-100 dark:bg-slate-800 font-medium"
                 class="mt-1 block px-2 py-1.5 rounded hover:bg-slate-100 dark:hover:bg-slate-800">
                Tasks
              </a>
              <a routerLink="/habits" routerLinkActive="bg-slate-100 dark:bg-slate-800 font-medium"
                 class="mt-1 block px-2 py-1.5 rounded hover:bg-slate-100 dark:hover:bg-slate-800">
                Habits
              </a>
            </div>
            <div>
              <p class="px-2 text-xs font-semibold uppercase tracking-wider text-slate-400">Growth</p>
              <a routerLink="/goals" routerLinkActive="bg-slate-100 dark:bg-slate-800 font-medium"
                 class="mt-1 block px-2 py-1.5 rounded hover:bg-slate-100 dark:hover:bg-slate-800">
                Goals
              </a>
              <a routerLink="/projects" routerLinkActive="bg-slate-100 dark:bg-slate-800 font-medium"
                 class="mt-1 block px-2 py-1.5 rounded hover:bg-slate-100 dark:hover:bg-slate-800">
                Projects
              </a>
              <a routerLink="/learning" routerLinkActive="bg-slate-100 dark:bg-slate-800 font-medium"
                 class="mt-1 block px-2 py-1.5 rounded hover:bg-slate-100 dark:hover:bg-slate-800">
                Learning
              </a>
              <a routerLink="/focus" routerLinkActive="bg-slate-100 dark:bg-slate-800 font-medium"
                 class="mt-1 block px-2 py-1.5 rounded hover:bg-slate-100 dark:hover:bg-slate-800">
                Focus Timer
              </a>
            </div>
            <div>
              <p class="px-2 text-xs font-semibold uppercase tracking-wider text-slate-400">Life</p>
              <a routerLink="/finance" routerLinkActive="bg-slate-100 dark:bg-slate-800 font-medium"
                 class="mt-1 block px-2 py-1.5 rounded hover:bg-slate-100 dark:hover:bg-slate-800">
                Finance
              </a>
              <a routerLink="/health" routerLinkActive="bg-slate-100 dark:bg-slate-800 font-medium"
                 class="mt-1 block px-2 py-1.5 rounded hover:bg-slate-100 dark:hover:bg-slate-800">
                Health
              </a>
              <a routerLink="/knowledge" routerLinkActive="bg-slate-100 dark:bg-slate-800 font-medium"
                 class="mt-1 block px-2 py-1.5 rounded hover:bg-slate-100 dark:hover:bg-slate-800">
                Knowledge
              </a>
              <a routerLink="/journal" routerLinkActive="bg-slate-100 dark:bg-slate-800 font-medium"
                 class="mt-1 block px-2 py-1.5 rounded hover:bg-slate-100 dark:hover:bg-slate-800">
                Journal
              </a>
            </div>
            <div>
              <p class="px-2 text-xs font-semibold uppercase tracking-wider text-slate-400">Insights &amp; AI</p>
              <a routerLink="/ai" routerLinkActive="bg-slate-100 dark:bg-slate-800 font-medium"
                 class="mt-1 block px-2 py-1.5 rounded hover:bg-slate-100 dark:hover:bg-slate-800">
                AI Assistant
              </a>
              <a routerLink="/reviews" routerLinkActive="bg-slate-100 dark:bg-slate-800 font-medium"
                 class="mt-1 block px-2 py-1.5 rounded hover:bg-slate-100 dark:hover:bg-slate-800">
                Reviews
              </a>
              <a routerLink="/notifications" routerLinkActive="bg-slate-100 dark:bg-slate-800 font-medium"
                 class="mt-1 block px-2 py-1.5 rounded hover:bg-slate-100 dark:hover:bg-slate-800">
                Notifications
              </a>
              <a routerLink="/profile" routerLinkActive="bg-slate-100 dark:bg-slate-800 font-medium"
                 class="mt-1 block px-2 py-1.5 rounded hover:bg-slate-100 dark:hover:bg-slate-800">
                Profile
              </a>
              <a routerLink="/admin" routerLinkActive="bg-slate-100 dark:bg-slate-800 font-medium"
                 class="mt-1 block px-2 py-1.5 rounded hover:bg-slate-100 dark:hover:bg-slate-800">
                Account &amp; Audit
              </a>
            </div>
          </nav>
        </div>

        <button
          type="button"
          (click)="auth.logout()"
          class="w-full text-left px-2 py-1.5 text-sm rounded text-rose-600 dark:text-rose-400 hover:bg-rose-50 dark:hover:bg-rose-950/40"
        >
          Sign out
        </button>
      </aside>

      <main class="flex-1 p-6 overflow-y-auto">
        <router-outlet />
      </main>
    </div>
  `,
})
export class AppShellComponent {
  readonly auth = inject(AuthService);
  readonly darkMode = signal(false);

  toggleTheme(): void {
    this.darkMode.update((v) => !v);
  }
}
