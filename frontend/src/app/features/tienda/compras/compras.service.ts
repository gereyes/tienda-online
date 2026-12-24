import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ArticuloCarrito } from '../carrito/carrito.service';

export interface ArticuloComprado {
  articuloId: number;
  articulo: string;
  sucursal: string;
  cantidad: number;
  precioUnitario: number;
}

export interface Compra {
  id: number;
  fecha: string;
  total: number;
  articulos: ArticuloComprado[];
}

@Injectable({ providedIn: 'root' })
export class ComprasService {
  private readonly http = inject(HttpClient);

  // No se envía el precio: la API lo toma de la base de datos.
  confirmar(carrito: ArticuloCarrito[]): Observable<{ id: number }> {
    const articulos = carrito.map(({ articuloId, tiendaId, cantidad }) => ({
      articuloId,
      tiendaId,
      cantidad,
    }));

    return this.http.post<{ id: number }>('/api/compras', { articulos });
  }

  misCompras(): Observable<Compra[]> {
    return this.http.get<Compra[]>('/api/mi-cuenta/compras');
  }

  deCliente(clienteId: number): Observable<Compra[]> {
    return this.http.get<Compra[]>(`/api/clientes/${clienteId}/compras`);
  }
}
