import { computed, Injectable, signal } from '@angular/core';
import { ArticuloCatalogo } from '../catalogo/catalogo.service';

const CLAVE = 'carrito';

export interface ArticuloCarrito extends ArticuloCatalogo {
  cantidad: number;
}

@Injectable({ providedIn: 'root' })
export class CarritoService {
  private readonly _articulos = signal<ArticuloCarrito[]>(this.leer());

  readonly articulos = this._articulos.asReadonly();
  readonly piezas = computed(() => this._articulos().reduce((suma, a) => suma + a.cantidad, 0));
  readonly total = computed(() =>
    this._articulos().reduce((suma, a) => suma + a.precio * a.cantidad, 0),
  );

  // Regresa false si ya no hay más stock para agregar.
  agregar(articulo: ArticuloCatalogo): boolean {
    const actual = this._articulos().find((a) => this.esElMismo(a, articulo));
    const cantidad = (actual?.cantidad ?? 0) + 1;
    if (cantidad > articulo.stock) {
      return false;
    }

    if (actual) {
      this.cambiarCantidad(actual, cantidad);
    } else {
      this.guardar([...this._articulos(), { ...articulo, cantidad }]);
    }

    return true;
  }

  cambiarCantidad(articulo: ArticuloCarrito, cantidad: number): void {
    this.guardar(
      this._articulos().map((a) => (this.esElMismo(a, articulo) ? { ...a, cantidad } : a)),
    );
  }

  quitar(articulo: ArticuloCarrito): void {
    this.guardar(this._articulos().filter((a) => !this.esElMismo(a, articulo)));
  }

  vaciar(): void {
    this.guardar([]);
  }

  // El precio o el stock pudieron cambiar desde que se agregó el artículo.
  actualizar(catalogo: ArticuloCatalogo[]): void {
    this.guardar(
      this._articulos().map((articulo) => {
        const actual = catalogo.find((a) => this.esElMismo(a, articulo));
        if (!actual) {
          return { ...articulo, stock: 0 };
        }

        return { ...actual, cantidad: articulo.cantidad };
      }),
    );
  }

  // El mismo artículo en otra tienda va en otro renglón.
  private esElMismo(a: ArticuloCatalogo, b: ArticuloCatalogo): boolean {
    return a.articuloId === b.articuloId && a.tiendaId === b.tiendaId;
  }

  private guardar(articulos: ArticuloCarrito[]): void {
    localStorage.setItem(CLAVE, JSON.stringify(articulos));
    this._articulos.set(articulos);
  }

  private leer(): ArticuloCarrito[] {
    return JSON.parse(localStorage.getItem(CLAVE) ?? '[]');
  }
}
