CREATE DATABASE deepz;
GO

USE deepz;
GO

-- ==========================================
-- TABELAS DE APOIO (DOMÍNIO)
-- ==========================================

CREATE TABLE tipos_cancelamento (
    id_tipo_cancelamento INT PRIMARY KEY IDENTITY(1,1),
    descricao VARCHAR(100) NOT NULL,
    aplicavel_a VARCHAR(20) NOT NULL
    CHECK (aplicavel_a IN ('cliente', 'motorista', 'ambos'))
);

CREATE TABLE tipos_prioridade (
    id_tipo_prioridade INT PRIMARY KEY IDENTITY(1,1),
    descricao VARCHAR(50) NOT NULL,
    percentual_ajuste DECIMAL(5,2) NOT NULL
);

-- ==========================================
-- NÚCLEO DE USUÁRIOS
-- ==========================================

CREATE TABLE usuarios (
    id_usuario INT PRIMARY KEY IDENTITY(1,1),

    email VARCHAR(255) UNIQUE NOT NULL,

    senha VARCHAR(255) NOT NULL,

    tipo_usuario VARCHAR(20) NOT NULL
    CHECK (tipo_usuario IN ('cliente', 'motorista', 'empresa')),

    status_cadastro VARCHAR(20) NOT NULL DEFAULT 'basico'
    CHECK (status_cadastro IN ('basico', 'ativo', 'pendente', 'bloqueado')),

    data_criacao DATETIME DEFAULT GETDATE()
);

CREATE TABLE clientes (
    id_cliente INT PRIMARY KEY,

    nome_completo VARCHAR(100) NOT NULL,

    cpf VARCHAR(14) UNIQUE NOT NULL,

    data_nascimento DATE,

    telefone VARCHAR(15),

    is_prioridade BIT DEFAULT 0,

    CONSTRAINT FK_Cliente_Usuario
    FOREIGN KEY (id_cliente)
    REFERENCES usuarios(id_usuario)
    ON DELETE CASCADE
);

CREATE TABLE empresa (
    id_empresa INT PRIMARY KEY,

    nome_empresa VARCHAR(100) NOT NULL,

    cnpj VARCHAR(18) UNIQUE NOT NULL,

    telefone_comercial VARCHAR(15),

    cargo VARCHAR(100),

    CONSTRAINT FK_Empresa_Usuario
    FOREIGN KEY (id_empresa)
    REFERENCES usuarios(id_usuario)
    ON DELETE CASCADE
);

CREATE TABLE motoristas (
    id_motorista INT PRIMARY KEY,

    nome_completo VARCHAR(100) NOT NULL,

    cpf VARCHAR(14) UNIQUE NOT NULL,

    data_nascimento DATE,

    telefone VARCHAR(15),

    cnh_numero VARCHAR(20),

    cnh_categoria VARCHAR(5),

    cnh_validade DATE,

    foto_rosto_url VARCHAR(255),

    foto_cnh_url VARCHAR(255),

    exame_toxico_validade DATE,

    num_corridas INT DEFAULT 0,

    saldo_virtual DECIMAL(10,2) DEFAULT 0.00,

    nota_media DECIMAL(3,1) DEFAULT 5.0,

    CONSTRAINT FK_Motorista_Usuario
    FOREIGN KEY (id_motorista)
    REFERENCES usuarios(id_usuario)
    ON DELETE CASCADE
);

-- ==========================================
-- FROTA E VIAGENS
-- ==========================================

CREATE TABLE veiculos (
    id_veiculo INT PRIMARY KEY IDENTITY(1,1),

    id_proprietario INT NOT NULL,

    placa VARCHAR(10) UNIQUE NOT NULL,

    renavam VARCHAR(20) UNIQUE,

    marca VARCHAR(60) NOT NULL,

    modelo VARCHAR(60) NOT NULL,

    ano_modelo INT,

    tipo_veiculo VARCHAR(50),

    capacidade_carga_kg INT,

    capacidade_passageiros INT,

    CONSTRAINT FK_Veiculo_Proprietario
    FOREIGN KEY (id_proprietario)
    REFERENCES usuarios(id_usuario)
);

