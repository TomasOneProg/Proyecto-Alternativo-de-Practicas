using CapaComun;
using System;
using System.Data;
using CapaAccesoDatos.Compras;

namespace CapaLogicaNegocio.Compras
{
    /// <summary>CN_Stock: implementa las reglas de negocio de Stock y conecta la interfaz con la capa de acceso a datos.</summary>
    public class CN_Stock
    {
        private CD_Stock stock = new CD_Stock();

        #region PROPERTIES
        public int IdStock { get; set; }
        public int IdProducto { get; set; }
        public string NumeroLote { get; set; }
        public decimal Cantidad { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public decimal Precio { get; set; }
        public int StockMinimo { get; set; }
        public int StockMaximo { get; set; }
        public int IdProveedor { get; set; }
        #endregion

        #region METODOS
        // Obtiene la información necesaria mediante la capa de acceso a datos y la prepara para el componente que la consume.
        public DataTable MostrarStock()
        {
            return stock.Mostrar();
        }

        // Valida y coordina el registro de la información mediante la capa de acceso a datos.
        public void InsertarStock()
        {
            Validar();
            PasarDatos();
            stock.InsertarStock();
        }

        // Aplica la actualización solicitada y delega su persistencia a la capa de acceso a datos.
        public void ModificarStock()
        {
            Validar();
            PasarDatos();
            stock.ModificarStock();
        }

        // Coordina la operación EliminarStock y procesa los parámetros recibidos para los componentes de la aplicación.
        public void EliminarStock()
        {
            stock.IdStock = IdStock;
            stock.EliminarStock();
        }

        /// <summary>Lotes cuya existencia llego al minimo configurado (alerta de stock bajo).</summary>
        public DataTable LotesBajoMinimo()
        {
            return stock.LotesBajoMinimo();
        }

        /// <summary>Historial de movimientos (trazabilidad) de un producto; 0 trae todos.</summary>
        public DataTable Historial(int idProducto)
        {
            return stock.Historial(idProducto);
        }

        // El maximo, si se configura, no puede ser menor que el minimo.
        private void Validar()
        {
            if (StockMinimo < 0 || StockMaximo < 0)
            {
                throw new InvalidOperationException(Idioma.Texto("Msg_StockNegativo"));
            }
            if (StockMaximo > 0 && StockMaximo < StockMinimo)
            {
                throw new InvalidOperationException(Idioma.Texto("Msg_StockMaxMenor"));
            }
        }

        // Coordina la operación PasarDatos y procesa los parámetros recibidos para los componentes de la aplicación.
        private void PasarDatos()
        {
            stock.IdStock = IdStock;
            stock.IdProducto = IdProducto;
            stock.NumeroLote = NumeroLote;
            stock.Cantidad = Cantidad;
            stock.FechaVencimiento = FechaVencimiento;
            stock.Precio = Precio;
            stock.StockMinimo = StockMinimo;
            stock.StockMaximo = StockMaximo;
            stock.IdProveedor = IdProveedor;
        }
        #endregion
    }
}
