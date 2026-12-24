import { HttpErrorResponse } from '@angular/common/http';

export function mensajeDeError(error: HttpErrorResponse): string {
  if (error.status === 0) {
    return 'No se pudo conectar con el servidor.';
  }

  if (error.status === 429) {
    return 'Demasiados intentos. Espera un minuto y vuelve a intentar.';
  }

  if (error.status === 404) {
    return 'El registro ya no existe.';
  }

  if (error.status === 413) {
    return 'La imagen no debe pesar más de 2 MB.';
  }

  // Los errores de validación traen "errors" y su título viene en inglés.
  if (error.error?.errors) {
    return 'Revisa los datos e intenta de nuevo.';
  }

  if (error.status < 500 && error.error?.title) {
    return error.error.title;
  }

  return 'Ocurrió un error. Intenta de nuevo.';
}
