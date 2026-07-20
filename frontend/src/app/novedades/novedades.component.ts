import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';

import { NovedadesService } from './novedades.service';

const MAX_HORAS_MENSUALES = 744;

@Component({
  selector: 'app-novedades',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './novedades.component.html'
})
export class NovedadesComponent {
  private readonly fb = inject(FormBuilder);
  private readonly novedadesService = inject(NovedadesService);
  private readonly route = inject(ActivatedRoute);

  personalId = this.route.snapshot.paramMap.get('personalId') ?? '';
  guardado = false;
  errorMessage: string | null = null;

  private readonly horasValidators = [Validators.required, Validators.min(0), Validators.max(MAX_HORAS_MENSUALES)];

  form = this.fb.nonNullable.group({
    anio: [new Date().getFullYear(), Validators.required],
    mes: [new Date().getMonth() + 1, Validators.required],
    horasNormales: [0, this.horasValidators],
    horasFeriados: [0, this.horasValidators],
    horasExtra: [0, this.horasValidators]
  });

  submit(): void {
    if (this.form.invalid) {
      return;
    }

    this.errorMessage = null;
    const { anio, mes, horasNormales, horasFeriados, horasExtra } = this.form.getRawValue();

    this.novedadesService.guardar(this.personalId, anio, mes, { horasNormales, horasFeriados, horasExtra }).subscribe({
      next: () => (this.guardado = true),
      error: (err) => {
        this.errorMessage = err.error?.mensaje ?? 'No se pudieron guardar las novedades';
      }
    });
  }
}
