import { Dialog } from '@angular/cdk/dialog';
import { ComponentType } from '@angular/cdk/portal';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Confirmar, DatosConfirmar } from './confirmar';

@Injectable({ providedIn: 'root' })
export class ModalService {
  private readonly dialog = inject(Dialog);

  // Regresa true si se guardó algo, o undefined si se cerró sin guardar.
  abrir<T>(componente: ComponentType<T>, data?: unknown): Observable<boolean | undefined> {
    return this.dialog.open<boolean>(componente, {
      data,
      width: '32rem',
      maxWidth: '95vw',
      ariaLabelledBy: 'titulo-modal',
    }).closed;
  }

  confirmar(datos: DatosConfirmar): Observable<boolean | undefined> {
    return this.abrir(Confirmar, datos);
  }
}
