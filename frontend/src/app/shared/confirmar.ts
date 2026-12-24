import { DIALOG_DATA, DialogRef } from '@angular/cdk/dialog';
import { Component, inject } from '@angular/core';

export interface DatosConfirmar {
  titulo: string;
  mensaje: string;
  boton: string;
}

@Component({
  selector: 'app-confirmar',
  template: `
    <div class="tarjeta p-6">
      <h2 id="titulo-modal" class="text-lg font-semibold">{{ datos.titulo }}</h2>
      <p class="mt-2 text-sm text-zinc-600">{{ datos.mensaje }}</p>
      <div class="mt-6 flex justify-end gap-2">
        <button type="button" class="btn btn-secundario" (click)="modal.close()">Cancelar</button>
        <button type="button" class="btn btn-peligro" (click)="modal.close(true)">
          {{ datos.boton }}
        </button>
      </div>
    </div>
  `,
})
export class Confirmar {
  protected readonly datos = inject<DatosConfirmar>(DIALOG_DATA);
  protected readonly modal = inject<DialogRef<boolean>>(DialogRef);
}
