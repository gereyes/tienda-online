import { Routes } from '@angular/router';
import { adminGuard, invitadoGuard } from './core/auth/auth.guard';

export const routes: Routes = [
  {
    path: '',
    pathMatch: 'full',
    title: 'Tienda Online',
    loadComponent: () => import('./features/inicio/inicio').then((m) => m.Inicio),
  },
  {
    path: 'login',
    title: 'Iniciar sesión',
    canActivate: [invitadoGuard],
    loadComponent: () => import('./features/auth/login').then((m) => m.Login),
  },
  {
    path: 'registro',
    title: 'Crear cuenta',
    canActivate: [invitadoGuard],
    loadComponent: () => import('./features/auth/registro').then((m) => m.Registro),
  },
  {
    path: 'admin',
    canActivate: [adminGuard],
    loadComponent: () => import('./features/admin/admin-layout').then((m) => m.AdminLayout),
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'tiendas' },
      {
        path: 'tiendas',
        title: 'Tiendas',
        loadComponent: () => import('./features/admin/tiendas/tiendas').then((m) => m.Tiendas),
      },
      {
        path: 'articulos',
        title: 'Artículos',
        loadComponent: () =>
          import('./features/admin/articulos/articulos').then((m) => m.Articulos),
      },
      {
        path: 'clientes',
        title: 'Clientes',
        loadComponent: () => import('./features/admin/clientes/clientes').then((m) => m.Clientes),
      },
    ],
  },
  { path: '**', redirectTo: '' },
];
