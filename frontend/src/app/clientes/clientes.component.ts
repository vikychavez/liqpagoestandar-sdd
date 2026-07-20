import { CommonModule } from '@angular/common';
import { Component, OnInit, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';

import { ClienteRequest, ClienteResponse, ClientesService, Sexo } from './clientes.service';

@Component({
  selector: 'app-clientes',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './clientes.component.html'
})
export class ClientesComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly clientesService = inject(ClientesService);

  clientes: ClienteResponse[] = [];
  errorMessage: string | null = null;
  editandoId: string | null = null;

  // El DNI es el primer control del formulario (AC-44); no existe control de CUIT
  // porque se calcula en el servidor y nunca es editable (RF-006).
  form = this.fb.nonNullable.group({
    dni: ['', Validators.required],
    sexo: ['Masculino' as Sexo, Validators.required],
    apellido: ['', Validators.required],
    nombre: ['', Validators.required],
    fechaNacimiento: ['', Validators.required],
    email: ['', [Validators.required, Validators.email]],
    telefono: [''],
    direccion: ['']
  });

  ngOnInit(): void {
    this.cargarActivos();
  }

  private cargarActivos(): void {
    this.clientesService.getActivos().subscribe((clientes) => (this.clientes = clientes));
  }

  submit(): void {
    if (this.form.invalid) {
      return;
    }

    this.errorMessage = null;
    const request: ClienteRequest = this.form.getRawValue();
    const operacion = this.editandoId
      ? this.clientesService.editar(this.editandoId, request)
      : this.clientesService.crear(request);

    operacion.subscribe({
      next: () => {
        this.form.reset({ sexo: 'Masculino' });
        this.editandoId = null;
        this.cargarActivos();
      },
      error: (err) => {
        this.errorMessage = err.error?.mensaje ?? 'No se pudo guardar el Cliente';
      }
    });
  }

  editar(cliente: ClienteResponse): void {
    this.editandoId = cliente.id;
    this.form.patchValue({ ...cliente, telefono: cliente.telefono ?? '', direccion: cliente.direccion ?? '' });
  }

  darDeBaja(id: string): void {
    this.clientesService.darDeBaja(id).subscribe(() => this.cargarActivos());
  }
}
