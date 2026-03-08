IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'CoreasERP')
    CREATE DATABASE CoreasERP;
USE CoreasERP;
GO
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
INSERT INTO Categorias (Nombre) VALUES ('Nupcial'), ('Adultos'), ('Herramientas');

INSERT INTO Usuarios (NombreFull, Usuario, Clave, NivelAcceso) VALUES 
('Mauricio Coreas', 'mcoreas', 'cbg2026', 1),
('Mauricio Admin', 'mcoreas2', 'cbg2026', 2),
('Mauricio Cajero', 'mcoreas3', 'cbg2026', 3);

INSERT INTO Correlativos (TipoDocumento, UltimoNumero) VALUES 
('Ticket', 0), ('Factura', 0), ('CCF', 0), ('Envio', 0), ('Cotizacion', 0);

INSERT INTO Clientes (Nombre, DUI_NIT, Direccion) VALUES ('CONSUMIDOR FINAL', '00000000-0', 'CIUDAD');

USE CoreasERP;
GO
CREATE OR ALTER PROCEDURE sp_BuscarProductoPorNombre
    @Busqueda VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        IdProducto, 
        CodigoBarras, 
        Nombre, 
        PrecioVenta, 
        StockActual
    FROM Productos 
    WHERE Nombre LIKE '%' + @Busqueda + '%';
END
GO
GO
CREATE OR ALTER PROCEDURE sp_BuscarProductoPorSku
    @Sku VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        IdProducto, 
        CodigoBarras, 
        Nombre, 
        PrecioVenta, 
        PrecioCosto,
        StockActual
    FROM Productos
    WHERE CodigoBarras = @Sku;
END
GO
GO
CREATE OR ALTER PROCEDURE sp_EditarCliente
    @IdCliente INT,
    @Nombre VARCHAR(150),
    @Direccion VARCHAR(255),
    @Telefono VARCHAR(20),
    @Email VARCHAR(100),
    @EsContribuyente BIT,
    @DUI_NIT VARCHAR(20),
    @NRC VARCHAR(20),
    @Giro VARCHAR(150)
AS
BEGIN
    UPDATE Clientes SET 
        Nombre = @Nombre,
        Direccion = @Direccion,
        Telefono = @Telefono,
        Email = @Email,
        EsContribuyente = @EsContribuyente,
        DUI_NIT = @DUI_NIT,
        NRC = @NRC,
        Giro = @Giro
    WHERE IdCliente = @IdCliente
END
GO
GO
CREATE OR ALTER PROCEDURE sp_EditarProducto
    @IdProducto INT,
    @CodigoBarras VARCHAR(50),
    @Nombre VARCHAR(100),
    @IdCategoria INT,
    @PrecioVenta DECIMAL(18,2),
    @PrecioCosto DECIMAL(18,2),
    @StockActual INT,
    @StockMinimo INT,
    @Imagen NVARCHAR(MAX)
AS
BEGIN
    UPDATE Productos SET 
        CodigoBarras = @CodigoBarras,
        Nombre = @Nombre,
        IdCategoria = @IdCategoria,
        PrecioVenta = @PrecioVenta,
        PrecioCosto = @PrecioCosto,
        StockActual = @StockActual,
        StockMinimo = @StockMinimo,
        Imagen = @Imagen
    WHERE IdProducto = @IdProducto
END
GO
GO
CREATE OR ALTER PROCEDURE sp_EliminarCliente
    @IdCliente INT
AS
BEGIN
    DELETE FROM Clientes WHERE IdCliente = @IdCliente
END
GO
GO
CREATE OR ALTER PROCEDURE sp_EliminarProducto
    @IdProducto INT
AS
BEGIN
    DELETE FROM Productos WHERE IdProducto = @IdProducto
