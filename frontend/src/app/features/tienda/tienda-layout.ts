import { Component, inject } from '@angular/core';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from '../../core/auth/auth.service';
import { CarritoService } from './carrito/carrito.service';

@Component({
  selector: 'app-tienda-layout',
  imports: [RouterLink, RouterLinkActive, RouterOutlet],
  templateUrl: './tienda-layout.html',
})
export class TiendaLayout {
  private readonly router = inject(Router);
  protected readonly auth = inject(AuthService);
  protected readonly carrito = inject(CarritoService);

  protected salir(): void {
    this.auth.cerrarSesion();
    this.router.navigateByUrl('/');
  }
}
