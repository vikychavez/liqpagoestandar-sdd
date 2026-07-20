import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ActivatedRoute } from '@angular/router';

import { NovedadesComponent } from './novedades.component';

const PERSONAL_ID = '22222222-2222-2222-2222-222222222222';

describe('NovedadesComponent', () => {
  let fixture: ComponentFixture<NovedadesComponent>;
  let component: NovedadesComponent;
  let httpMock: HttpTestingController;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [NovedadesComponent],
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        {
          provide: ActivatedRoute,
          useValue: { snapshot: { paramMap: { get: () => PERSONAL_ID } } }
        }
      ]
    }).compileComponents();

    httpMock = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(NovedadesComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('rechaza un valor de horas negativo', () => {
    component.form.patchValue({ anio: 2026, mes: 7, horasNormales: -1, horasFeriados: 0, horasExtra: 0 });

    expect(component.form.controls.horasNormales.valid).toBeFalse();
  });

  it('rechaza un valor de horas mayor a 744', () => {
    component.form.patchValue({ anio: 2026, mes: 7, horasNormales: 0, horasFeriados: 745, horasExtra: 0 });

    expect(component.form.controls.horasFeriados.valid).toBeFalse();
  });

  it('envia PUT /api/personal/{personalId}/novedades/{anio}/{mes} con valores validos', () => {
    component.form.setValue({ anio: 2026, mes: 7, horasNormales: 36, horasFeriados: 3, horasExtra: 8 });

    component.submit();

    const req = httpMock.expectOne(`/api/personal/${PERSONAL_ID}/novedades/2026/7`);
    expect(req.request.method).toBe('PUT');
    expect(req.request.body).toEqual({ horasNormales: 36, horasFeriados: 3, horasExtra: 8 });
    req.flush({ personalId: PERSONAL_ID, anio: 2026, mes: 7, horasNormales: 36, horasFeriados: 3, horasExtra: 8 });
  });
});
