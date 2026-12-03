using System.Data;
using CapaAccesoDatos.Ventas;

namespace CapaLogicaNegocio.Ventas
{
    /// <summary>CN_Estadisticas: implementa la funcionalidad de Estadisticas y conecta los componentes de la aplicación con las operaciones compartidas o de acceso a datos.</summary>
    public class CN_Estadisticas
    {
        private CD_Estadisticas datos = new CD_Estadisticas();

        // Implementa la operación ResumenPedidosPorEstado y procesa los parámetros recibidos para los componentes que utilizan esta clase.
        public DataTable ResumenPedidosPorEstado()
        {
            return datos.ResumenPedidosPorEstado();
        }

        // Implementa la operación VentasPorPeriodo y procesa los parámetros recibidos para los componentes que utilizan esta clase.
        public DataTable VentasPorPeriodo(System.DateTime desde, System.DateTime hasta, string agrupar)
        {
            if (desde.Date > hasta.Date)
            {
                throw new System.InvalidOperationException(CapaComun.Idioma.Texto("Msg_RangoFechasInvalido"));
            }
            return datos.VentasPorPeriodo(desde.Date, hasta.Date, agrupar);
        }

        // Implementa la operación PlatosMasVendidos y procesa los parámetros recibidos para los componentes que utilizan esta clase.
        public DataTable PlatosMasVendidos(System.DateTime desde, System.DateTime hasta, int cuantos)
        {
            if (desde.Date > hasta.Date)
            {
                throw new System.InvalidOperationException(CapaComun.Idioma.Texto("Msg_RangoFechasInvalido"));
            }
            return datos.PlatosMasVendidos(desde.Date, hasta.Date, cuantos);
        }

        // Implementa la operación PedidosDelDia y procesa los parámetros recibidos para los componentes que utilizan esta clase.
        public DataTable PedidosDelDia()
        {
            return datos.PedidosDelDia();
        }
    }
}
