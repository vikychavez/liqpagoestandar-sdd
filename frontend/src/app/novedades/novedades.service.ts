import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

export interface NovedadRequest {
  horasNormales: number;
  horasFeriados: number;
  horasExtra: number;
}

export interface NovedadResponse extends NovedadRequest {
  personalId: string;
  anio: number;
  mes: number;
}

/** Registro mensual de horas de un Personal (Historia 6, RF-016 a RF-021a). */
@Injectable({ providedIn: 'root' })
export class NovedadesService {
  private readonly http = inject(HttpClient);

  guardar(personalId: string, anio: number, mes: number, request: NovedadRequest): Observable<NovedadResponse> {
    return this.http.put<NovedadResponse>(`/api/personal/${personalId}/novedades/${anio}/${mes}`, request);
  }

  get(personalId: string, anio: number, mes: number): Observable<NovedadResponse> {
    return this.http.get<NovedadResponse>(`/api/personal/${personalId}/novedades/${anio}/${mes}`);
  }
}