CREATE TABLE pedidos_frete (
    id_pedido INT PRIMARY KEY IDENTITY(1,1),

    id_solicitante INT NOT NULL,

    id_motorista INT NOT NULL,

    data_agendada DATETIME NOT NULL,

    origem VARCHAR(255) NOT NULL,

    destino VARCHAR(255) NOT NULL,

    precisa_ajudante BIT DEFAULT 0,

    tem_escada BIT DEFAULT 0,

    local_retirada VARCHAR(50),

    valor_total DECIMAL(10,2) NOT NULL,

    status_pedido VARCHAR(30) NOT NULL
    CHECK (status_pedido IN ('Pendente', 'Em andamento', 'Finalizado', 'Cancelado')),

    data_finalizacao DATETIME NULL,

    data_cancelamento DATETIME NULL,

    CONSTRAINT FK_Frete_Solicitante
    FOREIGN KEY (id_solicitante)
    REFERENCES usuarios(id_usuario),

    CONSTRAINT FK_Frete_Motorista
    FOREIGN KEY (id_motorista)
    REFERENCES motoristas(id_motorista)
);

CREATE TABLE viagens_coletivas (
    id_viagem INT PRIMARY KEY IDENTITY(1,1),

    id_veiculo INT NOT NULL,

    data_partida DATETIME NOT NULL,

    vagas_totais INT NOT NULL,

    vagas_ocupadas INT DEFAULT 0,

    valor_passagem DECIMAL(10,2) NOT NULL,

    tipo_servico VARCHAR(20),

    CONSTRAINT FK_Viagem_Veiculo
    FOREIGN KEY (id_veiculo)
    REFERENCES veiculos(id_veiculo)
);

CREATE TABLE itinerarios (
    id_ponto INT PRIMARY KEY IDENTITY(1,1),

    id_viagem INT NOT NULL,

    sequencia INT NOT NULL,

    nome_ponto VARCHAR(100) NOT NULL,

    endereco_completo VARCHAR(255) NOT NULL,

    horario_estimado TIME,

    CONSTRAINT FK_Itinerario_Viagem
    FOREIGN KEY (id_viagem)
    REFERENCES viagens_coletivas(id_viagem)
);

CREATE TABLE passageiros_viagem (
    id_reserva INT PRIMARY KEY IDENTITY(1,1),

    id_viagem INT NOT NULL,

    id_cliente INT NOT NULL,

    id_ponto_embarque INT NOT NULL,

    id_ponto_desembarque INT NOT NULL,

    status_reserva VARCHAR(20) DEFAULT 'confirmada'
    CHECK (status_reserva IN ('confirmada', 'cancelada', 'pendente')),

    qr_code VARCHAR(100),

    CONSTRAINT FK_Reserva_Viagem
    FOREIGN KEY (id_viagem)
    REFERENCES viagens_coletivas(id_viagem),

    CONSTRAINT FK_Reserva_Cliente
    FOREIGN KEY (id_cliente)
    REFERENCES usuarios(id_usuario),

    CONSTRAINT FK_Reserva_Embarque
    FOREIGN KEY (id_ponto_embarque)
    REFERENCES itinerarios(id_ponto),

    CONSTRAINT FK_Reserva_Desembarque
    FOREIGN KEY (id_ponto_desembarque)
    REFERENCES itinerarios(id_ponto)
);

-- ==========================================
-- REGRAS, LOGS E SEGURANÇA
-- ==========================================

CREATE TABLE status_prioridade_motorista (
    id_status INT PRIMARY KEY IDENTITY(1,1),

    id_motorista INT NOT NULL,

    id_tipo_prioridade INT NOT NULL,

    data_inicio DATETIME DEFAULT GETDATE(),

    data_fim DATETIME,

    ativo BIT DEFAULT 1,

    CONSTRAINT FK_Prioridade_Motorista
    FOREIGN KEY (id_motorista)
    REFERENCES motoristas(id_motorista),

    CONSTRAINT FK_Status_TipoPrioridade
    FOREIGN KEY (id_tipo_prioridade)
    REFERENCES tipos_prioridade(id_tipo_prioridade)
);

