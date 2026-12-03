using System;
using System.Data;
using System.Globalization;
using System.Text;
using System.Collections.Generic;
using System.Linq;
using CapaAccesoDatos;

namespace CapaAccesoDatos.Ventas
{
    /// <summary>Persistencia del catalogo independiente de recetas, con cantidades y unidades por ingrediente.</summary>
    public class CD_ControlRecetas
    {
        // Consulta la información solicitada y la entrega al componente que utiliza esta clase.
        public DataTable Listar()
        {
            return new clsEjecutarComando().Ejecutar(
                "SELECT IdReceta, Nombre, CantidadIngredientes FROM dbo.Recetas ORDER BY Nombre");
        }

        // Implementa la operación Detalle y procesa los parámetros recibidos para los componentes que utilizan esta clase.
        public DataTable Detalle(int idReceta)
        {
            StringBuilder sql = new StringBuilder();
            for (int i = 1; i <= 30; i++)
            {
                if (i > 1) sql.Append(" UNION ALL ");
                sql.Append("SELECT ").Append(i).Append(" AS Numero, p.Nombre AS Producto, ")
                    .Append("r.[Tipo Unidad de ").Append(i).Append("] AS Unidad, ")
                    .Append("r.[Cantidad Requerida ").Append(i).Append("] AS Cantidad ")
                    .Append("FROM dbo.Recetas r LEFT JOIN dbo.Producto p ON p.IdProducto = r.Ingrediente").Append(i)
                    .Append(" WHERE r.IdReceta = ").Append(idReceta)
                    .Append(" AND r.Ingrediente").Append(i).Append(" IS NOT NULL");
            }
            sql.Append(" ORDER BY Numero");
            return new clsEjecutarComando().Ejecutar(sql.ToString());
        }

        // Implementa la operación ProductosDisponibles y procesa los parámetros recibidos para los componentes que utilizan esta clase.
        public DataTable ProductosDisponibles()
        {
            return new clsEjecutarComando().Ejecutar(
                "SELECT IdProducto, Nombre, ISNULL(Medida, N'') AS Medida FROM dbo.Producto WHERE Activo = 1 ORDER BY Nombre");
        }

        // Registra la información recibida y coordina su persistencia en la base de datos.
        public void Insertar(string nombre, IList<int> ingredientes, IList<string> unidades, IList<decimal> cantidades)
        {
            StringBuilder columnas = new StringBuilder("Nombre, CantidadIngredientes");
            StringBuilder valores = new StringBuilder("N'" + nombre.Replace("'", "''") + "', " + ingredientes.Count);
            for (int i = 1; i <= 30; i++)
            {
                columnas.Append(", Ingrediente").Append(i)
                    .Append(", [Tipo Unidad de ").Append(i).Append("]")
                    .Append(", [Cantidad Requerida ").Append(i).Append("]");
                if (i <= ingredientes.Count)
                {
                    columnas.Append("");
                    valores.Append(", ").Append(ingredientes[i - 1])
                        .Append(", N'").Append(unidades[i - 1].Replace("'", "''")).Append("'")
                        .Append(", ").Append(cantidades[i - 1].ToString(CultureInfo.InvariantCulture));
                }
                else valores.Append(", NULL, NULL, NULL");
            }
            new clsEjecutarComando().EjecucionDirecta(
    "INSERT INTO dbo.Recetas (" + columnas + ") VALUES (" + valores + ")");
        }

        // Implementa la operación Eliminar y procesa los parámetros recibidos para los componentes que utilizan esta clase.
        public void Eliminar(int idReceta)
        {
            new clsEjecutarComando().EjecucionDirecta("DELETE FROM dbo.Recetas WHERE IdReceta = " + idReceta);
        }
    }
}