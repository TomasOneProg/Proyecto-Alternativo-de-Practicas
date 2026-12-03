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
    /// <summary>CL_clsLogicaBloqueoUser: implementa las reglas de negocio de clsLogicaBloqueoUser y conecta la interfaz con la capa de acceso a datos.</summary>
    public class CL_clsLogicaBloqueoUser
    {
        CD_BloqueoUser bloqueo = new CD_BloqueoUser();

        // Coordina la operación BlokUser y procesa los parámetros recibidos para los componentes de la aplicación.
        public string BlokUser(string User)
        {
            // ----------------------------------
  
            bool encontrado = false;
            int lista = clsVerificCache.ListVerifCache.Count;
            string result = "";
            
            for (int i = 0; i < lista; i++)
                {
                    // Los intentos fallidos se cuentan en memoria (una lista de usuario + intentos) mientras la aplicacion esta abierta.
                    // Ojo: Contains busca coincidencia parcial; con usuarios de nombres parecidos habria que comparar por igualdad exacta.
                    if (clsVerificCache.ListVerifCache[i].Usuario.Contains(User))
                    {
                        encontrado = true;
                        clsVerificCache.ListVerifCache[i].intentos++; //suma 1
                        result = Idioma.Texto("Msg_PasswordErronea");

                        // Al tercer intento fallido se desactiva el usuario en la base; solo un administrador puede reactivarlo.
                        if(clsVerificCache.ListVerifCache[i].intentos == 3)
                        {
                            //Bloquear usuario [Usuario.UsuarioDesactivado = true]
                            bloqueo.BloquearUser(User);
                            //Registra Bloqueo en Bitacora
                            CL_clsBitacora Guardar = new CL_clsBitacora("Ingreso al Sistema", "Usuario Bloqueado", "frmLoguin");
                            // Mensaje de Usuario bloqueado
                            result = Idioma.Texto("Msg_IntentosExcedidos");
                        }
                    
                    
                    }
                }
                
                if (encontrado == false)
                {
                    clsVerificCache.ListVerifCache.Add(new ElementVerificCache()
                    {
                        Usuario = User,
                        intentos = 1
                    });
                result = Idioma.Texto("Msg_PasswordErronea");
                // Mensaje de Inicio erroneo


                
            }
            return result;
            // --------------------------------------
        }



    }


    /// <summary>CL_clsLogicaBloqueoUser: implementa las reglas de negocio de clsLogicaBloqueoUser y conecta la interfaz con la capa de acceso a datos.</summary>
    public class clsUser
    {
        public string User { get; set; }
    }

    
}
        
        