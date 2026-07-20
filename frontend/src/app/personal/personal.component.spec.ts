import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ActivatedRoute } from '@angular/router';

import { PersonalComponent } from './personal.component';

const CLIENTE_ID = '11111111-1111-1111-1111-111111111111';

describe('PersonalComponent', () => {
  let fixture: ComponentFixture<PersonalComponent>;
  let component: PersonalComponent;
  let httpMock: HttpTestingController;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [PersonalComponent],
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        {
          provide: ActivatedRoute,
          useValue: { snapshot: { paramMap: { get: () => CLIENTE_ID } } }
        }
      ]
    }).compileComponents();

    httpMock = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(PersonalComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();

    httpMock.expectOne(`/api/clientes/${CLIENTE_ID}/personal?activos=true`).flush([]);
    httpMock.expectOne('/api/categorias?activas=true').flush([]);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('el formulario exige provincia', () => {
    component.form.patchValue({ provincia: '' });

    expect(component.form.controls.provincia.valid).toBeFalse();
  });

  it('el formulario exige DNI', () => {
    component.form.patchValue({ dni: '' });

    expect(component.form.controls.dni.valid).toBeFalse();
  });

  it('envia POST /api/personal con el clienteId de la ruta al dar de alta', () => {
    component.form.setValue({
      dni: '35111222',
      fechaIngreso: '2022-03-01',
      apellido: 'Gómez',
      nombre: 'Ana',
      direccion: 'Calle 123',
      telefono: '1122334455',
      categoriaId: 'cat-1',
      tipoRetiro: 'Con',
      provincia: 'Buenos Aires',
      horasMensuales: 36
    });

    component.submit();

    const req = httpMock.expectOne('/api/personal');
    expect(req.request.method).toBe('POST');
    expect(req.request.body.clienteId).toBe(CLIENTE_ID);
    req.flush({
      id: '1',
      dni: '35111222',
      clienteId: CLIENTE_ID,
      fechaIngreso: '2022-03-01',
      apellido: 'Gómez',
      nombre: 'Ana',
      direccion: 'Calle 123',
      telefono: '1122334455',
      categoriaId: 'cat-1',
      tipoRetiro: 'Con',
      provincia: 'Buenos Aires',
      activo: true
    });

    httpMock.expectOne(`/api/clientes/${CLIENTE_ID}/personal?activos=true`).flush([]);
  });
});
