using System.Data;
using CapaAccesoDatos.Administrador;

namespace CapaLogicaNegocio.Administrador
{
    /// <summary>CN_UsuariosGrupos: aplica las reglas de negocio de UsuariosGrupos y coordina las solicitudes de la interfaz con la capa de acceso a datos.</summary>
    public class CN_UsuariosGrupos
    {
        private CD_UsuariosGrupos datos = new CD_UsuariosGrupos();

        public int IdUsuario { get; set; }
        public int IdGrupo { get; set; }

        // Obtiene la información solicitada mediante la capa de acceso a datos y la prepara para el componente que la consume.
        public DataTable MostrarUsuariosConRol()
        {
            return datos.MostrarUsuariosConRol();
        }

        // Aplica la actualización solicitada y delega su persistencia a la capa de acceso a datos.
        public void AsignarGrupo()
        {
            datos.IdUsuario = IdUsuario;
            datos.IdGrupo = IdGrupo;
            datos.AsignarGrupo();
        }

        // Obtiene la información solicitada mediante la capa de acceso a datos y la prepara para el componente que la consume.
        public int ObtenerIdGrupo(int idUsuario)
        {
            return datos.ObtenerIdGrupo(idUsuario);
        }
    }
}
