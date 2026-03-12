import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class ImpressaoService {
  private readonly apiUrl = '/api/impressao';

  constructor(private http: HttpClient) {}

  imprimir(prescricaoId: string): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/${prescricaoId}`);
  }
}
