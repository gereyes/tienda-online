import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';
import { AuthService } from './auth.service';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const auth = inject(AuthService);
  const router = inject(Router);
  const sesion = auth.sesion();

  if (!sesion || !req.url.startsWith('/api/')) {
    return next(req);
  }

  const conToken = req.clone({ setHeaders: { Authorization: `Bearer ${sesion.token}` } });

  return next(conToken).pipe(
    catchError((error: HttpErrorResponse) => {
      // El token ya venció: se pide iniciar sesión otra vez.
      if (error.status === 401) {
        auth.cerrarSesion();
        router.navigate(['/login'], { queryParams: { volver: router.url } });
      }

      return throwError(() => error);
    }),
  );
};
