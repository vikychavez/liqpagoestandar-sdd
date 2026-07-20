import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { provideHttpClient } from '@angular/common/http';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { provideRouter } from '@angular/router';

import { TokenStorageService } from '../../core/token-storage.service';
import { LoginComponent } from './login.component';

describe('LoginComponent', () => {
  let fixture: ComponentFixture<LoginComponent>;
  let component: LoginComponent;
  let httpMock: HttpTestingController;
  let router: Router;
  let tokenStorage: TokenStorageService;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [LoginComponent],
      providers: [provideHttpClient(), provideHttpClientTesting(), provideRouter([])]
    }).compileComponents();

    fixture = TestBed.createComponent(LoginComponent);
    component = fixture.componentInstance;
    httpMock = TestBed.inject(HttpTestingController);
    router = TestBed.inject(Router);
    tokenStorage = TestBed.inject(TokenStorageService);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('envia usuario y contrasena a POST /api/auth/login al enviar el formulario', () => {
    component.form.setValue({ nombreUsuario: 'contador1', password: 'Secreta123!' });

    component.submit();

    const req = httpMock.expectOne('/api/auth/login');
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual({ nombreUsuario: 'contador1', password: 'Secreta123!' });
    req.flush({ token: 'un-token', expiraEn: new Date().toISOString() });
  });

  it('guarda el token y navega al home cuando el login es exitoso', () => {
    const navigateSpy = spyOn(router, 'navigateByUrl');
    component.form.setValue({ nombreUsuario: 'contador1', password: 'Secreta123!' });

    component.submit();
    httpMock
      .expectOne('/api/auth/login')
      .flush({ token: 'un-token', expiraEn: new Date().toISOString() });

    expect(tokenStorage.getToken()).toBe('un-token');
    expect(navigateSpy).toHaveBeenCalledWith('/');
  });

  it('muestra un mensaje generico cuando las credenciales son incorrectas (401)', () => {
    component.form.setValue({ nombreUsuario: 'contador1', password: 'incorrecta' });

    component.submit();
    httpMock
      .expectOne('/api/auth/login')
      .flush({ mensaje: 'Usuario o contraseña incorrectos' }, { status: 401, statusText: 'Unauthorized' });

    expect(component.errorMessage).toContain('incorrect');
  });

  it('muestra un mensaje de bloqueo temporal cuando la cuenta esta bloqueada (423)', () => {
    component.form.setValue({ nombreUsuario: 'contador1', password: 'Secreta123!' });

    component.submit();
    httpMock.expectOne('/api/auth/login').flush(
      { mensaje: 'Cuenta bloqueada', bloqueadoHasta: new Date().toISOString() },
      { status: 423, statusText: 'Locked' }
    );

    expect(component.errorMessage).toContain('bloqueada');
  });
});
