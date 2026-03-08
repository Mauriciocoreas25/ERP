-- =============================================
-- SCRIPT MAESTRO: CoreasERP
-- CLIENTE: Coreas Business Group (CBG)
-- FECHA: 01/03/2026
-- =============================================

USE master;
GO
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'CoreasERP')
    CREATE DATABASE CoreasERP;
GO
USE CoreasERP;
GO

-- =============================================
-- ESTRUCTURA DE TABLAS
-- =============================================

CREATE TABLE Categorias (
    IdCategoria INT PRIMARY KEY IDENTITY(1,1),
    Nombre VARCHAR(50) NOT NULL,
    Descripcion VARCHAR(255)
);

CREATE TABLE Productos (
    IdProducto INT PRIMARY KEY IDENTITY(1,1),
    CodigoBarras VARCHAR(50) UNIQUE,
    Nombre VARCHAR(100) NOT NULL,
    IdCategoria INT FOREIGN KEY REFERENCES Categorias(IdCategoria),
    PrecioVenta DECIMAL(18,2) NOT NULL,
    PrecioCosto DECIMAL(18,2) NOT NULL,
    StockActual INT DEFAULT 0,
    StockMinimo INT DEFAULT 5,
    Imagen NVARCHAR(MAX),
    FechaRegistro DATETIME DEFAULT GETDATE()
);

CREATE TABLE Clientes (
    IdCliente INT PRIMARY KEY IDENTITY(1,1),
    Nombre VARCHAR(150) NOT NULL,
    Direccion VARCHAR(255),
    Telefono VARCHAR(20),
    Email VARCHAR(100) UNIQUE,
    EsContribuyente BIT DEFAULT 0,
    DUI_NIT VARCHAR(20) UNIQUE,
    NRC VARCHAR(20),
    Giro VARCHAR(150),
    Departamento VARCHAR(50),
    Municipio VARCHAR(50)
);

CREATE TABLE Usuarios (
    IdUsuario INT PRIMARY KEY IDENTITY(1,1),
    NombreFull VARCHAR(100),
    Usuario VARCHAR(50) UNIQUE,
    Clave VARCHAR(50),
    NivelAcceso INT -- 1: Mauricio (Maestro), 2: Admin, 3: Cajero
);

CREATE TABLE Proveedores (
    IdProveedor INT PRIMARY KEY IDENTITY(1,1),
    NombreEmpresa VARCHAR(150) NOT NULL,
    NombreContacto VARCHAR(100),
    Telefono VARCHAR(20),
    NIT VARCHAR(20) NOT NULL,
    NRC VARCHAR(20),
    Giro VARCHAR(150),
    Direccion VARCHAR(255)
);

CREATE TABLE Correlativos (
    IdCorrelativo INT PRIMARY KEY IDENTITY(1,1),
    TipoDocumento VARCHAR(20),
    UltimoNumero INT DEFAULT 0
);

CREATE TABLE Ventas (
    IdVenta INT PRIMARY KEY IDENTITY(1,1),
    Fecha DATETIME DEFAULT GETDATE(),
    IdCliente INT FOREIGN KEY REFERENCES Clientes(IdCliente),
    IdUsuario INT FOREIGN KEY REFERENCES Usuarios(IdUsuario),
    TipoDocumento VARCHAR(20),
    NumeroDocumento INT,
    Total DECIMAL(18,2) NOT NULL,
    MetodoPago VARCHAR(50)
);

CREATE TABLE DetalleVentas (
    IdDetalle INT PRIMARY KEY IDENTITY(1,1),
    IdVenta INT FOREIGN KEY REFERENCES Ventas(IdVenta),
    IdProducto INT FOREIGN KEY REFERENCES Productos(IdProducto),
    Cantidad INT NOT NULL,
    PrecioUnitario DECIMAL(18,2) NOT NULL,
    Subtotal AS (Cantidad * PrecioUnitario)
);

CREATE TABLE RetirosCaja (
    IdRetiro INT PRIMARY KEY IDENTITY(1,1),
    IdUsuario INT FOREIGN KEY REFERENCES Usuarios(IdUsuario),
    Monto DECIMAL(18,2) NOT NULL,
    Motivo VARCHAR(255) NOT NULL,
    AutorizadoPor VARCHAR(100) NOT NULL,
    Fecha DATETIME DEFAULT GETDATE()
);

CREATE TABLE Devoluciones (
    IdDevolucion INT PRIMARY KEY IDENTITY(1,1),
    IdVenta INT FOREIGN KEY REFERENCES Ventas(IdVenta),
    IdProducto INT FOREIGN KEY REFERENCES Productos(IdProducto),
    IdUsuario INT FOREIGN KEY REFERENCES Usuarios(IdUsuario),
    Cantidad INT NOT NULL,
    Motivo VARCHAR(255),
    Fecha DATETIME DEFAULT GETDATE()
);

CREATE TABLE EstadoCaja (
    Fecha DATE PRIMARY KEY,
    Estado VARCHAR(10) DEFAULT 'ABIERTO'
);

GO

-- =============================================
-- CARGA DE DATOS INICIALES
-- =============================================

INSERT INTO Categorias (Nombre) VALUES ('Nupcial'), ('Adultos'), ('Herramientas');

INSERT INTO Usuarios (NombreFull, Usuario, Clave, NivelAcceso) VALUES 
('Mauricio Coreas', 'mcoreas', 'cbg2026', 1),
('Mauricio Admin', 'mcoreas2', 'cbg2026', 2),
('Mauricio Cajero', 'mcoreas3', 'cbg2026', 3);

