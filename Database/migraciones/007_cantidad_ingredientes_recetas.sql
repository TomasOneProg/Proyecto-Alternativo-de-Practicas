/* 007_cantidad_ingredientes_recetas.sql
   Guarda explicitamente la cantidad de ingredientes declarada para cada receta.
*/
SET NOCOUNT ON;
GO

ALTER TABLE dbo.Recetas
ADD CantidadIngredientes INT NULL;
GO

UPDATE dbo.Recetas
SET CantidadIngredientes =
    (CASE WHEN Ingrediente1 IS NOT NULL THEN 1 ELSE 0 END) +
    (CASE WHEN Ingrediente2 IS NOT NULL THEN 1 ELSE 0 END) +
    (CASE WHEN Ingrediente3 IS NOT NULL THEN 1 ELSE 0 END) +
    (CASE WHEN Ingrediente4 IS NOT NULL THEN 1 ELSE 0 END) +
    (CASE WHEN Ingrediente5 IS NOT NULL THEN 1 ELSE 0 END) +
    (CASE WHEN Ingrediente6 IS NOT NULL THEN 1 ELSE 0 END) +
    (CASE WHEN Ingrediente7 IS NOT NULL THEN 1 ELSE 0 END) +
    (CASE WHEN Ingrediente8 IS NOT NULL THEN 1 ELSE 0 END) +
    (CASE WHEN Ingrediente9 IS NOT NULL THEN 1 ELSE 0 END) +
    (CASE WHEN Ingrediente10 IS NOT NULL THEN 1 ELSE 0 END) +
    (CASE WHEN Ingrediente11 IS NOT NULL THEN 1 ELSE 0 END) +
    (CASE WHEN Ingrediente12 IS NOT NULL THEN 1 ELSE 0 END) +
    (CASE WHEN Ingrediente13 IS NOT NULL THEN 1 ELSE 0 END) +
    (CASE WHEN Ingrediente14 IS NOT NULL THEN 1 ELSE 0 END) +
    (CASE WHEN Ingrediente15 IS NOT NULL THEN 1 ELSE 0 END) +
    (CASE WHEN Ingrediente16 IS NOT NULL THEN 1 ELSE 0 END) +
    (CASE WHEN Ingrediente17 IS NOT NULL THEN 1 ELSE 0 END) +
    (CASE WHEN Ingrediente18 IS NOT NULL THEN 1 ELSE 0 END) +
    (CASE WHEN Ingrediente19 IS NOT NULL THEN 1 ELSE 0 END) +
    (CASE WHEN Ingrediente20 IS NOT NULL THEN 1 ELSE 0 END) +
    (CASE WHEN Ingrediente21 IS NOT NULL THEN 1 ELSE 0 END) +
    (CASE WHEN Ingrediente22 IS NOT NULL THEN 1 ELSE 0 END) +
    (CASE WHEN Ingrediente23 IS NOT NULL THEN 1 ELSE 0 END) +
    (CASE WHEN Ingrediente24 IS NOT NULL THEN 1 ELSE 0 END) +
    (CASE WHEN Ingrediente25 IS NOT NULL THEN 1 ELSE 0 END) +
    (CASE WHEN Ingrediente26 IS NOT NULL THEN 1 ELSE 0 END) +
    (CASE WHEN Ingrediente27 IS NOT NULL THEN 1 ELSE 0 END) +
    (CASE WHEN Ingrediente28 IS NOT NULL THEN 1 ELSE 0 END) +
    (CASE WHEN Ingrediente29 IS NOT NULL THEN 1 ELSE 0 END) +
    (CASE WHEN Ingrediente30 IS NOT NULL THEN 1 ELSE 0 END);
GO

ALTER TABLE dbo.Recetas ALTER COLUMN CantidadIngredientes INT NOT NULL;
GO
ALTER TABLE dbo.Recetas ADD CONSTRAINT CK_Recetas_CantidadIngredientes
CHECK (CantidadIngredientes BETWEEN 1 AND 30);
GO