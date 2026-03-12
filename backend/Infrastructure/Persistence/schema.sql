-- Script de criação das tabelas para MySQL
CREATE TABLE pacientes (
    id CHAR(36) PRIMARY KEY,
    nome VARCHAR(100) NOT NULL,
    data_nascimento DATE NOT NULL,
    sexo VARCHAR(1) NOT NULL,
    endereco VARCHAR(200),
    telefone VARCHAR(20)
);

CREATE TABLE profissionais (
    id CHAR(36) PRIMARY KEY,
    nome VARCHAR(100) NOT NULL,
    crm VARCHAR(20) NOT NULL,
    uf VARCHAR(2) NOT NULL,
    cnes VARCHAR(20)
);

CREATE TABLE medicamentos (
    id CHAR(36) PRIMARY KEY,
    nome VARCHAR(100) NOT NULL,
    principio_ativo VARCHAR(100),
    forma_farmaceutica VARCHAR(50)
);

CREATE TABLE prescricoes (
    id CHAR(36) PRIMARY KEY,
    tipo_receita INT NOT NULL,
    data DATETIME NOT NULL,
    paciente_id CHAR(36) NOT NULL,
    profissional_id CHAR(36) NOT NULL,
    FOREIGN KEY (paciente_id) REFERENCES pacientes(id),
    FOREIGN KEY (profissional_id) REFERENCES profissionais(id)
);

CREATE TABLE prescricoes_medicamentos (
    prescricao_id CHAR(36) NOT NULL,
    medicamento_id CHAR(36) NOT NULL,
    dose VARCHAR(50),
    unidade_medida VARCHAR(20),
    frequencia VARCHAR(50),
    via_administracao VARCHAR(50),
    data_inicio DATE,
    duracao_dias INT,
    uso_continuo BOOLEAN,
    observacao VARCHAR(200),
    PRIMARY KEY (prescricao_id, medicamento_id),
    FOREIGN KEY (prescricao_id) REFERENCES prescricoes(id),
    FOREIGN KEY (medicamento_id) REFERENCES medicamentos(id)
);

CREATE TABLE medicamentos_favoritos (
    profissional_id CHAR(36) NOT NULL,
    medicamento_id CHAR(36) NOT NULL,
    PRIMARY KEY (profissional_id, medicamento_id),
    FOREIGN KEY (profissional_id) REFERENCES profissionais(id),
    FOREIGN KEY (medicamento_id) REFERENCES medicamentos(id)
);
