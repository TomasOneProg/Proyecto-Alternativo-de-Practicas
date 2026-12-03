using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaAccesoDatos.Loguin
{
    /// <summary>CD_BloqueoUser: reúne las operaciones de BloqueoUser y conecta el resto del sistema con los datos almacenados en SQL Server.</summary>
    public class CD_BloqueoUser
    {

        clsEjecutarComando Ejecutar = new clsEjecutarComando();
        // Implementa la operación BloquearUser dentro de la capa de acceso a datos y procesa los parámetros recibidos.
        public void BloquearUser(string User)
        {
            string SSql = "UPDATE Usuarios SET Usuarios.UsuarioDesactivado = 1 WHERE Usuarios.Usuario ='" + (User ?? "").Replace("'", "''") + "'";
            Ejecutar.EjecucionDirecta(SSql);
            new CD_Seguridad().RecalcularDigitos();
        }
    }
}
