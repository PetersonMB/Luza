import { Component, Input, Output, EventEmitter } from '@angular/core';
import { Prescricao } from '../domain/prescricao.model';

@Component({
  selector: 'app-prescricao-form',
  template: `
    <form (ngSubmit)="salvar()" *ngIf="prescricao">
      <label>Paciente: <input [(ngModel)]="prescricao.paciente.nome" name="paciente" required></label><br>
      <label>Profissional: <input [(ngModel)]="prescricao.profissional.nome" name="profissional" required></label><br>
      <label>Tipo de Receita:
        <select [(ngModel)]="prescricao.tipoReceita" name="tipoReceita">
          <option value="Estruturada">Estruturada</option>
          <option value="TextoLivre">Texto Livre</option>
        </select>
      </label><br>
      <label>Data: <input type="date" [(ngModel)]="prescricao.data" name="data" required></label><br>
      <!-- Campos para itens/medicamentos -->
      <button type="submit">Salvar</button>
      <button type="button" (click)="cancelar.emit()">Cancelar</button>
    </form>
  `,
  styleUrls: ['./prescricao-form.component.scss']
})
export class PrescricaoFormComponent {
  @Input() prescricao?: Prescricao;
  @Output() salvarPrescricao = new EventEmitter<Prescricao>();
  @Output() cancelar = new EventEmitter<void>();

  salvar() {
    if (this.prescricao) {
      this.salvarPrescricao.emit(this.prescricao);
    }
  }
}
