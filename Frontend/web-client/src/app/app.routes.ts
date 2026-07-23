import { Routes } from '@angular/router';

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
    path: 'dashboard',
    loadComponent: () => import('./domain/dashboard/dashboard').then(c => c.Dashboard)
  },
  {
    path: '',
    redirectTo: '/login',
    pathMatch: 'full'
  },
  {
    path: '**',
    redirectTo: '/login'
  }
];
