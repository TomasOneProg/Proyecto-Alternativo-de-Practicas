using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CapaComun;
using CapaAccesoDatos;
using CapaAccesoDatos.Administrador;

namespace CapaAccesoDatos.Administrador
{
    /// <summary>CD_Provincias: concentra las consultas y operaciones de persistencia relacionadas con Provincias en la base de datos.</summary>
    public class CD_Provincias
    {


        #region ATRIBUTOS
        private string provincia;
        private int idprovincia;
        #endregion

        #region PROPERTIES

        public string Provincia
        {
            get => provincia; 
            set {provincia = value;}
        }

        public int IdProvincia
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
             sSql = "Select * from Provincias ";
             clsEjecutarComando Ejecutar = new clsEjecutarComando();
             return Ejecutar.Ejecutar(sSql);

        }
        
            // Registra la información recibida y coordina su persistencia en la capa de acceso a datos.
            public void InsertarProvincia()
        {
            string sSql = "INSERT INTO Provincias " +
                "(Provincia)" +
                "values" +
                " ('" +provincia + "')";
            clsEjecutarComando Ejecutar = new clsEjecutarComando();
            Ejecutar.Ejecutar(sSql);
        }

        // Actualiza los datos o el estado indicado y mantiene la información sincronizada con los componentes relacionados.
        public void ModificarProvincia()
        {
            string sSql = "UPDATE Provincias set " +
                " Provincia = '" + provincia + "'" +
                " WHERE IdProvincia =" + idprovincia;
            clsEjecutarComando Ejecutar = new clsEjecutarComando();
            Ejecutar.Ejecutar(sSql);
        }

        // Implementa la operación EliminarProvincia dentro de la capa de acceso a datos y procesa los parámetros recibidos para los componentes que la utilizan.
        public void EliminarProvincia()
        {
            string sSql = "DELETE FROM Provincias WHERE IdProvincia =" + idprovincia;
            clsEjecutarComando Ejecutar = new clsEjecutarComando();
            Ejecutar.Ejecutar(sSql);
        }

        #endregion
    }
}