CREATE TABLE logs_cancelamento (
    id_log INT PRIMARY KEY IDENTITY(1,1),

    id_pedido INT NOT NULL,

    id_tipo_cancelamento INT NOT NULL,

    cancelado_por INT NOT NULL,

    motivo_adicional TEXT,

    data_cancelamento DATETIME DEFAULT GETDATE(),

    horas_antecedencia INT,

    CONSTRAINT FK_Log_Pedido
    FOREIGN KEY (id_pedido)
    REFERENCES pedidos_frete(id_pedido),

    CONSTRAINT FK_Log_TipoCancelamento
    FOREIGN KEY (id_tipo_cancelamento)
    REFERENCES tipos_cancelamento(id_tipo_cancelamento),

    CONSTRAINT FK_Log_Usuario_Cancelou
    FOREIGN KEY (cancelado_por)
    REFERENCES usuarios(id_usuario)
);

CREATE TABLE avaliacoes (
    id_avaliacao INT PRIMARY KEY IDENTITY(1,1),

    id_pedido INT NOT NULL,

    id_avaliador INT NOT NULL,

    id_avaliado INT NOT NULL,

    nota INT NOT NULL
    CHECK (nota BETWEEN 1 AND 5),

    comentario TEXT,

    data_avaliacao DATETIME DEFAULT GETDATE(),

    CONSTRAINT FK_Avaliacao_Pedido
    FOREIGN KEY (id_pedido)
    REFERENCES pedidos_frete(id_pedido),

    CONSTRAINT FK_Avaliacao_Avaliador
    FOREIGN KEY (id_avaliador)
    REFERENCES usuarios(id_usuario),

    CONSTRAINT FK_Avaliacao_Avaliado
    FOREIGN KEY (id_avaliado)
    REFERENCES usuarios(id_usuario)
);

CREATE TABLE ocorrencias_usuarios (
    id_ocorrencia INT PRIMARY KEY IDENTITY(1,1),

    id_denunciante INT NOT NULL,

    id_denunciado INT NOT NULL,

    tipo_ocorrencia VARCHAR(20) NOT NULL
    CHECK (tipo_ocorrencia IN ('DENUNCIA', 'BLOQUEIO')),

    motivo TEXT NOT NULL,

    data_ocorrencia DATETIME DEFAULT GETDATE(),

    status_analise VARCHAR(20) DEFAULT 'pendente'
    CHECK (status_analise IN ('pendente', 'em_analise', 'resolvido')),

    CONSTRAINT FK_Denunciante
    FOREIGN KEY (id_denunciante)
    REFERENCES usuarios(id_usuario),

    CONSTRAINT FK_Denunciado
    FOREIGN KEY (id_denunciado)
    REFERENCES usuarios(id_usuario)
);

CREATE TABLE movimentacoes_financeiras (
    id_movimentacao INT PRIMARY KEY IDENTITY(1,1),

    id_pedido INT NOT NULL,

    tipo_movimentacao VARCHAR(50) NOT NULL,

    valor DECIMAL(10,2) NOT NULL,

    descricao VARCHAR(255),

    data_movimentacao DATETIME DEFAULT GETDATE(),

    CONSTRAINT FK_Movimentacao_Pedido
    FOREIGN KEY (id_pedido)
    REFERENCES pedidos_frete(id_pedido)
);

-- ==========================================
-- ÍNDICES
-- ==========================================

CREATE INDEX IDX_Pedidos_Status
ON pedidos_frete(status_pedido);

CREATE INDEX IDX_Pedidos_Motorista
ON pedidos_frete(id_motorista);

CREATE INDEX IDX_Pedidos_Data
ON pedidos_frete(data_agendada);

-- ==========================================
-- CARGA INICIAL
-- ==========================================

INSERT INTO tipos_cancelamento (descricao, aplicavel_a)
VALUES
('Motorista não responde', 'cliente'),
('Endereço incorreto', 'cliente'),
('Veículo em más condições', 'cliente'),
('Mudei de ideia', 'cliente'),
('Veículo quebrou', 'motorista'),
('Carga excede limite', 'motorista'),
('Cliente não apareceu', 'motorista'),
('Outro Motivo', 'motorista'),
('Outro Motivo', 'cliente');

