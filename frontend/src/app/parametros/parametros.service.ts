import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

export interface ParametroRequest {
  porcentajeZonaDesfavorable: number;
  porcentajeAntiguedad: number;
  multiplicadorHorasExtra: number;
  multiplicadorFeriados: number;
}

export interface ParametroVigenteDto extends ParametroRequest {
  modificadoPor: string;
  modificadoEn: string;
}

export interface ParametrosResponse {
  vigente: ParametroVigenteDto;
  historial: ParametroVigenteDto[];
}

/** Parámetros regulatorios usados en los cálculos (Historia 8, RF-028, RF-030, RF-030a). */
@Injectable({ providedIn: 'root' })
export class ParametrosService {
  private readonly http = inject(HttpClient);

  get(): Observable<ParametrosResponse> {
    return this.http.get<ParametrosResponse>('/api/parametros-regulatorios');
  }

  actualizar(request: ParametroRequest): Observable<ParametroVigenteDto> {
    return this.http.put<ParametroVigenteDto>('/api/parametros-regulatorios', request);
  }
}
