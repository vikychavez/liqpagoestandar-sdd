import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CategoriasComponent } from './categorias.component';

describe('CategoriasComponent', () => {
  let fixture: ComponentFixture<CategoriasComponent>;
  let component: CategoriasComponent;
  let httpMock: HttpTestingController;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CategoriasComponent],
      providers: [provideHttpClient(), provideHttpClientTesting()]
    }).compileComponents();

    httpMock = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(CategoriasComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
    httpMock.expectOne('/api/categorias?activas=true').flush([]);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('el formulario exige valor hora con retiro y sin retiro', () => {
    component.form.setValue({ nombre: 'Niñera', valorHoraConRetiro: null, valorHoraSinRetiro: null });

    expect(component.form.invalid).toBeTrue();
  });

  it('envia POST /api/categorias con ambos valores hora al dar de alta', () => {
    component.form.setValue({ nombre: 'Niñera', valorHoraConRetiro: 10000, valorHoraSinRetiro: 8000 });

    component.submit();

    const req = httpMock.expectOne('/api/categorias');
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual({ nombre: 'Niñera', valorHoraConRetiro: 10000, valorHoraSinRetiro: 8000 });
    req.flush({ id: '1', nombre: 'Niñera', valorHoraConRetiro: 10000, valorHoraSinRetiro: 8000, activo: true });

    httpMock.expectOne('/api/categorias?activas=true').flush([]);
  });
});
