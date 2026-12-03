using System;
using System.Data;
using CapaComun;
using CapaAccesoDatos.Compras;

namespace CapaLogicaNegocio.Compras
{
    /// <summary>CN_Proveedor: implementa las reglas de negocio de Proveedor y conecta la interfaz con la capa de acceso a datos.</summary>
    public class CN_Proveedor
    {
        private CD_Proveedor proveedor = new CD_Proveedor();

        #region PROPERTIES
        public int IdProveedor { get; set; }
        public string Nombre { get; set; }
        public string RazonSocial { get; set; }
        public string Categoria { get; set; }
        public string CUIT { get; set; }
        public string CertificadoAfip { get; set; }
        public string Direccion { get; set; }
        public string Email { get; set; }
        public string Telefono { get; set; }
        #endregion

        #region METODOS
        // Obtiene la información necesaria mediante la capa de acceso a datos y la prepara para el componente que la consume.
        public DataTable MostrarProveedor()
        {
            return proveedor.Mostrar();
        }

        // CUIT valido (digito verificador) y sin duplicados: lo que el sistema puede controlar de las "normas legales".
        private void Validar()
        {
            if (!ValidadorCuit.EsValido(CUIT))
            {
                throw new InvalidOperationException(Idioma.Texto("Msg_CuitInvalido"));
            }
            switch (proveedor.Duplicado(CUIT, Nombre, IdProveedor))
            {
                case 1:
                    throw new InvalidOperationException(Idioma.Texto("Msg_ProveedorCuitDuplicado"));
                case 2:
                    throw new InvalidOperationException(Idioma.Texto("Msg_ProveedorNombreDuplicado"));
            }
        }

        // Valida y coordina el registro de la información mediante la capa de acceso a datos.
        public void InsertarProveedor()
        {
            IdProveedor = 0;
            Validar();
            PasarDatos();
            proveedor.InsertarProveedor();
        }

        // Aplica la actualización solicitada y delega su persistencia a la capa de acceso a datos.
        public void ModificarProveedor()
        {
            Validar();
            PasarDatos();
            proveedor.ModificarProveedor();
        }

        // Coordina la operación EliminarProveedor y procesa los parámetros recibidos para los componentes de la aplicación.
        public void EliminarProveedor()
        {
            proveedor.IdProveedor = IdProveedor;
            proveedor.EliminarProveedor();
        }

        // Coordina la operación PasarDatos y procesa los parámetros recibidos para los componentes de la aplicación.
        private void PasarDatos()
        {
            proveedor.IdProveedor = IdProveedor;
            proveedor.Nombre = Nombre;
            proveedor.RazonSocial = RazonSocial;
            proveedor.Categoria = Categoria;
            proveedor.CUIT = CUIT;
            proveedor.CertificadoAfip = CertificadoAfip;
            proveedor.Direccion = Direccion;
            proveedor.Email = Email;
            proveedor.Telefono = Telefono;
        }
        #endregion
    }
}
