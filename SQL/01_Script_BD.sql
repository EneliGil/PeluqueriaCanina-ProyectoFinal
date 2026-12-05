-- Script de base de datos - Peluquería Canina
-- Ejecutar en SQL Server Management Studio. Es seguro correrlo varias veces.
IF DB_ID('PeluqueriaCaninaDataBase') IS NULL CREATE DATABASE PeluqueriaCaninaDataBase;
GO
USE PeluqueriaCaninaDataBase;
GO
IF OBJECT_ID('dbo.Duenos') IS NULL
CREATE TABLE dbo.Duenos (
    DuenoID INT IDENTITY(1,1) PRIMARY KEY,
    NombreCompleto NVARCHAR(100) NOT NULL,
    Telefono NVARCHAR(15) NOT NULL,
    Email NVARCHAR(100) NULL
);
IF OBJECT_ID('dbo.Mascotas') IS NULL
CREATE TABLE dbo.Mascotas (
    MascotaID INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Raza NVARCHAR(100) NOT NULL,
    Peso DECIMAL(6,2) NOT NULL,
    FechaNacimiento DATE NOT NULL,
    DuenoID INT NOT NULL REFERENCES dbo.Duenos(DuenoID)
);
IF OBJECT_ID('dbo.Servicios') IS NULL
CREATE TABLE dbo.Servicios (
    ServicioID INT IDENTITY(1,1) PRIMARY KEY,
    NombreServicio NVARCHAR(100) NOT NULL,
    Descripcion NVARCHAR(250) NULL,
    Precio DECIMAL(10,2) NOT NULL
);
IF OBJECT_ID('dbo.Citas') IS NULL
CREATE TABLE dbo.Citas (
    CitaID INT IDENTITY(1,1) PRIMARY KEY,
    MascotaID INT NOT NULL REFERENCES dbo.Mascotas(MascotaID),
    ServicioID INT NOT NULL REFERENCES dbo.Servicios(ServicioID),
    FechaHora DATETIME NOT NULL,
    Estado NVARCHAR(30) NOT NULL,
    Notas NVARCHAR(250) NULL
);
-- NUEVA: usuarios para el login (contraseña guardada como hash SHA-256)
IF OBJECT_ID('dbo.Usuarios') IS NULL
CREATE TABLE dbo.Usuarios (
    UsuarioID INT IDENTITY(1,1) PRIMARY KEY,
    NombreUsuario NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(64) NOT NULL
);
GO
-- Usuario de pruebas: admin / Admin123!
IF NOT EXISTS (SELECT 1 FROM dbo.Usuarios WHERE NombreUsuario = 'admin')
    INSERT INTO dbo.Usuarios (NombreUsuario, PasswordHash)
    VALUES ('admin', '3EB3FE66B31E3B4D10FA70B5CAD49C7112294AF6AE4E476A1C405155D45AA121');

-- Datos fijos que usan las pruebas (NO borrar)
IF NOT EXISTS (SELECT 1 FROM dbo.Duenos WHERE NombreCompleto = 'Cliente Con Mascota')
BEGIN
    INSERT INTO dbo.Duenos (NombreCompleto, Telefono, Email) VALUES ('Cliente Con Mascota', '8095550000', 'cliente@correo.com');
    INSERT INTO dbo.Mascotas (Nombre, Raza, Peso, FechaNacimiento, DuenoID)
    VALUES ('Rex', 'Labrador', 25.5, '2020-05-10', SCOPE_IDENTITY());
END
IF NOT EXISTS (SELECT 1 FROM dbo.Servicios)
    INSERT INTO dbo.Servicios (NombreServicio, Descripcion, Precio) VALUES ('Baño y Corte', 'Baño completo y corte de pelo', 800);
GO
