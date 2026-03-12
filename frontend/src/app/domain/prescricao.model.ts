// Modelo de domínio para Prescrição Médica (completo SBIS)
export interface Prescricao {
  id: string;
  tipoReceita: 'Estruturada' | 'TextoLivre';
  data: Date;
  paciente: Paciente;
  profissional: Profissional;
  itens: PrescricaoMedicamento[];
}

export interface Paciente {
  id: string;
  nome: string;
  dataNascimento: Date;
  sexo: string;
  endereco: string;
  telefone: string;
}

export interface Profissional {
  id: string;
  nome: string;
  crm: string;
  uf: string;
  cnes: string;
}

export interface Medicamento {
  id: string;
  nome: string;
  principioAtivo: string;
  formaFarmaceutica: string;
}

export interface PrescricaoMedicamento {
  prescricaoId: string;
  medicamento: Medicamento;
  dose: string;
  unidadeMedida: string;
  frequencia: string;
  viaAdministracao: string;
  dataInicio: Date;
  duracaoDias: number;
  usoContinuo: boolean;
  observacao: string;
}