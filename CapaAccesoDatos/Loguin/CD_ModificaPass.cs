using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaAccesoDatos.Loguin
{
    /// <summary>CD_ModificaPass: reúne las operaciones de ModificaPass y conecta el resto del sistema con los datos almacenados en SQL Server.</summary>
    public class CD_ModificaPass
    {
        
        clsEjecutarComando Ejecutar = new clsEjecutarComando();
        // Implementa la operación ModificaPass dentro de la capa de acceso a datos y procesa los parámetros recibidos.
        public void ModificaPass(int IdUser, String Pass )
        {
            string SSql = "UPDATE Usuarios SET Usuarios.Password ='" + (Pass ?? "").Replace("'", "''") + "', DebeCambiarPassword = 0, FechaUltimoCambio = CAST(GETDATE() AS DATE) WHERE Usuarios.IdUsuario =" + IdUser ;
            Ejecutar.EjecucionDirecta(SSql);
            new CD_Seguridad().RecalcularDigitos();
        }
        

    }
}
