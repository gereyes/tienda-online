import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

export interface ArticuloCatalogo {
  articuloId: number;
  codigo: string;
  nombre: string;
  descripcion: string;
  precio: number;
  imagenUrl: string | null;
  tiendaId: number;
  sucursal: string;
  stock: number;
}

@Injectable({ providedIn: 'root' })
export class CatalogoService {
  private readonly http = inject(HttpClient);

  buscar(texto = '', tiendaId = ''): Observable<ArticuloCatalogo[]> {
    const params: Record<string, string> = {};
    if (texto.trim()) {
      params['texto'] = texto.trim();
    }
    if (tiendaId) {
      params['tiendaId'] = tiendaId;
    }

    return this.http.get<ArticuloCatalogo[]>('/api/catalogo', { params });
  }
}
