using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaComun;
using CapaAccesoDatos;
using CapaAccesoDatos.Loguin;

namespace CapaLogicaNegocio.Loguin
{
    /// <summary>CL_clsCambioPass: implementa las reglas de negocio de clsCambioPass y conecta la interfaz con la capa de acceso a datos.</summary>
    public class CL_clsCambioPass
    {
        clsConectarUsuario VerificaPass = new clsConectarUsuario();
        

        private bool existe;
        // Coordina la operación CambioPass y procesa los parámetros recibidos para los componentes de la aplicación.
        public bool CambioPass(string Usuario, string passVieja, string PassNueva, string PassNueva1)
        {

            existe = VerificaPass.Login(Usuario, clsSeguridad.SHA256(passVieja));
            if (existe)
            {
                if (PassNueva == PassNueva1)
                {
                    CD_ModificaPass MP = new CD_ModificaPass();
                    MP.ModificaPass(IdUser: UserCache.IdUsuario, Pass: clsSeguridad.SHA256(PassNueva));
                    UserCache.DebeCambiarPassword = false;
                    new CL_clsBitacora("Cambio de contraseña", "El usuario " + UserCache.Usuario + " cambió su contraseña", "frmCambioPassword");
                }
                else
                {
                    throw new Exception(Idioma.Texto("Msg_PassNoCoinciden"));
                }
            }
            else
            {
                throw new Exception(Idioma.Texto("Msg_PassIncorrecta"));
            }
            return true;
        }

    }
}
        
        