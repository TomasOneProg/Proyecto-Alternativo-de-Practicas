/* 009_stock_decimal.sql
   Permite que el stock y sus movimientos representen las cantidades fraccionarias
   que ya admite el catalogo de recetas (DECIMAL(18,3)).
*/
SET NOCOUNT ON;
GO

ALTER TABLE dbo.Stock ALTER COLUMN Cantidad DECIMAL(18,3) NOT NULL;
GO

ALTER TABLE dbo.MovimientoStock ALTER COLUMN Cantidad DECIMAL(18,3) NOT NULL;
GO

ALTER TABLE dbo.MovimientoStock ALTER COLUMN CantidadResultante DECIMAL(18,3) NULL;
GO
