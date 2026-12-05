USE BD_InventarioMecanica
GO

CREATE OR ALTER PROCEDURE usp_ValidarUsuario
    @usuario VARCHAR(30),
    @clave VARCHAR(50)
AS
BEGIN
    SELECT 
        u.id_usuario,
        u.nombre_completo,
        u.usuario,
        u.id_rol,
        r.nombre_rol
    FROM dbo.Usuarios u
    INNER JOIN dbo.Roles r ON u.id_rol = r.id_rol
    WHERE u.usuario = @usuario 
      AND u.clave = @clave 
      AND u.estado = 1
END
GO

CREATE OR ALTER PROCEDURE usp_ListarCategorias
AS
BEGIN
    SELECT 
        id_categoria,
        nombre_categoria
    FROM dbo.Categorias
    WHERE estado = 1
END
GO

CREATE OR ALTER PROCEDURE usp_ListarProveedores
AS
BEGIN
    SELECT 
        id_proveedor,
        ruc,
        razon_social
    FROM dbo.Proveedores
    WHERE estado = 1
END
GO

CREATE OR ALTER PROCEDURE usp_ListarRepuestos
AS
BEGIN
    SELECT 
        r.id_repuesto,
        r.codigo_repuesto,
        r.nombre,
        r.marca,
        r.id_categoria,
        c.nombre_categoria,
        r.id_proveedor,
        p.razon_social,
        r.precio_unitario,
        r.stock_actual,
        r.stock_minimo,
        r.estado
    FROM dbo.Repuestos r
    INNER JOIN dbo.Categorias c ON r.id_categoria = c.id_categoria
    INNER JOIN dbo.Proveedores p ON r.id_proveedor = p.id_proveedor
    WHERE r.estado = 1
    ORDER BY r.id_repuesto DESC
END
GO

CREATE OR ALTER PROCEDURE usp_ObtenerRepuesto
    @id_repuesto INT
AS
BEGIN
    SELECT 
        id_repuesto,
        codigo_repuesto,
        nombre,
        marca,
        id_categoria,
        id_proveedor,
        precio_unitario,
        stock_actual,
        stock_minimo,
        estado
    FROM dbo.Repuestos
    WHERE id_repuesto = @id_repuesto
END
GO

CREATE OR ALTER PROCEDURE usp_RegistrarRepuesto
    @codigo_repuesto VARCHAR(15),
    @nombre VARCHAR(100),
    @marca VARCHAR(50),
    @id_categoria INT,
    @id_proveedor INT,
    @precio_unitario DECIMAL(10,2),
    @stock_actual INT,
    @stock_minimo INT
AS
BEGIN
    INSERT INTO dbo.Repuestos (
        codigo_repuesto,
        nombre,
        marca,
        id_categoria,
        id_proveedor,
        precio_unitario,
        stock_actual,
        stock_minimo,
        estado
    )
    VALUES (
        @codigo_repuesto,
        @nombre,
        @marca,
        @id_categoria,
        @id_proveedor,
        @precio_unitario,
        @stock_actual,
        @stock_minimo,
        1
    )
END
GO

CREATE OR ALTER PROCEDURE usp_ActualizarRepuesto
    @id_repuesto INT,
    @codigo_repuesto VARCHAR(15),
    @nombre VARCHAR(100),
    @marca VARCHAR(50),
    @id_categoria INT,
    @id_proveedor INT,
    @precio_unitario DECIMAL(10,2),
    @stock_actual INT,
    @stock_minimo INT
AS
BEGIN
    UPDATE dbo.Repuestos
    SET codigo_repuesto = @codigo_repuesto,
        nombre = @nombre,
        marca = @marca,
        id_categoria = @id_categoria,
        id_proveedor = @id_proveedor,
        precio_unitario = @precio_unitario,
        stock_actual = @stock_actual,
        stock_minimo = @stock_minimo
    WHERE id_repuesto = @id_repuesto
END
GO

CREATE OR ALTER PROCEDURE usp_EliminarRepuesto
    @id_repuesto INT
AS
BEGIN
    UPDATE dbo.Repuestos
    SET estado = 0
    WHERE id_repuesto = @id_repuesto
END
GO

