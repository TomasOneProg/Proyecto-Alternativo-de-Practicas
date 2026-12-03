using CapaAccesoDatos.Administrador;
using CapaComun;

namespace CapaLogicaNegocio.Administrador
{
    /// <summary>CN_RegistroUsuario: aplica las reglas de negocio de RegistroUsuario y coordina las solicitudes de la interfaz con la capa de acceso a datos.</summary>
    public class CN_RegistroUsuario
    {
        private readonly CD_RegistroUsuario datos = new CD_RegistroUsuario();

        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public int IdTipoDoc { get; set; }
        public string Calle { get; set; }
        public int NroCalle { get; set; }
        public System.DateTime FechaNacimiento { get; set; }
        public int NroDoc { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }
        public int IdLocalidad { get; set; }
        public int IdCargo { get; set; }
        public string Usuario { get; set; }
        public string Password { get; set; }
        public int IdGrupo { get; set; }

        // Comprueba las reglas y condiciones necesarias para permitir o rechazar la operación.
        public bool ExisteUsuario(string nombreUsuario)
        {
            return datos.ExisteUsuario(nombreUsuario);
        }

        // Comprueba las reglas y condiciones necesarias para permitir o rechazar la operación.
        public bool ExisteDocumento(int idTipoDoc, int nroDoc)
        {
            return datos.ExisteDocumento(idTipoDoc, nroDoc);
        }

        // Obtiene la información solicitada mediante la capa de acceso a datos y la prepara para el componente que la consume.
        public int ObtenerIdPersonaPorDocumento(int idTipoDoc, int nroDoc)
        {
            return datos.ObtenerIdPersonaPorDocumento(idTipoDoc, nroDoc);
        }

        // Comprueba las reglas y condiciones necesarias para permitir o rechazar la operación.
        public bool ExisteUsuarioPorPersona(int idPersona)
        {
            return datos.ExisteUsuarioPorPersona(idPersona);
        }

        // Valida y coordina el registro de la información mediante la capa de acceso a datos.
        public int Registrar(int idPersonaExistente = 0)
        {
            datos.Apellido = Apellido;
            datos.Nombres = Nombres;
            datos.IdTipoDoc = IdTipoDoc;
            datos.Calle = Calle ?? "";
            datos.NroCalle = NroCalle;
            datos.FechaNacimiento = FechaNacimiento;
            datos.NroDoc = NroDoc;
            datos.Telefono = Telefono ?? "";
            datos.Correo = Correo ?? "";
            datos.IdLocalidad = IdLocalidad;
            datos.IdCargo = IdCargo;
            datos.Usuario = Usuario;
            datos.PasswordHash = clsSeguridad.SHA256(Password);
            datos.IdGrupo = IdGrupo;
            return datos.Registrar(idPersonaExistente);
        }
    }
}
