import { CommonModule } from '@angular/common';
import { Component, OnInit, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';

import { CategoriaResponse, CategoriasService } from '../categorias/categorias.service';
import { PersonalRequest, PersonalResponse, PersonalService, TipoRetiro } from './personal.service';

@Component({
  selector: 'app-personal',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './personal.component.html'
})
export class PersonalComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly personalService = inject(PersonalService);
  private readonly categoriasService = inject(CategoriasService);
  private readonly route = inject(ActivatedRoute);

  clienteId = '';
  personal: PersonalResponse[] = [];
  categorias: CategoriaResponse[] = [];
  errorMessage: string | null = null;
  editandoId: string | null = null;

  form = this.fb.nonNullable.group({
    dni: ['', Validators.required],
    fechaIngreso: ['', Validators.required],
    apellido: ['', Validators.required],
    nombre: ['', Validators.required],
    direccion: ['', Validators.required],
    telefono: ['', Validators.required],
    categoriaId: ['', Validators.required],
    tipoRetiro: ['Con' as TipoRetiro, Validators.required],
    provincia: ['', Validators.required],
    horasMensuales: [0, Validators.required]
  });

  ngOnInit(): void {
    this.clienteId = this.route.snapshot.paramMap.get('clienteId') ?? '';
    this.cargarActivos();
    this.categoriasService.getActivas().subscribe((categorias) => (this.categorias = categorias));
  }

  private cargarActivos(): void {
    this.personalService
      .getActivosPorCliente(this.clienteId)
      .subscribe((personal) => (this.personal = personal));
  }

  submit(): void {
    if (this.form.invalid) {
      return;
    }

    this.errorMessage = null;
    const request: PersonalRequest = { ...this.form.getRawValue(), clienteId: this.clienteId };
    const operacion = this.editandoId
      ? this.personalService.editar(this.editandoId, request)
      : this.personalService.crear(request);

    operacion.subscribe({
      next: () => {
        this.form.reset({ tipoRetiro: 'Con' });
        this.editandoId = null;
        this.cargarActivos();
      },
      error: (err) => {
        this.errorMessage = err.error?.mensaje ?? 'No se pudo guardar el Personal';
      }
    });
  }

  editar(personal: PersonalResponse): void {
    this.editandoId = personal.id;
    this.form.patchValue(personal);
  }

  darDeBaja(id: string): void {
    this.personalService.darDeBaja(id).subscribe(() => this.cargarActivos());
  }
}
