import { HttpClient } from '@angular/common/http';
import { computed, inject, Injectable, signal } from '@angular/core';
import { Observable, tap } from 'rxjs';
import { DatosLogin, DatosRegistro, Sesion } from './auth.models';

const CLAVE = 'sesion';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly _sesion = signal<Sesion | null>(this.leerSesion());

  readonly sesion = this._sesion.asReadonly();
  readonly esAdmin = computed(() => this._sesion()?.rol === 'Admin');
  readonly esCliente = computed(() => this._sesion()?.rol === 'Cliente');

  login(datos: DatosLogin): Observable<Sesion> {
    return this.http
      .post<Sesion>('/api/auth/login', datos)
      .pipe(tap((sesion) => this.guardarSesion(sesion)));
  }

  registrar(datos: DatosRegistro): Observable<Sesion> {
    return this.http
      .post<Sesion>('/api/auth/registro', datos)
      .pipe(tap((sesion) => this.guardarSesion(sesion)));
  }

  cerrarSesion(): void {
    localStorage.removeItem(CLAVE);
    this._sesion.set(null);
  }

  private guardarSesion(sesion: Sesion): void {
    localStorage.setItem(CLAVE, JSON.stringify(sesion));
    this._sesion.set(sesion);
  }

  private leerSesion(): Sesion | null {
    const guardada = localStorage.getItem(CLAVE);
    if (!guardada) {
      return null;
    }

    const sesion: Sesion = JSON.parse(guardada);
    if (new Date(sesion.expiraEn) <= new Date()) {
      localStorage.removeItem(CLAVE);
      return null;
    }

    return sesion;
  }
}
