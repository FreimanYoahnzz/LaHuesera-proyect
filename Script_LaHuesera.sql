-- ============================================================================
-- SCRIPT DE BASE DE DATOS: VIDEO TIENDA "LA HUESERA"
-- Motor: SQL Server (LAPTOP-PPNLPGR9\SQLEXPRESS)
-- Incluye: Tablas relacionadas (Peliculas, Clientes, Prestamos),
--          Tabla de Control de Acceso con Roles (Usuarios),
--          y Vista de Base de Datos (VW_PRESTAMOS_DETALLE)
-- ============================================================================

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'LAHUESERA')
BEGIN
    CREATE DATABASE LAHUESERA;
END
GO

USE LAHUESERA;
GO

-- Limpiar objetos previos si existen para recrear limpio
IF OBJECT_ID('VW_PRESTAMOS_DETALLE', 'V') IS NOT NULL
    DROP VIEW VW_PRESTAMOS_DETALLE;
GO

IF OBJECT_ID('Prestamos', 'U') IS NOT NULL
    DROP TABLE Prestamos;
GO

IF OBJECT_ID('Peliculas', 'U') IS NOT NULL
    DROP TABLE Peliculas;
GO

IF OBJECT_ID('Clientes', 'U') IS NOT NULL
    DROP TABLE Clientes;
GO

IF OBJECT_ID('Usuarios', 'U') IS NOT NULL
    DROP TABLE Usuarios;
GO

-- ============================================================================
-- 1. TABLA DE CONTROL DE ACCESO CON ROLES: Usuarios
-- ============================================================================
CREATE TABLE Usuarios (
    Id INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    NombreUsuario NVARCHAR(50) NOT NULL UNIQUE,
    Clave NVARCHAR(50) NOT NULL,
    Rol NVARCHAR(30) NOT NULL, -- 'Administrador', 'Empleado', 'Cliente'
    NombreCompleto NVARCHAR(100) NOT NULL
);
GO

-- ============================================================================
-- 2. TABLA DE CLIENTES: Clientes
-- ============================================================================
CREATE TABLE Clientes (
    Id INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    Documento NVARCHAR(20) NOT NULL UNIQUE,
    Nombre NVARCHAR(100) NOT NULL,
    Apellidos NVARCHAR(100) NOT NULL,
    Telefono NVARCHAR(30) NOT NULL,
    Direccion NVARCHAR(150) NOT NULL
);
GO

-- ============================================================================
-- 3. TABLA DE VIDEOS / PELÍCULAS: Peliculas
-- Nota: Solo se maneja un (1) ejemplar de cada película (Disponible: 1=Sí, 0=No)
-- ============================================================================
CREATE TABLE Peliculas (
    Id INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    Codigo NVARCHAR(20) NOT NULL UNIQUE,
    Nombre NVARCHAR(150) NOT NULL,
    Genero NVARCHAR(60) NOT NULL,
    Director NVARCHAR(100) NOT NULL,
    Anio INT NOT NULL,
    PrecioAlquiler DECIMAL(18,2) NOT NULL,
    Disponible BIT NOT NULL DEFAULT 1
);
GO

-- ============================================================================
-- 4. TABLA DE PRÉSTAMOS (NOVEDADES): Prestamos
-- Relaciona Clientes con Peliculas
-- ============================================================================
CREATE TABLE Prestamos (
    Id INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    PeliculaId INT NOT NULL,
    ClienteId INT NOT NULL,
    FechaPrestamo DATETIME NOT NULL DEFAULT GETDATE(),
    FechaDevolucion DATETIME NULL,
    Estado NVARCHAR(20) NOT NULL, -- 'Prestado' o 'Devuelto'
    Observaciones NVARCHAR(200) NULL,
    CONSTRAINT FK_Prestamos_Peliculas FOREIGN KEY (PeliculaId) REFERENCES Peliculas(Id) ON DELETE CASCADE,
    CONSTRAINT FK_Prestamos_Clientes FOREIGN KEY (ClienteId) REFERENCES Clientes(Id) ON DELETE CASCADE
);
GO