INSERT INTO tipos_prioridade (descricao, percentual_ajuste)
VALUES
('Alta Performance Mensal', 5.00),
('Nota Máxima', 2.00),
('Cancelamento Excessivo', -15.00),
('Denúncia Procedente', -20.00);

-- ==========================================
-- USUÁRIOS
-- ==========================================

INSERT INTO usuarios (email, senha, tipo_usuario, status_cadastro)
VALUES
('admin31@deepz.com', '123456', 'cliente', 'ativo'),
('motorista@deepz.com', '123456', 'motorista', 'ativo'),
('cliente@deepz.com', '123456', 'cliente', 'ativo'),
('motorista2@deepz.com', '123456', 'motorista', 'ativo');

-- ==========================================
-- MOTORISTAS
-- ==========================================

INSERT INTO motoristas (id_motorista, nome_completo, cpf)
VALUES
(2, 'Carlos Silva', '12345678900'),
(4, 'João Pereira', '98765432100');

-- ==========================================
-- PEDIDOS FRETE
-- ==========================================

INSERT INTO pedidos_frete
(
    id_solicitante,
    id_motorista,
    data_agendada,
    origem,
    destino,
    valor_total,
    status_pedido
)
VALUES

(1, 2, GETDATE(), 'São Paulo', 'Campinas', 150.00, 'Pendente'),
(1, 2, GETDATE(), 'São Paulo', 'Santos', 220.00, 'Finalizado'),
(1, 2, GETDATE(), 'Guarulhos', 'Sorocaba', 180.00, 'Em andamento'),
(1, 2, DATEADD(DAY, -1, GETDATE()), 'Osasco', 'Jundiaí', 130.00, 'Finalizado'),
(1, 2, DATEADD(DAY, -2, GETDATE()), 'ABC', 'São Paulo', 90.00, 'Pendente'),
(1, 2, GETDATE(), 'São Paulo', 'Rio de Janeiro', 450.00, 'Finalizado'),
(1, 2, GETDATE(), 'Campinas', 'Piracicaba', 110.00, 'Pendente'),
(1, 2, GETDATE(), 'São Paulo', 'Belo Horizonte', 600.00, 'Em andamento'),
(1, 2, GETDATE(), 'Santos', 'São Paulo', 200.00, 'Finalizado'),
(1, 2, GETDATE(), 'Sorocaba', 'São Paulo', 140.00, 'Pendente'),

(1, 4, GETDATE(), 'São Paulo', 'Campinas', 150.00, 'Pendente'),
(1, 4, GETDATE(), 'São Paulo', 'Santos', 200.00, 'Finalizado'),
(1, 4, DATEADD(DAY, -1, GETDATE()), 'Campinas', 'São Paulo', 180.00, 'Em andamento'),
(1, 4, DATEADD(DAY, -2, GETDATE()), 'Osasco', 'Jundiaí', 120.00, 'Finalizado'),
(1, 4, DATEADD(DAY, -3, GETDATE()), 'São Paulo', 'Sorocaba', 140.00, 'Pendente'),
(1, 4, DATEADD(DAY, -4, GETDATE()), 'São Paulo', 'Rio de Janeiro', 480.00, 'Finalizado'),
(1, 4, DATEADD(DAY, -5, GETDATE()), 'Santos', 'São Paulo', 210.00, 'Finalizado'),

(1, 4, GETDATE(), 'São Paulo', 'Atibaia', 170.00, 'Pendente'),
(1, 4, GETDATE(), 'São Paulo', 'Barueri', 95.00, 'Pendente'),
(1, 4, GETDATE(), 'Campinas', 'Indaiatuba', 120.00, 'Finalizado'),
(1, 4, DATEADD(HOUR, -3, GETDATE()), 'São Paulo', 'Guarulhos', 70.00, 'Em andamento');

-- ==========================================
-- CONSULTAS
-- ==========================================

SELECT * FROM usuarios;

SELECT * FROM motoristas;

SELECT * FROM pedidos_frete;

SELECT DB_NAME() AS BancoAtual;

