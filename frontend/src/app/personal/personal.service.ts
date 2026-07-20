import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

export type TipoRetiro = 'Con' | 'Sin';

export interface PersonalRequest {
  dni: string;
  clienteId: string;
  fechaIngreso: string;
  apellido: string;
  nombre: string;
  direccion: string;
  telefono: string;
  categoriaId: string;
  tipoRetiro: TipoRetiro;
  provincia: string;
  horasMensuales: number;
}

export interface PersonalResponse extends PersonalRequest {
  id: string;
  activo: boolean;
}

/** Alta/edición/baja de Personal por Cliente (Historia 5, RF-015 a RF-019). */
@Injectable({ providedIn: 'root' })
export class PersonalService {
  private readonly http = inject(HttpClient);

  getActivosPorCliente(clienteId: string): Observable<PersonalResponse[]> {
    return this.http.get<PersonalResponse[]>(`/api/clientes/${clienteId}/personal?activos=true`);
  }

  crear(request: PersonalRequest): Observable<PersonalResponse> {
    return this.http.post<PersonalResponse>('/api/personal', request);
  }

  editar(id: string, request: PersonalRequest): Observable<PersonalResponse> {
    return this.http.put<PersonalResponse>(`/api/personal/${id}`, request);
  }

  darDeBaja(id: string): Observable<void> {
    return this.http.delete<void>(`/api/personal/${id}`);
  }
}
