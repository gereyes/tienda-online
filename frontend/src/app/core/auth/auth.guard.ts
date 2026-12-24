import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from './auth.service';

export const adminGuard: CanActivateFn = (route, state) => {
  const auth = inject(AuthService);
  const router = inject(Router);

  if (auth.esAdmin()) {
    return true;
  }

  if (auth.sesion()) {
    return router.createUrlTree(['/']);
  }

  return router.createUrlTree(['/login'], { queryParams: { volver: state.url } });
};

export const clienteGuard: CanActivateFn = (route, state) => {
  const auth = inject(AuthService);
  const router = inject(Router);

  if (auth.esCliente()) {
    return true;
  }

  if (auth.sesion()) {
    return router.createUrlTree(['/']);
  }

  return router.createUrlTree(['/login'], { queryParams: { volver: state.url } });
};

// Quien ya inició sesión no necesita ver el login ni el registro.
export const invitadoGuard: CanActivateFn = () => {
  const auth = inject(AuthService);
  const router = inject(Router);

  if (!auth.sesion()) {
    return true;
  }

  return router.createUrlTree([auth.esAdmin() ? '/admin' : '/']);
};
