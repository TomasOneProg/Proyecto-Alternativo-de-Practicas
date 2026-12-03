using System;
using System.Data;
using System.Globalization;
using CapaAccesoDatos;
using CapaComun;

namespace CapaAccesoDatos.Compras
{
    /// <summary>CD_Stock: reúne las operaciones de Stock y conecta el resto del sistema con los datos almacenados en SQL Server.</summary>
    public class CD_Stock
    {
        #region PROPERTIES
        public int IdStock { get; set; }
        public int IdProducto { get; set; }
        public string NumeroLote { get; set; }
        public decimal Cantidad { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public decimal Precio { get; set; }
        public int StockMinimo { get; set; }
        public int StockMaximo { get; set; }
        /// <summary>Proveedor del lote (0 = sin proveedor).</summary>
        public int IdProveedor { get; set; }

        // Implementa la operación Proveedor dentro de la capa de acceso a datos y procesa los parámetros recibidos.
        private string Proveedor()
        {
            return IdProveedor > 0 ? IdProveedor.ToString() : "NULL";
        }
        #endregion

        #region METODOS
        // Consulta o carga la información necesaria y la devuelve al componente que la solicita desde la capa de acceso a datos.
        public DataTable Mostrar()
        {
            string sSql = "SELECT * FROM Stock ORDER BY IdStock";
            clsEjecutarComando Ejecutar = new clsEjecutarComando();
            return Ejecutar.Ejecutar(sSql);
        }

        // Cada cambio de stock deja un movimiento (trazabilidad). Todo va en una transaccion.
        public void InsertarStock()
        {
            string sSql = "SET XACT_ABORT ON; BEGIN TRAN; " +
                "INSERT INTO Stock (IdProducto, NumeroLote, Cantidad, FechaVencimiento, Precio, StockMinimo, StockMaximo, IdProveedor) VALUES (" +
                IdProducto + ",'" + T(NumeroLote) + "'," + Num(Cantidad) + ",'" + Fecha() + "'," + Num(Precio) + "," +
                StockMinimo + "," + StockMaximo + "," + Proveedor() + "); " +
                "DECLARE @id INT = SCOPE_IDENTITY(); " +
                "INSERT INTO MovimientoStock (Tipo, IdStock, IdProducto, NumeroLote, Cantidad, CantidadResultante, IdUsuario, Detalle) VALUES (" +
                "N'Ingreso', @id, " + IdProducto + ",'" + T(NumeroLote) + "'," + Num(Cantidad) + "," + Num(Cantidad) + "," +
                UserCache.IdUsuario + ", N'Alta de lote'); " +
                "COMMIT;";
            clsEjecutarComando Ejecutar = new clsEjecutarComando();
            Ejecutar.EjecucionDirecta(sSql);
        }

        // Actualiza los datos o el estado indicado y mantiene sincronizada la información relacionada.
        public void ModificarStock()
        {
            string sSql = "SET XACT_ABORT ON; BEGIN TRAN; " +
                "DECLARE @ant DECIMAL(18,3) = (SELECT Cantidad FROM Stock WITH (UPDLOCK) WHERE IdStock=" + IdStock + "); " +
                "UPDATE Stock SET " +
                "IdProducto=" + IdProducto + ", NumeroLote='" + T(NumeroLote) + "', Cantidad=" + Num(Cantidad) +
                ", FechaVencimiento='" + Fecha() + "', Precio=" + Num(Precio) +
                ", StockMinimo=" + StockMinimo + ", StockMaximo=" + StockMaximo + ", IdProveedor=" + Proveedor() + " " +
                "WHERE IdStock=" + IdStock + "; " +
                "IF @ant IS NOT NULL AND @ant <> " + Num(Cantidad) + " " +
                "INSERT INTO MovimientoStock (Tipo, IdStock, IdProducto, NumeroLote, Cantidad, CantidadResultante, IdUsuario, Detalle) VALUES (" +
                "N'Ajuste', " + IdStock + ", " + IdProducto + ",'" + T(NumeroLote) + "'," + Num(Cantidad) + " - @ant," + Num(Cantidad) + "," +
                UserCache.IdUsuario + ", N'Modificacion manual del lote'); " +
                "COMMIT;";
            clsEjecutarComando Ejecutar = new clsEjecutarComando();
            Ejecutar.EjecucionDirecta(sSql);
        }

        // Implementa la operación EliminarStock dentro de la capa de acceso a datos y procesa los parámetros recibidos.
        public void EliminarStock()
        {
            string sSql = "SET XACT_ABORT ON; BEGIN TRAN; " +
                "INSERT INTO MovimientoStock (Tipo, IdStock, IdProducto, NumeroLote, Cantidad, CantidadResultante, IdUsuario, Detalle) " +
                "SELECT N'Baja', IdStock, IdProducto, NumeroLote, -Cantidad, 0, " + UserCache.IdUsuario + ", N'Baja del lote' " +
                "FROM Stock WHERE IdStock=" + IdStock + " AND Cantidad > 0; " +
                "DELETE FROM Stock WHERE IdStock=" + IdStock + "; " +
                "COMMIT;";
            clsEjecutarComando Ejecutar = new clsEjecutarComando();
            Ejecutar.EjecucionDirecta(sSql);
        }

        /// <summary>Lotes con existencia igual o menor al minimo configurado (alerta de stock bajo).</summary>
        public DataTable LotesBajoMinimo()
        {
            string sSql = "SELECT s.IdStock, p.Nombre AS Producto, s.NumeroLote, s.Cantidad, s.StockMinimo " +
                "FROM Stock s INNER JOIN Producto p ON p.IdProducto = s.IdProducto " +
                "WHERE s.StockMinimo > 0 AND s.Cantidad <= s.StockMinimo AND p.Activo = 1 ORDER BY p.Nombre";
            clsEjecutarComando Ejecutar = new clsEjecutarComando();
            return Ejecutar.Ejecutar(sSql);
        }

        /// <summary>Historial de movimientos de un producto (todos si idProducto es 0).</summary>
        public DataTable Historial(int idProducto)
        {
            string sSql = "SELECT m.Fecha, p.Nombre AS Producto, m.NumeroLote AS Lote, m.Tipo, m.Cantidad, " +
                "m.CantidadResultante AS Resultante, ISNULL(u.Usuario, '') AS Usuario, " +
                "ISNULL(CAST(m.IdPedido AS NVARCHAR(20)), '') AS Pedido, ISNULL(m.Detalle, '') AS Detalle " +
                "FROM MovimientoStock m INNER JOIN Producto p ON p.IdProducto = m.IdProducto " +
                "LEFT JOIN Usuarios u ON u.IdUsuario = m.IdUsuario " +
                (idProducto > 0 ? "WHERE m.IdProducto = " + idProducto + " " : "") +
                "ORDER BY m.Fecha DESC, m.IdMovimiento DESC";
            clsEjecutarComando Ejecutar = new clsEjecutarComando();
            return Ejecutar.Ejecutar(sSql);
        }

        // Escapa las comillas simples de los textos que van dentro de la consulta.
        private string T(string valor)
        {
            return (valor ?? "").Replace("'", "''");
        }

        // Formato de fecha no ambiguo para SQL Server (yyyyMMdd)
        private string Fecha()
        {
            return FechaVencimiento.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
        }

        // Numero con punto decimal, independiente de la cultura/idioma activo
        private string Num(decimal valor)
        {
            return valor.ToString(CultureInfo.InvariantCulture);
        }
        #endregion
    }
}
