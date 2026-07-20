import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ParametrosComponent } from './parametros.component';

describe('ParametrosComponent', () => {
  let fixture: ComponentFixture<ParametrosComponent>;
  let component: ParametrosComponent;
  let httpMock: HttpTestingController;

  const vigente = {
    porcentajeZonaDesfavorable: 0.31,
    porcentajeAntiguedad: 0.01,
    multiplicadorHorasExtra: 1.5,
    multiplicadorFeriados: 2,
    modificadoPor: 'sistema',
    modificadoEn: '2026-07-20T00:00:00Z'
  };

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ParametrosComponent],
      providers: [provideHttpClient(), provideHttpClientTesting()]
    }).compileComponents();

    httpMock = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(ParametrosComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
    httpMock.expectOne('/api/parametros-regulatorios').flush({ vigente, historial: [vigente] });
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('muestra el historial de auditoría con quién y cuándo modificó cada versión', () => {
    expect(component.historial.length).toBe(1);
    expect(component.historial[0].modificadoPor).toBe('sistema');
  });

  it('envia PUT /api/parametros-regulatorios con los nuevos valores', () => {
    component.form.setValue({
      porcentajeZonaDesfavorable: 0.35,
      porcentajeAntiguedad: 0.015,
      multiplicadorHorasExtra: 1.6,
      multiplicadorFeriados: 2.5
    });

    component.submit();

    const req = httpMock.expectOne('/api/parametros-regulatorios');
    expect(req.request.method).toBe('PUT');
    req.flush({ ...vigente, porcentajeZonaDesfavorable: 0.35, modificadoPor: 'contador1' });

    httpMock.expectOne('/api/parametros-regulatorios').flush({ vigente, historial: [vigente] });
  });
});
