import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

export interface DatosArticulo {
  codigo: string;
  nombre: string;
  descripcion: string;
  precio: number;
}

export interface Existencia {
  tiendaId: number;
  sucursal: string;
  stock: number;
  fecha: string;
}

export interface Articulo extends DatosArticulo {
  id: number;
  imagenUrl: string | null;
  existencias: Existencia[];
}

@Injectable({ providedIn: 'root' })
export class ArticulosService {
  private readonly http = inject(HttpClient);
  private readonly url = '/api/articulos';

  listar(): Observable<Articulo[]> {
    return this.http.get<Articulo[]>(this.url);
  }

  obtener(id: number): Observable<Articulo> {
    return this.http.get<Articulo>(`${this.url}/${id}`);
  }

  crear(datos: DatosArticulo): Observable<Articulo> {
    return this.http.post<Articulo>(this.url, datos);
  }

  actualizar(id: number, datos: DatosArticulo): Observable<void> {
    return this.http.put<void>(`${this.url}/${id}`, datos);
  }

  desactivar(id: number): Observable<void> {
    return this.http.delete<void>(`${this.url}/${id}`);
  }

  cambiarImagen(id: number, imagen: File): Observable<void> {
    const datos = new FormData();
    datos.append('imagen', imagen);
    return this.http.put<void>(`${this.url}/${id}/imagen`, datos);
  }

  guardarExistencia(id: number, tiendaId: number, stock: number): Observable<void> {
    return this.http.put<void>(`${this.url}/${id}/tiendas/${tiendaId}`, { stock });
  }

  quitarDeTienda(id: number, tiendaId: number): Observable<void> {
    return this.http.delete<void>(`${this.url}/${id}/tiendas/${tiendaId}`);
  }
}
