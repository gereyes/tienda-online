import { DIALOG_DATA, DialogRef } from '@angular/cdk/dialog';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, OnInit, signal } from '@angular/core';
import { forkJoin } from 'rxjs';
import { mensajeDeError } from '../../../core/mensaje-de-error';
import { AvisosService } from '../../../shared/avisos.service';
import { TiendasService } from '../tiendas/tiendas.service';
import { Articulo, ArticulosService } from './articulos.service';

interface StockDeTienda {
  tiendaId: number;
  sucursal: string;
  stock: number | null;
}

@Component({
  selector: 'app-existencias',
  templateUrl: './existencias.html',
})
export class Existencias implements OnInit {
  private readonly service = inject(ArticulosService);
  private readonly tiendasService = inject(TiendasService);
  private readonly avisos = inject(AvisosService);
  protected readonly modal = inject<DialogRef<boolean>>(DialogRef);
  protected readonly articulo = inject<Articulo>(DIALOG_DATA);

  protected readonly tiendas = signal<StockDeTienda[]>([]);
  protected readonly cargando = signal(true);
  protected readonly error = signal('');

  ngOnInit(): void {
    this.cargar();
  }

  protected guardar(tiendaId: number, stock: number): void {
    if (!Number.isInteger(stock) || stock < 0 || stock > 1000000) {
      this.error.set('El stock debe ser un número entero entre 0 y 1,000,000.');
      return;
    }

    this.service.guardarExistencia(this.articulo.id, tiendaId, stock).subscribe({
      next: () => {
        this.avisos.exito('Stock guardado.');
        this.cargar();
      },
      error: (error: HttpErrorResponse) => this.error.set(mensajeDeError(error)),
    });
  }

  protected quitar(tiendaId: number): void {
    this.service.quitarDeTienda(this.articulo.id, tiendaId).subscribe({
      next: () => {
        this.avisos.exito('Artículo quitado de la tienda.');
        this.cargar();
      },
      error: (error: HttpErrorResponse) => this.error.set(mensajeDeError(error)),
    });
  }

  private cargar(): void {
    this.error.set('');
    forkJoin({
      tiendas: this.tiendasService.listar(),
      articulo: this.service.obtener(this.articulo.id),
    }).subscribe({
      next: ({ tiendas, articulo }) => {
        const filas = tiendas.map((tienda) => {
          const existencia = articulo.existencias.find((e) => e.tiendaId === tienda.id);
          return {
            tiendaId: tienda.id,
            sucursal: tienda.sucursal,
            stock: existencia?.stock ?? null,
          };
        });
        this.tiendas.set(filas);
        this.cargando.set(false);
      },
      error: (error: HttpErrorResponse) => {
        this.error.set(mensajeDeError(error));
        this.cargando.set(false);
      },
    });
  }
}
