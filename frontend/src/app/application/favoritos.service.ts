import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Medicamento } from '../domain/prescricao.model';

@Injectable({ providedIn: 'root' })
export class FavoritosService {
  private readonly apiUrl = '/api/favoritos';

  constructor(private http: HttpClient) {}

  listar(profissionalId: string): Observable<Medicamento[]> {
    return this.http.get<Medicamento[]>(`${this.apiUrl}/${profissionalId}`);
  }

  adicionar(profissionalId: string, medicamentoId: string): Observable<void> {
    return this.http.post<void>(this.apiUrl, { profissionalId, medicamentoId });
  }

  remover(profissionalId: string, medicamentoId: string): Observable<void> {
    return this.http.request<void>('delete', this.apiUrl, { body: { profissionalId, medicamentoId } });
  }
}