SELECT COLUMN_NAME
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'pedidos_frete';

ALTER TABLE movimentacoes_financeiras
ADD forma_pagamento VARCHAR(50);

ALTER TABLE usuarios ADD nome VARCHAR(100);

select * from usuarios;

UPDATE usuarios SET nome = 'Gabriel Martins' WHERE id_usuario = 1;
UPDATE usuarios SET nome = 'Lucas Ferreira' WHERE id_usuario = 2;
UPDATE usuarios SET nome = 'Matheus Almeida' WHERE id_usuario = 3;
UPDATE usuarios SET nome = 'Rafael Costa' WHERE id_usuario = 4;
UPDATE usuarios SET nome = 'João Pedro Lima' WHERE id_usuario = 5;
UPDATE usuarios SET nome = 'Bruno Henrique' WHERE id_usuario = 6;
UPDATE usuarios SET nome = 'Felipe Rocha' WHERE id_usuario = 7;
UPDATE usuarios SET nome = 'Thiago Souza' WHERE id_usuario = 8;
UPDATE usuarios SET nome = 'Carlos Eduardo' WHERE id_usuario = 9;
UPDATE usuarios SET nome = 'Vinicius Moraes' WHERE id_usuario = 10;

UPDATE usuarios SET nome = 'Fernanda Oliveira' WHERE id_usuario = 11;
UPDATE usuarios SET nome = 'Amanda Ribeiro' WHERE id_usuario = 12;
UPDATE usuarios SET nome = 'Juliana Castro' WHERE id_usuario = 13;
UPDATE usuarios SET nome = 'Camila Santos' WHERE id_usuario = 14;
UPDATE usuarios SET nome = 'Beatriz Gomes' WHERE id_usuario = 15;
UPDATE usuarios SET nome = 'Larissa Mendes' WHERE id_usuario = 16;
UPDATE usuarios SET nome = 'Patricia Lopes' WHERE id_usuario = 17;
UPDATE usuarios SET nome = 'Mariana Alves' WHERE id_usuario = 18;
UPDATE usuarios SET nome = 'Vanessa Cardoso' WHERE id_usuario = 19;
UPDATE usuarios SET nome = 'Bianca Nogueira' WHERE id_usuario = 20;

UPDATE usuarios SET nome = 'Ricardo Barros' WHERE id_usuario = 21;
UPDATE usuarios SET nome = 'Eduardo Farias' WHERE id_usuario = 22;
UPDATE usuarios SET nome = 'André Vinicius' WHERE id_usuario = 23;
UPDATE usuarios SET nome = 'Leonardo Silva' WHERE id_usuario = 24;
UPDATE usuarios SET nome = 'Pedro Henrique' WHERE id_usuario = 25;
UPDATE usuarios SET nome = 'Diego Ramos' WHERE id_usuario = 26;
UPDATE usuarios SET nome = 'Gustavo Freitas' WHERE id_usuario = 27;
UPDATE usuarios SET nome = 'Caio Augusto' WHERE id_usuario = 28;
UPDATE usuarios SET nome = 'Renan Teixeira' WHERE id_usuario = 29;
UPDATE usuarios SET nome = 'Murilo Azevedo' WHERE id_usuario = 30;
UPDATE usuarios SET nome = 'Roberto Teixeira' WHERE id_usuario = 31;
UPDATE usuarios SET nome = 'Rominick Azevedo' WHERE id_usuario = 32;

SELECT name FROM sys.check_constraints WHERE parent_object_id = OBJECT_ID('usuarios');

ALTER TABLE usuarios ADD CONSTRAINT CK_Usuarios_Tipo CHECK
(
    tipo_usuario IN
    (
        'admin',
        'operador',
        'cliente',
        'motorista',
        'empresa'
    )
);

ALTER TABLE usuarios DROP CONSTRAINT DF__usuarios__status__4F7CD00D;

ALTER TABLE usuarios ADD CONSTRAINT DF_Usuarios_Status DEFAULT 'Ativo' FOR status_cadastro;

