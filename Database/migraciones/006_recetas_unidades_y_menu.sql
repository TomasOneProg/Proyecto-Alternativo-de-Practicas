/* 006_recetas_unidades_y_menu.sql
   Agrega unidad y cantidad requerida a cada uno de los 30 ingredientes.
   Vincula cada platillo con una receta del catalogo y normaliza popularidad a 1..5.
*/
SET NOCOUNT ON;
GO
ALTER TABLE dbo.Recetas ADD
    [Tipo Unidad de 1] NVARCHAR(20) NULL,
    [Cantidad Requerida 1] DECIMAL(18,3) NULL,
    [Tipo Unidad de 2] NVARCHAR(20) NULL,
    [Cantidad Requerida 2] DECIMAL(18,3) NULL,
    [Tipo Unidad de 3] NVARCHAR(20) NULL,
    [Cantidad Requerida 3] DECIMAL(18,3) NULL,
    [Tipo Unidad de 4] NVARCHAR(20) NULL,
    [Cantidad Requerida 4] DECIMAL(18,3) NULL,
    [Tipo Unidad de 5] NVARCHAR(20) NULL,
    [Cantidad Requerida 5] DECIMAL(18,3) NULL,
    [Tipo Unidad de 6] NVARCHAR(20) NULL,
    [Cantidad Requerida 6] DECIMAL(18,3) NULL,
    [Tipo Unidad de 7] NVARCHAR(20) NULL,
    [Cantidad Requerida 7] DECIMAL(18,3) NULL,
    [Tipo Unidad de 8] NVARCHAR(20) NULL,
    [Cantidad Requerida 8] DECIMAL(18,3) NULL,
    [Tipo Unidad de 9] NVARCHAR(20) NULL,
    [Cantidad Requerida 9] DECIMAL(18,3) NULL,
    [Tipo Unidad de 10] NVARCHAR(20) NULL,
    [Cantidad Requerida 10] DECIMAL(18,3) NULL,
    [Tipo Unidad de 11] NVARCHAR(20) NULL,
    [Cantidad Requerida 11] DECIMAL(18,3) NULL,
    [Tipo Unidad de 12] NVARCHAR(20) NULL,
    [Cantidad Requerida 12] DECIMAL(18,3) NULL,
    [Tipo Unidad de 13] NVARCHAR(20) NULL,
    [Cantidad Requerida 13] DECIMAL(18,3) NULL,
    [Tipo Unidad de 14] NVARCHAR(20) NULL,
    [Cantidad Requerida 14] DECIMAL(18,3) NULL,
    [Tipo Unidad de 15] NVARCHAR(20) NULL,
    [Cantidad Requerida 15] DECIMAL(18,3) NULL,
    [Tipo Unidad de 16] NVARCHAR(20) NULL,
    [Cantidad Requerida 16] DECIMAL(18,3) NULL,
    [Tipo Unidad de 17] NVARCHAR(20) NULL,
    [Cantidad Requerida 17] DECIMAL(18,3) NULL,
    [Tipo Unidad de 18] NVARCHAR(20) NULL,
    [Cantidad Requerida 18] DECIMAL(18,3) NULL,
    [Tipo Unidad de 19] NVARCHAR(20) NULL,
    [Cantidad Requerida 19] DECIMAL(18,3) NULL,
    [Tipo Unidad de 20] NVARCHAR(20) NULL,
    [Cantidad Requerida 20] DECIMAL(18,3) NULL,
    [Tipo Unidad de 21] NVARCHAR(20) NULL,
    [Cantidad Requerida 21] DECIMAL(18,3) NULL,
    [Tipo Unidad de 22] NVARCHAR(20) NULL,
    [Cantidad Requerida 22] DECIMAL(18,3) NULL,
    [Tipo Unidad de 23] NVARCHAR(20) NULL,
    [Cantidad Requerida 23] DECIMAL(18,3) NULL,
    [Tipo Unidad de 24] NVARCHAR(20) NULL,
    [Cantidad Requerida 24] DECIMAL(18,3) NULL,
    [Tipo Unidad de 25] NVARCHAR(20) NULL,
    [Cantidad Requerida 25] DECIMAL(18,3) NULL,
    [Tipo Unidad de 26] NVARCHAR(20) NULL,
    [Cantidad Requerida 26] DECIMAL(18,3) NULL,
    [Tipo Unidad de 27] NVARCHAR(20) NULL,
    [Cantidad Requerida 27] DECIMAL(18,3) NULL,
    [Tipo Unidad de 28] NVARCHAR(20) NULL,
    [Cantidad Requerida 28] DECIMAL(18,3) NULL,
    [Tipo Unidad de 29] NVARCHAR(20) NULL,
    [Cantidad Requerida 29] DECIMAL(18,3) NULL,
    [Tipo Unidad de 30] NVARCHAR(20) NULL,
    [Cantidad Requerida 30] DECIMAL(18,3) NULL;
GO
ALTER TABLE dbo.Menu ADD IdReceta INT NULL;
GO
ALTER TABLE dbo.Menu ADD CONSTRAINT FK_Menu_Recetas FOREIGN KEY (IdReceta) REFERENCES dbo.Recetas(IdReceta);
GO
UPDATE dbo.Menu
SET Popularidad = CASE
    WHEN LOWER(LTRIM(RTRIM(Popularidad))) = N'alta' THEN N'5'
    WHEN LOWER(LTRIM(RTRIM(Popularidad))) = N'media' THEN N'3'
    WHEN LOWER(LTRIM(RTRIM(Popularidad))) = N'baja' THEN N'1'
    WHEN TRY_CONVERT(INT, Popularidad) BETWEEN 1 AND 5 THEN CONVERT(NVARCHAR(50), TRY_CONVERT(INT, Popularidad))
    ELSE NULL END;
GO
ALTER TABLE dbo.Menu ALTER COLUMN Popularidad INT NULL;
GO