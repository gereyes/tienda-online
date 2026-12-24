import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { Component } from '@angular/core';
import { adminGuard } from './auth.guard';
import { authInterceptor } from './auth.interceptor';
import { Sesion } from './auth.models';
import { AuthService } from './auth.service';

@Component({ template: '' })
class Pagina {}

function crearSesion(rol: Sesion['rol'], minutos = 60): Sesion {
  const expiraEn = new Date(Date.now() + minutos * 60000).toISOString();
  return { token: 'abc', expiraEn, email: 'ana@correo.com', rol };
}

function guardar(sesion: Sesion): void {
  localStorage.setItem('sesion', JSON.stringify(sesion));
}

describe('Autenticación', () => {
  let http: HttpTestingController;

  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(withInterceptors([authInterceptor])),
        provideHttpClientTesting(),
        provideRouter([
          { path: '', component: Pagina },
          { path: 'login', component: Pagina },
          { path: 'admin', component: Pagina, canActivate: [adminGuard] },
        ]),
      ],
    });
    http = TestBed.inject(HttpTestingController);
  });

  it('guarda la sesión al entrar y la borra al salir', () => {
    const auth = TestBed.inject(AuthService);
    auth.login({ email: 'ana@correo.com', password: '12345678' }).subscribe();
    http.expectOne('/api/auth/login').flush(crearSesion('Admin'));

    expect(auth.esAdmin()).toBe(true);
    expect(localStorage.getItem('sesion')).toContain('abc');

    auth.cerrarSesion();
    expect(auth.sesion()).toBeNull();
    expect(localStorage.getItem('sesion')).toBeNull();
  });

  it('ignora una sesión vencida', () => {
    guardar(crearSesion('Admin', -1));

    expect(TestBed.inject(AuthService).sesion()).toBeNull();
  });

  it('envía el token en las peticiones a la API', () => {
    guardar(crearSesion('Admin'));
    TestBed.inject(HttpClient).get('/api/clientes').subscribe();

    const peticion = http.expectOne('/api/clientes');
    expect(peticion.request.headers.get('Authorization')).toBe('Bearer abc');
  });

  it('cierra la sesión si la API responde 401', () => {
    guardar(crearSesion('Admin'));
    TestBed.inject(HttpClient)
      .get('/api/clientes')
      .subscribe({ error: () => undefined });
    http.expectOne('/api/clientes').flush(null, { status: 401, statusText: 'Unauthorized' });

    expect(TestBed.inject(AuthService).sesion()).toBeNull();
  });

  it('manda al login a quien no ha iniciado sesión', async () => {
    await RouterTestingHarness.create('/admin');

    expect(TestBed.inject(Router).url).toBe('/login?volver=%2Fadmin');
  });

  it('no deja entrar a un cliente al administrador', async () => {
    guardar(crearSesion('Cliente'));
    await RouterTestingHarness.create('/admin');

    expect(TestBed.inject(Router).url).toBe('/');
  });

  it('deja entrar al administrador', async () => {
    guardar(crearSesion('Admin'));
    await RouterTestingHarness.create('/admin');

    expect(TestBed.inject(Router).url).toBe('/admin');
  });
});
