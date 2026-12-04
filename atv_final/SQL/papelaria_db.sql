-- Pg_Visual | MySQL 8.0.16+ | executar uma vez em banco novo.
-- Nao apaga bancos existentes. Nao executar novamente sobre dados reais.
CREATE DATABASE IF NOT EXISTS papelaria_db CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci;
USE papelaria_db;

CREATE TABLE Usuarios (
    id_usuario INT AUTO_INCREMENT PRIMARY KEY,
    nome VARCHAR(100) NOT NULL,
    email VARCHAR(150) NOT NULL UNIQUE,
    login VARCHAR(50) NOT NULL UNIQUE,
    senha_hash VARCHAR(255) NOT NULL,
    perfil ENUM('ADMINISTRADOR','OPERADOR') NOT NULL,
    ativo BOOLEAN NOT NULL DEFAULT TRUE,
    data_cadastro DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB;

CREATE TABLE Clientes (
    id_cliente INT AUTO_INCREMENT PRIMARY KEY,
    nome VARCHAR(150) NOT NULL,
    cpf CHAR(11) UNIQUE,
    telefone VARCHAR(20),
    email VARCHAR(150),
    endereco VARCHAR(200),
    numero VARCHAR(10),
    bairro VARCHAR(100),
    cidade VARCHAR(100),
    estado CHAR(2),
    cep CHAR(8),
    ativo BOOLEAN NOT NULL DEFAULT TRUE,
    data_cadastro DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB;

CREATE TABLE Categorias (
    id_categoria INT AUTO_INCREMENT PRIMARY KEY,
    nome VARCHAR(100) NOT NULL UNIQUE,
    descricao VARCHAR(255),
    ativo BOOLEAN NOT NULL DEFAULT TRUE
) ENGINE=InnoDB;

CREATE TABLE Fornecedores (
    id_fornecedor INT AUTO_INCREMENT PRIMARY KEY,
    razao_social VARCHAR(150) NOT NULL,
    nome_fantasia VARCHAR(150),
    cnpj CHAR(14) NOT NULL UNIQUE,
    telefone VARCHAR(20),
    email VARCHAR(150),
    endereco VARCHAR(200),
    numero VARCHAR(10),
    bairro VARCHAR(100),
    cidade VARCHAR(100),
    estado CHAR(2),
    cep CHAR(8),
    ativo BOOLEAN NOT NULL DEFAULT TRUE,
    data_cadastro DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB;

CREATE TABLE Produtos (
    id_produto INT AUTO_INCREMENT PRIMARY KEY,
    id_categoria INT NOT NULL,
    codigo_barras VARCHAR(30) UNIQUE,
    nome VARCHAR(150) NOT NULL,
    descricao VARCHAR(500),
    marca VARCHAR(100),
    preco_custo DECIMAL(12,2) NOT NULL,
    preco_venda DECIMAL(12,2) NOT NULL,
    unidade_medida VARCHAR(10) NOT NULL,
    ativo BOOLEAN NOT NULL DEFAULT TRUE,
    data_cadastro DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (id_categoria) REFERENCES Categorias (id_categoria) ON DELETE RESTRICT ON UPDATE RESTRICT,
    CHECK (preco_custo >= 0 AND preco_venda >= 0),
    INDEX ix_produto_nome (nome)
) ENGINE=InnoDB;

CREATE TABLE FornecedorProduto (
    id_fornecedor INT NOT NULL,
    id_produto INT NOT NULL,
    codigo_fornecedor VARCHAR(50),
    preco_fornecimento DECIMAL(12,2) NOT NULL,
    prazo_entrega_dias INT,
    PRIMARY KEY (id_fornecedor,id_produto),
    FOREIGN KEY (id_fornecedor) REFERENCES Fornecedores (id_fornecedor) ON DELETE RESTRICT ON UPDATE RESTRICT,
    FOREIGN KEY (id_produto) REFERENCES Produtos (id_produto) ON DELETE RESTRICT ON UPDATE RESTRICT,
    CHECK (preco_fornecimento >= 0 AND prazo_entrega_dias >= 0)
) ENGINE=InnoDB;

CREATE TABLE Estoque (
    id_estoque INT AUTO_INCREMENT PRIMARY KEY,
    id_produto INT NOT NULL UNIQUE,
    quantidade INT NOT NULL DEFAULT 0,
    estoque_minimo INT NOT NULL DEFAULT 5,
    data_atualizacao DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (id_produto) REFERENCES Produtos (id_produto) ON DELETE RESTRICT ON UPDATE RESTRICT,
    CHECK (quantidade >= 0 AND estoque_minimo >= 0)
) ENGINE=InnoDB;

CREATE TABLE Vendas (
    id_venda INT AUTO_INCREMENT PRIMARY KEY,
    id_cliente INT,
    id_usuario INT NOT NULL,
    data_venda DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    valor_total DECIMAL(12,2) NOT NULL,
    forma_pagamento ENUM('DINHEIRO','PIX','CREDITO','DEBITO') NOT NULL,
    status ENUM('FINALIZADA','CANCELADA') NOT NULL DEFAULT 'FINALIZADA',
    FOREIGN KEY (id_cliente) REFERENCES Clientes (id_cliente) ON DELETE RESTRICT ON UPDATE RESTRICT,
    FOREIGN KEY (id_usuario) REFERENCES Usuarios (id_usuario) ON DELETE RESTRICT ON UPDATE RESTRICT,
    CHECK (valor_total >= 0),
    INDEX ix_venda_data (data_venda)
) ENGINE=InnoDB;

CREATE TABLE ItensVenda (
    id_item_venda INT AUTO_INCREMENT PRIMARY KEY,
    id_venda INT NOT NULL,
    id_produto INT NOT NULL,
    quantidade INT NOT NULL,
    valor_unitario DECIMAL(12,2) NOT NULL,
    desconto_unitario DECIMAL(12,2) NOT NULL DEFAULT 0,
    subtotal DECIMAL(12,2) GENERATED ALWAYS AS (quantidade * (valor_unitario - desconto_unitario)) STORED,
    FOREIGN KEY (id_venda) REFERENCES Vendas (id_venda) ON DELETE RESTRICT ON UPDATE RESTRICT,
    FOREIGN KEY (id_produto) REFERENCES Produtos (id_produto) ON DELETE RESTRICT ON UPDATE RESTRICT,
    CHECK (quantidade > 0 AND valor_unitario >= 0 AND desconto_unitario BETWEEN 0 AND valor_unitario),
    UNIQUE (id_venda,id_produto)
) ENGINE=InnoDB;

CREATE TABLE PedidosCompra (
    id_pedido INT AUTO_INCREMENT PRIMARY KEY,
    id_fornecedor INT NOT NULL,
    id_usuario INT NOT NULL,
    data_pedido DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    data_recebimento DATETIME,
    valor_total DECIMAL(12,2) NOT NULL,
    status ENUM('PENDENTE','RECEBIDO','CANCELADO') NOT NULL DEFAULT 'PENDENTE',
    observacao VARCHAR(500),
    FOREIGN KEY (id_fornecedor) REFERENCES Fornecedores (id_fornecedor) ON DELETE RESTRICT ON UPDATE RESTRICT,
    FOREIGN KEY (id_usuario) REFERENCES Usuarios (id_usuario) ON DELETE RESTRICT ON UPDATE RESTRICT,
    CHECK (valor_total >= 0),
    CHECK ((status = 'RECEBIDO' AND data_recebimento IS NOT NULL) OR (status <> 'RECEBIDO' AND data_recebimento IS NULL))
) ENGINE=InnoDB;

CREATE TABLE ItensPedidoCompra (
    id_item_pedido INT AUTO_INCREMENT PRIMARY KEY,
    id_pedido INT NOT NULL,
    id_produto INT NOT NULL,
    quantidade INT NOT NULL,
    valor_unitario DECIMAL(12,2) NOT NULL,
    subtotal DECIMAL(12,2) GENERATED ALWAYS AS (quantidade * valor_unitario) STORED,
    FOREIGN KEY (id_pedido) REFERENCES PedidosCompra (id_pedido) ON DELETE RESTRICT ON UPDATE RESTRICT,
    FOREIGN KEY (id_produto) REFERENCES Produtos (id_produto) ON DELETE RESTRICT ON UPDATE RESTRICT,
    CHECK (quantidade > 0 AND valor_unitario >= 0),
    UNIQUE (id_pedido,id_produto)
) ENGINE=InnoDB;

CREATE TABLE Promocoes (
    id_promocao INT AUTO_INCREMENT PRIMARY KEY,
    nome VARCHAR(100) NOT NULL,
    descricao VARCHAR(255),
    percentual_desconto DECIMAL(5,2) NOT NULL,
    data_inicio DATETIME NOT NULL,
    data_fim DATETIME NOT NULL,
    ativo BOOLEAN NOT NULL DEFAULT TRUE,
    CHECK (percentual_desconto > 0 AND percentual_desconto <= 100),
    CHECK (data_fim >= data_inicio)
) ENGINE=InnoDB;

CREATE TABLE PromocaoProduto (
    id_promocao INT NOT NULL,
    id_produto INT NOT NULL,
    PRIMARY KEY (id_promocao,id_produto),
    FOREIGN KEY (id_promocao) REFERENCES Promocoes (id_promocao) ON DELETE RESTRICT ON UPDATE RESTRICT,
    FOREIGN KEY (id_produto) REFERENCES Produtos (id_produto) ON DELETE RESTRICT ON UPDATE RESTRICT
) ENGINE=InnoDB;

CREATE TABLE MovimentacoesEstoque (
    id_movimentacao INT AUTO_INCREMENT PRIMARY KEY,
    id_produto INT NOT NULL,
    id_usuario INT NOT NULL,
    id_venda INT,
    id_pedido INT,
    tipo ENUM('ENTRADA','SAIDA') NOT NULL,
    origem ENUM('VENDA','COMPRA','AJUSTE_MANUAL','CANCELAMENTO') NOT NULL,
    quantidade INT NOT NULL,
    saldo_anterior INT NOT NULL,
    saldo_posterior INT NOT NULL,
    motivo VARCHAR(255),
    data_movimentacao DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (id_produto) REFERENCES Produtos (id_produto) ON DELETE RESTRICT ON UPDATE RESTRICT,
    FOREIGN KEY (id_usuario) REFERENCES Usuarios (id_usuario) ON DELETE RESTRICT ON UPDATE RESTRICT,
    FOREIGN KEY (id_venda) REFERENCES Vendas (id_venda) ON DELETE RESTRICT ON UPDATE RESTRICT,
    FOREIGN KEY (id_pedido) REFERENCES PedidosCompra (id_pedido) ON DELETE RESTRICT ON UPDATE RESTRICT,
    CHECK (quantidade > 0 AND saldo_anterior >= 0 AND saldo_posterior >= 0),
    CHECK ((tipo='ENTRADA' AND saldo_posterior=saldo_anterior+quantidade) OR (tipo='SAIDA' AND saldo_posterior=saldo_anterior-quantidade)),
    CHECK ((origem='VENDA' AND tipo='SAIDA' AND id_venda IS NOT NULL AND id_pedido IS NULL) OR (origem='CANCELAMENTO' AND tipo='ENTRADA' AND id_venda IS NOT NULL AND id_pedido IS NULL) OR (origem='COMPRA' AND tipo='ENTRADA' AND id_pedido IS NOT NULL AND id_venda IS NULL) OR (origem='AJUSTE_MANUAL' AND id_venda IS NULL AND id_pedido IS NULL)),
    INDEX ix_mov_data (id_produto,data_movimentacao)
) ENGINE=InnoDB;

-- Massa ficticia. Senha de demonstracao: PgVisual@2026 (alterar antes de uso real).
-- Formato: pbkdf2_sha256$iteracoes$salt_hex$hash_hex; implementar no C#.
START TRANSACTION;
INSERT INTO Usuarios (nome,email,login,senha_hash,perfil) VALUES ('Administrador teste','admin@example.invalid','admin','pbkdf2_sha256$600000$9a7e42b5c61f8d203ac490bf12e6d853$b7fe4e8edb7edd0477a282f9a652e851cf5cfaa78404c56387cdad0159b00d2e','ADMINISTRADOR');
INSERT INTO Clientes (nome) VALUES ('Cliente demonstracao');
INSERT INTO Categorias (nome) VALUES ('Escolar'),('Escritorio');
INSERT INTO Fornecedores (razao_social,cnpj) VALUES ('Fornecedor ficticio','00000000000000');
INSERT INTO Produtos (id_categoria,nome,preco_custo,preco_venda,unidade_medida) VALUES (1,'Caderno',10,25,'UN'),(2,'Papel A4',15,30,'UN'),(1,'Caneta',1,3,'UN');
INSERT INTO FornecedorProduto (id_fornecedor,id_produto,preco_fornecimento) VALUES (1,1,10),(1,2,15),(1,3,1);
INSERT INTO Estoque (id_produto,quantidade,estoque_minimo) VALUES (1,18,5),(2,4,5),(3,0,5);
INSERT INTO PedidosCompra (id_fornecedor,id_usuario,data_recebimento,valor_total,status) VALUES (1,1,NOW(),260,'RECEBIDO');
INSERT INTO ItensPedidoCompra (id_pedido,id_produto,quantidade,valor_unitario) VALUES (1,1,20,10),(1,2,4,15);
INSERT INTO Vendas (id_cliente,id_usuario,valor_total,forma_pagamento) VALUES (1,1,50,'PIX');
INSERT INTO ItensVenda (id_venda,id_produto,quantidade,valor_unitario) VALUES (1,1,2,25);
INSERT INTO MovimentacoesEstoque (id_produto,id_usuario,id_pedido,tipo,origem,quantidade,saldo_anterior,saldo_posterior) VALUES (1,1,1,'ENTRADA','COMPRA',20,0,20),(2,1,1,'ENTRADA','COMPRA',4,0,4);
INSERT INTO MovimentacoesEstoque (id_produto,id_usuario,id_venda,tipo,origem,quantidade,saldo_anterior,saldo_posterior) VALUES (1,1,1,'SAIDA','VENDA',2,20,18);
INSERT INTO Promocoes (nome,percentual_desconto,data_inicio,data_fim) VALUES ('Oferta teste',10,NOW(),DATE_ADD(NOW(),INTERVAL 30 DAY));
INSERT INTO PromocaoProduto VALUES (1,3);
COMMIT;
CREATE VIEW vw_estoque_baixo AS SELECT p.id_produto,p.nome,e.quantidade,e.estoque_minimo FROM Produtos p JOIN Estoque e ON e.id_produto=p.id_produto WHERE p.ativo=TRUE AND e.quantidade<=e.estoque_minimo;
CREATE VIEW vw_vendas_diarias AS SELECT DATE(data_venda) AS dia,COUNT(*) AS vendas,SUM(valor_total) AS total FROM Vendas WHERE status='FINALIZADA' GROUP BY DATE(data_venda);
-- Consultas de verificacao: 14 tabelas, 2 produtos com estoque baixo, total vendido 50.
SELECT COUNT(*) AS tabelas FROM information_schema.tables WHERE table_schema='papelaria_db' AND table_type='BASE TABLE';
SELECT * FROM vw_estoque_baixo;
SELECT * FROM vw_vendas_diarias;
