USE [master]
GO

CREATE DATABASE [floristeria2]

USE [floristeria2]
GO

select * from Proveedor


CREATE TABLE [dbo].[categoria](
    [id_categoria]  INT          NOT NULL,
    [categoria_nom] VARCHAR(50)  NULL,
    CONSTRAINT [PK_categoria] PRIMARY KEY CLUSTERED ([id_categoria] ASC)
)
GO

SELECT COLUMN_NAME, IS_NULLABLE, DATA_TYPE FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Proveedor'


CREATE TABLE [dbo].[empleado](
    [id_empleado]      INT IDENTITY(1,1) NOT NULL,
    [nombre]           VARCHAR(50)       NULL,
    [apellido]         VARCHAR(50)       NULL,
    [identidad]        VARCHAR(20)       NULL,
    [telefono]         VARCHAR(20)       NULL,
    [correo]           VARCHAR(80)       NULL,
    [direccion]        VARCHAR(100)      NULL,
    [fecha_nacimiento] DATE              NULL,
    [cargo]            VARCHAR(50)       NULL,
    [fecha_ingreso]    DATE              NULL,
    CONSTRAINT [PK_empleado] PRIMARY KEY CLUSTERED ([id_empleado] ASC)
)
GO

select * from Proveedor


CREATE TABLE [dbo].[Usuarios](
    [id_usuario]  INT IDENTITY(1,1) NOT NULL,
    [id_empleado] INT               NULL,
    [usuario]     VARCHAR(50)       NOT NULL,
    [password]    VARCHAR(100)      NOT NULL,
    [rol]         VARCHAR(30)       NULL,
    CONSTRAINT [PK_Usuarios]        PRIMARY KEY CLUSTERED ([id_usuario] ASC),
    CONSTRAINT [UQ_Usuarios_usuario] UNIQUE ([usuario]),
    CONSTRAINT [FK_Usuarios_Empleado] FOREIGN KEY ([id_empleado])
        REFERENCES [dbo].[empleado] ([id_empleado])
)
GO


CREATE TABLE [dbo].[Cliente](
    [id_cliente]         INT          NOT NULL,
    [nombre]             VARCHAR(100) NULL,
    [correo]             VARCHAR(100) NULL,
    [telefono]           VARCHAR(20)  NULL,
    [servicio_solicitado] VARCHAR(100) NULL,
    [direccion]          VARCHAR(150) NULL,
    CONSTRAINT [PK_Cliente] PRIMARY KEY CLUSTERED ([id_cliente] ASC)
)
GO

/****** Tabla: Producto ******/
CREATE TABLE [dbo].[Producto](
    [id_producto]    INT             NOT NULL,
    [nombre_producto] VARCHAR(100)   NULL,
    [idcategoria]    INT             NULL,
    [stock]          INT             NULL,
    [precio_unitario] DECIMAL(10,2)  NULL,
    [precio_histo]   DECIMAL(10,2)   NULL,
    [fecha_ingreso]  DATE            NULL,
    [cantidad]       INT             NULL,
    CONSTRAINT [PK_Producto] PRIMARY KEY CLUSTERED ([id_producto] ASC),
    CONSTRAINT [FK_Producto_categoria] FOREIGN KEY ([idcategoria])
        REFERENCES [dbo].[categoria] ([id_categoria])
)
GO

/****** Tabla: Proveedor ******/
CREATE TABLE [dbo].[Proveedor](
    [id_proveedor]       INT          NOT NULL,
    [nombre_proveedor]   VARCHAR(100) NULL,
    [telefono_proveedor] VARCHAR(20)  NULL,
    [correo_proveedor]   VARCHAR(100) NULL,
    [direccion_proveedor] VARCHAR(150) NULL,
    CONSTRAINT [PK_Proveedor] PRIMARY KEY CLUSTERED ([id_proveedor] ASC)
)
GO

