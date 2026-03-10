// Infraestrutura para integração futura com API
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Prescricao } from '../domain/prescricao.model';

@Injectable({ providedIn: 'root' })
export class PrescricaoApi {
  private readonly apiUrl = '/api/prescricoes';

  constructor(private http: HttpClient) {}

  listar(): Observable<Prescricao[]> {
    return this.http.get<Prescricao[]>(this.apiUrl);
  }
}
