import { Routes } from '@angular/router';
import { authGuard } from './services/auth.guard';

export const routes: Routes = [
  {
    path: 'login',
    loadComponent: () => import('./domain/auth/login/login').then(c => c.Login)
  },
  {
    path: 'register',
    loadComponent: () => import('./domain/auth/register/register').then(c => c.Register)
  },
  {
    path: 'forgot-password',
    loadComponent: () => import('./domain/auth/forgot-password/forgot-password').then(c => c.ForgotPassword)
  },
  {
    path: 'confirmEmail',
    loadComponent: () => import('./domain/auth/confirm-email/confirm-email').then(c => c.ConfirmEmail)
  },
  {
    path: 'reset-password',
    loadComponent: () => import('./domain/auth/reset-password/reset-password').then(c => c.ResetPassword)
  },
  {
    path: '',
    loadComponent: () => import('./layout/main-layout/main-layout').then(c => c.MainLayout),
    canActivate: [authGuard],
    children: [
      {
        path: '',
        redirectTo: 'dashboard',
        pathMatch: 'full'
      },
      {
        path: 'dashboard',
        loadComponent: () => import('./domain/dashboard/dashboard').then(c => c.Dashboard)
      },
      {
        path: 'settings',
        loadComponent: () => import('./domain/settings/settings').then(c => c.Settings)
      },
      {
        path: 'workouts',
        loadComponent: () => import('./domain/workouts/workouts.component').then(c => c.WorkoutsComponent)
      },
      {
        path: 'workouts/:id',
        loadComponent: () => import('./domain/workouts/workout-plan-details/workout-plan-details.component').then(c => c.WorkoutPlanDetailsComponent)
      },
      {
        path: 'progress',
        loadComponent: () => import('./domain/progress/progress.component').then(c => c.Progress)
      },
      {
        path: 'chat',
        loadComponent: () => import('./domain/chat/chat.component').then(c => c.ChatComponent)
      }
    ]
  },
  {
    path: '',
    redirectTo: '/login',
    pathMatch: 'full'
  }
];
