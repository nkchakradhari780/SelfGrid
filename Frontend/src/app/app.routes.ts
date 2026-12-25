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
        path: 'goals/:goalId',
        loadComponent: () =>
          import('./features/goals/pages/goal-detail.page').then((m) => m.GoalDetailPage),
      },
      {
        path: 'projects',
        loadComponent: () =>
          import('./features/projects/pages/projects.page').then((m) => m.ProjectsPage),
      },
      {
        path: 'projects/:projectId',
        loadComponent: () =>
          import('./features/projects/pages/project-detail.page').then((m) => m.ProjectDetailPage),
      },
      {
        path: 'profile',
        loadComponent: () =>
          import('./features/profile/pages/profile.page').then((m) => m.ProfilePage),
      },
      {
        path: 'ai',
        loadComponent: () => import('./features/ai/pages/ai.page').then((m) => m.AiPage),
      },
      {
        path: 'learning',
        loadComponent: () =>
          import('./features/learning/pages/learning.page').then((m) => m.LearningPage),
      },
      {
        path: 'learning/skills/:skillId',
        loadComponent: () =>
          import('./features/learning/pages/skill-detail.page').then((m) => m.SkillDetailPage),
      },
      {
        path: 'finance',
        loadComponent: () =>
          import('./features/finance/pages/finance.page').then((m) => m.FinancePage),
      },
      {
        path: 'focus',
        loadComponent: () => import('./features/focus/pages/focus.page').then((m) => m.FocusPage),
      },
      {
        path: 'health',
        loadComponent: () =>
          import('./features/health/pages/health.page').then((m) => m.HealthPage),
      },
      {
        path: 'knowledge',
        loadComponent: () =>
          import('./features/knowledge/pages/knowledge.page').then((m) => m.KnowledgePage),
      },
      {
        path: 'journal',
        loadComponent: () =>
          import('./features/journal/pages/journal.page').then((m) => m.JournalPage),
      },
      {
        path: 'reviews',
        loadComponent: () =>
          import('./features/reviews/pages/reviews.page').then((m) => m.ReviewsPage),
      },
      {
        path: 'notifications',
        loadComponent: () =>
          import('./features/notifications/pages/notifications.page').then(
            (m) => m.NotificationsPage
          ),
      },
      {
        path: 'admin',
        loadComponent: () => import('./features/admin/pages/admin.page').then((m) => m.AdminPage),
      },
      {
        path: 'planning',
        loadComponent: () =>
          import('./features/planning/pages/planning.page').then((m) => m.PlanningPage),
      },
      {
        path: 'calendar',
        loadComponent: () =>
          import('./features/calendar/pages/calendar.page').then((m) => m.CalendarPage),
      },
      {
        path: 'pro-dev',
        loadComponent: () =>
          import('./features/pro-dev/pages/pro-dev.page').then((m) => m.ProDevPage),
      },
      {
        path: 'activity',
        loadComponent: () =>
          import('./features/analytics/pages/activity.page').then((m) => m.ActivityPage),
      },
    ],
  },
  { path: '**', redirectTo: '' },
];
