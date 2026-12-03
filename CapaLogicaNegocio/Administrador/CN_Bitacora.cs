using System;
using System.Data;
using CapaAccesoDatos.Administrador;

namespace CapaLogicaNegocio.Administrador
{
    /// <summary>CN_Bitacora: aplica las reglas de negocio de Bitacora y coordina las solicitudes de la interfaz con la capa de acceso a datos.</summary>
    public class CN_Bitacora
    {
        private CD_Bitacora bitacora = new CD_Bitacora();

        // Obtiene la información solicitada mediante la capa de acceso a datos y la prepara para el componente que la consume.
        public DataTable MostrarBitacora()
        {
            return bitacora.Mostrar();
        }

        // Obtiene la información solicitada mediante la capa de acceso a datos y la prepara para el componente que la consume.
        public DataTable MostrarBitacoraFiltrada(string evento, string usuario, DateTime? fechaDesde, DateTime? fechaHasta)
        {
            return bitacora.MostrarFiltrada(evento, usuario, fechaDesde, fechaHasta);
        }
    }
}
