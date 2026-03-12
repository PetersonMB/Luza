// Service de aplicação para Prescrição Médica
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Prescricao } from '../domain/prescricao.model';

@Injectable({ providedIn: 'root' })
export class PrescricaoService {
  private readonly apiUrl = '/api/prescricoes';

  constructor(private http: HttpClient) {}

  listar(): Observable<Prescricao[]> {
    return this.http.get<Prescricao[]>(this.apiUrl);
  }

  obterPorId(id: string): Observable<Prescricao> {
    return this.http.get<Prescricao>(`${this.apiUrl}/${id}`);
  }

  adicionar(prescricao: Prescricao): Observable<Prescricao> {
    // Garante que os campos estejam no formato esperado pelo backend
    return this.http.post<Prescricao>(this.apiUrl, prescricao);
  }

  atualizar(prescricao: Prescricao): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/${prescricao.id}`, prescricao);
  }

  remover(id: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
