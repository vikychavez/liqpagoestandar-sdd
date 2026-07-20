import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ClientesComponent } from './clientes.component';

describe('ClientesComponent', () => {
  let fixture: ComponentFixture<ClientesComponent>;
  let component: ClientesComponent;
  let httpMock: HttpTestingController;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ClientesComponent],
      providers: [provideHttpClient(), provideHttpClientTesting()]
    }).compileComponents();

    httpMock = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(ClientesComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
    httpMock.expectOne('/api/clientes?activos=true').flush([]);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('el DNI es el primer campo del formulario de alta (AC-44)', () => {
    const inputs = fixture.nativeElement.querySelectorAll('input, select');
    expect(inputs[0].getAttribute('formcontrolname')).toBe('dni');
  });

  it('el formulario no tiene un control editable para el CUIT (se calcula en el servidor)', () => {
    expect(component.form.contains('cuit')).toBeFalse();
    const cuitInput = fixture.nativeElement.querySelector('input[formcontrolname="cuit"]');
    expect(cuitInput).toBeNull();
  });

  it('envia POST /api/clientes al dar de alta un cliente valido', () => {
    component.form.setValue({
      dni: '30111222',
      sexo: 'Masculino',
      apellido: 'Fernández',
      nombre: 'José',
      fechaNacimiento: '1980-05-20',
      email: 'jose@example.com',
      telefono: '',
      direccion: ''
    });

    component.submit();

    const req = httpMock.expectOne('/api/clientes');
    expect(req.request.method).toBe('POST');
    req.flush({
      id: '1',
      dni: '30111222',
      cuit: '20-30111222-0',
      sexo: 'Masculino',
      apellido: 'Fernández',
      nombre: 'José',
      fechaNacimiento: '1980-05-20',
      email: 'jose@example.com',
      activo: true
    });

    // Tras el alta exitosa el componente recarga el listado de activos.
    httpMock.expectOne('/api/clientes?activos=true').flush([]);
  });

  it('envia DELETE /api/clientes/{id} al dar de baja un cliente', () => {
    component.darDeBaja('1');

    const req = httpMock.expectOne({ url: '/api/clientes/1', method: 'DELETE' });
    expect(req.request.method).toBe('DELETE');
    req.flush(null);

    // Tras la baja exitosa el componente recarga el listado de activos.
    httpMock.expectOne('/api/clientes?activos=true').flush([]);
  });
});
