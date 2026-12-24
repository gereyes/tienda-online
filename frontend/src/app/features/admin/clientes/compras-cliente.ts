import { DIALOG_DATA, DialogRef } from '@angular/cdk/dialog';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, OnInit, signal } from '@angular/core';
import { mensajeDeError } from '../../../core/mensaje-de-error';
import { Compra, ComprasService } from '../../tienda/compras/compras.service';
import { ListaCompras } from '../../tienda/compras/lista-compras';
import { Cliente } from './clientes.service';

@Component({
  selector: 'app-compras-cliente',
  imports: [ListaCompras],
  templateUrl: './compras-cliente.html',
})
export class ComprasCliente implements OnInit {
  private readonly service = inject(ComprasService);
  protected readonly modal = inject<DialogRef<boolean>>(DialogRef);
  protected readonly cliente = inject<Cliente>(DIALOG_DATA);

  protected readonly compras = signal<Compra[]>([]);
  protected readonly cargando = signal(true);
  protected readonly error = signal('');

  ngOnInit(): void {
    this.service.deCliente(this.cliente.id).subscribe({
      next: (compras) => {
        this.compras.set(compras);
        this.cargando.set(false);
      },
      error: (error: HttpErrorResponse) => {
        this.error.set(mensajeDeError(error));
        this.cargando.set(false);
      },
    });
  }
}
