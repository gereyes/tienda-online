import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, OnInit, signal } from '@angular/core';
import { mensajeDeError } from '../../../core/mensaje-de-error';
import { Compra, ComprasService } from './compras.service';
import { ListaCompras } from './lista-compras';

@Component({
  selector: 'app-mis-compras',
  imports: [ListaCompras],
  templateUrl: './mis-compras.html',
})
export class MisCompras implements OnInit {
  private readonly service = inject(ComprasService);

  protected readonly compras = signal<Compra[]>([]);
  protected readonly cargando = signal(true);
  protected readonly error = signal('');

  ngOnInit(): void {
    this.service.misCompras().subscribe({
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
