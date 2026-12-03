using CapaAccesoDatos.Administrador;

namespace CapaLogicaNegocio.Administrador
{
    /// <summary>Copia de respaldo de la base de datos.</summary>
    public class CN_Backup
    {
        private readonly CD_Backup backup = new CD_Backup();

        // Coordina la operación RutaPredeterminada y procesa los parámetros recibidos para los componentes de la aplicación.
        public string RutaPredeterminada()
        {
            return backup.RutaPredeterminada();
        }

        // Coordina la operación NombreBase y procesa los parámetros recibidos para los componentes de la aplicación.
        public string NombreBase()
        {
            return backup.NombreBase();
        }

        // Coordina la operación Respaldar y procesa los parámetros recibidos para los componentes de la aplicación.
        public void Respaldar(string rutaArchivo)
        {
            backup.Respaldar(rutaArchivo);
        }
    }
}