INSERT INTO Correlativos (TipoDocumento, UltimoNumero) VALUES 
('Ticket', 0), ('Factura', 0), ('CCF', 0), ('Envio', 0), ('Cotizacion', 0);

INSERT INTO Clientes (Nombre, DUI_NIT, Direccion) VALUES ('CONSUMIDOR FINAL', '00000000-0', 'CIUDAD');

GO

-- =============================================
-- PROCEDIMIENTOS ALMACENADOS (REVISADOS)
-- =============================================

CREATE OR ALTER PROCEDURE sp_RegistrarVenta
    @IdCliente INT,
    @IdUsuario INT,
    @TipoDocumento VARCHAR(20),
    @Total DECIMAL(18,2),
    @MetodoPago VARCHAR(50),
    @IdProducto INT,
    @Cantidad INT,
    @PrecioUnitario DECIMAL(18,2),
    @IdVentaExistente INT = 0
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM EstadoCaja WHERE Fecha = CAST(GETDATE() AS DATE) AND Estado = 'CERRADO')
    BEGIN
        RAISERROR('La caja ya fue cerrada hoy.', 16, 1);
        RETURN;
    END

    BEGIN TRANSACTION
    BEGIN TRY
        DECLARE @IdVenta INT = @IdVentaExistente;

        IF @IdVenta = 0
        BEGIN
            UPDATE Correlativos SET UltimoNumero = UltimoNumero + 1 WHERE TipoDocumento = @TipoDocumento;
            DECLARE @NuevoNumero INT;
            SELECT @NuevoNumero = UltimoNumero FROM Correlativos WHERE TipoDocumento = @TipoDocumento;

            INSERT INTO Ventas (IdCliente, IdUsuario, TipoDocumento, NumeroDocumento, Total, MetodoPago, Fecha)
            VALUES (@IdCliente, @IdUsuario, @TipoDocumento, @NuevoNumero, @Total, @MetodoPago, GETDATE());
            
            SET @IdVenta = SCOPE_IDENTITY();
        END

        INSERT INTO DetalleVentas (IdVenta, IdProducto, Cantidad, PrecioUnitario)
        VALUES (@IdVenta, @IdProducto, @Cantidad, @PrecioUnitario);

        UPDATE Productos SET StockActual = StockActual - @Cantidad WHERE IdProducto = @IdProducto;

        COMMIT TRANSACTION
        SELECT @IdVenta AS IdGenerado; 
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE sp_ReporteCorteX
    @IdUsuario INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @InicioHoy DATETIME = CAST(GETDATE() AS DATE);
    DECLARE @FinHoy DATETIME = DATEADD(SECOND, -1, DATEADD(DAY, 1, @InicioHoy));

    DECLARE @Retiros DECIMAL(18,2) = ISNULL((SELECT SUM(Monto) FROM RetirosCaja WHERE IdUsuario = @IdUsuario AND Fecha BETWEEN @InicioHoy AND @FinHoy), 0);
    DECLARE @Devoluciones DECIMAL(18,2) = ISNULL((SELECT SUM(D.Cantidad * DV.PrecioUnitario) FROM Devoluciones D INNER JOIN DetalleVentas DV ON D.IdVenta = DV.IdVenta WHERE D.IdUsuario = @IdUsuario AND D.Fecha BETWEEN @InicioHoy AND @FinHoy), 0);

    SELECT 
        U.NombreFull AS Cajero,
        ISNULL(SUM(CASE WHEN V.TipoDocumento = 'Ticket' THEN V.Total ELSE 0 END), 0) AS TotalTickets,
        ISNULL(SUM(CASE WHEN V.TipoDocumento = 'Factura' THEN V.Total ELSE 0 END), 0) AS TotalFacturas,
        (ISNULL(SUM(V.Total), 0) - @Devoluciones - @Retiros) AS GranTotalNeto,
        @Devoluciones AS MontoDevoluciones,
        @Retiros AS MontoRetiros,
        ISNULL(MIN(CASE WHEN V.TipoDocumento = 'Ticket' THEN V.NumeroDocumento END), 0) AS TicketInicial,
        ISNULL(MAX(CASE WHEN V.TipoDocumento = 'Ticket' THEN V.NumeroDocumento END), 0) AS TicketFinal,
        ISNULL(COUNT(DISTINCT V.IdVenta), 0) AS CantidadVentas
    FROM Usuarios U
    LEFT JOIN Ventas V ON U.IdUsuario = V.IdUsuario AND V.Fecha BETWEEN @InicioHoy AND @FinHoy
    WHERE U.IdUsuario = @IdUsuario
    GROUP BY U.NombreFull;
END
GO

CREATE OR ALTER PROCEDURE sp_GenerarCorteZ
    @IdUsuario INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Hoy DATE = CAST(GETDATE() AS DATE);

    IF NOT EXISTS (SELECT 1 FROM EstadoCaja WHERE Fecha = @Hoy)
        INSERT INTO EstadoCaja (Fecha, Estado) VALUES (@Hoy, 'CERRADO');
    ELSE
        UPDATE EstadoCaja SET Estado = 'CERRADO' WHERE Fecha = @Hoy;

    EXEC sp_ReporteCorteX @IdUsuario; -- Reutilizamos la lógica del X para el SELECT final
END
GO