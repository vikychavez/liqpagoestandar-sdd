import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ResumenesComponent } from './resumenes.component';

describe('ResumenesComponent', () => {
  let fixture: ComponentFixture<ResumenesComponent>;
  let component: ResumenesComponent;
  let httpMock: HttpTestingController;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ResumenesComponent],
      providers: [provideHttpClient(), provideHttpClientTesting()]
    }).compileComponents();

    httpMock = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(ResumenesComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('al cargar un periodo, compone GET clientes -> GET personal por cliente -> GET novedades por personal', () => {
    component.anio = 2026;
    component.mes = 7;

    component.cargarPeriodo();

    httpMock.expectOne('/api/clientes?activos=true').flush([{ id: 'cli-1', nombre: 'José', apellido: 'Fernández' }]);
    httpMock
      .expectOne('/api/clientes/cli-1/personal?activos=true')
      .flush([{ id: 'per-1', nombre: 'Ana', apellido: 'Gómez', dni: '35111222' }]);
    httpMock
      .expectOne('/api/personal/per-1/novedades/2026/7')
      .flush({ personalId: 'per-1', anio: 2026, mes: 7, horasNormales: 36, horasFeriados: 3, horasExtra: 8 });

    expect(component.personalDelPeriodo.length).toBe(1);
    expect(component.personalDelPeriodo[0].novedades?.horasNormales).toBe(36);
  });

  it('al generar, envia POST /api/resumenes/{anio}/{mes}/generar y muestra los resultados', () => {
    component.anio = 2026;
    component.mes = 7;

    component.generar();

    const req = httpMock.expectOne('/api/resumenes/2026/7/generar');
    expect(req.request.method).toBe('POST');
    req.flush([
      {
        personalId: 'per-1',
        anio: 2026,
        mes: 7,
        sueldoBasicoNormal: 360000,
        totalHorasNormales: 360000,
        antiguedad: 14400,
        zonaDesfavorable: 116064,
        horasExtraItem: 120000,
        feriados: 60000,
        totalAPagar: 670464,
        estadoEnvio: 'Pendiente'
      }
    ]);

    expect(component.resumenes.length).toBe(1);
    expect(component.resumenes[0].totalAPagar).toBe(670464);
  });

  it('arma la url de descarga del pdf de un personal', () => {
    component.anio = 2026;
    component.mes = 7;

    expect(component.pdfUrl('per-1')).toBe('/api/resumenes/2026/7/per-1/pdf');
  });

  it('al enviar, envia POST /api/resumenes/{anio}/{mes}/enviar y muestra el reporte de resultados', () => {
    component.anio = 2026;
    component.mes = 7;

    component.enviar();

    const req = httpMock.expectOne('/api/resumenes/2026/7/enviar');
    expect(req.request.method).toBe('POST');
    req.flush({
      enviados: ['cli-1'],
      excluidosSinEmail: ['cli-2'],
      fallidos: [{ clienteId: 'cli-3', motivo: 'Fallo simulado de SMTP' }]
    });

    expect(component.reporteEnvio?.enviados).toEqual(['cli-1']);
    expect(component.reporteEnvio?.excluidosSinEmail).toEqual(['cli-2']);
    expect(component.reporteEnvio?.fallidos.length).toBe(1);
  });
});
