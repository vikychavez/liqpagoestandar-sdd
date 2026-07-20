import { TestBed } from '@angular/core/testing';
import { Router, UrlTree, provideRouter } from '@angular/router';

import { TokenStorageService } from '../core/token-storage.service';
import { sessionGuard } from './session.guard';

describe('sessionGuard', () => {
  let tokenStorage: TokenStorageService;
  let router: Router;

  beforeEach(() => {
    TestBed.configureTestingModule({ providers: [provideRouter([])] });
    tokenStorage = TestBed.inject(TokenStorageService);
    router = TestBed.inject(Router);
  });

  function runGuard() {
    return TestBed.runInInjectionContext(() =>
      sessionGuard({} as never, { url: '/clientes' } as never)
    );
  }

  it('permite el acceso cuando hay un token guardado', () => {
    tokenStorage.setToken('un-token');

    expect(runGuard()).toBeTrue();
  });

  it('redirige a /login cuando no hay token (sesion expirada o inexistente)', () => {
    tokenStorage.clearToken();

    const result = runGuard();

    expect(result).toEqual(router.createUrlTree(['/login']));
    expect(result instanceof UrlTree).toBeTrue();
  });
});
