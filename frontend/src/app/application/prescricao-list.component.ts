
import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { PrescricaoService } from './prescricao.service';
import { Prescricao } from '../domain/prescricao.model';

@Component({
  selector: 'app-prescricao-list',
  template: `
    <h2>Prescrições</h2>
    <table class="prescricao-table">
      <thead>
        <tr>
          <th>Paciente</th>
          <th>Profissional</th>
          <th>Data</th>
          <th>Tipo</th>
          <th>Ações</th>
        </tr>
      </thead>
      <tbody>
        <tr *ngFor="let p of prescricoes; let i = index" [class.alt-row]="i % 2 === 1" (click)="selecionar(p)" [class.selected]="p === selecionada">
          <td>{{ p.paciente.nome }}</td>
          <td>{{ p.profissional.nome }}</td>
          <td>{{ p.data | date:'shortDate' }}</td>
          <td>{{ p.tipoReceita }}</td>
          <td>
            <button (click)="editar(p); $event.stopPropagation()">Editar</button>
            <button (click)="imprimir(p); $event.stopPropagation()">Imprimir</button>
            <button (click)="remover(p); $event.stopPropagation()">Remover</button>
          </td>
        </tr>
      </tbody>
    </table>
    <button (click)="criar()">Nova Prescrição</button>
  `,
  styleUrls: ['./prescricao-list.component.scss']
})
export class PrescricaoListComponent implements OnInit {
  prescricoes: Prescricao[] = [];
  selecionada?: Prescricao;

  constructor(private service: PrescricaoService, private router: Router) {}

  ngOnInit() {
    this.service.listar().subscribe(p => this.prescricoes = p);
  }

  selecionar(p: Prescricao) {
    this.selecionada = p;
  }

  editar(p: Prescricao) {
    this.router.navigate(['/prescricoes', p.id, 'editar']);
  }

  imprimir(p: Prescricao) {
    // Chamar endpoint de impressão
  }

  remover(p: Prescricao) {
    if (confirm('Remover prescrição?')) {
      this.service.remover(p.id).subscribe(() => {
        this.prescricoes = this.prescricoes.filter(x => x.id !== p.id);
      });
    }
  }

  criar() {
    this.router.navigate(['/prescricoes/nova']);
  }
}