END
GO
GO
CREATE OR ALTER PROCEDURE sp_GenerarCorteZ
    @IdUsuario INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Hoy DATE = CAST(GETDATE() AS DATE);

    -- 1. Registro del cierre en la tabla de control
    IF NOT EXISTS (SELECT 1 FROM EstadoCaja WHERE Fecha = @Hoy)
        INSERT INTO EstadoCaja (Fecha, Estado) VALUES (@Hoy, 'CERRADO');
    ELSE
        UPDATE EstadoCaja SET Estado = 'CERRADO' WHERE Fecha = @Hoy;

    -- 2. El SELECT final con los nombres exactos para el reporte en C#
    SELECT 
        U.NombreFull AS Cajero,
        ISNULL(SUM(CASE WHEN V.TipoDocumento = 'Ticket' THEN V.Total ELSE 0 END), 0) AS TotalTickets,
        ISNULL(SUM(CASE WHEN V.TipoDocumento = 'Factura' THEN V.Total ELSE 0 END), 0) AS TotalFacturas,
        ISNULL(SUM(V.Total), 0) AS GranTotalNeto,
        ISNULL(MIN(V.NumeroDocumento), 0) AS TicketInicial, 
        ISNULL(MAX(V.NumeroDocumento), 0) AS TicketFinal,   
        COUNT(V.IdVenta) AS CantidadVentas,
        0 AS MontoDevoluciones, 
        ISNULL((SELECT SUM(Monto) FROM RetirosCaja WHERE IdUsuario = @IdUsuario AND CAST(Fecha AS DATE) = @Hoy), 0) AS MontoRetiros
    FROM Usuarios U
    LEFT JOIN Ventas V ON U.IdUsuario = V.IdUsuario AND CAST(V.Fecha AS DATE) = @Hoy
    WHERE U.IdUsuario = @IdUsuario
    GROUP BY U.NombreFull;
END
GO
GO
CREATE OR ALTER PROCEDURE sp_InsertarCliente
    @Nombre VARCHAR(150),
    @Direccion VARCHAR(255),
    @Telefono VARCHAR(20),
    @Email VARCHAR(100),
    @EsContribuyente BIT,
    @DUI_NIT VARCHAR(20),
    @NRC VARCHAR(20),
    @Giro VARCHAR(150),
    @Departamento VARCHAR(50),
    @Municipio VARCHAR(50)
AS
BEGIN
    INSERT INTO Clientes (Nombre, Direccion, Telefono, Email, EsContribuyente, DUI_NIT, NRC, Giro, Departamento, Municipio)
    VALUES (@Nombre, @Direccion, @Telefono, @Email, @EsContribuyente, @DUI_NIT, @NRC, @Giro, @Departamento, @Municipio);
END
GO
GO
CREATE OR ALTER PROCEDURE sp_InsertarProducto
    @CodigoBarras VARCHAR(50),
    @Nombre VARCHAR(100),
    @IdCategoria INT,
    @PrecioVenta DECIMAL(18,2),
    @PrecioCosto DECIMAL(18,2),
    @StockActual INT,
    @StockMinimo INT,
    @Imagen NVARCHAR(MAX)
AS
BEGIN
    INSERT INTO Productos (CodigoBarras, Nombre, IdCategoria, PrecioVenta, PrecioCosto, StockActual, StockMinimo, Imagen)
    VALUES (@CodigoBarras, @Nombre, @IdCategoria, @PrecioVenta, @PrecioCosto, @StockActual, @StockMinimo, @Imagen);
END
GO
GO
CREATE OR ALTER PROCEDURE sp_ListarClientes
AS
BEGIN
    SELECT 
        IdCliente AS [ID],
        Nombre AS [Nombre Completo],
        DUI_NIT AS [DUI/NIT],
        Telefono AS [Teléfono],
        Email AS [Correo electrónico],
        Direccion AS [Dirección],
        EsContribuyente AS [Contribuyente],
        NRC,
        Giro
    FROM Clientes
    ORDER BY IdCliente DESC;
END
GO
GO
CREATE OR ALTER PROCEDURE sp_ListarProductos
AS
BEGIN
    SELECT 
        P.IdProducto,
        P.CodigoBarras,
        P.Nombre,
        C.Nombre AS [NombreCategoria],
        P.PrecioVenta,
        P.PrecioCosto,
        P.StockActual,
        P.StockMinimo,
        P.Imagen
    FROM Productos P
    INNER JOIN Categorias C ON P.IdCategoria = C.IdCategoria
    ORDER BY P.IdProducto DESC;
END
GO
GO
CREATE OR ALTER PROCEDURE sp_ListarProveedores
AS
BEGIN
    SELECT IdProveedor, NombreEmpresa FROM Proveedores ORDER BY NombreEmpresa ASC;
