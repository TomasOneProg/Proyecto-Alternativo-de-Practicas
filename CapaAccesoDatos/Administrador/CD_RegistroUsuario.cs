using CapaComun;
using System;
using System.Data;
using CapaAccesoDatos;

namespace CapaAccesoDatos.Administrador
{
    /// <summary>CD_RegistroUsuario: concentra las consultas y operaciones de persistencia relacionadas con RegistroUsuario en la base de datos.</summary>
    public class CD_RegistroUsuario
    {
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public int IdTipoDoc { get; set; }
        public string Calle { get; set; }
        public int NroCalle { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public int NroDoc { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }
        public int IdLocalidad { get; set; }
        public int IdCargo { get; set; }
        public string Usuario { get; set; }
        public string PasswordHash { get; set; }
        public int IdGrupo { get; set; }

        // Duplica las comillas simples para que un texto con apostrofe no rompa la consulta.
        private static string SqlTxt(string valor)
        {
            return (valor ?? "").Replace("'", "''");
        }

        // Comprueba las condiciones necesarias antes de continuar y comunica el resultado al componente que invoca el método.
        public bool ExisteUsuario(string nombreUsuario)
        {
            string sSql = "SELECT IdUsuario FROM Usuarios WHERE [Usuario] = '" + SqlTxt(nombreUsuario.Trim()) + "'";
            clsEjecutarComando ejecutar = new clsEjecutarComando();
            DataTable dt = ejecutar.Ejecutar(sSql);
            return dt.Rows.Count > 0;
        }

        // Comprueba las condiciones necesarias antes de continuar y comunica el resultado al componente que invoca el método.
        public bool ExisteDocumento(int idTipoDoc, int nroDoc)
        {
            return ObtenerIdPersonaPorDocumento(idTipoDoc, nroDoc) > 0;
        }

        // Consulta la información necesaria y la devuelve al componente que la solicita mediante la capa de acceso a datos.
        public int ObtenerIdPersonaPorDocumento(int idTipoDoc, int nroDoc)
        {
            string sSql = "SELECT IdPersona FROM Personal WHERE IdTDoc = " + idTipoDoc +
                " AND NroDoc = " + nroDoc;
            clsEjecutarComando ejecutar = new clsEjecutarComando();
            DataTable dt = ejecutar.Ejecutar(sSql);
            if (dt.Rows.Count == 0 || dt.Rows[0][0] == DBNull.Value)
            {
                return 0;
            }
            return Convert.ToInt32(dt.Rows[0][0]);
        }

        // Comprueba las condiciones necesarias antes de continuar y comunica el resultado al componente que invoca el método.
        public bool ExisteUsuarioPorPersona(int idPersona)
        {
            string sSql = "SELECT IdUsuario FROM Usuarios WHERE IdPersona = " + idPersona;
            clsEjecutarComando ejecutar = new clsEjecutarComando();
            DataTable dt = ejecutar.Ejecutar(sSql);
            return dt.Rows.Count > 0;
        }

        /// <param name="idPersonaExistente">Si es mayor a 0, no inserta en Personal y usa ese IdPersona.</param>
        public int Registrar(int idPersonaExistente = 0)
        {
            clsEjecutarComando ejecutar = new clsEjecutarComando();
            int idPersona = idPersonaExistente;
            bool personalNuevo = idPersona <= 0;

            try
            {
                if (personalNuevo)
                {
                    int idCargo = IdCargo > 0 ? IdCargo : 6;
                    int idLocalidad = IdLocalidad > 0 ? IdLocalidad : 1;

                    string sqlPersonal = "INSERT INTO Personal " +
                        "(Apellido, Nombres, IdTDoc, NroDoc, Telefono, Correo, Calle, Nro, Piso, Dto, IdLocalidad, IdCargo, FechaNacimiento) " +
                        "VALUES ('" + SqlTxt(Apellido) + "','" + SqlTxt(Nombres) + "'," + IdTipoDoc + "," + NroDoc +
                        ",'" + SqlTxt(Telefono) + "','" + SqlTxt(Correo) + "','" + SqlTxt(Calle) + "','" + NroCalle + "','',''," +
                        idLocalidad + "," + idCargo + ",'" + FechaNacimiento.ToString("yyyyMMdd") + "')";
                    idPersona = InsertarYObtenerId(ejecutar, sqlPersonal);
                    if (idPersona <= 0)
                    {
                        throw new InvalidOperationException(Idioma.Texto("Msg_SinIdPersona"));
                    }
                }

                if (ExisteUsuarioPorPersona(idPersona))
                {
                    throw new InvalidOperationException(Idioma.Texto("Msg_PersonaConUsuario"));
                }

                string fechaAlta = DateTime.Today.ToString("yyyyMMdd");
                string sqlUsuario = "INSERT INTO Usuarios " +
                    "([Usuario], [Password], [IdPersona], [FechaAlta], [CambiaCada], [UsuarioDesactivado]) " +
                    "VALUES ('" + SqlTxt(Usuario.Trim()) + "','" + PasswordHash + "'," + idPersona +
                    ",'" + fechaAlta + "',90,0)";
                int idUsuario = InsertarYObtenerId(ejecutar, sqlUsuario);
                if (idUsuario <= 0)
                {
                    throw new InvalidOperationException(Idioma.Texto("Msg_SinIdUsuario"));
                }

                // El digito verificador de Usuarios incluye al usuario recien creado.
                new Loguin.CD_Seguridad().RecalcularDigitos();

                if (IdGrupo > 0)
                {
                    ejecutar.EjecucionDirecta(
                        "INSERT INTO UsuariosGrupos (IdUsuario, IdGrupo) VALUES (" + idUsuario + ", " + IdGrupo + ")");
                }

                return idUsuario;
            }
            catch
            {
                if (personalNuevo && idPersona > 0)
                {
                    try
                    {
                        ejecutar.EjecucionDirecta("DELETE FROM Personal WHERE IdPersona = " + idPersona);
                    }
                    catch
                    {
                    }
                }
                throw;
            }
        }

        // Ejecuta el INSERT y devuelve el Id que genero ESA misma sentencia.
        // (SCOPE_IDENTITY es seguro con varios usuarios a la vez; MAX(Id) no lo era.)
        private static int InsertarYObtenerId(clsEjecutarComando ejecutar, string sqlInsert)
        {
            object nuevoId = ejecutar.EjecutarEscalar(sqlInsert + "; SELECT CAST(SCOPE_IDENTITY() AS INT)");
            if (nuevoId == null || nuevoId == DBNull.Value)
            {
                return 0;
            }
            return Convert.ToInt32(nuevoId);
        }
    }
}
