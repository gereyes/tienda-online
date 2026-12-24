import { AbstractControl, ValidationErrors } from '@angular/forms';

// Validators.required acepta espacios en blanco y la API no.
export function requerido(control: AbstractControl): ValidationErrors | null {
  if (String(control.value ?? '').trim() === '') {
    return { required: true };
  }

  return null;
}
