import { HttpErrorResponse } from '@angular/common/http';
import { mensajeDeError } from './mensaje-de-error';

describe('mensajeDeError', () => {
  it('muestra el mensaje que manda la API', () => {
    const error = new HttpErrorResponse({
      status: 409,
      error: { title: 'El correo ya está registrado.' },
    });

    expect(mensajeDeError(error)).toBe('El correo ya está registrado.');
  });

  it('no muestra los detalles de un error del servidor', () => {
    const error = new HttpErrorResponse({ status: 500, error: { title: 'SqlException' } });

    expect(mensajeDeError(error)).toBe('Ocurrió un error. Intenta de nuevo.');
  });
});