/****** Tabla: Proveedor_product ******/
CREATE TABLE [dbo].[Proveedor_product](
    [idprov]     INT NOT NULL,
    [IdProducto] INT NOT NULL,
    CONSTRAINT [PK_Proveedor_product] PRIMARY KEY CLUSTERED ([idprov] ASC, [IdProducto] ASC),
    CONSTRAINT [FK_ProvProd_Proveedor] FOREIGN KEY ([idprov])
        REFERENCES [dbo].[Proveedor] ([id_proveedor]),
    CONSTRAINT [FK_ProvProd_Producto] FOREIGN KEY ([IdProducto])
        REFERENCES [dbo].[Producto] ([id_producto])
)
GO

/****** Tabla: Factura ******/
CREATE TABLE [dbo].[Factura](
    [num_factura]   INT         NOT NULL,
    [fecha_factura] DATE        NULL,
    [metodo_pago]   VARCHAR(50) NULL,
    [id_cliente]    INT         NULL,
    [idprod]        INT         NULL,
    CONSTRAINT [PK_Factura] PRIMARY KEY CLUSTERED ([num_factura] ASC),
    CONSTRAINT [FK_Factura_Cliente]  FOREIGN KEY ([id_cliente])
        REFERENCES [dbo].[Cliente] ([id_cliente]),
    CONSTRAINT [FK_Factura_Producto] FOREIGN KEY ([idprod])
        REFERENCES [dbo].[Producto] ([id_producto])
)
GO

/****** Tabla: Detalle_Factura ******/
CREATE TABLE [dbo].[Detalle_Factura](
    [NumFactura] INT NOT NULL,
    [IdProducto] INT NOT NULL,
    [Cantidad]   INT NOT NULL,
    CONSTRAINT [PK_Detalle_Factura] PRIMARY KEY CLUSTERED ([NumFactura] ASC, [IdProducto] ASC),
    CONSTRAINT [FK_DetFact_Factura]  FOREIGN KEY ([NumFactura])
        REFERENCES [dbo].[Factura] ([num_factura]),
    CONSTRAINT [FK_DetFact_Producto] FOREIGN KEY ([IdProducto])
        REFERENCES [dbo].[Producto] ([id_producto]),
    CONSTRAINT [CK_Cantidad_positiva] CHECK ([Cantidad] > 0)
)
GO

/****** Tabla: Orden_Compra ******/
CREATE TABLE [dbo].[Orden_Compra](
    [id_orden_compra] INT  NOT NULL,
    [fecha_orden]     DATE NULL,
    [fecha_entrega]   DATE NULL,
    [idresponsable]   INT  NULL,
    [id_proveedor]    INT  NULL,
    [id_producto]     INT  NULL,
    CONSTRAINT [PK_Orden_Compra] PRIMARY KEY CLUSTERED ([id_orden_compra] ASC),
    CONSTRAINT [FK_OC_Empleado]  FOREIGN KEY ([idresponsable])
        REFERENCES [dbo].[empleado] ([id_empleado]),
    CONSTRAINT [FK_OC_Proveedor] FOREIGN KEY ([id_proveedor])
        REFERENCES [dbo].[Proveedor] ([id_proveedor]),
    CONSTRAINT [FK_OC_Producto]  FOREIGN KEY ([id_producto])
        REFERENCES [dbo].[Producto] ([id_producto])
)
GO

-- ============================================================
--  INSERCIÓN DE DATOS
-- ============================================================

/****** categoria ******/
INSERT INTO [dbo].[categoria] ([id_categoria], [categoria_nom]) VALUES
(1, N'Flores'),
(2, N'Arreglos'),
(3, N'Peluches')
GO

/****** empleado (3 registros con todos los campos) ******/
INSERT INTO [dbo].[empleado]
    ([nombre], [apellido], [identidad], [telefono], [correo], [direccion], [fecha_nacimiento], [cargo], [fecha_ingreso])
VALUES
    ('Luis',  'Martinez', '0801-1990-12345', '99887766', 'luis@floristeria.com',  'Tegucigalpa', '1990-03-15', 'Vendedor',      '2024-01-10'),
    ('Ana',   'Torres',   '0501-1992-67890', '88776655', 'ana@floristeria.com',   'Tegucigalpa',   '1992-07-22', 'Administrador', '2024-06-01'),
    ('Pedro', 'Cruz',     '0101-1988-11223', '77665544', 'pedro@floristeria.com', 'Tegucigalpa',    '1988-11-05', 'Repartidor',    '2025-02-20')
