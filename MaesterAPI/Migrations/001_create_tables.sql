-- Criação da tabela Cadastros
CREATE TABLE IF NOT EXISTS Cadastros (
    Id SERIAL PRIMARY KEY,
    Nome VARCHAR(200) NOT NULL,
    Email VARCHAR(150),
    Celular VARCHAR(20),
    Rg VARCHAR(20),
    Cpf VARCHAR(20),
    Endereco VARCHAR(250),
    Complemento VARCHAR(150),
    DataNascimento TIMESTAMP NOT NULL,
    DataCadastro TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    DataResposta TIMESTAMP
);

-- Criação da tabela Dependentes
CREATE TABLE IF NOT EXISTS Dependentes (
    Id SERIAL PRIMARY KEY,
    CadastroId INT NOT NULL REFERENCES Cadastros(Id) ON DELETE CASCADE,
    Nome VARCHAR(200) NOT NULL,
    Cpf VARCHAR(20),
    DataNascimento TIMESTAMP NOT NULL,
    Sexo VARCHAR(10),
    EstadoCivil VARCHAR(50),
    GrauParentesco VARCHAR(50)
);

-- Tabela de histórico de migrations
CREATE TABLE IF NOT EXISTS __MigrationsHistory (
    Id SERIAL PRIMARY KEY,
    ScriptName VARCHAR(200) NOT NULL,
    AppliedOn TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);