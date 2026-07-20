import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

export interface ZonaDesfavorableRequest {
  provincia: string;
}

export interface ZonaDesfavorableResponse extends ZonaDesfavorableRequest {
  id: string;
  activo: boolean;
}

/** Mantenimiento de Zona Desfavorable (Historia 7, RF-013 a RF-015, FR-020). */
@Injectable({ providedIn: 'root' })
export class ZonasDesfavorablesService {
  private readonly http = inject(HttpClient);

  getActivas(): Observable<ZonaDesfavorableResponse[]> {
    return this.http.get<ZonaDesfavorableResponse[]>('/api/zonas-desfavorables?activas=true');
  }

  crear(request: ZonaDesfavorableRequest): Observable<ZonaDesfavorableResponse> {
    return this.http.post<ZonaDesfavorableResponse>('/api/zonas-desfavorables', request);
  }

  editar(id: string, request: ZonaDesfavorableRequest): Observable<ZonaDesfavorableResponse> {
    return this.http.put<ZonaDesfavorableResponse>(`/api/zonas-desfavorables/${id}`, request);
  }

  darDeBaja(id: string): Observable<void> {
    return this.http.delete<void>(`/api/zonas-desfavorables/${id}`);
  }
}
