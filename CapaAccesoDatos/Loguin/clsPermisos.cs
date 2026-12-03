using System;
using System.Data;
using CapaComun;
using CapaAccesoDatos;

namespace CapaDatos
{
    /// <summary>clsPermisos: implementa operaciones de acceso a datos de Permisos y consulta o actualiza las tablas correspondientes de SQL Server.</summary>
    public class clsPermisos : clsConexion
    {
        private const string FiltroUsuarioActivo =
            " AND PermisosUsuarios.FechaBaja IS NULL " +
            " AND (PermisosUsuarios.AltaProvisoria IS NULL OR PermisosUsuarios.AltaProvisoria >= CAST(GETDATE() AS DATE)) ";

        // Consulta la información solicitada y la entrega al componente que utiliza esta clase.
        public bool Permisos(int idUser)
        {
            UserCache.PermisosUsuario.Clear();

            bool tieneAlguno = false;
            tieneAlguno |= CargarPermisosDirectos(idUser);
            tieneAlguno |= CargarPermisosPorGrupo(idUser);
            CargarGrupoUsuario(idUser);

            return tieneAlguno;
        }

        // Implementa la operación CargarGrupoUsuario y procesa los parámetros recibidos para los componentes que utilizan esta clase.
        private void CargarGrupoUsuario(int idUser)
        {
            UserCache.IdGrupo = 0;
            UserCache.NombreGrupo = null;

            string sSql = "SELECT UsuariosGrupos.IdGrupo, Grupos.Grupo " +
                "FROM UsuariosGrupos INNER JOIN Grupos ON UsuariosGrupos.IdGrupo = Grupos.IdGrupo " +
                "WHERE UsuariosGrupos.IdUsuario = " + idUser;

            clsEjecutarComando ejecutar = new clsEjecutarComando();
            DataTable dt = ejecutar.Ejecutar(sSql);
            if (dt.Rows.Count > 0)
            {
                UserCache.IdGrupo = Convert.ToInt32(dt.Rows[0][0]);
                UserCache.NombreGrupo = dt.Rows[0][1].ToString();
            }
        }

        // Implementa la operación CargarPermisosDirectos y procesa los parámetros recibidos para los componentes que utilizan esta clase.
        private bool CargarPermisosDirectos(int idUser)
        {
            string sSql = "SELECT PermisosUsuarios.IdPermiso, Permisos.Funcionalidad " +
                "FROM Permisos INNER JOIN PermisosUsuarios ON Permisos.IdPermiso = PermisosUsuarios.IdPermiso " +
                "WHERE PermisosUsuarios.IdUsuario = " + idUser + FiltroUsuarioActivo;

            clsEjecutarComando ejecutar = new clsEjecutarComando();
            return AgregarPermisos(ejecutar.Ejecutar(sSql));
        }

        // Implementa la operación CargarPermisosPorGrupo y procesa los parámetros recibidos para los componentes que utilizan esta clase.
        private bool CargarPermisosPorGrupo(int idUser)
        {
            string sSql = "SELECT Permisos.IdPermiso, Permisos.Funcionalidad " +
                "FROM UsuariosGrupos INNER JOIN PermisosGrupos ON UsuariosGrupos.IdGrupo = PermisosGrupos.IdGrupo " +
                "INNER JOIN Permisos ON PermisosGrupos.IdPermiso = Permisos.IdPermiso " +
                "WHERE UsuariosGrupos.IdUsuario = " + idUser;

            clsEjecutarComando ejecutar = new clsEjecutarComando();
            return AgregarPermisos(ejecutar.Ejecutar(sSql));
        }

        // Registra la información recibida y coordina su persistencia en la base de datos.
        private bool AgregarPermisos(DataTable dt)
        {
            if (dt == null || dt.Rows.Count == 0)
            {
                return false;
            }

            foreach (DataRow row in dt.Rows)
            {
                int idPermiso = Convert.ToInt32(row[0]);
                string funcionalidad = row[1].ToString();
                if (!UserCache.PermisosUsuario.ContainsKey(idPermiso))
                {
                    UserCache.PermisosUsuario.Add(idPermiso, funcionalidad);
                }
            }
            return true;
        }
    }
}
