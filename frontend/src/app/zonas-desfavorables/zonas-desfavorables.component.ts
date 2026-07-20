import { CommonModule } from '@angular/common';
import { Component, OnInit, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';

import { ZonaDesfavorableResponse, ZonasDesfavorablesService } from './zonas-desfavorables.service';

@Component({
  selector: 'app-zonas-desfavorables',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './zonas-desfavorables.component.html'
})
export class ZonasDesfavorablesComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly zonasService = inject(ZonasDesfavorablesService);

  zonas: ZonaDesfavorableResponse[] = [];
  errorMessage: string | null = null;
  editandoId: string | null = null;

  form = this.fb.nonNullable.group({
    provincia: ['', Validators.required]
  });

  ngOnInit(): void {
    this.cargarActivas();
  }

  private cargarActivas(): void {
    this.zonasService.getActivas().subscribe((zonas) => (this.zonas = zonas));
  }

  submit(): void {
    if (this.form.invalid) {
      return;
    }

    this.errorMessage = null;
    const request = this.form.getRawValue();
    const operacion = this.editandoId
      ? this.zonasService.editar(this.editandoId, request)
      : this.zonasService.crear(request);

    operacion.subscribe({
      next: () => {
        this.form.reset();
        this.editandoId = null;
        this.cargarActivas();
      },
      error: (err) => {
        this.errorMessage = err.error?.mensaje ?? 'No se pudo guardar la Zona Desfavorable';
      }
    });
  }

  editar(zona: ZonaDesfavorableResponse): void {
    this.editandoId = zona.id;
    this.form.patchValue(zona);
  }

  darDeBaja(id: string): void {
    this.zonasService.darDeBaja(id).subscribe(() => this.cargarActivas());
  }
}
