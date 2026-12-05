USE master
GO

IF DB_ID('BD_InventarioMecanica') IS NOT NULL
BEGIN
    ALTER DATABASE BD_InventarioMecanica SET SINGLE_USER WITH ROLLBACK IMMEDIATE
    DROP DATABASE BD_InventarioMecanica
END
GO

CREATE DATABASE BD_InventarioMecanica
GO

USE BD_InventarioMecanica
GO

CREATE TABLE dbo.Roles (
    id_rol INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    nombre_rol VARCHAR(30) NOT NULL
)
GO

CREATE TABLE dbo.Usuarios (
    id_usuario INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    nombre_completo VARCHAR(100) NOT NULL,
    usuario VARCHAR(30) NOT NULL UNIQUE,
    clave VARCHAR(50) NOT NULL,
    id_rol INT NOT NULL REFERENCES dbo.Roles(id_rol),
    estado BIT NOT NULL DEFAULT 1
)
GO

CREATE TABLE dbo.Categorias (
    id_categoria INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    nombre_categoria VARCHAR(60) NOT NULL,
    estado BIT NOT NULL DEFAULT 1
)
GO

CREATE TABLE dbo.Proveedores (
    id_proveedor INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    ruc CHAR(11) NOT NULL UNIQUE,
    razon_social VARCHAR(100) NOT NULL,
    telefono VARCHAR(15) NULL,
    correo VARCHAR(80) NULL,
    estado BIT NOT NULL DEFAULT 1
)
GO

CREATE TABLE dbo.Repuestos (
    id_repuesto INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    codigo_repuesto VARCHAR(15) NOT NULL UNIQUE,
    nombre VARCHAR(100) NOT NULL,
    marca VARCHAR(50) NOT NULL,
    id_categoria INT NOT NULL REFERENCES dbo.Categorias(id_categoria),
    id_proveedor INT NOT NULL REFERENCES dbo.Proveedores(id_proveedor),
    precio_unitario DECIMAL(10,2) NOT NULL,
    stock_actual INT NOT NULL,
    stock_minimo INT NOT NULL,
    estado BIT NOT NULL DEFAULT 1
)
GO

CREATE TABLE dbo.OrdenesDespacho (
    id_orden INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    placa_vehiculo VARCHAR(10) NOT NULL,
    mecanico_responsable VARCHAR(80) NOT NULL,
    observacion VARCHAR(150) NULL,
    fecha_despacho DATETIME NOT NULL DEFAULT GETDATE(),
    id_usuario INT NOT NULL REFERENCES dbo.Usuarios(id_usuario),
    total DECIMAL(10,2) NOT NULL,
    estado VARCHAR(20) NOT NULL DEFAULT 'Despachado'
)
GO

CREATE TABLE dbo.DetalleOrdenDespacho (
    id_detalle INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    id_orden INT NOT NULL REFERENCES dbo.OrdenesDespacho(id_orden),
    id_repuesto INT NOT NULL REFERENCES dbo.Repuestos(id_repuesto),
    cantidad INT NOT NULL,
    precio_unitario DECIMAL(10,2) NOT NULL,
    subtotal DECIMAL(10,2) NOT NULL
)
GO

INSERT INTO dbo.Roles (nombre_rol) VALUES
('Administrador'),
('Almacenero')
GO

INSERT INTO dbo.Usuarios (nombre_completo, usuario, clave, id_rol, estado) VALUES
('Carlos Mendoza Ruiz', 'admin', '1234', 1, 1),
('Jorge Quispe Mamani', 'almacen', '1234', 2, 1)
GO

INSERT INTO dbo.Categorias (nombre_categoria, estado) VALUES
('Filtros y Lubricantes', 1),
('Sistema de Frenos', 1),
('Suspension y Direccion', 1),
('Sistema Electrico', 1),
('Motor y Transmision', 1)
GO

INSERT INTO dbo.Proveedores (ruc, razon_social, telefono, correo, estado) VALUES
('20512345671', 'Importadora Automotriz del Peru SAC', '987654321', 'ventas@impauto.pe', 1),
('20609876543', 'Repuestos y Filtros Lima EIRL', '912345678', 'contacto@filtrosperu.com', 1),
('20456789123', 'Distribuidora Bosch Peru SA', '945612378', 'pedidos@boschperu.pe', 1),
('20554433221', 'Autopartes El Volante SAC', '998877665', 'atencion@elvolante.pe', 1)
GO

INSERT INTO dbo.Repuestos (codigo_repuesto, nombre, marca, id_categoria, id_proveedor, precio_unitario, stock_actual, stock_minimo, estado) VALUES
('REP-001', 'Filtro de Aceite Sintetico', 'Bosch', 1, 3, 35.00, 40, 10, 1),
('REP-002', 'Aceite Motor 10W-40 Galon', 'Castrol', 1, 2, 115.00, 25, 8, 1),
('REP-003', 'Pastillas de Freno Delanteras', 'Brembo', 2, 1, 145.00, 18, 5, 1),
('REP-004', 'Disco de Freno Ventilado', 'TRW', 2, 1, 190.00, 12, 4, 1),
('REP-005', 'Amortiguador Delantero Gas', 'KYB', 3, 4, 240.00, 10, 4, 1),
('REP-006', 'Rotula de Suspension Inferior', '555 Japan', 3, 4, 85.00, 16, 5, 1),
('REP-007', 'Bateria 12V 13 Placas', 'Etna', 4, 3, 320.00, 8, 3, 1),
('REP-008', 'Bujia de Iridio', 'NGK', 4, 3, 42.00, 50, 15, 1),
('REP-009', 'Kit de Embrague Completo', 'Valeo', 5, 1, 580.00, 6, 2, 1),
('REP-010', 'Faja de Distribucion Dentada', 'Gates', 5, 1, 130.00, 14, 5, 1),
('REP-011', 'Filtro de Aire Motor', 'Mann Filter', 1, 2, 48.00, 3, 8, 1),
('REP-012', 'Liquido de Frenos DOT 4', 'Motul', 2, 2, 32.00, 4, 10, 1)
GO

INSERT INTO dbo.OrdenesDespacho (placa_vehiculo, mecanico_responsable, observacion, fecha_despacho, id_usuario, total, estado) VALUES
('ABC-123', 'Luis Paredes', 'Mantenimiento preventivo 10,000 km', DATEADD(DAY, -2, GETDATE()), 2, 185.00, 'Despachado'),
('XYZ-987', 'Marco Antonio Silva', 'Cambio completo de frenos delanteros', DATEADD(DAY, -1, GETDATE()), 2, 335.00, 'Despachado')
GO

INSERT INTO dbo.DetalleOrdenDespacho (id_orden, id_repuesto, cantidad, precio_unitario, subtotal) VALUES
(1, 1, 2, 35.00, 70.00),
(1, 2, 1, 115.00, 115.00),
(2, 3, 1, 145.00, 145.00),
(2, 4, 1, 190.00, 190.00)
GO