import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Cliente, DatosCliente } from '../../admin/clientes/clientes.service';

@Injectable({ providedIn: 'root' })
export class MiCuentaService {
  private readonly http = inject(HttpClient);
  private readonly url = '/api/mi-cuenta';

  obtener(): Observable<Cliente> {
    return this.http.get<Cliente>(this.url);
  }

  actualizar(datos: DatosCliente): Observable<void> {
    return this.http.put<void>(this.url, datos);
  }
}
