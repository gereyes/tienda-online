import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, OnInit, signal } from '@angular/core';
import { mensajeDeError } from '../../../core/mensaje-de-error';
import { AvisosService } from '../../../shared/avisos.service';
import { ModalService } from '../../../shared/modal.service';
import { Tienda, TiendasService } from './tiendas.service';
import { TiendaForm } from './tienda-form';

@Component({
  selector: 'app-tiendas',
  templateUrl: './tiendas.html',
})
export class Tiendas implements OnInit {
  private readonly service = inject(TiendasService);
  private readonly modal = inject(ModalService);
  private readonly avisos = inject(AvisosService);

  protected readonly tiendas = signal<Tienda[]>([]);
  protected readonly cargando = signal(true);
  protected readonly error = signal('');

  ngOnInit(): void {
    this.cargar();
  }

  protected abrirFormulario(tienda?: Tienda): void {
    this.modal.abrir(TiendaForm, tienda).subscribe((guardado) => {
      if (guardado) {
        this.avisos.exito('Tienda guardada.');
        this.cargar();
      }
    });
  }

  protected desactivar(tienda: Tienda): void {
    this.modal
      .confirmar({
        titulo: 'Desactivar tienda',
        mensaje: `${tienda.sucursal} ya no aparecerá en la tienda. Sus ventas se conservan.`,
        boton: 'Desactivar',
      })
      .subscribe((confirmado) => {
        if (confirmado) {
          this.confirmarDesactivar(tienda.id);
        }
      });
  }

  private confirmarDesactivar(id: number): void {
    this.service.desactivar(id).subscribe({
      next: () => {
        this.avisos.exito('Tienda desactivada.');
        this.cargar();
      },
      error: (error: HttpErrorResponse) => this.avisos.error(mensajeDeError(error)),
    });
  }

  private cargar(): void {
    this.error.set('');
    this.service.listar().subscribe({
      next: (tiendas) => {
        this.tiendas.set(tiendas);
        this.cargando.set(false);
      },
      error: (error: HttpErrorResponse) => {
        this.error.set(mensajeDeError(error));
        this.cargando.set(false);
      },
    });
  }
}