GO

/****** Usuarios (vinculados a empleados) ******/
INSERT INTO [dbo].[Usuarios] ([id_empleado], [usuario], [password], [rol])
VALUES
    (1, 'luis.martinez', 'luis2026',  'vendedor'),
    (2, 'ana.torres',    'ana2026',   'admin'),
    (3, 'pedro.cruz',    'pedro2026', 'repartidor')
GO

/****** Cliente ******/
INSERT INTO [dbo].[Cliente] ([id_cliente], [nombre], [correo], [telefono], [servicio_solicitado], [direccion])
VALUES
    (1, N'Juan Perez',     N'juan@gmail.com',   N'99887766', N'Arreglo floral',      N'Tegucigalpa'),
    (2, N'Maria Lopez',    N'maria@gmail.com',  N'88776655', N'Decoracion de bodas', N'Comayagua'),
    (3, N'Carlos Ramirez', N'carlos@gmail.com', N'77665544', N'Entrega de rosas',    N'San Pedro Sula')
GO

/****** Producto ******/
INSERT INTO [dbo].[Producto] ([id_producto], [nombre_producto], [idcategoria], [stock], [precio_unitario], [precio_histo], [fecha_ingreso], [cantidad])
VALUES
    (1, N'Ramo de rosas',        2, 50, 350.00, 300.00, '2026-05-01', 10),
    (2, N'Tulipanes blancos',    1, 30, 500.00, 450.00, '2026-05-05',  8),
    (3, N'Girasoles decorativos',2, 40, 250.00, 200.00, '2026-05-10', 12)
GO

/****** Proveedor ******/
INSERT INTO [dbo].[Proveedor] ([id_proveedor], [nombre_proveedor], [telefono_proveedor], [correo_proveedor], [direccion_proveedor])
VALUES
    (1, N'Flores del Valle',  N'99998888', N'valle@gmail.com',   N'Tegucigalpa'),
    (2, N'Jardines Honduras', N'98887777', N'jardines@gmail.com', N'La Ceiba'),
    (3, N'Rosas Express',     N'97776666', N'rosas@gmail.com',    N'Choluteca')
GO

/****** Proveedor_product ******/
INSERT INTO [dbo].[Proveedor_product] ([idprov], [IdProducto])
VALUES
    (1, 1),
    (2, 2),
    (3, 3)
GO

/****** Factura ******/
INSERT INTO [dbo].[Factura] ([num_factura], [fecha_factura], [metodo_pago], [id_cliente], [idprod])
VALUES
    (1001, '2026-05-15', N'Efectivo',      1, 1),
    (1002, '2026-05-16', N'Tarjeta',       2, 2),
    (1003, '2026-05-17', N'Transferencia', 3, 3)
GO

/****** Detalle_Factura ******/
INSERT INTO [dbo].[Detalle_Factura] ([NumFactura], [IdProducto], [Cantidad])
VALUES
    (1001, 1, 2),
    (1002, 2, 1),
    (1003, 3, 4)
GO

/****** Orden_Compra ******/
INSERT INTO [dbo].[Orden_Compra] ([id_orden_compra], [fecha_orden], [fecha_entrega], [idresponsable], [id_proveedor], [id_producto])
VALUES
    (1, '2026-05-01', '2026-05-03', 1, 1, 1),
    (2, '2026-05-04', '2026-05-06', 2, 2, 2),
    (3, '2026-05-07', '2026-05-09', 3, 3, 3)
GO

-- ============================================================
--  CONSULTAS DE VERIFICACIÓN
-- ============================================================

-- Todos los empleados
SELECT * FROM [dbo].[empleado]
GO

-- Usuarios con su empleado vinculado
SELECT
    u.id_usuario,
    u.usuario,
    u.rol,
    e.nombre + ' ' + e.apellido AS nombre_completo,
    e.cargo
FROM [dbo].[Usuarios] u
INNER JOIN [dbo].[empleado] e ON u.id_empleado = e.id_empleado
GO

-- Facturas con cliente y producto
SELECT
    f.num_factura,
    f.fecha_factura,
    f.metodo_pago,
    c.nombre   AS cliente,
    p.nombre_producto,
    df.Cantidad,
    (df.Cantidad * p.precio_unitario) AS total
