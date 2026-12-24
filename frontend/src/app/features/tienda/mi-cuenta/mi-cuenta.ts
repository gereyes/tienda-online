import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, OnInit, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { mensajeDeError } from '../../../core/mensaje-de-error';
import { AvisosService } from '../../../shared/avisos.service';
import { ErrorCampo } from '../../../shared/error-campo';
import { requerido } from '../../../shared/requerido';
import { MiCuentaService } from './mi-cuenta.service';

@Component({
  selector: 'app-mi-cuenta',
  imports: [ReactiveFormsModule, ErrorCampo],
  templateUrl: './mi-cuenta.html',
})
export class MiCuenta implements OnInit {
  private readonly service = inject(MiCuentaService);
  private readonly avisos = inject(AvisosService);

  protected readonly email = signal('');
  protected readonly error = signal('');
  protected readonly guardando = signal(false);
  protected readonly form = inject(FormBuilder).nonNullable.group({
    nombre: ['', [requerido, Validators.maxLength(100)]],
    apellidos: ['', [requerido, Validators.maxLength(150)]],
    direccion: ['', [requerido, Validators.maxLength(300)]],
  });

  ngOnInit(): void {
    this.service.obtener().subscribe({
      next: (cliente) => {
        this.email.set(cliente.email);
        this.form.patchValue(cliente);
      },
      error: (error: HttpErrorResponse) => this.error.set(mensajeDeError(error)),
    });
  }

  protected guardar(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.error.set('');
    this.guardando.set(true);
    this.service.actualizar(this.form.getRawValue()).subscribe({
      next: () => {
        this.avisos.exito('Tus datos se guardaron.');
        this.guardando.set(false);
      },
      error: (error: HttpErrorResponse) => {
        this.error.set(mensajeDeError(error));
        this.guardando.set(false);
      },
    });
  }
}
