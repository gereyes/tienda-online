import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, input } from '@angular/core';
import { Compra } from './compras.service';

@Component({
  selector: 'app-lista-compras',
  imports: [CurrencyPipe, DatePipe],
  templateUrl: './lista-compras.html',
})
export class ListaCompras {
  readonly compras = input.required<Compra[]>();
}
