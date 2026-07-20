import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';

import { AuthService } from '../auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [ReactiveFormsModule],
  templateUrl: './login.component.html'
})
export class LoginComponent {
  private readonly fb = inject(FormBuilder);
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);

  form = this.fb.nonNullable.group({
    nombreUsuario: ['', Validators.required],
    password: ['', Validators.required]
  });

  errorMessage: string | null = null;

  submit(): void {
    if (this.form.invalid) {
      return;
    }

    this.errorMessage = null;
    const { nombreUsuario, password } = this.form.getRawValue();

    this.authService.login(nombreUsuario, password).subscribe({
      next: () => this.router.navigateByUrl('/'),
      error: (err: HttpErrorResponse) => {
        this.errorMessage =
          err.status === 423
            ? 'Cuenta bloqueada temporalmente por intentos fallidos. Intentá de nuevo en unos minutos.'
            : 'Usuario o contraseña incorrectos';
      }
    });
  }
}
