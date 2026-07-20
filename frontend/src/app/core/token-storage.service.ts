import { Injectable } from '@angular/core';

const TOKEN_KEY = 'liqpago_token';

/**
 * Guarda el JWT emitido por POST /api/auth/login (Historia 9). La expiración
 * deslizante de 24h la valida el backend; acá solo se persiste el token vigente.
 */
@Injectable({ providedIn: 'root' })
export class TokenStorageService {
  getToken(): string | null {
    return localStorage.getItem(TOKEN_KEY);
  }

  setToken(token: string): void {
    localStorage.setItem(TOKEN_KEY, token);
  }

  clearToken(): void {
    localStorage.removeItem(TOKEN_KEY);
  }
}
