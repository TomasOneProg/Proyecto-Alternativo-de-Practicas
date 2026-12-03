using System;
using System.Data;
using System.Text.RegularExpressions;
using CapaComun;
using CapaAccesoDatos.Compras;

namespace CapaLogicaNegocio.Compras
{
    /// <summary>CN_Producto: implementa las reglas de negocio de Producto y conecta la interfaz con la capa de acceso a datos.</summary>
    public class CN_Producto
    {
        private CD_Producto producto = new CD_Producto();

        #region PROPERTIES
        public int IdProducto { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Marca { get; set; }
        public string Categoria { get; set; }
        public string Medida { get; set; }
        public int IdProveedor { get; set; }
        #endregion

        #region METODOS
        // Obtiene la información necesaria mediante la capa de acceso a datos y la prepara para el componente que la consume.
        public DataTable MostrarProducto()
        {
            return producto.Mostrar();
        }

        // Nombre, marca y categoria: solo letras, numeros y signos comunes. No se repite el mismo producto.
        private static readonly Regex TextoPermitido = new Regex(@"^[\p{L}\p{N} .,'\-/()&%+°]+$", RegexOptions.Compiled);

        // Comprueba las reglas y condiciones necesarias para permitir o rechazar la operación.
        private void Validar()
        {
            foreach (string valor in new[] { Nombre, Marca, Categoria })
            {
                if (!string.IsNullOrWhiteSpace(valor) && !TextoPermitido.IsMatch(valor.Trim()))
                {
                    throw new InvalidOperationException(Idioma.Texto("Msg_CaracteresInvalidos"));
                }
            }
            PasarDatos();
            if (producto.Duplicado())
            {
                throw new InvalidOperationException(Idioma.Texto("Msg_ProductoDuplicado"));
            }
        }

        // Valida y coordina el registro de la información mediante la capa de acceso a datos.
        public void InsertarProducto()
        {
            IdProducto = 0;
            Validar();
            PasarDatos();
            producto.InsertarProducto();
        }

        // Aplica la actualización solicitada y delega su persistencia a la capa de acceso a datos.
        public void ModificarProducto()
        {
            Validar();
            PasarDatos();
            producto.ModificarProducto();
        }

        // Coordina la operación EliminarProducto y procesa los parámetros recibidos para los componentes de la aplicación.
        public void EliminarProducto()
        {
            producto.IdProducto = IdProducto;
            producto.EliminarProducto();
        }

        // Coordina la operación PasarDatos y procesa los parámetros recibidos para los componentes de la aplicación.
        private void PasarDatos()
        {
            producto.IdProducto = IdProducto;
            producto.Nombre = Nombre;
            producto.Descripcion = Descripcion;
            producto.Marca = Marca;
            producto.Categoria = Categoria;
            producto.Medida = Medida;
            producto.IdProveedor = IdProveedor;
        }
        #endregion
    }
}