END
GO
CREATE OR ALTER PROCEDURE sp_ProcesarCompra
    @IdProveedor INT,
    @Total DECIMAL(18,2),
    @IdProducto INT,
    @Cantidad INT,
    @CostoUnitario DECIMAL(18,2)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION
            -- A. Insertar la cabecera de la compra
            DECLARE @IdCompra INT;
            INSERT INTO Compras (IdProveedor, Total, Fecha) 
            VALUES (@IdProveedor, @Total, GETDATE());
            
            SET @IdCompra = SCOPE_IDENTITY();

            -- B. Insertar el detalle de la compra
            INSERT INTO DetalleCompras (IdCompra, IdProducto, Cantidad, CostoUnitario)
            VALUES (@IdCompra, @IdProducto, @Cantidad, @CostoUnitario);

            -- C. ACTUALIZACIÓN DE INVENTARIO
            UPDATE Productos 
            SET StockActual = StockActual + @Cantidad,
                PrecioCosto = @CostoUnitario 
            WHERE IdProducto = @IdProducto;

        COMMIT TRANSACTION
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR(@ErrorMessage, 16, 1);
    END CATCH
END
GO
GO
CREATE OR ALTER PROCEDURE sp_ProcesarDevolucion
    @IdVenta INT,
    @IdProducto INT,
    @Cantidad INT,
    @IdUsuario INT,
    @Motivo VARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRANSACTION
    BEGIN TRY
        -- 1. Registrar el movimiento en la tabla de devoluciones
        INSERT INTO Devoluciones (IdVenta, IdProducto, IdUsuario, Cantidad, Motivo)
        VALUES (@IdVenta, @IdProducto, @IdUsuario, @Cantidad, @Motivo);

        -- 2. REINGRESAR AL STOCK (Sumar lo que el cliente devolvió)
        UPDATE Productos 
        SET StockActual = StockActual + @Cantidad
        WHERE IdProducto = @IdProducto;

        COMMIT TRANSACTION
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO
GO
CREATE OR ALTER PROCEDURE sp_RegistrarRetiro
    @IdUsuario INT,
    @Monto DECIMAL(18,2),
    @Motivo VARCHAR(255),
    @AutorizadoPor VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO RetirosCaja (IdUsuario, Monto, Motivo, AutorizadoPor, Fecha)
    VALUES (@IdUsuario, @Monto, @Motivo, @AutorizadoPor, GETDATE());
    
    -- Retornamos el ID por si ocupamos imprimir un vale de caja
    SELECT SCOPE_IDENTITY() AS IdRetiro;
END
GO
GO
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
    
    -- Verificación de seguridad de caja: No permite vender si ya se hizo el Corte Z
    IF EXISTS (SELECT 1 FROM EstadoCaja WHERE Fecha = CAST(GETDATE() AS DATE) AND Estado = 'CERRADO')
    BEGIN
        RAISERROR('La caja ya fue cerrada hoy.', 16, 1);
        RETURN;
    END

    BEGIN TRANSACTION
    BEGIN TRY
        DECLARE @IdVenta INT = @IdVentaExistente;

        -- Si es el primer producto del carrito, generamos el documento
        IF @IdVenta = 0
        BEGIN
            -- Actualizar correlativo de forma atómica
            UPDATE Correlativos SET UltimoNumero = UltimoNumero + 1 WHERE TipoDocumento = @TipoDocumento;
            
            DECLARE @NumDoc INT;
            SELECT @NumDoc = UltimoNumero FROM Correlativos WHERE TipoDocumento = @TipoDocumento;

            INSERT INTO Ventas (IdCliente, IdUsuario, TipoDocumento, NumeroDocumento, Total, MetodoPago, Fecha)
            VALUES (@IdCliente, @IdUsuario, @TipoDocumento, @NumDoc, @Total, @MetodoPago, GETDATE());
            
            SET @IdVenta = SCOPE_IDENTITY();
        END

        -- Insertar el detalle del producto
        INSERT INTO DetalleVentas (IdVenta, IdProducto, Cantidad, PrecioUnitario)
        VALUES (@IdVenta, @IdProducto, @Cantidad, @PrecioUnitario);

        -- DESCUENTO DE INVENTARIO
        UPDATE Productos SET StockActual = StockActual - @Cantidad WHERE IdProducto = @IdProducto;

        COMMIT TRANSACTION
        
        -- Devolvemos el ID para que el bucle en C# siga agregando items a la misma venta
        SELECT @IdVenta AS IdGenerado; 
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        DECLARE @ErrorMsg NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR(@ErrorMsg, 16, 1);
    END CATCH
