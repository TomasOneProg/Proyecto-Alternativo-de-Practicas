using CapaAccesoDatos.Administrador;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogicaNegocio.Administrador.ABMsUbicaciones
{
    /// <summary>CLN_Partido: aplica las reglas de negocio de Partido y coordina las solicitudes de la interfaz con la capa de acceso a datos.</summary>
    public class CLN_Partido
    {
        private CD_Partidos partido = new CD_Partidos();

        #region ATRIBUTOS
        private string provincia;
        private int idprovincia;
        #endregion

        #region PROPERTIES

        public string Partido
        {
            get => provincia;
            set { provincia = value; }
        }
        public string Provincia
        {
            get => provincia;
            set { provincia = value; }
        }

        public int IdPartido
        {
            get => idprovincia;
            set { idprovincia = value; }
        }
        #endregion

        #region METODOS

        // Obtiene la información solicitada mediante la capa de acceso a datos y la prepara para el componente que la consume.
        public DataTable MostrarPartido()
        {
            DataTable tabla = new DataTable();
            PasarDatos();
            tabla = partido.Mostrar();
            return tabla;
        }

        // Valida y coordina el registro de la información mediante la capa de acceso a datos.
        public void InsertarPartido()
        {
            PasarDatos();
            //partido.InsertarPartido();
        }

        // Aplica la actualización solicitada y delega su persistencia a la capa de acceso a datos.
        public void ModificarPartido()
        {
            PasarDatos();
            //partido.ModificarPartido();
        }

        // Coordina la operación EliminarPartido y procesa los parámetros recibidos para los componentes de la aplicación.
        public void EliminarPartido()
        {
            //partido.IdPartido = idpartido;
            //partido.EliminarPartido();
        }

        // Coordina la operación PasarDatos y procesa los parámetros recibidos para los componentes de la aplicación.
        public void PasarDatos()
        {
            //partido.Provincia = this.partido;
            //partido.IdPartido = Convert.ToInt32(this.idpartido);
        }
        #endregion
    }
}
