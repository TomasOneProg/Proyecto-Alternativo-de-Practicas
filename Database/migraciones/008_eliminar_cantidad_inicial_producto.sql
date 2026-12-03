/* 008_eliminar_cantidad_inicial_producto.sql
   El stock se administra exclusivamente desde el modulo Stock.
   Quita CantidadInicial de Producto si existe, incluyendo su DEFAULT asociado.
*/
SET NOCOUNT ON;
GO

IF COL_LENGTH(N'dbo.Producto', N'CantidadInicial') IS NOT NULL
BEGIN
    DECLARE @defaultConstraint SYSNAME;
    DECLARE @sql NVARCHAR(MAX);

    SELECT @defaultConstraint = dc.name
    FROM sys.default_constraints dc
    INNER JOIN sys.columns c
        ON c.object_id = dc.parent_object_id
       AND c.column_id = dc.parent_column_id
    WHERE dc.parent_object_id = OBJECT_ID(N'dbo.Producto')
      AND c.name = N'CantidadInicial';

    IF @defaultConstraint IS NOT NULL
    BEGIN
        SET @sql = N'ALTER TABLE dbo.Producto DROP CONSTRAINT ' + QUOTENAME(@defaultConstraint) + N';';
        EXEC sys.sp_executesql @sql;
    END;

    ALTER TABLE dbo.Producto DROP COLUMN CantidadInicial;
END;
GO
