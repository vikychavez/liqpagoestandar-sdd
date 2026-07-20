import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';

import { TokenStorageService } from '../core/token-storage.service';

/**
 * Deniega el acceso a rutas protegidas cuando no hay token guardado (sin login o
 * sesión expirada, RF-001/RF-002), redirigiendo a /login.
 */
export const sessionGuard: CanActivateFn = () => {
  const tokenStorage = inject(TokenStorageService);
  const router = inject(Router);

  if (tokenStorage.getToken()) {
    return true;
  }

  return router.createUrlTree(['/login']);
};
