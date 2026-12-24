import { CurrencyPipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, OnInit, signal } from '@angular/core';
import { mensajeDeError } from '../../../core/mensaje-de-error';
import { AvisosService } from '../../../shared/avisos.service';
import { Tienda, TiendasService } from '../../admin/tiendas/tiendas.service';
import { CarritoService } from '../carrito/carrito.service';
import { ArticuloCatalogo, CatalogoService } from './catalogo.service';

@Component({
  selector: 'app-catalogo',
  imports: [CurrencyPipe],
  templateUrl: './catalogo.html',
})
export class Catalogo implements OnInit {
  private readonly service = inject(CatalogoService);
  private readonly tiendasService = inject(TiendasService);
  private readonly carrito = inject(CarritoService);
  private readonly avisos = inject(AvisosService);

  protected readonly articulos = signal<ArticuloCatalogo[]>([]);
  protected readonly tiendas = signal<Tienda[]>([]);
  protected readonly cargando = signal(true);
  protected readonly error = signal('');

  ngOnInit(): void {
    this.buscar('', '');
    this.tiendasService.listar().subscribe({
      next: (tiendas) => this.tiendas.set(tiendas),
      error: (error: HttpErrorResponse) => this.error.set(mensajeDeError(error)),
    });
  }

  protected buscar(texto: string, tiendaId: string): void {
    this.error.set('');
    this.service.buscar(texto, tiendaId).subscribe({
      next: (articulos) => {
        this.articulos.set(articulos);
        this.cargando.set(false);
      },
      error: (error: HttpErrorResponse) => {
        this.error.set(mensajeDeError(error));
        this.cargando.set(false);
      },
    });
  }

  protected agregar(articulo: ArticuloCatalogo): void {
    if (this.carrito.agregar(articulo)) {
      this.avisos.exito(`${articulo.nombre} se agregó al carrito.`);
      return;
    }

    this.avisos.error(`Ya tienes en el carrito todo el stock de ${articulo.nombre}.`);
  }
}
