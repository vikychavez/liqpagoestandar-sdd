import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

export interface ResumenDePagoResponse {
  personalId: string;
  anio: number;
  mes: number;
  sueldoBasicoNormal: number;
  totalHorasNormales: number;
  antiguedad: number;
  zonaDesfavorable: number;
  horasExtraItem: number;
  feriados: number;
  totalAPagar: number;
  estadoEnvio: 'Pendiente' | 'Enviado' | 'Fallido';
}

export interface EnvioFallido {
  clienteId: string;
  motivo: string;
}

export interface EnvioResumenReporte {
  enviados: string[];
  excluidosSinEmail: string[];
  fallidos: EnvioFallido[];
}

/** Generación y consulta del resumen de pago mensual (Historia 1, RF-003 a RF-036). */
@Injectable({ providedIn: 'root' })
export class ResumenesService {
  private readonly http = inject(HttpClient);

  generar(anio: number, mes: number): Observable<ResumenDePagoResponse[]> {
    return this.http.post<ResumenDePagoResponse[]>(`/api/resumenes/${anio}/${mes}/generar`, null);
  }

  getPorPeriodo(anio: number, mes: number): Observable<ResumenDePagoResponse[]> {
    return this.http.get<ResumenDePagoResponse[]>(`/api/resumenes/${anio}/${mes}`);
  }

  enviar(anio: number, mes: number): Observable<EnvioResumenReporte> {
    return this.http.post<EnvioResumenReporte>(`/api/resumenes/${anio}/${mes}/enviar`, null);
  }
}
