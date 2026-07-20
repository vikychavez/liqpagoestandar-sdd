import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, tap } from 'rxjs';

import { TokenStorageService } from '../core/token-storage.service';

export interface LoginResponse {
  token: string;
  expiraEn: string;
}

/**
 * Login (RF-001) contra POST /api/auth/login. El guard de sesión
 * (session.guard.ts) decide si una ruta es accesible según haya o no token.
 */
@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly tokenStorage = inject(TokenStorageService);

  login(nombreUsuario: string, password: string): Observable<LoginResponse> {
    return this.http
      .post<LoginResponse>('/api/auth/login', { nombreUsuario, password })
      .pipe(tap((response) => this.tokenStorage.setToken(response.token)));
  }

  logout(): void {
    this.tokenStorage.clearToken();
  }

  isAuthenticated(): boolean {
    return !!this.tokenStorage.getToken();
  }
}
