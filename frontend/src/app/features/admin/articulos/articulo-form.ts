import { DIALOG_DATA, DialogRef } from '@angular/cdk/dialog';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { map, Observable, of, switchMap, tap } from 'rxjs';
import { mensajeDeError } from '../../../core/mensaje-de-error';
import { ErrorCampo } from '../../../shared/error-campo';
import { requerido } from '../../../shared/requerido';
import { Articulo, ArticulosService } from './articulos.service';

@Component({
  selector: 'app-articulo-form',
  imports: [ReactiveFormsModule, ErrorCampo],
  templateUrl: './articulo-form.html',
})
export class ArticuloForm {
  private readonly service = inject(ArticulosService);
  protected readonly modal = inject<DialogRef<boolean>>(DialogRef);
  protected readonly articulo = inject<Articulo | null>(DIALOG_DATA);

  protected readonly error = signal('');
  protected readonly guardando = signal(false);
  protected readonly form = inject(FormBuilder).nonNullable.group({
    codigo: [this.articulo?.codigo ?? '', [requerido, Validators.maxLength(50)]],
    nombre: [this.articulo?.nombre ?? '', [requerido, Validators.maxLength(150)]],
    descripcion: [this.articulo?.descripcion ?? '', [requerido, Validators.maxLength(1000)]],
    precio: [
      this.articulo?.precio ?? 0,
      [Validators.required, Validators.min(0.01), Validators.max(9999999.99)],
    ],
  });

  private id = this.articulo?.id;
  private imagen: File | null = null;
  protected readonly vistaPrevia = signal(this.articulo?.imagenUrl ?? null);

  protected elegirImagen(event: Event): void {
    const input = event.target as HTMLInputElement;
    this.imagen = input.files?.[0] ?? null;

    if (!this.imagen) {
      this.vistaPrevia.set(this.articulo?.imagenUrl ?? null);
      return;
    }

    const lector = new FileReader();
    lector.onload = () => this.vistaPrevia.set(lector.result as string);
    lector.readAsDataURL(this.imagen);
  }

  protected guardar(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.error.set('');
    this.guardando.set(true);
    this.guardarDatos()
      .pipe(switchMap((id) => this.guardarImagen(id)))
      .subscribe({
        next: () => this.modal.close(true),
        error: (error: HttpErrorResponse) => {
          this.error.set(mensajeDeError(error));
          this.guardando.set(false);
        },
      });
  }

  private guardarDatos(): Observable<number> {
    const datos = this.form.getRawValue();
    if (this.id) {
      const id = this.id;
      return this.service.actualizar(id, datos).pipe(map(() => id));
    }

    // Se guarda el id por si falla la imagen: al reintentar se actualiza en vez de crear otro.
    return this.service.crear(datos).pipe(
      map((articulo) => articulo.id),
      tap((id) => (this.id = id)),
    );
  }

  private guardarImagen(id: number): Observable<unknown> {
    if (!this.imagen) {
      return of(null);
    }

    return this.service.cambiarImagen(id, this.imagen);
  }
}