INSERT INTO usuarios
(
    email,
    senha,
    tipo_usuario,
    status_cadastro,
    nome
)
VALUES
(
    'admin1@deepz.com',
    '123456',
    'admin',
    'Ativo',
    'Mariana Oliveira'
);

INSERT INTO movimentacoes_financeiras
(
    id_pedido,
    tipo_movimentacao,
    valor,
    descricao,
    data_movimentacao,
    forma_pagamento
)
VALUES

(1,'Receita',150.00,'Entrega concluída',GETDATE(),'PIX'),
(2,'Receita',85.50,'Entrega residencial',GETDATE(),'Cartão'),
(3,'Receita',220.00,'Frete empresarial',GETDATE(),'Dinheiro'),
(4,'Receita',95.00,'Entrega local',GETDATE(),'PIX'),
(5,'Receita',340.00,'Mudança residencial',GETDATE(),'Cartão'),
(6,'Receita',120.00,'Entrega comercial',GETDATE(),'PIX'),
(7,'Receita',78.90,'Entrega rápida',GETDATE(),'Dinheiro'),
(8,'Receita',450.00,'Frete corporativo',GETDATE(),'Cartão'),
(9,'Receita',110.00,'Entrega expressa',GETDATE(),'PIX'),
(10,'Receita',180.00,'Entrega concluída',GETDATE(),'PIX'),

(11,'Receita',92.00,'Entrega residencial',GETDATE(),'Cartão'),
(12,'Receita',134.00,'Entrega comercial',GETDATE(),'PIX'),
(13,'Receita',88.50,'Entrega rápida',GETDATE(),'Dinheiro'),
(14,'Receita',520.00,'Mudança empresarial',GETDATE(),'Cartão'),
(15,'Receita',99.90,'Entrega local',GETDATE(),'PIX'),
(16,'Receita',145.00,'Frete urgente',GETDATE(),'PIX'),
(17,'Receita',199.90,'Entrega concluída',GETDATE(),'Cartão'),
(18,'Receita',320.00,'Frete empresarial',GETDATE(),'Dinheiro'),
(19,'Receita',125.00,'Entrega rápida',GETDATE(),'PIX'),
(20,'Receita',245.00,'Mudança pequena',GETDATE(),'Cartão'),

(21,'Cancelamento',-55.00,'Cliente desistiu da entrega',GETDATE(),'PIX'),
(22,'Cancelamento',-80.00,'Endereço incorreto',GETDATE(),'Cartão'),
(23,'Cancelamento',-120.00,'Pedido cancelado pelo cliente',GETDATE(),'PIX'),
(24,'Cancelamento',-45.00,'Problema operacional',GETDATE(),'Dinheiro'),
(25,'Cancelamento',-95.00,'Motorista indisponível',GETDATE(),'Cartão'),

(26,'Receita',680.00,'Mudança residencial completa',GETDATE(),'PIX'),

(1,'Receita',390.00,'Frete corporativo',GETDATE(),'Cartão'),
(2,'Receita',129.90,'Entrega local',GETDATE(),'PIX'),
(3,'Receita',175.00,'Entrega expressa',GETDATE(),'Dinheiro'),
(4,'Receita',220.00,'Entrega comercial',GETDATE(),'PIX'),
(5,'Receita',560.00,'Mudança empresarial',GETDATE(),'Cartão'),
(6,'Receita',89.90,'Entrega rápida',GETDATE(),'PIX'),
(7,'Receita',135.00,'Entrega residencial',GETDATE(),'Dinheiro'),
(8,'Receita',299.90,'Frete executivo',GETDATE(),'Cartão'),
(9,'Receita',420.00,'Frete especial',GETDATE(),'PIX');

INSERT INTO usuarios
(email, senha, tipo_usuario, status_cadastro, nome)
VALUES
('motorista33@deepz.com','123456','motorista','Ativo','Anderson Lima'),
('motorista34@deepz.com','123456','motorista','Ativo','Bruno Carvalho'),
('motorista35@deepz.com','123456','motorista','Ativo','Carlos Henrique'),
('motorista36@deepz.com','123456','motorista','Ativo','Daniel Martins'),
('motorista37@deepz.com','123456','motorista','Ativo','Eduardo Souza'),
('motorista38@deepz.com','123456','motorista','Ativo','Felipe Rocha'),
('motorista39@deepz.com','123456','motorista','Ativo','Gabriel Ferreira'),
('motorista40@deepz.com','123456','motorista','Ativo','Henrique Alves'),
('motorista41@deepz.com','123456','motorista','Ativo','Igor Santos'),
('motorista42@deepz.com','123456','motorista','Ativo','João Victor'),

