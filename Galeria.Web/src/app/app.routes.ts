import { Routes } from '@angular/router';
import { authGuard } from './core/services/auth.guard';

export const routes: Routes = [
  {
    path: 'login',
    title: 'Login',
    loadComponent: () => import('./features/pages/login').then((m) => m.Login),
  },
  {
    path: '',
    canActivate: [authGuard],
    loadComponent: () => import('./layouts/home-layout/home-layout').then((m) => m.HomeLayout),
    children: [
      {
        path: '',
        title: 'Início',
        loadComponent: () =>
          import('./features/pages/dashboard/dashboard').then((m) => m.Dashboard),
      },
      {
        path: 'new',
        loadComponent: () =>
          import('./features/pages/new-galeria/new-galeria').then((m) => m.NewGaleria),
      },
      {
        path: 'whatsapp',
        loadComponent: () => import('./features/pages/whats/whats').then((m) => m.WhatsComponent),
      },
    ],
  },
];
