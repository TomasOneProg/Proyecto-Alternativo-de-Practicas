using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using CapaAccesoDatos.Administrador;
using CapaComun;

namespace CapaLogicaNegocio.Administrador
{
    /// <summary>Gestion de roles y permisos (CU-USU-004).</summary>
    public class CN_RolesPermisos
    {
        private readonly CD_RolesPermisos datos = new CD_RolesPermisos();

        // Roles que trae el sistema: no se pueden eliminar.
        private static readonly string[] RolesBase =
        {
            PermisosSistema.GrupoGerente, PermisosSistema.GrupoPropietario, PermisosSistema.GrupoCajero,
            PermisosSistema.GrupoJefeCocina, PermisosSistema.GrupoJefeSalon
        };

        // Obtiene la información solicitada mediante la capa de acceso a datos y la prepara para el componente que la consume.
        public DataTable Roles()
        {
            return datos.Roles();
        }

        // Obtiene la información solicitada mediante la capa de acceso a datos y la prepara para el componente que la consume.
        public DataTable Permisos()
        {
            return datos.Permisos();
        }

        // Obtiene la información solicitada mediante la capa de acceso a datos y la prepara para el componente que la consume.
        public List<int> PermisosDelRol(int idGrupo)
        {
            return datos.PermisosDelRol(idGrupo);
        }

        // Coordina la operación EsRolBase y procesa los parámetros recibidos para los componentes de la aplicación.
        public static bool EsRolBase(string rol)
        {
            return RolesBase.Contains(rol);
        }

        /// <summary>El Gerente siempre tiene todos los permisos: sus permisos no se editan.</summary>
        public void GuardarPermisos(int idGrupo, string rol, IEnumerable<int> permisos)
        {
            if (rol == PermisosSistema.GrupoGerente)
            {
                throw new InvalidOperationException(Idioma.Texto("Msg_PermisosGerente"));
            }
            datos.GuardarPermisos(idGrupo, permisos);
        }

        // Valida y coordina el registro de la información mediante la capa de acceso a datos.
        public int CrearRol(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
            {
                throw new InvalidOperationException(Idioma.Texto("Msg_CampoObligatorio"));
            }
            if (nombre.Trim().Length > 50)
            {
                throw new InvalidOperationException(Idioma.Texto("Msg_RolLargo"));
            }
            if (datos.ExisteRol(nombre))
            {
                throw new InvalidOperationException(Idioma.Texto("Msg_RolExiste"));
            }
            return datos.CrearRol(nombre);
        }

        // Coordina la operación EliminarRol y procesa los parámetros recibidos para los componentes de la aplicación.
        public void EliminarRol(int idGrupo, string rol)
        {
            if (EsRolBase(rol))
            {
                throw new InvalidOperationException(Idioma.Texto("Msg_RolBase"));
            }
            if (datos.UsuariosDelRol(idGrupo) > 0)
            {
                throw new InvalidOperationException(Idioma.Texto("Msg_RolConUsuarios"));
            }
            datos.EliminarRol(idGrupo);
        }
    }
}
