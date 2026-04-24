-- Script de Criação de Estrutura e Carga Inicial
-- Teste Técnico: Web Forms

-- 1. Criação do Banco de Dados
CREATE DATABASE PDVLegal_Teste;
GO

USE PDVLegal_Teste;
GO

-- 2. Criação da Tabela
CREATE TABLE Produtos (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nome VARCHAR(150) NOT NULL,
    Preco DECIMAL(18,2) NOT NULL,
    Estoque INT NOT NULL
);
GO

-- 3. Inserindo carga de dados inicial para testar a paginação visual
INSERT INTO Produtos (Nome, Preco, Estoque) VALUES 
('Teclado Mecânico RGB', 350.00, 15),
('Mouse Gamer Laser', 120.00, 42),
('Monitor 24" IPS', 850.00, 8),
('Cabo HDMI 2.0 2m', 25.00, 100),
('SSD NVMe 500GB', 280.00, 30),
('Memória RAM DDR4 8GB', 150.00, 50),
('Placa de Vídeo RTX 3060', 2500.00, 5),
('Fonte 600W 80 Plus', 300.00, 12),
('Gabinete ATX Vidro Temperado', 200.00, 20),
('Placa Mãe B450M', 500.00, 15),
('Headset Gamer 7.1', 220.00, 25),
('Webcam Full HD 1080p', 180.00, 18),
('Microfone Condensador USB', 400.00, 10),
('Cadeira Gamer Ergonômica', 900.00, 4),
('Mesa de Escritório L', 450.00, 7),
('Roteador Wi-Fi 6 Gigabite', 320.00, 11),
('Filtro de Linha 5 Tomadas', 45.00, 80),
('Pasta Térmica Prata', 35.00, 60),
('Cooler FAN 120mm LED', 30.00, 40),
('Water Cooler 240mm RGB', 450.00, 9),
('Pendrive 64GB USB 3.0', 40.00, 55),
('Adaptador Bluetooth 5.0', 25.00, 35),
('Cabo de Rede CAT6 5m', 15.00, 70),
('Hub USB 3.0 4 Portas', 60.00, 22),
('Bateria Placa Mãe CR2032', 5.00, 150),
('Teclado de Membrana', 50.00, 30),
('Mouse Sem Fio Office', 45.00, 50),
('Cabo DisplayPort 1.4', 60.00, 25),
('HD Externo 1TB', 350.00, 15),
('Suporte Articulado Monitor', 200.00, 12);
GO
