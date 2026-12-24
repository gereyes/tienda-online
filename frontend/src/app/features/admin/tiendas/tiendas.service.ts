import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

export interface DatosTienda {
  sucursal: string;
  direccion: string;
}

export interface Tienda extends DatosTienda {
  id: number;
}

@Injectable({ providedIn: 'root' })
export class TiendasService {
  private readonly http = inject(HttpClient);
  private readonly url = '/api/tiendas';

  listar(): Observable<Tienda[]> {
    return this.http.get<Tienda[]>(this.url);
  }

  crear(datos: DatosTienda): Observable<Tienda> {
    return this.http.post<Tienda>(this.url, datos);
  }

  actualizar(id: number, datos: DatosTienda): Observable<void> {
    return this.http.put<void>(`${this.url}/${id}`, datos);
  }

  desactivar(id: number): Observable<void> {
    return this.http.delete<void>(`${this.url}/${id}`);
  }
}
