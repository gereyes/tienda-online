import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { ComprasService } from './compras.service';

describe('ComprasService', () => {
  it('no envía el precio al confirmar', () => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    const articulo = {
      articuloId: 1,
      codigo: 'M-01',
      nombre: 'Mouse',
      descripcion: 'Mouse',
      precio: 100,
      imagenUrl: null,
      tiendaId: 3,
      sucursal: 'Centro',
      stock: 5,
      cantidad: 2,
    };

    TestBed.inject(ComprasService).confirmar([articulo]).subscribe();

    const peticion = TestBed.inject(HttpTestingController).expectOne('/api/compras');
    expect(peticion.request.body).toEqual({
      articulos: [{ articuloId: 1, tiendaId: 3, cantidad: 2 }],
    });
  });
});