CREATE OR ALTER PROCEDURE usp_RegistrarOrdenDespacho
    @placa_vehiculo VARCHAR(10),
    @mecanico_responsable VARCHAR(80),
    @observacion VARCHAR(150),
    @id_usuario INT,
    @total DECIMAL(10,2),
    @detalle_json NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRAN

        INSERT INTO dbo.OrdenesDespacho (
            placa_vehiculo,
            mecanico_responsable,
            observacion,
            fecha_despacho,
            id_usuario,
            total,
            estado
        )
        VALUES (
            @placa_vehiculo,
            @mecanico_responsable,
            @observacion,
            GETDATE(),
            @id_usuario,
            @total,
            'Despachado'
        )

        DECLARE @id_orden INT = SCOPE_IDENTITY()

        INSERT INTO dbo.DetalleOrdenDespacho (
            id_orden,
            id_repuesto,
            cantidad,
            precio_unitario,
            subtotal
        )
        SELECT 
            @id_orden,
            id_repuesto,
            cantidad,
            precio_unitario,
            subtotal
        FROM OPENJSON(@detalle_json)
        WITH (
            id_repuesto INT '$.id_repuesto',
            cantidad INT '$.cantidad',
            precio_unitario DECIMAL(10,2) '$.precio_unitario',
            subtotal DECIMAL(10,2) '$.subtotal'
        )

        UPDATE r
        SET r.stock_actual = r.stock_actual - d.cantidad
        FROM dbo.Repuestos r
        INNER JOIN OPENJSON(@detalle_json)
        WITH (
            id_repuesto INT '$.id_repuesto',
            cantidad INT '$.cantidad'
        ) d ON r.id_repuesto = d.id_repuesto

        IF EXISTS (SELECT 1 FROM dbo.Repuestos WHERE stock_actual < 0)
        BEGIN
            RAISERROR('Stock insuficiente para uno o mas repuestos seleccionados.', 16, 1)
        END

        COMMIT TRAN
        SELECT @id_orden AS id_orden
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRAN;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE usp_ReporteOrdenesDespacho
    @placa VARCHAR(10) = '',
    @fecha_inicio DATE = NULL,
    @fecha_fin DATE = NULL
AS
BEGIN
    SELECT 
        o.id_orden,
        o.placa_vehiculo,
        o.mecanico_responsable,
        ISNULL(o.observacion, '') AS observacion,
        o.fecha_despacho,
        u.nombre_completo AS usuario_registro,
        o.total,
        o.estado
    FROM dbo.OrdenesDespacho o
    INNER JOIN dbo.Usuarios u ON o.id_usuario = u.id_usuario
    WHERE (@placa = '' OR o.placa_vehiculo LIKE '%' + @placa + '%')
      AND (@fecha_inicio IS NULL OR CAST(o.fecha_despacho AS DATE) >= @fecha_inicio)
      AND (@fecha_fin IS NULL OR CAST(o.fecha_despacho AS DATE) <= @fecha_fin)
    ORDER BY o.id_orden DESC
END
GO

CREATE OR ALTER PROCEDURE usp_ObtenerDetalleOrden
    @id_orden INT
AS
BEGIN
    SELECT 
        d.id_detalle,
        d.id_orden,
        r.codigo_repuesto,
        r.nombre AS repuesto,
        r.marca,
        d.cantidad,
        d.precio_unitario,
        d.subtotal
    FROM dbo.DetalleOrdenDespacho d
    INNER JOIN dbo.Repuestos r ON d.id_repuesto = r.id_repuesto
    WHERE d.id_orden = @id_orden
END
GO

CREATE OR ALTER PROCEDURE usp_ReporteStockCritico
    @id_categoria INT = 0
AS
BEGIN
    SELECT 
        r.id_repuesto,
        r.codigo_repuesto,
        r.nombre,
        r.marca,
        c.nombre_categoria,
        p.razon_social,
        r.precio_unitario,
        r.stock_actual,
        r.stock_minimo,
        (r.stock_minimo - r.stock_actual) AS faltante
    FROM dbo.Repuestos r
    INNER JOIN dbo.Categorias c ON r.id_categoria = c.id_categoria
    INNER JOIN dbo.Proveedores p ON r.id_proveedor = p.id_proveedor
    WHERE r.estado = 1
      AND r.stock_actual <= r.stock_minimo
      AND (@id_categoria = 0 OR r.id_categoria = @id_categoria)
    ORDER BY faltante DESC
END
GO