import { DIALOG_DATA, DialogRef } from '@angular/cdk/dialog';
import { TestBed } from '@angular/core/testing';
import { of } from 'rxjs';
import { TiendaForm } from './tienda-form';
import { Tienda, TiendasService } from './tiendas.service';

describe('TiendaForm', () => {
  const service = { crear: vi.fn(), actualizar: vi.fn() };
  const modal = { close: vi.fn() };

  async function abrir(tienda: Tienda | null): Promise<HTMLElement> {
    TestBed.configureTestingModule({
      providers: [
        { provide: TiendasService, useValue: service },
        { provide: DialogRef, useValue: modal },
        { provide: DIALOG_DATA, useValue: tienda },
      ],
    });
    const fixture = TestBed.createComponent(TiendaForm);
    await fixture.whenStable();
    return fixture.nativeElement;
  }

  beforeEach(() => {
    vi.resetAllMocks();
    service.crear.mockReturnValue(of({}));
    service.actualizar.mockReturnValue(of(undefined));
  });

  it('no guarda si faltan datos', async () => {
    const html = await abrir(null);
    html.querySelector<HTMLButtonElement>('button[type=submit]')!.click();

    expect(service.crear).not.toHaveBeenCalled();
  });

  it('crea la tienda y cierra la ventana', async () => {
    const html = await abrir(null);
    escribir(html, '#sucursal', 'Centro');
    escribir(html, '#direccion', 'Calle 60');
    html.querySelector<HTMLButtonElement>('button[type=submit]')!.click();

    expect(service.crear).toHaveBeenCalledWith({ sucursal: 'Centro', direccion: 'Calle 60' });
    expect(modal.close).toHaveBeenCalledWith(true);
  });

  it('actualiza la tienda que recibe', async () => {
    const html = await abrir({ id: 5, sucursal: 'Centro', direccion: 'Calle 60' });
    escribir(html, '#sucursal', 'Norte');
    html.querySelector<HTMLButtonElement>('button[type=submit]')!.click();

    expect(service.actualizar).toHaveBeenCalledWith(5, {
      sucursal: 'Norte',
      direccion: 'Calle 60',
    });
  });
});

function escribir(html: HTMLElement, selector: string, valor: string): void {
  const campo = html.querySelector<HTMLInputElement>(selector)!;
  campo.value = valor;
  campo.dispatchEvent(new Event('input'));
}
