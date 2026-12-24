import { CurrencyPipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../../core/auth/auth.service';
import { mensajeDeError } from '../../../core/mensaje-de-error';
import { AvisosService } from '../../../shared/avisos.service';
import { CatalogoService } from '../catalogo/catalogo.service';
import { ComprasService } from '../compras/compras.service';
import { CarritoService } from './carrito.service';

@Component({
  selector: 'app-carrito',
  imports: [CurrencyPipe, RouterLink],
  templateUrl: './carrito.html',
})
export class Carrito implements OnInit {
  private readonly compras = inject(ComprasService);
  private readonly catalogo = inject(CatalogoService);
  private readonly avisos = inject(AvisosService);
  private readonly router = inject(Router);
  protected readonly auth = inject(AuthService);
  protected readonly carrito = inject(CarritoService);

  protected readonly error = signal('');
  protected readonly comprando = signal(false);
  protected readonly faltaStock = computed(() =>
    this.carrito.articulos().some((articulo) => articulo.cantidad > articulo.stock),
  );

  ngOnInit(): void {
    this.actualizarCarrito();
  }

  protected comprar(): void {
    if (!this.auth.sesion()) {
      this.router.navigate(['/login'], { queryParams: { volver: '/carrito' } });
      return;
    }

    this.error.set('');
    this.comprando.set(true);
    this.compras.confirmar(this.carrito.articulos()).subscribe({
      next: () => {
        this.carrito.vaciar();
        this.avisos.exito('¡Gracias por tu compra!');
        this.router.navigateByUrl('/mis-compras');
      },
      error: (error: HttpErrorResponse) => {
        this.error.set(mensajeDeError(error));
        this.comprando.set(false);
        this.actualizarCarrito();
      },
    });
  }

  private actualizarCarrito(): void {
    this.catalogo.buscar().subscribe({
      next: (articulos) => this.carrito.actualizar(articulos),
      error: (error: HttpErrorResponse) => this.error.set(mensajeDeError(error)),
    });
  }
}
