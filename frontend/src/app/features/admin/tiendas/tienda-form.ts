import { DIALOG_DATA, DialogRef } from '@angular/cdk/dialog';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Observable } from 'rxjs';
import { mensajeDeError } from '../../../core/mensaje-de-error';
import { ErrorCampo } from '../../../shared/error-campo';
import { requerido } from '../../../shared/requerido';
import { Tienda, TiendasService } from './tiendas.service';

@Component({
  selector: 'app-tienda-form',
  imports: [ReactiveFormsModule, ErrorCampo],
  templateUrl: './tienda-form.html',
})
export class TiendaForm {
  private readonly service = inject(TiendasService);
  protected readonly modal = inject<DialogRef<boolean>>(DialogRef);
  protected readonly tienda = inject<Tienda | null>(DIALOG_DATA);

  protected readonly error = signal('');
  protected readonly guardando = signal(false);
  protected readonly form = inject(FormBuilder).nonNullable.group({
    sucursal: [this.tienda?.sucursal ?? '', [requerido, Validators.maxLength(100)]],
    direccion: [this.tienda?.direccion ?? '', [requerido, Validators.maxLength(300)]],
  });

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
    const datos = this.form.getRawValue();
    if (this.tienda) {
      return this.service.actualizar(this.tienda.id, datos);
    }

    return this.service.crear(datos);
  }
}
