import { TestBed } from '@angular/core/testing';
import { ArticuloCatalogo } from '../catalogo/catalogo.service';
import { CarritoService } from './carrito.service';

const mouse: ArticuloCatalogo = {
  articuloId: 1,
  codigo: 'M-01',
  nombre: 'Mouse',
  descripcion: 'Mouse inalámbrico',
  precio: 100,
  imagenUrl: null,
  tiendaId: 1,
  sucursal: 'Centro',
  stock: 2,
};

describe('CarritoService', () => {
  let carrito: CarritoService;

  beforeEach(() => {
    localStorage.clear();
    carrito = TestBed.inject(CarritoService);
  });

  it('suma la cantidad si el artículo ya estaba', () => {
    carrito.agregar(mouse);
    carrito.agregar(mouse);

    expect(carrito.articulos().length).toBe(1);
    expect(carrito.piezas()).toBe(2);
    expect(carrito.total()).toBe(200);
  });

  it('no deja agregar más piezas que el stock', () => {
    carrito.agregar(mouse);
    carrito.agregar(mouse);

    expect(carrito.agregar(mouse)).toBe(false);
    expect(carrito.piezas()).toBe(2);
  });

  it('separa el mismo artículo de otra tienda', () => {
    carrito.agregar(mouse);
    carrito.agregar({ ...mouse, tiendaId: 2, sucursal: 'Norte' });

    expect(carrito.articulos().length).toBe(2);
  });

  it('actualiza el precio y marca sin stock lo que ya no existe', () => {
    const teclado = { ...mouse, articuloId: 2, nombre: 'Teclado' };
    carrito.agregar(mouse);
    carrito.agregar(teclado);

    carrito.actualizar([{ ...mouse, precio: 150 }]);

    expect(carrito.articulos()[0].precio).toBe(150);
    expect(carrito.articulos()[1].stock).toBe(0);
  });

  it('se conserva al recargar la página', () => {
    carrito.agregar(mouse);
    TestBed.resetTestingModule();

    expect(TestBed.inject(CarritoService).piezas()).toBe(1);
  });
});