('motorista43@deepz.com','123456','motorista','Ativo','Kleber Ramos'),
('motorista44@deepz.com','123456','motorista','Ativo','Leonardo Costa'),
('motorista45@deepz.com','123456','motorista','Ativo','Marcos Vinicius'),
('motorista46@deepz.com','123456','motorista','Ativo','Nathan Silva'),
('motorista47@deepz.com','123456','motorista','Ativo','Otavio Mendes'),
('motorista48@deepz.com','123456','motorista','Ativo','Paulo Ricardo'),
('motorista49@deepz.com','123456','motorista','Ativo','Rafael Oliveira'),
('motorista50@deepz.com','123456','motorista','Ativo','Samuel Gomes'),
('motorista51@deepz.com','123456','motorista','Ativo','Thiago Ribeiro'),
('motorista52@deepz.com','123456','motorista','Ativo','Victor Hugo'),

('motorista53@deepz.com','123456','motorista','Ativo','Wagner Almeida'),
('motorista54@deepz.com','123456','motorista','Ativo','Yuri Barros'),
('motorista55@deepz.com','123456','motorista','Ativo','Alex Teixeira'),
('motorista56@deepz.com','123456','motorista','Ativo','Brayan Lopes'),
('motorista57@deepz.com','123456','motorista','Ativo','Caio Augusto'),
('motorista58@deepz.com','123456','motorista','Ativo','Diego Nunes'),
('motorista59@deepz.com','123456','motorista','Ativo','Erick Moraes'),
('motorista60@deepz.com','123456','motorista','Ativo','Fernando Dias'),
('motorista61@deepz.com','123456','motorista','Ativo','Gustavo Freitas'),
('motorista62@deepz.com','123456','motorista','Ativo','Heitor Azevedo');

INSERT INTO motoristas
(
    id_motorista,
    nome_completo,
    cpf,
    data_nascimento,
    telefone,
    cnh_numero,
    cnh_categoria,
    cnh_validade,
    exame_toxico_validade,
    num_corridas,
    saldo_virtual,
    nota_media
)
VALUES
(
    2034,
    'Anderson Lima',
    '99999999934',
    '1989-05-10',
    '11999990034',
    'CNH2034',
    'B',
    '2028-05-10',
    '2027-05-10',
    124,
    850.50,
    4.8
);

SELECT
    id_usuario,
    nome
FROM usuarios
WHERE tipo_usuario = 'motorista'
AND id_usuario NOT IN
(
    SELECT id_motorista
    FROM motoristas
);

INSERT INTO motoristas
(
id_motorista,
nome_completo,
cpf,
data_nascimento,
telefone,
cnh_numero,
cnh_categoria,
cnh_validade,
exame_toxico_validade,
num_corridas,
saldo_virtual,
nota_media
)
VALUES

(2035,'Bruno Carvalho','99999999935','1987-03-12','11999990035','CNH2035','D','2029-03-12','2027-03-12',215,1200.00,4.9),
(2036,'Carlos Henrique','99999999936','1990-02-15','11999990036','CNH2036','E','2028-02-15','2027-02-15',342,980.75,4.7),
(2037,'Daniel Martins','99999999937','1985-08-21','11999990037','CNH2037','C','2029-08-21','2027-08-21',85,430.20,4.5),
(2038,'Eduardo Souza','99999999938','1991-09-01','11999990038','CNH2038','B','2028-09-01','2027-09-01',173,700.00,4.6),
(2039,'Felipe Rocha','99999999939','1988-04-18','11999990039','CNH2039','D','2029-04-18','2027-04-18',290,1500.30,4.9),
(2040,'Gabriel Ferreira','99999999940','1992-06-22','11999990040','CNH2040','E','2028-06-22','2027-06-22',410,2200.00,5.0),
(2041,'Henrique Alves','99999999941','1986-11-30','11999990041','CNH2041','B','2028-11-30','2027-11-30',97,315.90,4.3),
(2042,'Igor Santos','99999999942','1994-07-09','11999990042','CNH2042','C','2029-07-09','2027-07-09',132,640.00,4.7),
(2043,'João Victor','99999999943','1990-12-05','11999990043','CNH2043','D','2028-12-05','2027-12-05',180,980.00,4.8),
(2044,'Kleber Ramos','99999999944','1989-01-11','11999990044','CNH2044','B','2029-01-11','2027-01-11',145,570.00,4.6),

