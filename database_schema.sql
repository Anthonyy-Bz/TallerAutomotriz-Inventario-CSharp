-- Script de creación para el Módulo de Inventario - Taller Automotriz
CREATE DATABASE TallerAutomotriz;
GO

USE TallerAutomotriz;
GO

CREATE TABLE InventarioPiezas (
    IDPieza INT IDENTITY(1,1) PRIMARY KEY,
    Nombre VARCHAR(100) NOT NULL,
    Marca VARCHAR(100) NOT NULL,
    Proveedor VARCHAR(150),
    Tipo VARCHAR(50),
    StockDisponible INT DEFAULT 0
);
GO