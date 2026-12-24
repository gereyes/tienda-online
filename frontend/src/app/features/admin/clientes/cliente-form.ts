import { DIALOG_DATA, DialogRef } from '@angular/cdk/dialog';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Observable } from 'rxjs';
import { mensajeDeError } from '../../../core/mensaje-de-error';
import { ErrorCampo } from '../../../shared/error-campo';
import { requerido } from '../../../shared/requerido';
import { Cliente, ClientesService } from './clientes.service';

@Component({
  selector: 'app-cliente-form',
  imports: [ReactiveFormsModule, ErrorCampo],
  templateUrl: './cliente-form.html',
})
export class ClienteForm {
  private readonly service = inject(ClientesService);
  protected readonly modal = inject<DialogRef<boolean>>(DialogRef);
  protected readonly cliente = inject<Cliente | null>(DIALOG_DATA);

  protected readonly error = signal('');
  protected readonly guardando = signal(false);
  protected readonly form = inject(FormBuilder).nonNullable.group({
    nombre: [this.cliente?.nombre ?? '', [requerido, Validators.maxLength(100)]],
    apellidos: [this.cliente?.apellidos ?? '', [requerido, Validators.maxLength(150)]],
    direccion: [this.cliente?.direccion ?? '', [requerido, Validators.maxLength(300)]],
    email: ['', [Validators.required, Validators.email, Validators.maxLength(256)]],
    password: ['', [requerido, Validators.minLength(8), Validators.maxLength(100)]],
  });

  constructor() {
    // El correo y la contraseña solo se piden al crear la cuenta.
    if (this.cliente) {
      this.form.controls.email.disable();
      this.form.controls.password.disable();
    }
  }

  protected guardar(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.error.set('');
    this.guardando.set(true);
    this.enviar().subscribe({
      next: () => this.modal.close(true),
      error: (error: HttpErrorResponse) => {
        this.error.set(mensajeDeError(error));
        this.guardando.set(false);
      },
    });
  }

  private enviar(): Observable<unknown> {
    const { nombre, apellidos, direccion, email, password } = this.form.getRawValue();
    if (this.cliente) {
      return this.service.actualizar(this.cliente.id, { nombre, apellidos, direccion });
    }

    return this.service.crear({ nombre, apellidos, direccion, email, password });
  }
}
