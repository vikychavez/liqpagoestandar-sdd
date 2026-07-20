import { CommonModule } from '@angular/common';
import { Component, OnInit, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';

import { ParametroVigenteDto, ParametrosService } from './parametros.service';

@Component({
  selector: 'app-parametros',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './parametros.component.html'
})
export class ParametrosComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly parametrosService = inject(ParametrosService);

  historial: ParametroVigenteDto[] = [];
  errorMessage: string | null = null;

  form = this.fb.nonNullable.group({
    porcentajeZonaDesfavorable: [0, Validators.required],
    porcentajeAntiguedad: [0, Validators.required],
    multiplicadorHorasExtra: [0, Validators.required],
    multiplicadorFeriados: [0, Validators.required]
  });

  ngOnInit(): void {
    this.cargar();
  }

  private cargar(): void {
    this.parametrosService.get().subscribe(({ vigente, historial }) => {
      this.historial = historial;
      this.form.patchValue(vigente);
    });
  }

  submit(): void {
    if (this.form.invalid) {
      return;
    }

    this.errorMessage = null;
    this.parametrosService.actualizar(this.form.getRawValue()).subscribe({
      next: () => this.cargar(),
      error: (err) => {
        this.errorMessage = err.error?.mensaje ?? 'No se pudieron guardar los parámetros';
      }
    });
  }
}
