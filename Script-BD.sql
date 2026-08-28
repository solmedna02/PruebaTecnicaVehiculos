CREATE DATABASE Bd_Vehiculos;

USE Bd_Vehiculos;

CREATE TABLE Usuarios (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre VARCHAR(150) NULL,
    Email VARCHAR(150) NULL,
    PasswordHash VARCHAR(255) NULL,
    Rol VARCHAR(50) NULL
);

CREATE TABLE Categorias
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre VARCHAR(100) NULL
);

CREATE TABLE Vehiculos
(
    Id INT IDENTITY(1,1) PRIMARY KEY,

    Marca VARCHAR(100) NULL,

    Modelo VARCHAR(100) NULL,

    FabricacionAnio INT NOT NULL,

    PrecioDia DECIMAL(10,2) NOT NULL,

    Kilometraje DECIMAL(12,2) NOT NULL,

    Estado INT NOT NULL,

    ElimEstado BIT NOT NULL DEFAULT 0,

    EstadoManteni INT NOT NULL,

    CategoriaId INT NOT NULL,
    
    CONSTRAINT FK_Vehiculos_Categorias
        FOREIGN KEY (CategoriaId)
        REFERENCES Categorias(Id)
);

INSERT INTO Categorias (Nombre)
VALUES
    ('Sedán'),
    ('SUV'),
    ('Camioneta'),
    ('Lujo');
