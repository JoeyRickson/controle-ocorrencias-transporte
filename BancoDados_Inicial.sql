CREATE DATABASE TransporteOcorrenciasDb;
GO
USE TransporteOcorrenciasDb;
GO
-- O projeto usa ASP.NET Core Identity. As tabelas de usuários/perfis são criadas pela Migration do EF Core.
-- Tabelas principais de negócio, referência simplificada:
CREATE TABLE Ocorrencias (
    Id INT IDENTITY PRIMARY KEY,
    Codigo NVARCHAR(30) NOT NULL UNIQUE,
    DataOcorrencia DATETIME2 NOT NULL,
    Transportadora NVARCHAR(120) NOT NULL,
    AreaImpactada NVARCHAR(100) NOT NULL,
    TipoProblema NVARCHAR(100) NOT NULL,
    DescricaoProblema NVARCHAR(2000) NOT NULL,
    ImpactoCausado NVARCHAR(1000) NOT NULL,
    HouveParadaLinha BIT NOT NULL DEFAULT 0,
    ParadaLinhaEvitada BIT NOT NULL DEFAULT 0,
    Prioridade INT NOT NULL,
    ResponsavelId NVARCHAR(450) NOT NULL,
    PrazoResposta DATETIME2 NOT NULL,
    Status INT NOT NULL,
    PlanoAcao NVARCHAR(MAX) NULL,
    CausaRaiz NVARCHAR(MAX) NULL,
    AcaoCorretiva NVARCHAR(MAX) NULL,
    DataConclusao DATETIME2 NULL,
    CriadoEm DATETIME2 NOT NULL DEFAULT GETDATE(),
    CriadoPorId NVARCHAR(450) NOT NULL
);
GO
CREATE TABLE ComentariosOcorrencia (
    Id INT IDENTITY PRIMARY KEY,
    OcorrenciaId INT NOT NULL FOREIGN KEY REFERENCES Ocorrencias(Id),
    Texto NVARCHAR(2000) NOT NULL,
    CriadoEm DATETIME2 NOT NULL DEFAULT GETDATE(),
    UsuarioId NVARCHAR(450) NOT NULL
);
GO
CREATE TABLE HistoricosOcorrencia (
    Id INT IDENTITY PRIMARY KEY,
    OcorrenciaId INT NOT NULL FOREIGN KEY REFERENCES Ocorrencias(Id),
    Acao NVARCHAR(MAX) NOT NULL,
    ValorAnterior NVARCHAR(MAX) NULL,
    ValorNovo NVARCHAR(MAX) NULL,
    CriadoEm DATETIME2 NOT NULL DEFAULT GETDATE(),
    UsuarioId NVARCHAR(450) NOT NULL
);
GO
CREATE TABLE AnexosOcorrencia (
    Id INT IDENTITY PRIMARY KEY,
    OcorrenciaId INT NOT NULL FOREIGN KEY REFERENCES Ocorrencias(Id),
    NomeArquivo NVARCHAR(MAX) NOT NULL,
    CaminhoArquivo NVARCHAR(MAX) NOT NULL,
    EnviadoEm DATETIME2 NOT NULL DEFAULT GETDATE()
);
GO
