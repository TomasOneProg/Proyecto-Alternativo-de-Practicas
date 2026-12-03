using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CapaComun;
using CapaAccesoDatos;

namespace CapaAccesoDatos.Administrador
{
    /// <summary>CD_Partidos: concentra las consultas y operaciones de persistencia relacionadas con Partidos en la base de datos.</summary>
    public class CD_Partidos
    {

        #region ATRIBUTOS
        private int idpartido;
        private string partido;
        private int idprovincia;
        #endregion

        #region PROPERTIES

        public int idPartido
        {
            get => idpartido;
            set { idpartido = value; }
        }

        public string Partido
        {
            get => partido; 
            set {partido = value;}
        }

        public int idProvincia
        {
            get => idprovincia;
            set {idprovincia = value;}
        }
        #endregion

        #region METODOS

        // Consulta la información necesaria y la devuelve al componente que la solicita mediante la capa de acceso a datos.
        public DataTable Mostrar()
        {
             string sSql;
             sSql = "Select * from Partidos ";
             clsEjecutarComando Ejecutar = new clsEjecutarComando();
             return Ejecutar.Ejecutar(sSql);  
            
        }

            // Registra la información recibida y coordina su persistencia en la capa de acceso a datos.
            public void InsertarPersona()
        {
            string sSql = "INSERT INTO Partidos " +
               "(Partido, IdProvincia ) " +
                "values" +
                " ('" + partido + "'," + idprovincia + ")";
            clsEjecutarComando Ejecutar = new clsEjecutarComando();
            Ejecutar.Ejecutar(sSql);
        }

        // Actualiza los datos o el estado indicado y mantiene la información sincronizada con los componentes relacionados.
        public void ModificarPersona()
        {
            string sSql = "UPDATE Partidos set " +
                "Partido='" + partido + "', IdProvincia = " + idprovincia +
                " WHERE IdPartido =" + idpartido;
            clsEjecutarComando Ejecutar = new clsEjecutarComando();
            Ejecutar.Ejecutar(sSql);
        }

        // Implementa la operación EliminarPersona dentro de la capa de acceso a datos y procesa los parámetros recibidos para los componentes que la utilizan.
        public void EliminarPersona()
        {
            string sSql = "DELETE FROM Partidos WHERE IdPartido =" + idpartido;
            clsEjecutarComando Ejecutar = new clsEjecutarComando();
            Ejecutar.Ejecutar(sSql);
        }
        
        #endregion
    }
}
