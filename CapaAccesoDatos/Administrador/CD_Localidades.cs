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
    /// <summary>CD_Localidades: concentra las consultas y operaciones de persistencia relacionadas con Localidades en la base de datos.</summary>
    public class CD_Localidades
    {

        #region ATRIBUTOS
        private int idpartido;
        private int cp;
        private string localidades;
        private int idlocalidad;
        #endregion

        #region PROPERTIES

        public int idLocalidad
        {
            get => idlocalidad;
            set { idlocalidad = value; }
        }

        public string Localidades 
        {
            get => localidades; 
            set {localidades = value;}
        }

        public int CP
        {
            get => cp;
            set {cp = value;}
        }

        public int idPartido
        {
            get => idpartido; 
            set {idpartido = value;}
        }
        #endregion

        #region METODOS

        // Consulta la información necesaria y la devuelve al componente que la solicita mediante la capa de acceso a datos.
        public DataTable Mostrar()
        {
             string sSql;
             sSql = "Select * from Localidades ";
             clsEjecutarComando Ejecutar = new clsEjecutarComando();
             return Ejecutar.Ejecutar(sSql);  
            
        }

            // Registra la información recibida y coordina su persistencia en la capa de acceso a datos.
            public void InsertarPersona()
        {
            string sSql = "INSERT INTO Localidades " +
               "(Localidades, CP, idPartido) " +
                "values" +
                " ('" + localidades + "'," + cp + "," + idpartido +
                ")";
            clsEjecutarComando Ejecutar = new clsEjecutarComando();
            Ejecutar.Ejecutar(sSql);
        }

        // Actualiza los datos o el estado indicado y mantiene la información sincronizada con los componentes relacionados.
        public void ModificarPersona()
        {
            string sSql = "UPDATE Localidades set " +
                "Localidades='" + localidades + "', CP =" + cp +
                ", idPartido = " + idpartido +
                " WHERE idLocalidad =" + idlocalidad;
            clsEjecutarComando Ejecutar = new clsEjecutarComando();
            Ejecutar.Ejecutar(sSql);
        }

        // Implementa la operación EliminarPersona dentro de la capa de acceso a datos y procesa los parámetros recibidos para los componentes que la utilizan.
        public void EliminarPersona()
        {
            string sSql = "DELETE FROM Localidades WHERE idLocalidad =" + idlocalidad;
            clsEjecutarComando Ejecutar = new clsEjecutarComando();
            Ejecutar.Ejecutar(sSql);
        }
        
        #endregion
    }
}