(2045,'Leonardo Costa','99999999945','1987-05-15','11999990045','CNH2045','E','2028-05-15','2027-05-15',398,2400.00,4.9),
(2046,'Marcos Vinicius','99999999946','1991-10-08','11999990046','CNH2046','D','2028-10-08','2027-10-08',211,1110.00,4.8),
(2047,'Nathan Silva','99999999947','1993-04-25','11999990047','CNH2047','B','2029-04-25','2027-04-25',77,290.00,4.2),
(2048,'Otavio Mendes','99999999948','1988-02-17','11999990048','CNH2048','C','2028-02-17','2027-02-17',134,640.00,4.6),
(2049,'Paulo Ricardo','99999999949','1986-08-14','11999990049','CNH2049','E','2029-08-14','2027-08-14',355,1950.00,4.9),
(2050,'Rafael Oliveira','99999999950','1992-09-27','11999990050','CNH2050','D','2028-09-27','2027-09-27',245,1320.00,4.8),
(2051,'Samuel Gomes','99999999951','1990-01-19','11999990051','CNH2051','B','2029-01-19','2027-01-19',115,520.00,4.4),
(2052,'Thiago Ribeiro','99999999952','1987-12-21','11999990052','CNH2052','C','2028-12-21','2027-12-21',178,890.00,4.7),
(2053,'Victor Hugo','99999999953','1991-07-04','11999990053','CNH2053','E','2029-07-04','2027-07-04',420,2700.00,5.0),
(2054,'Wagner Almeida','99999999954','1988-03-09','11999990054','CNH2054','D','2028-03-09','2027-03-09',201,1050.00,4.8),

(2055,'Yuri Barros','99999999955','1994-05-20','11999990055','CNH2055','B','2029-05-20','2027-05-20',94,410.00,4.5),
(2056,'Alex Teixeira','99999999956','1989-11-11','11999990056','CNH2056','E','2028-11-11','2027-11-11',365,2200.00,4.9),
(2057,'Brayan Lopes','99999999957','1993-01-14','11999990057','CNH2057','C','2029-01-14','2027-01-14',166,770.00,4.6),
(2058,'Caio Augusto','99999999958','1990-06-18','11999990058','CNH2058','D','2028-06-18','2027-06-18',243,1290.00,4.8),
(2059,'Diego Nunes','99999999959','1987-09-02','11999990059','CNH2059','B','2029-09-02','2027-09-02',88,350.00,4.4),
(2060,'Erick Moraes','99999999960','1991-08-28','11999990060','CNH2060','E','2028-08-28','2027-08-28',430,2800.00,5.0),
(2061,'Fernando Dias','99999999961','1988-10-15','11999990061','CNH2061','D','2029-10-15','2027-10-15',275,1450.00,4.8),
(2062,'Gustavo Freitas','99999999962','1992-04-07','11999990062','CNH2062','C','2028-04-07','2027-04-07',154,690.00,4.6),
(2063,'Heitor Azevedo','99999999963','1990-02-26','11999990063','CNH2063','B','2029-02-26','2027-02-26',121,580.00,4.5);

DELETE FROM movimentacoes_financeiras WHERE id_pedido IN
(
    SELECT id_pedido
    FROM pedidos_frete
    WHERE id_motorista IN (2,4)
);

DELETE FROM pedidos_frete WHERE id_motorista IN (2,4);

DELETE FROM motoristas WHERE id_motorista IN (2,4);