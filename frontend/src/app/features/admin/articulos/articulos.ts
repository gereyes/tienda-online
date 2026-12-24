import { HttpErrorResponse } from '@angular/common/http';
import { CurrencyPipe } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { mensajeDeError } from '../../../core/mensaje-de-error';
import { AvisosService } from '../../../shared/avisos.service';
import { ModalService } from '../../../shared/modal.service';
import { Articulo, ArticulosService } from './articulos.service';
import { ArticuloForm } from './articulo-form';
import { Existencias } from './existencias';

@Component({
  selector: 'app-articulos',
  imports: [CurrencyPipe],
  templateUrl: './articulos.html',
})
export class Articulos implements OnInit {
  private readonly service = inject(ArticulosService);
  private readonly modal = inject(ModalService);
  private readonly avisos = inject(AvisosService);

  protected readonly articulos = signal<Articulo[]>([]);
  protected readonly cargando = signal(true);
  protected readonly error = signal('');

  ngOnInit(): void {
    this.cargar();
  }

  protected abrirFormulario(articulo?: Articulo): void {
    this.modal.abrir(ArticuloForm, articulo).subscribe((guardado) => {
      if (guardado) {
        this.avisos.exito('Artículo guardado.');
        this.cargar();
      }
    });
  }

  protected abrirExistencias(articulo: Articulo): void {
    this.modal.abrir(Existencias, articulo).subscribe(() => this.cargar());
  }

  protected stockTotal(articulo: Articulo): number {
    return articulo.existencias.reduce((total, existencia) => total + existencia.stock, 0);
  }

  protected desactivar(articulo: Articulo): void {
    this.modal
      .confirmar({
        titulo: 'Desactivar artículo',
        mensaje: `${articulo.nombre} ya no aparecerá en la tienda. Sus ventas se conservan.`,
        boton: 'Desactivar',
      })
      .subscribe((confirmado) => {
        if (confirmado) {
          this.confirmarDesactivar(articulo.id);
        }
      });
  }

  private confirmarDesactivar(id: number): void {
    this.service.desactivar(id).subscribe({
      next: () => {
        this.avisos.exito('Artículo desactivado.');
        this.cargar();
      },
      error: (error: HttpErrorResponse) => this.avisos.error(mensajeDeError(error)),
    });
  }

  private cargar(): void {
    this.error.set('');
    this.service.listar().subscribe({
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
}
