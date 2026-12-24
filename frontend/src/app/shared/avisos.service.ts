import { Injectable, signal } from '@angular/core';

export interface Aviso {
  id: number;
  texto: string;
  tipo: 'exito' | 'error';
}

@Injectable({ providedIn: 'root' })
export class AvisosService {
  private readonly _avisos = signal<Aviso[]>([]);
  private siguienteId = 1;

  readonly avisos = this._avisos.asReadonly();

  exito(texto: string): void {
    this.mostrar(texto, 'exito');
  }

  error(texto: string): void {
    this.mostrar(texto, 'error');
  }

  private mostrar(texto: string, tipo: Aviso['tipo']): void {
    const id = this.siguienteId++;
    this._avisos.update((avisos) => [...avisos, { id, texto, tipo }]);

    setTimeout(() => {
      this._avisos.update((avisos) => avisos.filter((aviso) => aviso.id !== id));
    }, 4000);
  }
}
