import { Routes } from '@angular/router';
import { adminGuard, clienteGuard, invitadoGuard } from './core/auth/auth.guard';

export const routes: Routes = [
  {
    path: '',
    loadComponent: () => import('./features/tienda/tienda-layout').then((m) => m.TiendaLayout),
    children: [
      {
        path: '',
        pathMatch: 'full',
        title: 'Tienda Online',
        loadComponent: () => import('./features/tienda/catalogo/catalogo').then((m) => m.Catalogo),
      },
      {
        path: 'carrito',
        title: 'Carrito',
        loadComponent: () => import('./features/tienda/carrito/carrito').then((m) => m.Carrito),
      },
      {
        path: 'mis-compras',
        title: 'Mis compras',
        canActivate: [clienteGuard],
        loadComponent: () =>
          import('./features/tienda/compras/mis-compras').then((m) => m.MisCompras),
      },
      {
        path: 'mi-cuenta',
        title: 'Mi cuenta',
        canActivate: [clienteGuard],
        loadComponent: () =>
          import('./features/tienda/mi-cuenta/mi-cuenta').then((m) => m.MiCuenta),
      },
    ],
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
