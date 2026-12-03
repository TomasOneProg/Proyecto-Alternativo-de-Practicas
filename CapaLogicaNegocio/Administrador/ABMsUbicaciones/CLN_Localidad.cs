using CapaAccesoDatos.Administrador;
using System.Data;

namespace CapaLogicaNegocio.Administrador.ABMsUbicaciones
{
    /// <summary>CLN_Localidad: aplica las reglas de negocio de Localidad y coordina las solicitudes de la interfaz con la capa de acceso a datos.</summary>
    public class CLN_Localidad
    {
        private CD_Localidades localidad = new CD_Localidades();

        // Obtiene la información solicitada mediante la capa de acceso a datos y la prepara para el componente que la consume.
        public DataTable MostrarLocalidad()
        {
            return localidad.Mostrar();
        }
    }
}
