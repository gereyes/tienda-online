import { Component, inject } from '@angular/core';
import { AvisosService } from './avisos.service';

@Component({
  selector: 'app-avisos',
  template: `
    <div class="fixed right-4 bottom-4 z-[2000] flex w-80 flex-col gap-2" aria-live="polite">
      @for (aviso of avisos(); track aviso.id) {
        <p
          class="tarjeta border-l-4 px-4 py-3 text-sm shadow-lg"
          [class.border-l-green-600]="aviso.tipo === 'exito'"
          [class.border-l-red-600]="aviso.tipo === 'error'"
        >
          {{ aviso.texto }}
        </p>
      }
    </div>
  `,
})
export class Avisos {
  protected readonly avisos = inject(AvisosService).avisos;
}
