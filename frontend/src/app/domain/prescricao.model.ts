// Modelo de domínio para Prescrição Médica
export interface Prescricao {
  id: string;
  paciente: string;
  medico: string;
  data: Date;
  medicamentos: Medicamento[];
}

export interface Medicamento {
  nome: string;
  dosagem: string;
  frequencia: string;
}