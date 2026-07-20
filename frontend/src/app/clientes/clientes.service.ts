import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

export type Sexo = 'Masculino' | 'Femenino';

export interface ClienteRequest {
  dni: string;
  sexo: Sexo;
  apellido: string;
  nombre: string;
  fechaNacimiento: string;
  email: string;
  telefono?: string | null;
  direccion?: string | null;
}

export interface ClienteResponse extends ClienteRequest {
  id: string;
  cuit: string;
  activo: boolean;
}

/** Alta/edición/baja de Clientes (Historia 3, RF-004 a RF-010, RF-033). */
@Injectable({ providedIn: 'root' })
export class ClientesService {
  private readonly http = inject(HttpClient);

  getActivos(): Observable<ClienteResponse[]> {
    return this.http.get<ClienteResponse[]>('/api/clientes?activos=true');
  }

  crear(request: ClienteRequest): Observable<ClienteResponse> {
    return this.http.post<ClienteResponse>('/api/clientes', request);
  }

  editar(id: string, request: ClienteRequest): Observable<ClienteResponse> {
    return this.http.put<ClienteResponse>(`/api/clientes/${id}`, request);
  }

  darDeBaja(id: string): Observable<void> {
    return this.http.delete<void>(`/api/clientes/${id}`);
  }
}
