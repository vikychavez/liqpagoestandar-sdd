import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ZonasDesfavorablesComponent } from './zonas-desfavorables.component';

describe('ZonasDesfavorablesComponent', () => {
  let fixture: ComponentFixture<ZonasDesfavorablesComponent>;
  let component: ZonasDesfavorablesComponent;
  let httpMock: HttpTestingController;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ZonasDesfavorablesComponent],
      providers: [provideHttpClient(), provideHttpClientTesting()]
    }).compileComponents();

    httpMock = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(ZonasDesfavorablesComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
    httpMock.expectOne('/api/zonas-desfavorables?activas=true').flush([]);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('el formulario exige el nombre de la provincia', () => {
    component.form.setValue({ provincia: '' });

    expect(component.form.invalid).toBeTrue();
  });

  it('envia POST /api/zonas-desfavorables al dar de alta una provincia', () => {
    component.form.setValue({ provincia: 'Chaco' });

    component.submit();

    const req = httpMock.expectOne('/api/zonas-desfavorables');
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual({ provincia: 'Chaco' });
    req.flush({ id: '1', provincia: 'Chaco', activo: true });

    httpMock.expectOne('/api/zonas-desfavorables?activas=true').flush([]);
  });
});
