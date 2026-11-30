using System;
using System.Data;
using System.Text;
using CapaAccesoDatos;

namespace CapaAccesoDatos.Ventas
{
    /// <summary>Persistencia de recetas independientes de los platillos del Menu.</summary>
    public class CD_ControlRecetas
    {
        public DataTable Listar()
        {
            string sql = "SELECT IdReceta, Nombre, " +
                "(CASE WHEN Ingrediente1 IS NOT NULL THEN 1 ELSE 0 END + " +
                "CASE WHEN Ingrediente2 IS NOT NULL THEN 1 ELSE 0 END + " +
                "CASE WHEN Ingrediente3 IS NOT NULL THEN 1 ELSE 0 END + " +
                "CASE WHEN Ingrediente4 IS NOT NULL THEN 1 ELSE 0 END + " +
                "CASE WHEN Ingrediente5 IS NOT NULL THEN 1 ELSE 0 END + " +
                "CASE WHEN Ingrediente6 IS NOT NULL THEN 1 ELSE 0 END + " +
                "CASE WHEN Ingrediente7 IS NOT NULL THEN 1 ELSE 0 END + " +
                "CASE WHEN Ingrediente8 IS NOT NULL THEN 1 ELSE 0 END + " +
                "CASE WHEN Ingrediente9 IS NOT NULL THEN 1 ELSE 0 END + " +
                "CASE WHEN Ingrediente10 IS NOT NULL THEN 1 ELSE 0 END + " +
                "CASE WHEN Ingrediente11 IS NOT NULL THEN 1 ELSE 0 END + " +
                "CASE WHEN Ingrediente12 IS NOT NULL THEN 1 ELSE 0 END + " +
                "CASE WHEN Ingrediente13 IS NOT NULL THEN 1 ELSE 0 END + " +
                "CASE WHEN Ingrediente14 IS NOT NULL THEN 1 ELSE 0 END + " +
                "CASE WHEN Ingrediente15 IS NOT NULL THEN 1 ELSE 0 END + " +
                "CASE WHEN Ingrediente16 IS NOT NULL THEN 1 ELSE 0 END + " +
                "CASE WHEN Ingrediente17 IS NOT NULL THEN 1 ELSE 0 END + " +
                "CASE WHEN Ingrediente18 IS NOT NULL THEN 1 ELSE 0 END + " +
                "CASE WHEN Ingrediente19 IS NOT NULL THEN 1 ELSE 0 END + " +
                "CASE WHEN Ingrediente20 IS NOT NULL THEN 1 ELSE 0 END + " +
                "CASE WHEN Ingrediente21 IS NOT NULL THEN 1 ELSE 0 END + " +
                "CASE WHEN Ingrediente22 IS NOT NULL THEN 1 ELSE 0 END + " +
                "CASE WHEN Ingrediente23 IS NOT NULL THEN 1 ELSE 0 END + " +
                "CASE WHEN Ingrediente24 IS NOT NULL THEN 1 ELSE 0 END + " +
                "CASE WHEN Ingrediente25 IS NOT NULL THEN 1 ELSE 0 END + " +
                "CASE WHEN Ingrediente26 IS NOT NULL THEN 1 ELSE 0 END + " +
                "CASE WHEN Ingrediente27 IS NOT NULL THEN 1 ELSE 0 END + " +
                "CASE WHEN Ingrediente28 IS NOT NULL THEN 1 ELSE 0 END + " +
                "CASE WHEN Ingrediente29 IS NOT NULL THEN 1 ELSE 0 END + " +
                "CASE WHEN Ingrediente30 IS NOT NULL THEN 1 ELSE 0 END) AS CantidadIngredientes " +
                "FROM dbo.Recetas ORDER BY Nombre";
            return new clsEjecutarComando().Ejecutar(sql);
        }

        public DataTable ProductosDisponibles()
        {
            return new clsEjecutarComando().Ejecutar(
                "SELECT IdProducto, Nombre, ISNULL(Medida, N'') AS Medida FROM dbo.Producto WHERE Activo = 1 ORDER BY Nombre");
        }

        public void Insertar(string nombre, int[] ingredientes)
        {
            StringBuilder columnas = new StringBuilder("Nombre");
            StringBuilder valores = new StringBuilder("N'" + nombre.Replace("'", "''") + "'");
            for (int i = 0; i < 30; i++)
            {
                columnas.Append(", Ingrediente").Append(i + 1);
                valores.Append(", ");
                valores.Append(i < ingredientes.Length ? ingredientes[i].ToString() : "NULL");
            }

            string sql = "INSERT INTO dbo.Recetas (" + columnas + ") VALUES (" + valores + ")";
            new clsEjecutarComando().EjecucionDirecta(sql);
        }

        public void Eliminar(int idReceta)
        {
            new clsEjecutarComando().EjecucionDirecta(
                "DELETE FROM dbo.Recetas WHERE IdReceta = " + idReceta);
        }
    }
}
