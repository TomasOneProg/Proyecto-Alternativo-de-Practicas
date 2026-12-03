using System;
using System.Data;
using CapaAccesoDatos;

namespace CapaAccesoDatos.Administrador
{
    /// <summary>CD_Bitacora: concentra las consultas y operaciones de persistencia relacionadas con Bitacora en la base de datos.</summary>
    public class CD_Bitacora
    {
        // Implementa la operación SqlTxt dentro de la capa de acceso a datos y procesa los parámetros recibidos para los componentes que la utilizan.
        private static string SqlTxt(string valor)
        {
            return (valor ?? "").Replace("'", "''");
        }

        // Consulta la información necesaria y la devuelve al componente que la solicita mediante la capa de acceso a datos.
        public DataTable Mostrar()
        {
            return MostrarFiltrada(null, null, null, null);
        }

        // Consulta la información necesaria y la devuelve al componente que la solicita mediante la capa de acceso a datos.
        public DataTable MostrarFiltrada(string evento, string usuario, DateTime? fechaDesde, DateTime? fechaHasta)
        {
            string sSql = "SELECT * FROM Bitacora WHERE 1=1";

            if (!string.IsNullOrWhiteSpace(evento))
            {
                sSql += " AND Evento LIKE '%" + SqlTxt(evento.Trim()) + "%'";
            }

            if (!string.IsNullOrWhiteSpace(usuario))
            {
                sSql += " AND Usuario LIKE '%" + SqlTxt(usuario.Trim()) + "%'";
            }

            if (fechaDesde.HasValue)
            {
                sSql += " AND Fecha >= '" + fechaDesde.Value.ToString("yyyyMMdd") + "'";
            }

            if (fechaHasta.HasValue)
            {
                sSql += " AND Fecha <= '" + fechaHasta.Value.ToString("yyyyMMdd") + "'";
            }

            sSql += " ORDER BY Fecha DESC, Hora DESC";
            clsEjecutarComando ejecutar = new clsEjecutarComando();
            return ejecutar.Ejecutar(sSql);
        }
    }
}
