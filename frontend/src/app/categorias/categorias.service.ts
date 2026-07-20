import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

export interface CategoriaRequest {
  nombre: string;
  valorHoraConRetiro: number | null;
  valorHoraSinRetiro: number | null;
}

export interface CategoriaResponse extends CategoriaRequest {
  id: string;
  activo: boolean;
}

/** Alta/edición/baja de Categorías (Historia 4, RF-011 a RF-014). */
@Injectable({ providedIn: 'root' })
export class CategoriasService {
  private readonly http = inject(HttpClient);

  getActivas(): Observable<CategoriaResponse[]> {
    return this.http.get<CategoriaResponse[]>('/api/categorias?activas=true');
  }

  crear(request: CategoriaRequest): Observable<CategoriaResponse> {
    return this.http.post<CategoriaResponse>('/api/categorias', request);
  }

  editar(id: string, request: CategoriaRequest): Observable<CategoriaResponse> {
    return this.http.put<CategoriaResponse>(`/api/categorias/${id}`, request);
  }

  darDeBaja(id: string): Observable<void> {
    return this.http.delete<void>(`/api/categorias/${id}`);
  }
}