-- ============================================================================
-- 5. VISTA DE BASE DE DATOS: VW_PRESTAMOS_DETALLE
-- Consolida la información de Préstamos, Películas y Clientes
-- ============================================================================
CREATE VIEW VW_PRESTAMOS_DETALLE
AS
SELECT 
    P.Id AS PrestamoId,
    V.Codigo AS CodigoPelicula,
    V.Nombre AS NombrePelicula,
    V.Genero AS Genero,
    V.PrecioAlquiler AS PrecioAlquiler,
    C.Documento AS DocumentoCliente,
    (C.Nombre + ' ' + C.Apellidos) AS NombreCliente,
    C.Telefono AS TelefonoCliente,
    P.FechaPrestamo AS FechaPrestamo,
    P.FechaDevolucion AS FechaDevolucion,
    P.Estado AS Estado,
    ISNULL(P.Observaciones, '') AS Observaciones
FROM Prestamos P
INNER JOIN Peliculas V ON P.PeliculaId = V.Id
INNER JOIN Clientes C ON P.ClienteId = C.Id;
GO

-- ============================================================================
-- DATOS SEMILLA (SEED DATA)
-- ============================================================================

-- Usuarios con diferentes roles para el Control de Acceso
INSERT INTO Usuarios (NombreUsuario, Clave, Rol, NombreCompleto) VALUES
('GABRIEL', '1234', 'Administrador', 'Gabriel Taborda (Admin)'),
('ADMIN', '1234', 'Administrador', 'Administrador La Huesera'),
('SAMUEL', '5678', 'Empleado', 'Samuel Cajero (Empleado)'),
('EMPLEADO', '5678', 'Empleado', 'Empleado Mostrador'),
('CLIENTE', '1111', 'Cliente', 'Cliente Invitado');

-- Clientes de la Video Tienda La Huesera
INSERT INTO Clientes (Documento, Nombre, Apellidos, Telefono, Direccion) VALUES
('1010', 'CARLOS', 'GOMEZ RUIZ', '3001112233', 'Calle 45 # 12-30'),
('2020', 'MARIA', 'LOPEZ PEREZ', '3102223344', 'Carrera 70 # 33-15'),
('3030', 'JUAN', 'MARTINEZ DIAZ', '3153334455', 'Avenida Oriental # 50-20'),
('4040', 'LAURA', 'RAMIREZ SOTO', '3204445566', 'Circular 4 # 66-10'),
('5050', 'ANDRES', 'TORRES MEJIA', '3015556677', 'Calle 10 # 43A-18');

-- Catálogo de Películas (1 solo ejemplar por película)
INSERT INTO Peliculas (Codigo, Nombre, Genero, Director, Anio, PrecioAlquiler, Disponible) VALUES
('101', N'LA HUESERA', N'Terror / Suspenso', N'Michelle Garza Cervera', 2022, 8500.00, 0),
('102', N'EL EXORCISTA', N'Terror', N'William Friedkin', 1973, 7000.00, 1),
('103', N'EL RESPLANDOR', N'Terror Psicológico', N'Stanley Kubrick', 1980, 7500.00, 0),
('104', N'HEREDITARY', N'Terror / Drama', N'Ari Aster', 2018, 8000.00, 1),
('105', N'NOSFERATU', N'Terror Gótico', N'Robert Eggers', 2024, 9500.00, 1),
('106', N'EL LABERINTO DEL FAUNO', N'Fantasía Oscura', N'Guillermo del Toro', 2006, 7500.00, 1),
('107', N'ALIEN: EL OCTAVO PASAJERO', N'Ciencia Ficción / Terror', N'Ridley Scott', 1979, 8000.00, 1);

-- Préstamos iniciales (Novedades)
-- Nota: Las películas 101 (Id=1) y 103 (Id=3) están prestadas actualmente (Disponible = 0)
INSERT INTO Prestamos (PeliculaId, ClienteId, FechaPrestamo, FechaDevolucion, Estado, Observaciones) VALUES
(1, 1, DATEADD(DAY, -2, GETDATE()), NULL, 'Prestado', N'Ejemplar único entregado en buen estado'),
(3, 2, DATEADD(DAY, -1, GETDATE()), NULL, 'Prestado', N'Préstamo por fin de semana'),
(2, 1, DATEADD(DAY, -10, GETDATE()), DATEADD(DAY, -7, GETDATE()), 'Devuelto', N'Entregada a tiempo sin novedad'),
(4, 3, DATEADD(DAY, -5, GETDATE()), DATEADD(DAY, -3, GETDATE()), 'Devuelto', N'Devuelta en perfecto estado');
GO