FROM [dbo].[Factura] f
INNER JOIN [dbo].[Cliente]         c  ON f.id_cliente = c.id_cliente
INNER JOIN [dbo].[Detalle_Factura] df ON f.num_factura = df.NumFactura
INNER JOIN [dbo].[Producto]        p  ON df.IdProducto = p.id_producto
GO

-- Órdenes de compra con responsable y proveedor
SELECT
    oc.id_orden_compra,
    oc.fecha_orden,
    oc.fecha_entrega,
    e.nombre + ' ' + e.apellido AS responsable,
    pr.nombre_proveedor,
    p.nombre_producto
FROM [dbo].[Orden_Compra] oc
INNER JOIN [dbo].[empleado]  e  ON oc.idresponsable = e.id_empleado
INNER JOIN [dbo].[Proveedor] pr ON oc.id_proveedor  = pr.id_proveedor
INNER JOIN [dbo].[Producto]  p  ON oc.id_producto   = p.id_producto
GO







USE [floristeria2]
GO

-- ══════════════════════════════════════════════════════════════
--  1. Agregar columna "activo" a la tabla Producto
--     (1 = activo, 0 = desactivado)
-- ══════════════════════════════════════════════════════════════
IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.Producto') AND name = 'activo'
)
BEGIN
    ALTER TABLE [dbo].[Producto]
    ADD [activo] BIT NOT NULL DEFAULT 1;

    -- Marcar todos los existentes como activos
    UPDATE [dbo].[Producto] SET activo = 1;

    select * from Producto

    PRINT 'Columna activo agregada correctamente.';
END
ELSE
    PRINT 'La columna activo ya existe.';
GO

-- ══════════════════════════════════════════════════════════════
--  2. Agregar IdProveedor a la tabla Producto
--     (para guardar el proveedor principal del producto)
-- ══════════════════════════════════════════════════════════════
IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.Producto') AND name = 'id_proveedor'
)
BEGIN
    ALTER TABLE [dbo].[Producto]
    ADD [id_proveedor] INT NULL;

    -- Asignar proveedor existente a los productos actuales (desde Proveedor_product)
    UPDATE p
    SET p.id_proveedor = pp.idprov
    FROM [dbo].[Producto] p
    INNER JOIN [dbo].[Proveedor_product] pp ON pp.IdProducto = p.id_producto;

    ALTER TABLE [dbo].[Producto]
    ADD CONSTRAINT [FK_Producto_Proveedor]
        FOREIGN KEY ([id_proveedor]) REFERENCES [dbo].[Proveedor]([id_proveedor]);

    PRINT 'Columna id_proveedor agregada correctamente.';
END
ELSE
    PRINT 'La columna id_proveedor ya existe.';
GO






-- ── 1. Agregar columna "productos" ─────────────────────────────────────────
IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.Proveedor') AND name = 'productos'
)
BEGIN
    ALTER TABLE [dbo].[Proveedor]
    ADD [productos] VARCHAR(300) NULL;
    PRINT 'Columna productos agregada.';
END
ELSE
    PRINT 'Columna productos ya existe.';
GO

-- ── 2. Agregar columna "observaciones" ─────────────────────────────────────
IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.Proveedor') AND name = 'observaciones'
)
BEGIN
    ALTER TABLE [dbo].[Proveedor]
    ADD [observaciones] VARCHAR(500) NULL;
    PRINT 'Columna observaciones agregada.';
END
ELSE
    PRINT 'Columna observaciones ya existe.';
GO

-- ── 3. Actualizar proveedores existentes con datos de ejemplo ───────────────
UPDATE [dbo].[Proveedor]
SET
    productos      = CASE id_proveedor
                        WHEN 1 THEN 'Rosas, tulipanes, orquídeas, gerberas'
                        WHEN 2 THEN 'Girasoles, lirios, margaritas'
                        WHEN 3 THEN 'Rosas rojas, rosas blancas, bouquets'
                        ELSE ''
                     END,
    observaciones  = CASE id_proveedor
                        WHEN 1 THEN 'Entrega los martes y viernes, hacer pedido con dos días de anticipación.'
                        WHEN 2 THEN 'Mejor precio en pedidos mayores a 100 unidades.'
                        WHEN 3 THEN 'Entrega rápida en 24 horas. Descuento por volumen.'
                        ELSE ''
                     END
