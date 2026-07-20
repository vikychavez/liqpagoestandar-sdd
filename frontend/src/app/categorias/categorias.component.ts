import { CommonModule } from '@angular/common';
import { Component, OnInit, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';

import { CategoriaResponse, CategoriasService } from './categorias.service';

@Component({
  selector: 'app-categorias',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './categorias.component.html'
})
export class CategoriasComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly categoriasService = inject(CategoriasService);

  categorias: CategoriaResponse[] = [];
  errorMessage: string | null = null;
  editandoId: string | null = null;

  form = this.fb.group({
    nombre: this.fb.nonNullable.control('', Validators.required),
    valorHoraConRetiro: this.fb.control<number | null>(null, Validators.required),
    valorHoraSinRetiro: this.fb.control<number | null>(null, Validators.required)
  });

  ngOnInit(): void {
    this.cargarActivas();
  }

  private cargarActivas(): void {
    this.categoriasService.getActivas().subscribe((categorias) => (this.categorias = categorias));
  }

  submit(): void {
    if (this.form.invalid) {
      return;
    }

    this.errorMessage = null;
    const request = this.form.getRawValue();
    const operacion = this.editandoId
      ? this.categoriasService.editar(this.editandoId, request)
      : this.categoriasService.crear(request);

    operacion.subscribe({
      next: () => {
        this.form.reset();
        this.editandoId = null;
        this.cargarActivas();
      },
      error: (err) => {
        this.errorMessage = err.error?.mensaje ?? 'No se pudo guardar la Categoría';
      }
    });
  }

  editar(categoria: CategoriaResponse): void {
    this.editandoId = categoria.id;
    this.form.patchValue(categoria);
  }

  darDeBaja(id: string): void {
    this.categoriasService.darDeBaja(id).subscribe(() => this.cargarActivas());
  }
}
