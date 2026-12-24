import { Component, input } from '@angular/core';
import { AbstractControl } from '@angular/forms';

@Component({
  selector: 'app-error-campo',
  template: `
    @if (control().touched && control().invalid) {
      <p class="mt-1 text-xs text-red-600">{{ mensaje() }}</p>
    }
  `,
})
export class ErrorCampo {
  readonly control = input.required<AbstractControl>();

  protected mensaje(): string {
    const control = this.control();

    if (control.hasError('required')) {
      return 'Este campo es obligatorio.';
    }
    if (control.hasError('email')) {
      return 'Escribe un correo válido.';
    }
    if (control.hasError('minlength')) {
      return `Escribe al menos ${control.getError('minlength').requiredLength} caracteres.`;
    }
    if (control.hasError('maxlength')) {
      return `Escribe máximo ${control.getError('maxlength').requiredLength} caracteres.`;
    }
    if (control.hasError('min')) {
      return `El mínimo es ${control.getError('min').min}.`;
    }
    if (control.hasError('max')) {
      return `El máximo es ${control.getError('max').max}.`;
    }

    return 'El valor no es válido.';
  }
}
