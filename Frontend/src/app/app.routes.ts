import { Routes } from '@angular/router';
import { authGuard } from './core/auth/auth.guard';
import { AppShellComponent } from './layouts/app-shell/app-shell.component';

export const routes: Routes = [
  {
    path: 'auth/login',
    loadComponent: () => import('./features/auth/pages/login.page').then((m) => m.LoginPage),
  },
  {
    path: 'auth/register',
    loadComponent: () => import('./features/auth/pages/register.page').then((m) => m.RegisterPage),
  },
  {
    path: '',
    component: AppShellComponent,
    canActivate: [authGuard],
    children: [
      { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
      {
        path: 'dashboard',
        loadComponent: () =>
          import('./features/dashboard/pages/dashboard.page').then((m) => m.DashboardPage),
      },
      {
        path: 'tasks',
        loadComponent: () =>
          import('./features/tasks/pages/tasks.page').then((m) => m.TasksPage),
      },
      {
        path: 'habits',
        loadComponent: () =>
          import('./features/habits/pages/habits.page').then((m) => m.HabitsPage),
      },
      {
        path: 'goals',
        loadComponent: () =>
          import('./features/goals/pages/goals.page').then((m) => m.GoalsPage),
      },
      {
        path: 'projects',
        loadComponent: () =>
          import('./features/projects/pages/projects.page').then((m) => m.ProjectsPage),
      },
      {
        path: 'profile',
        loadComponent: () =>
          import('./features/profile/pages/profile.page').then((m) => m.ProfilePage),
      },
    ],
  },
  { path: '**', redirectTo: '' },
];
