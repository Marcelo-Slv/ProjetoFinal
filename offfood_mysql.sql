-- Script MySQL para o projeto OffFoodApi
-- Tabela: TB_OFERTAS
-- Compatível com MySQL

CREATE DATABASE IF NOT EXISTS DB_OFFFOOD
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE DB_OFFFOOD;

-- -----------------------------------------------------
-- Tabela TB_OFERTAS
-- -----------------------------------------------------
DROP TABLE IF EXISTS TB_OFERTAS;

CREATE TABLE TB_OFERTAS (
    Id INT NOT NULL AUTO_INCREMENT,
    Titulo VARCHAR(120) NOT NULL,
    Descricao VARCHAR(500) NOT NULL,
    Categoria VARCHAR(80) NOT NULL,
    PrecoOriginal DECIMAL(18,2) NOT NULL,
    PrecoPromocional DECIMAL(18,2) NOT NULL,
    Quantidade INT NOT NULL,
    JanelaInicio DATETIME NOT NULL,
    JanelaFim DATETIME NOT NULL,
    Status INT NOT NULL DEFAULT 0 COMMENT '0 = Ativa, 1 = Pausada',
    PRIMARY KEY (Id),
    UNIQUE KEY UK_TB_OFERTAS_Titulo (Titulo)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- -----------------------------------------------------
-- Dados iniciais (seed)
-- -----------------------------------------------------
INSERT INTO TB_OFERTAS (
    Id, Titulo, Descricao, Categoria, PrecoOriginal, PrecoPromocional,
    Quantidade, JanelaInicio, JanelaFim, Status
) VALUES
(1, 'Pizza Margherita em dobro', 'Duas pizzas margherita pelo preço de uma.', 'Pizza', 59.90, 29.95, 20, '2026-12-01 18:00:00', '2026-12-01 22:00:00', 0),
(2, 'Combo hambúrguer + batata', 'Hambúrguer artesanal com batata rústica e refrigerante.', 'Lanche', 42.00, 32.90, 15, '2026-12-02 11:00:00', '2026-12-02 15:00:00', 0),
(3, 'Suco natural 500 ml', 'Sucos de laranja, limão ou maracujá feitos na hora.', 'Bebida', 12.00, 7.90, 30, '2026-12-02 08:00:00', '2026-12-02 20:00:00', 0),
(4, 'Sobremesa do dia', 'Pudim, mousse ou torta gelada, conforme o estoque do dia.', 'Sobremesa', 18.00, 11.90, 10, '2026-12-03 12:00:00', '2026-12-03 18:00:00', 1);

-- -----------------------------------------------------
-- Exemplos de SELECT
-- -----------------------------------------------------

-- Ver todas as ofertas
SELECT * FROM TB_OFERTAS;

-- Ver apenas as ativas (Status = 0)
SELECT Id, Titulo, Categoria, PrecoPromocional, JanelaInicio, JanelaFim
FROM TB_OFERTAS
WHERE Status = 0;

-- Ver ofertas de uma categoria
SELECT * FROM TB_OFERTAS
WHERE Categoria = 'Pizza';

-- Ver ofertas com preço promocional menor que 20
SELECT * FROM TB_OFERTAS
WHERE PrecoPromocional < 20;
