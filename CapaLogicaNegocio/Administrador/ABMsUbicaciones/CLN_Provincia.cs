using CapaAccesoDatos.Administrador;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaAccesoDatos;
using CapaAccesoDatos.Administrador;

namespace CapaLogicaNegocio.Administrador.ABMsUbicaciones
{
    /// <summary>CLN_Provincia: aplica las reglas de negocio de Provincia y coordina las solicitudes de la interfaz con la capa de acceso a datos.</summary>
    public class CLN_Provincia
    {
        private CD_Provincias provincias = new CD_Provincias();

        #region ATRIBUTOS
        private string provincia;
        private int idprovincia;
        #endregion

        #region PROPERTIES

        public string Provincia
        {
            get => provincia;
            set { provincia = value; }
        }

        public int IdProvincia
        {
            get => idprovincia;
            set { idprovincia = value; }
        }
        #endregion

        #region METODOS

        // Obtiene la información solicitada mediante la capa de acceso a datos y la prepara para el componente que la consume.
        public DataTable MostrarProvincia()
        {
            DataTable tabla = new DataTable();
            PasarDatos();
            tabla = provincias.Mostrar();
            return tabla;
        }

        // Valida y coordina el registro de la información mediante la capa de acceso a datos.
        public void InsertarProvincia()
        {
            PasarDatos();
            provincias.InsertarProvincia();
        }

        // Aplica la actualización solicitada y delega su persistencia a la capa de acceso a datos.
        public void ModificarProvincia()
        {
            PasarDatos();
            provincias.ModificarProvincia();
        }

        // Coordina la operación EliminarProvincia y procesa los parámetros recibidos para los componentes de la aplicación.
        public void EliminarProvincia()
        {
            provincias.IdProvincia = idprovincia;
            provincias.EliminarProvincia();
        }

        // Coordina la operación PasarDatos y procesa los parámetros recibidos para los componentes de la aplicación.
        public void PasarDatos()
        {
            provincias.Provincia = this.provincia;
            provincias.IdProvincia = Convert.ToInt32(this.idprovincia);
        }

        #endregion
    }
}
