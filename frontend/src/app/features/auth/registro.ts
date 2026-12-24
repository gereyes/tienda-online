import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { AuthService } from '../../core/auth/auth.service';
import { mensajeDeError } from '../../core/mensaje-de-error';
import { ErrorCampo } from '../../shared/error-campo';
import { requerido } from '../../shared/requerido';

@Component({
  selector: 'app-registro',
  imports: [ReactiveFormsModule, RouterLink, ErrorCampo],
  templateUrl: './registro.html',
})
export class Registro {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);

  protected readonly error = signal('');
  protected readonly enviando = signal(false);
  protected readonly form = inject(FormBuilder).nonNullable.group({
    nombre: ['', [requerido, Validators.maxLength(100)]],
    apellidos: ['', [requerido, Validators.maxLength(150)]],
    direccion: ['', [requerido, Validators.maxLength(300)]],
    email: ['', [Validators.required, Validators.email, Validators.maxLength(256)]],
    password: ['', [requerido, Validators.minLength(8), Validators.maxLength(100)]],
  });

  protected registrar(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.error.set('');
    this.enviando.set(true);
    this.auth.registrar(this.form.getRawValue()).subscribe({
      next: () => this.router.navigateByUrl(this.route.snapshot.queryParamMap.get('volver') ?? '/'),
      error: (error: HttpErrorResponse) => {
        this.error.set(mensajeDeError(error));
        this.enviando.set(false);
      },
    });
  }
}
