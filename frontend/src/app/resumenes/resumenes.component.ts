import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';

import { ClientesService } from '../clientes/clientes.service';
import { NovedadResponse, NovedadesService } from '../novedades/novedades.service';
import { PersonalService } from '../personal/personal.service';
import { EnvioResumenReporte, ResumenDePagoResponse, ResumenesService } from './resumenes.service';

interface PersonalDelPeriodo {
  id: string;
  nombre: string;
  apellido: string;
  dni: string;
  novedades?: NovedadResponse;
}

@Component({
  selector: 'app-resumenes',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './resumenes.component.html'
})
export class ResumenesComponent {
  private readonly clientesService = inject(ClientesService);
  private readonly personalService = inject(PersonalService);
  private readonly novedadesService = inject(NovedadesService);
  private readonly resumenesService = inject(ResumenesService);

  anio = new Date().getFullYear();
  mes = new Date().getMonth() + 1;
  personalDelPeriodo: PersonalDelPeriodo[] = [];
  resumenes: ResumenDePagoResponse[] = [];
  reporteEnvio: EnvioResumenReporte | null = null;
  errorMessage: string | null = null;

  /**
   * No existe un endpoint de listado bulk de novedades por período (ver decisión de
   * /speckit-clarify): se compone GET /api/clientes -> GET personal por cliente ->
   * GET novedades por personal, en vez de agregar un endpoint nuevo.
   */
  cargarPeriodo(): void {
    this.personalDelPeriodo = [];

    this.clientesService.getActivos().subscribe((clientes) => {
      for (const cliente of clientes) {
        this.personalService.getActivosPorCliente(cliente.id).subscribe((personalList) => {
          for (const personal of personalList) {
            const item: PersonalDelPeriodo = {
              id: personal.id,
              nombre: personal.nombre,
              apellido: personal.apellido,
              dni: personal.dni
            };
            this.personalDelPeriodo.push(item);

            this.novedadesService.get(personal.id, this.anio, this.mes).subscribe({
              next: (novedades) => (item.novedades = novedades),
              error: () => {
                // Sin novedades cargadas para el período: se tratan como 0 al
                // generar (ver Edge Cases del spec), no es un error para el usuario.
              }
            });
          }
        });
      }
    });
  }

  generar(): void {
    this.errorMessage = null;
    this.resumenesService.generar(this.anio, this.mes).subscribe({
      next: (resumenes) => (this.resumenes = resumenes),
      error: (err) => {
        this.errorMessage = err.error?.mensaje ?? 'No se pudo generar el resumen';
      }
    });
  }

  enviar(): void {
    this.errorMessage = null;
    this.resumenesService.enviar(this.anio, this.mes).subscribe({
      next: (reporte) => (this.reporteEnvio = reporte),
      error: (err) => {
        this.errorMessage = err.error?.mensaje ?? 'No se pudo enviar el resumen';
      }
    });
  }

  nombrePersonal(personalId: string): string {
    const personal = this.personalDelPeriodo.find((p) => p.id === personalId);
    return personal ? `${personal.nombre} ${personal.apellido}` : personalId;
  }

  pdfUrl(personalId: string): string {
    return `/api/resumenes/${this.anio}/${this.mes}/${personalId}/pdf`;
  }
}
