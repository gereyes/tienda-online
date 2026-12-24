import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { AuthService } from '../../core/auth/auth.service';
import { mensajeDeError } from '../../core/mensaje-de-error';
import { ErrorCampo } from '../../shared/error-campo';

@Component({
  selector: 'app-login',
  imports: [ReactiveFormsModule, RouterLink, ErrorCampo],
  templateUrl: './login.html',
})
export class Login {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);

  protected readonly error = signal('');
  protected readonly enviando = signal(false);
  protected readonly form = inject(FormBuilder).nonNullable.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', Validators.required],
  });

  protected entrar(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.error.set('');
    this.enviando.set(true);
    this.auth.login(this.form.getRawValue()).subscribe({
      next: () => this.irADestino(),
      error: (error: HttpErrorResponse) => {
        this.error.set(mensajeDeError(error));
        this.enviando.set(false);
      },
    });
  }

  private irADestino(): void {
    const volver = this.route.snapshot.queryParamMap.get('volver');
    if (volver) {
      this.router.navigateByUrl(volver);
      return;
    }

    this.router.navigateByUrl(this.auth.esAdmin() ? '/admin' : '/');
  }
}