WHERE productos IS NULL;
GO





IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.empleado') AND name = 'estado'
)
BEGIN
    ALTER TABLE [dbo].[empleado]
    ADD [estado] BIT NOT NULL DEFAULT 1;

    UPDATE [dbo].[empleado] SET estado = 1;

    PRINT 'Columna estado agregada correctamente.';
END
ELSE
    PRINT 'Columna estado ya existe.';
GO


IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.empleado') AND name = 'usuario'
)
BEGIN
    ALTER TABLE [dbo].[empleado]
    ADD [usuario] VARCHAR(50) NULL;

    -- Generar usuario base "nombre.apellido"
    UPDATE [dbo].[empleado]
    SET usuario = LOWER(REPLACE(nombre, ' ', '')) + '.' + LOWER(REPLACE(apellido, ' ', ''));

    -- Resolver colisiones añadiendo el id al duplicado
    UPDATE e
    SET e.usuario = LOWER(REPLACE(e.nombre, ' ', '')) + '.' + LOWER(REPLACE(e.apellido, ' ', '')) + CAST(e.id_empleado AS VARCHAR(10))
    FROM [dbo].[empleado] e
    WHERE (
        SELECT COUNT(*) FROM [dbo].[empleado] e2
        WHERE e2.usuario = LOWER(REPLACE(e.nombre, ' ', '')) + '.' + LOWER(REPLACE(e.apellido, ' ', ''))
    ) > 1;

    -- Ahora agregar la restricción UNIQUE y NOT NULL
    ALTER TABLE [dbo].[empleado]
    ALTER COLUMN [usuario] VARCHAR(50) NOT NULL;

    ALTER TABLE [dbo].[empleado]
    ADD CONSTRAINT [UQ_empleado_usuario] UNIQUE ([usuario]);

    PRINT 'Columna usuario agregada correctamente.';
END
ELSE
    PRINT 'Columna usuario ya existe.';
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.empleado') AND name = 'contrasena_hash'
)
BEGIN
    ALTER TABLE [dbo].[empleado]
    ADD [contrasena_hash] VARCHAR(256) NULL;

    -- Placeholder: la app reemplazará esto con hashes reales
    -- en el primer login o mediante el flujo de reseteo.
    UPDATE [dbo].[empleado]
    SET contrasena_hash = 'RESET_REQUIRED';

    PRINT 'Columna contrasena_hash agregada. Ejecutar reseteo de hashes desde la app.';
END
ELSE
    PRINT 'Columna contrasena_hash ya existe.';
GO

-- ──────────────────────────────────────────────────────────
-- 4. Verificación final
-- ──────────────────────────────────────────────────────────
SELECT
    id_empleado,
    nombre,
    apellido,
    usuario,
    contrasena_hash,
    estado
FROM [dbo].[empleado]
ORDER BY id_empleado;
GO

PRINT '=== Migración completada exitosamente ===';
GO



/* ============================================================
   MIGRACIÓN: agrega el campo "activo" a empleado y Usuarios
   (Requerido por FrmListaEmpleados.cs, que ya usa estas columnas
   pero el esquema actual de floristeria2 no las tiene todavía)
   ============================================================ */

USE floristeria2;
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.empleado') AND name = 'activo'
)
BEGIN
    ALTER TABLE dbo.empleado ADD activo BIT NOT NULL CONSTRAINT DF_empleado_activo DEFAULT (1);
END
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.Usuarios') AND name = 'activo'
)
BEGIN
    ALTER TABLE dbo.Usuarios ADD activo BIT NOT NULL CONSTRAINT DF_Usuarios_activo DEFAULT (1);
END
GO


SELECT COLUMN_NAME, IS_NULLABLE, DATA_TYPE FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'empleado'


select * from Proveedor


IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.Proveedor') AND name = 'estado'
)
BEGIN
    ALTER TABLE dbo.Proveedor
    ADD estado BIT NOT NULL CONSTRAINT DF_Proveedor_estado DEFAULT (1);
END
GO