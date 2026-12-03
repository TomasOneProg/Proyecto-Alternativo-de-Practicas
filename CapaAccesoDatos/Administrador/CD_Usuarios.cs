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
    /// <summary>CD_Usuarios: concentra las consultas y operaciones de persistencia de Usuarios y comunica la aplicación con SQL Server.</summary>
    public class CD_Usuarios
    {


        #region ATRIBUTOS
        private int idUsuario;
        private string usuario;
        private string password;
        private int idPersona;
        private DateTime fechaAlta;// modificar tipo
        private DateTime fechaBaja;// modificar tipo
        private int cambiaCada;
        private DateTime fechaUltimoCambio;// modificar tipo
        private bool usuarioDesactivado;
        private DateTime fechaDesactivacion;// modificar tipo
        #endregion

        #region PROPERTIES

        public int IdUsuario
        { get; set; }

        public string Usuario
        { get; set; }

        public string Password
        { get; set; }

        public int IdPersona
        { get; set; }

        public DateTime FechaAlta
        { get; set; }

        public DateTime FechaBaja
        { get; set; }

        public int CambiaCada
        { get; set; }

        public DateTime UltimoCambio
        { get; set; }

        public bool UsuarioDesactivado
        { get; set; }

        public DateTime FechaDesativacion
        { get; set; }

        #endregion

        #region METODOS

        // Consulta la información necesaria y la devuelve al componente que la solicita a través de la capa de acceso a datos.
        public DataTable Mostrar()
        {
             string sSql;
             sSql = "Select * from Usuarios ";
             clsEjecutarComando Ejecutar = new clsEjecutarComando();
             return Ejecutar.Ejecutar(sSql);  
            
        }

          
        // Registra la información recibida y coordina su persistencia en la capa de acceso a datos.
        public void InsertarUsuario()
        {
            string sSql = "INSERT INTO Usuarios " +
               "(Usuario, Password, IdPersona, FechaAlta, FechaBaja, CambiaCada, FechaUltimoCambio, UsuarioDesactivado, FechaDesactivacion) " +
                "values" +
                " ('" + usuario + "','" + password + "'," + idPersona + "," + fechaAlta +
                ",'" +fechaBaja + "','" + cambiaCada + "','" + fechaUltimoCambio + "','" + usuarioDesactivado +
                "','" + fechaDesactivacion + ")";
            clsEjecutarComando Ejecutar = new clsEjecutarComando();
            Ejecutar.Ejecutar(sSql);
        }

        
        // Actualiza los datos o el estado indicado y mantiene sincronizada la información relacionada.
        public void ModificarUsuario()
        {
            string sSql = "UPDATE Usuarios set " +
                "Usuario='" + usuario + "', Password='" + password  + "', IdPersona =" + idPersona  +
                ", FechaAlta = " + fechaAlta  + ", FechaBaja = '" + fechaBaja + "', CambiaCada = '" + cambiaCada  +
                "', FechaUltimoCambio = '" + fechaUltimoCambio + "', UsuarioDesactivado = '" + usuarioDesactivado + "', FechaDesactivacion = '" + FechaDesativacion +
                " WHERE IdPersona =" + idUsuario;
            clsEjecutarComando Ejecutar = new clsEjecutarComando();
            Ejecutar.Ejecutar(sSql);
        }

        // Implementa la operación EliminarUsuario dentro de la capa de acceso a datos y procesa los parámetros recibidos para los componentes que la utilizan.
        public void EliminarUsuario()
        {
            string sSql = "DELETE FROM Usuarios WHERE IdUsuario =" + idUsuario;
            clsEjecutarComando Ejecutar = new clsEjecutarComando();
            Ejecutar.Ejecutar(sSql);
        }
        
        #endregion
    }
}