END
GO
GO
CREATE OR ALTER PROCEDURE sp_ReporteCorteX
    @IdUsuario INT
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @InicioHoy DATETIME = CAST(GETDATE() AS DATE);
    DECLARE @FinHoy DATETIME = DATEADD(SECOND, -1, DATEADD(DAY, 1, @InicioHoy));

    -- 1. Calculamos los Retiros por separado para precisión
    DECLARE @TotalRetiros DECIMAL(18,2) = ISNULL((SELECT SUM(Monto) FROM RetirosCaja WHERE IdUsuario = @IdUsuario AND Fecha BETWEEN @InicioHoy AND @FinHoy), 0);

    -- 2. Consulta Principal de resumen de ventas
    SELECT 
        U.NombreFull AS Cajero,
        ISNULL(SUM(V.Total), 0) AS VentasBrutas,
        
        ISNULL(SUM(CASE WHEN V.TipoDocumento = 'Ticket' THEN V.Total ELSE 0 END), 0) AS TotalTickets,
        ISNULL(SUM(CASE WHEN V.TipoDocumento = 'Factura' THEN V.Total ELSE 0 END), 0) AS TotalFacturas,
        
        -- Gran Total Neto (Ventas - Retiros)
        (ISNULL(SUM(V.Total), 0) - @TotalRetiros) AS GranTotalNeto,
        
        @TotalRetiros AS MontoRetiros,
        0 AS MontoDevoluciones, 
        
        ISNULL(MIN(CASE WHEN V.TipoDocumento = 'Ticket' THEN V.NumeroDocumento END), 0) AS TicketInicial,
        ISNULL(MAX(CASE WHEN V.TipoDocumento = 'Ticket' THEN V.NumeroDocumento END), 0) AS TicketFinal,
        COUNT(V.IdVenta) AS CantidadVentas
    FROM Usuarios U
    LEFT JOIN Ventas V ON U.IdUsuario = V.IdUsuario 
        AND V.Fecha BETWEEN @InicioHoy AND @FinHoy
    WHERE U.IdUsuario = @IdUsuario
    GROUP BY U.NombreFull;
END
GO
GO
CREATE OR ALTER PROCEDURE sp_BuscarClientePorDUI
    @DUI VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdCliente, Nombre 
    FROM Clientes 
    WHERE DUI_NIT = @DUI;
END
GO
IF NOT EXISTS (SELECT 1 FROM Proveedores WHERE IdProveedor = 1)
BEGIN
    INSERT INTO Proveedores (NombreEmpresa, NombreContacto, Telefono, NIT, NRC, Giro, Direccion)
    VALUES ('PROVEEDOR GENERICO', 'OFICINA', '0000-0000', '0000-000000-000-0', '0000-0', 'VARIOS', 'SAN MIGUEL');
END
GO
GO
IF NOT EXISTS (SELECT * FROM sys.objects WHERE name = 'CierreCaja')
BEGIN
    CREATE TABLE CierreCaja (
        IdCierre INT PRIMARY KEY IDENTITY(1,1),
        IdUsuario INT,
        FechaCierre DATETIME DEFAULT GETDATE(),
        TotalTickets DECIMAL(18, 2),
        TotalFacturas DECIMAL(18, 2),
        TotalCCF DECIMAL(18, 2),
        TotalOtros DECIMAL(18, 2),
        TotalRetiros DECIMAL(18, 2),
        GranTotalNeto DECIMAL(18, 2),
        VentaInicial INT,
        VentaFinal INT,
        CONSTRAINT FK_Cierre_Usuario FOREIGN KEY (IdUsuario) REFERENCES Usuarios(IdUsuario)
    );
END
GO
GO
IF NOT EXISTS (SELECT * FROM sys.objects WHERE name = 'Compras')
BEGIN
    CREATE TABLE Compras (
        IdCompra INT PRIMARY KEY IDENTITY(1,1),
        Fecha DATETIME DEFAULT GETDATE(),
        IdProveedor INT,
        Total DECIMAL(18, 2) NOT NULL,
        NumeroDocumento VARCHAR(50) NULL,
        CONSTRAINT FK_Compras_Proveedor FOREIGN KEY (IdProveedor) REFERENCES Proveedores(IdProveedor)
    );
END
GO
GO
IF NOT EXISTS (SELECT * FROM sys.objects WHERE name = 'DetalleCompras')
BEGIN
    CREATE TABLE DetalleCompras (
        IdDetalleCompra INT PRIMARY KEY IDENTITY(1,1),
        IdCompra INT,
        IdProducto INT,
        Cantidad INT NOT NULL,
        CostoUnitario DECIMAL(18, 2) NOT NULL,
        CONSTRAINT FK_DetalleCompra_Compra FOREIGN KEY (IdCompra) REFERENCES Compras(IdCompra),
        CONSTRAINT FK_DetalleCompra_Producto FOREIGN KEY (IdProducto) REFERENCES Productos(IdProducto)
    );
END
GO