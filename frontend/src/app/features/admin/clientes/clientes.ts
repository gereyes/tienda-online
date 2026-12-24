import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, OnInit, signal } from '@angular/core';
import { mensajeDeError } from '../../../core/mensaje-de-error';
import { AvisosService } from '../../../shared/avisos.service';
import { ModalService } from '../../../shared/modal.service';
import { Cliente, ClientesService } from './clientes.service';
import { ClienteForm } from './cliente-form';
import { ComprasCliente } from './compras-cliente';

@Component({
  selector: 'app-clientes',
  templateUrl: './clientes.html',
})
export class Clientes implements OnInit {
  private readonly service = inject(ClientesService);
  private readonly modal = inject(ModalService);
  private readonly avisos = inject(AvisosService);

  protected readonly clientes = signal<Cliente[]>([]);
  protected readonly cargando = signal(true);
  protected readonly error = signal('');

  ngOnInit(): void {
    this.cargar();
  }

  protected abrirFormulario(cliente?: Cliente): void {
    this.modal.abrir(ClienteForm, cliente).subscribe((guardado) => {
      if (guardado) {
        this.avisos.exito('Cliente guardado.');
        this.cargar();
      }
    });
  }

  protected abrirCompras(cliente: Cliente): void {
    this.modal.abrir(ComprasCliente, cliente);
  }

  protected desactivar(cliente: Cliente): void {
    this.modal
      .confirmar({
        titulo: 'Desactivar cliente',
        mensaje: `${cliente.nombre} ${cliente.apellidos} ya no podrá iniciar sesión. Sus compras se conservan.`,
        boton: 'Desactivar',
      })
      .subscribe((confirmado) => {
        if (confirmado) {
          this.confirmarDesactivar(cliente.id);
        }
      });
  }

  private confirmarDesactivar(id: number): void {
    this.service.desactivar(id).subscribe({
      next: () => {
        this.avisos.exito('Cliente desactivado.');
        this.cargar();
      },
      error: (error: HttpErrorResponse) => this.avisos.error(mensajeDeError(error)),
    });
  }

  private cargar(): void {
    this.error.set('');
    this.service.listar().subscribe({
      next: (clientes) => {
        this.clientes.set(clientes);
        this.cargando.set(false);
      },
      error: (error: HttpErrorResponse) => {
        this.error.set(mensajeDeError(error));
        this.cargando.set(false);
      },
    });
  }
}
