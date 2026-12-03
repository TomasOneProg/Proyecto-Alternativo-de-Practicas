using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using CapaAccesoDatos;
using CapaComun;

namespace CapaAccesoDatos.Ventas
{
    /// <summary>
    /// Pedidos. El stock se valida al agregar/guardar y se descuenta al cobrar,
    /// tomando exclusivamente el primer lote de cada ingrediente. El cobro y sus movimientos
    /// se confirman juntos en una unica transaccion.
    /// </summary>
    public class CD_Pedido : clsConexion
    {
        public const string EstadoCancelado = "Cancelado";

        #region PROPERTIES
        public int IdPedido { get; set; }
        public string NombreCliente { get; set; }
        public string FormaPago { get; set; }
        public string InstruccionesEspeciales { get; set; }
        public string Estado { get; set; }
        public DateTime Fecha { get; set; }

        /// <summary>Salon, Barra o Delivery.</summary>
        public string Canal { get; set; }

        /// <summary>Mesa (solo para el salon).</summary>
        public string Mesa { get; set; }
        #endregion

        #region CONSULTAS
        // Consulta la información solicitada y la entrega al componente que utiliza esta clase.
        public DataTable Mostrar()
        {
            string sSql = "SELECT p.IdPedido, p.NombreCliente, p.IdMenu, p.Cantidad, p.FormaPago, " +
                "p.InstruccionesEspeciales, p.Estado, p.PrecioTotal, p.Fecha, ISNULL(u.Usuario, '') AS Empleado, " +
                "p.Canal, ISNULL(p.Mesa, '') AS Mesa " +
                "FROM Pedido p LEFT JOIN Usuarios u ON u.IdUsuario = p.IdUsuario ORDER BY p.IdPedido DESC";
            clsEjecutarComando Ejecutar = new clsEjecutarComando();
            return Ejecutar.Ejecutar(sSql);
        }

        // Implementa la operación Detalle y procesa los parámetros recibidos para los componentes que utilizan esta clase.
        public DataTable Detalle(int idPedido)
        {
            string sSql = "SELECT d.IdMenu, m.Nombre AS Platillo, d.Cantidad, d.PrecioUnitario " +
                "FROM PedidoDetalle d INNER JOIN Menu m ON m.IdMenu = d.IdMenu " +
                "WHERE d.IdPedido = " + idPedido + " ORDER BY d.IdDetalle";
            clsEjecutarComando Ejecutar = new clsEjecutarComando();
            return Ejecutar.Ejecutar(sSql);
        }

        /// <summary>Pedidos que estan en etapa de elaboracion (pendientes o en curso).</summary>
        public DataTable MostrarEnElaboracion()
        {
            string sSql = "SELECT p.IdPedido, p.NombreCliente AS Cliente, " +
                "ISNULL((SELECT STRING_AGG(CONCAT(d.Cantidad, N' x ', m.Nombre), N', ') " +
                "FROM PedidoDetalle d INNER JOIN Menu m ON m.IdMenu = d.IdMenu WHERE d.IdPedido = p.IdPedido), N'') AS Detalle, " +
                "p.Estado, p.Fecha, ISNULL(p.InstruccionesEspeciales, N'') AS Instrucciones " +
                "FROM Pedido p WHERE p.Estado IN (N'Pendiente', N'En curso') " +
                "ORDER BY CASE p.Estado WHEN N'En curso' THEN 0 ELSE 1 END, p.Fecha, p.IdPedido";
            clsEjecutarComando Ejecutar = new clsEjecutarComando();
            return Ejecutar.Ejecutar(sSql);
        }
        #endregion

        #region ALTA / MODIFICACION / BAJA
        /// <summary>Da de alta el pedido y guarda su detalle sin descontar stock.</summary>
        public int InsertarPedido(List<ItemPedido> items)
        {
            ValidarItems(items);
            if (string.Equals(Estado, "Cobrado", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("El estado Cobrado solo se asigna mediante el boton Cobrar.");
            using (SqlConnection cn = GetConexion())
            {
                cn.Open();
                using (SqlTransaction tx = cn.BeginTransaction())
                {
                    try
                    {
                        VerificarDisponibles(cn, tx, items, new List<ItemPedido>());
                        VerificarStock(cn, tx, items);
                        int id;
                        using (SqlCommand cmd = new SqlCommand(
                            "INSERT INTO Pedido (NombreCliente, IdMenu, Cantidad, FormaPago, InstruccionesEspeciales, Estado, PrecioTotal, Fecha, IdUsuario, Canal, Mesa) " +
                            "VALUES (@cli, @menu, @cant, @pago, @instr, @estado, @total, @fecha, @usr, @canal, @mesa); SELECT CAST(SCOPE_IDENTITY() AS INT);", cn, tx))
                        {
                            ParametrosPedido(cmd, items);
                            cmd.Parameters.AddWithValue("@usr", UserCache.IdUsuario > 0 ? (object)UserCache.IdUsuario : DBNull.Value);
                            id = (int)cmd.ExecuteScalar();
                        }
                        GuardarDetalle(cn, tx, id, items);
                        tx.Commit();
                        return id;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        /// <summary>Modifica el pedido sin mover stock; los ingredientes se descuentan al cobrar.</summary>
        public void ModificarPedido(List<ItemPedido> items)
        {
            ValidarItems(items);
            using (SqlConnection cn = GetConexion())
            {
                cn.Open();
                using (SqlTransaction tx = cn.BeginTransaction())
                {
                    try
                    {
                        string estadoActual = LeerEstado(cn, tx, IdPedido);
                        if (string.Equals(estadoActual, "Cobrado", StringComparison.OrdinalIgnoreCase))
                            throw new InvalidOperationException("No se puede modificar un pedido que ya fue cobrado.");
                        if (string.Equals(Estado, "Cobrado", StringComparison.OrdinalIgnoreCase))
                            throw new InvalidOperationException("El estado Cobrado solo se asigna mediante el boton Cobrar.");
                        List<ItemPedido> anteriores = LeerDetalle(cn, tx, IdPedido);
                        VerificarDisponibles(cn, tx, items, anteriores);
                        VerificarStock(cn, tx, items);
                        using (SqlCommand cmd = new SqlCommand(
                            "UPDATE Pedido SET NombreCliente=@cli, IdMenu=@menu, Cantidad=@cant, FormaPago=@pago, " +
                            "InstruccionesEspeciales=@instr, Estado=@estado, PrecioTotal=@total, Fecha=@fecha, Canal=@canal, Mesa=@mesa WHERE IdPedido=@id", cn, tx))
                        {
                            ParametrosPedido(cmd, items);
                            cmd.Parameters.AddWithValue("@id", IdPedido);
                            cmd.ExecuteNonQuery();
                        }
                        GuardarDetalle(cn, tx, IdPedido, items);
                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        /// <summary>Cambia el estado del pedido sin descontar ni reponer stock.</summary>
        public void CambiarEstado(int idPedido, string nuevoEstado)
        {
            using (SqlConnection cn = GetConexion())
            {
                cn.Open();
                using (SqlTransaction tx = cn.BeginTransaction())
                {
                    try
                    {
                        LeerEstado(cn, tx, idPedido);
                        using (SqlCommand cmd = new SqlCommand("UPDATE Pedido SET Estado=@e WHERE IdPedido=@id", cn, tx))
                        {
                            cmd.Parameters.AddWithValue("@e", nuevoEstado);
                            cmd.Parameters.AddWithValue("@id", idPedido);
                            cmd.ExecuteNonQuery();
                        }
                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        // Implementa la operación EliminarPedido y procesa los parámetros recibidos para los componentes que utilizan esta clase.
        public void EliminarPedido()
        {
            using (SqlConnection cn = GetConexion())
            {
                cn.Open();
                using (SqlCommand cmd = new SqlCommand("DELETE FROM Pedido WHERE IdPedido=@id", cn))
                {
                    cmd.Parameters.AddWithValue("@id", IdPedido);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Cobra el pedido y descuenta todos sus ingredientes en una unica transaccion.
        /// Si falla el stock o el cambio de estado, no se aplica ninguna modificacion.
        /// </summary>
        public void CobrarPedido(int idCaja)
        {
            using (SqlConnection cn = GetConexion())
            {
                cn.Open();
                using (SqlTransaction tx = cn.BeginTransaction())
                {
                    try
                    {
                        string estado = LeerEstado(cn, tx, IdPedido);
                        if (EsCancelado(estado) || string.Equals(estado, "Cobrado", StringComparison.OrdinalIgnoreCase))
                            throw new InvalidOperationException(Idioma.Texto("Msg_PedidoNoCobrable"));

                        List<ItemPedido> items = LeerDetalle(cn, tx, IdPedido);
                        ValidarItems(items);
                        Descontar(cn, tx, IdPedido, items);

                        using (SqlCommand cmd = new SqlCommand(
                            "UPDATE Pedido SET Estado=N'Cobrado', IdCaja=@caja, FechaCobro=SYSDATETIME() " +
                            "WHERE IdPedido=@id AND Estado NOT IN (N'Cancelado', N'Cobrado')", cn, tx))
                        {
                            cmd.Parameters.AddWithValue("@caja", idCaja);
                            cmd.Parameters.AddWithValue("@id", IdPedido);
                            if (cmd.ExecuteNonQuery() == 0)
                                throw new InvalidOperationException(Idioma.Texto("Msg_PedidoNoCobrable"));
                        }
                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        /// <summary>Estado actual del pedido (vacio si no existe).</summary>
        public string EstadoDe(int idPedido)
        {
            DataTable dt = new clsEjecutarComando().Ejecutar("SELECT Estado FROM Pedido WHERE IdPedido = " + idPedido);
            return dt.Rows.Count == 0 ? "" : Convert.ToString(dt.Rows[0][0]);
        }

        /// <summary>Datos de cabecera del pedido para el ticket.</summary>
        public DataRow Cabecera(int idPedido)
        {
            DataTable dt = new clsEjecutarComando().Ejecutar(
                "SELECT p.IdPedido, p.NombreCliente, p.Fecha, p.FormaPago, p.Estado, p.PrecioTotal, p.Canal, ISNULL(p.Mesa, N'') AS Mesa, " +
                "ISNULL(p.InstruccionesEspeciales, N'') AS Instrucciones, ISNULL(u.Usuario, N'') AS Empleado " +
                "FROM Pedido p LEFT JOIN Usuarios u ON u.IdUsuario = p.IdUsuario WHERE p.IdPedido = " + idPedido);
            return dt.Rows.Count == 0 ? null : dt.Rows[0];
        }
        #endregion

        #region STOCK
        /// <summary>CD_Pedido: implementa la funcionalidad de Pedido y sirve de apoyo a los componentes de la aplicación que la necesitan.</summary>
        private class Lote
        {
            public int IdStock;
            public string NumeroLote;
            public decimal Cantidad;
        }

        /// <summary>CD_Pedido: implementa la funcionalidad de Pedido y sirve de apoyo a los componentes de la aplicación que la necesitan.</summary>
        private class Ingrediente
        {
            public int IdProducto;
            public decimal Cantidad;
        }

        /// <summary>Valida el detalle completo usando solamente el primer lote de cada producto.</summary>
        public void ValidarStockPedido(List<ItemPedido> items)
        {
            ValidarItems(items);
            using (SqlConnection cn = GetConexion())
            {
                cn.Open();
                using (SqlTransaction tx = cn.BeginTransaction())
                {
                    try
                    {
                        VerificarStock(cn, tx, items);
                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        // Implementa la operación CalcularNecesidad y procesa los parámetros recibidos para los componentes que utilizan esta clase.
        private Dictionary<int, decimal> CalcularNecesidad(SqlConnection cn, SqlTransaction tx, List<ItemPedido> items)
        {
            Dictionary<int, decimal> necesidad = new Dictionary<int, decimal>();
            Dictionary<int, List<Ingrediente>> recetas = new Dictionary<int, List<Ingrediente>>();
            foreach (ItemPedido item in items)
            {
                if (!recetas.ContainsKey(item.IdMenu))
                    recetas[item.IdMenu] = LeerReceta(cn, tx, item.IdMenu);
                foreach (Ingrediente ing in recetas[item.IdMenu])
                {
                    decimal actual;
                    necesidad.TryGetValue(ing.IdProducto, out actual);
                    necesidad[ing.IdProducto] = actual + ing.Cantidad * item.Cantidad;
                }
            }
            return necesidad;
        }

        // Comprueba las condiciones necesarias y devuelve el resultado al componente que invoca el método.
        private void VerificarStock(SqlConnection cn, SqlTransaction tx, List<ItemPedido> items)
        {
            Dictionary<int, decimal> necesidad = CalcularNecesidad(cn, tx, items);
            List<string> faltantes = new List<string>();
            foreach (KeyValuePair<int, decimal> n in necesidad)
            {
                Lote lote = LeerPrimerLote(cn, tx, n.Key);
                decimal hay = lote == null ? 0m : lote.Cantidad;
                decimal necesita = n.Value;
                if (hay < necesita)
                {
                    string nombre = NombreProducto(cn, tx, n.Key);
                    faltantes.Add(string.Format(Idioma.Texto("Stock_Falta"), nombre, necesita, hay));
                }
            }
            if (faltantes.Count > 0)
                throw new StockInsuficienteException(Idioma.Texto("Stock_NoAlcanza") + Environment.NewLine + string.Join(Environment.NewLine, faltantes));
        }

        /// <summary>Descuenta cada ingrediente del primer lote de ese producto, registrando el movimiento.</summary>
        private void Descontar(SqlConnection cn, SqlTransaction tx, int idPedido, List<ItemPedido> items)
        {
            Dictionary<int, decimal> necesidad = CalcularNecesidad(cn, tx, items);
            VerificarStock(cn, tx, items);

            foreach (KeyValuePair<int, decimal> n in necesidad)
            {
                decimal toma = n.Value;
                if (toma <= 0m) continue;
                Lote lote = LeerPrimerLote(cn, tx, n.Key);
                if (lote == null || lote.Cantidad < toma)
                    throw new StockInsuficienteException(string.Format(Idioma.Texto("Stock_Falta"), NombreProducto(cn, tx, n.Key), toma, lote == null ? 0m : lote.Cantidad));

                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE Stock SET Cantidad = Cantidad - @t WHERE IdStock = @s AND Cantidad >= @t; " +
                    "IF @@ROWCOUNT = 0 THROW 51001, 'Stock insuficiente para completar el cobro.', 1; " +
                    "INSERT INTO MovimientoStock (Tipo, IdStock, IdProducto, NumeroLote, Cantidad, CantidadResultante, IdUsuario, IdPedido, Detalle) " +
                    "VALUES (N'Egreso', @s, @p, @lote, -@t, @res, @u, @ped, @det)", cn, tx))
                {
                    cmd.Parameters.AddWithValue("@t", toma);
                    cmd.Parameters.AddWithValue("@s", lote.IdStock);
                    cmd.Parameters.AddWithValue("@p", n.Key);
                    cmd.Parameters.AddWithValue("@lote", lote.NumeroLote ?? "");
                    cmd.Parameters.AddWithValue("@res", lote.Cantidad - toma);
                    cmd.Parameters.AddWithValue("@u", UserCache.IdUsuario);
                    cmd.Parameters.AddWithValue("@ped", idPedido);
                    cmd.Parameters.AddWithValue("@det", "Pedido #" + idPedido);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // La receta vigente se encuentra en dbo.Recetas y se vincula desde Menu.IdReceta.
        // Se leen las columnas Ingrediente1..30 y sus respectivas cantidades requeridas.
        private List<Ingrediente> LeerReceta(SqlConnection cn, SqlTransaction tx, int idMenu)
        {
            StringBuilder valores = new StringBuilder();
            for (int i = 1; i <= 30; i++)
            {
                if (i > 1) valores.Append(", ");
                valores.Append("(r.Ingrediente").Append(i).Append(", r.[Cantidad Requerida ").Append(i).Append("])");
            }

            List<Ingrediente> lista = new List<Ingrediente>();
            string sql = "SELECT v.IdProducto, v.Cantidad FROM Menu m " +
                "INNER JOIN dbo.Recetas r ON r.IdReceta = m.IdReceta " +
                "CROSS APPLY (VALUES " + valores + ") v(IdProducto, Cantidad) " +
                "WHERE m.IdMenu = @m AND v.IdProducto IS NOT NULL AND v.Cantidad IS NOT NULL";
            using (SqlCommand cmd = new SqlCommand(sql, cn, tx))
            {
                cmd.Parameters.AddWithValue("@m", idMenu);
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                        lista.Add(new Ingrediente { IdProducto = Convert.ToInt32(dr.GetValue(0)), Cantidad = Convert.ToDecimal(dr.GetValue(1)) });
                }
            }
            return lista;
        }

        // Se toma el primer lote registrado (menor IdStock), sin saltar al siguiente lote.
        private Lote LeerPrimerLote(SqlConnection cn, SqlTransaction tx, int idProducto)
        {
            using (SqlCommand cmd = new SqlCommand(
                "SELECT TOP 1 IdStock, NumeroLote, Cantidad FROM Stock WITH (UPDLOCK, ROWLOCK) " +
                "WHERE IdProducto = @p ORDER BY IdStock ASC", cn, tx))
            {
                cmd.Parameters.AddWithValue("@p", idProducto);
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (!dr.Read()) return null;
                    return new Lote
                    {
                        IdStock = dr.GetInt32(0),
                        NumeroLote = dr.IsDBNull(1) ? "" : dr.GetString(1),
                        Cantidad = dr.GetDecimal(2)
                    };
                }
            }
        }

        // Implementa la operación NombreProducto y procesa los parámetros recibidos para los componentes que utilizan esta clase.
        private string NombreProducto(SqlConnection cn, SqlTransaction tx, int idProducto)
        {
            using (SqlCommand cmd = new SqlCommand(
                "SELECT Nombre + CASE WHEN ISNULL(Medida, '') = '' THEN '' ELSE ' (' + Medida + ')' END FROM Producto WHERE IdProducto = @p", cn, tx))
            {
                cmd.Parameters.AddWithValue("@p", idProducto);
                object r = cmd.ExecuteScalar();
                return r == null ? "#" + idProducto : Convert.ToString(r);
            }
        }
        #endregion

        #region AUXILIARES
        // No se pueden pedir platillos dados de baja o marcados como no disponibles
        // (los que el pedido ya tenia antes de esta modificacion se respetan).
        private void VerificarDisponibles(SqlConnection cn, SqlTransaction tx, List<ItemPedido> items, List<ItemPedido> anteriores)
        {
            HashSet<int> previos = new HashSet<int>(anteriores.Select(i => i.IdMenu));
            // Solo se verifican los platillos nuevos: si el pedido ya tenia uno, no se lo rechaza aunque despues lo hayan marcado como no disponible.
            List<int> aVerificar = items.Select(i => i.IdMenu).Where(id => !previos.Contains(id)).Distinct().ToList();
            if (aVerificar.Count == 0)
            {
                return;
            }

            List<string> noDisponibles = new List<string>();
            using (SqlCommand cmd = new SqlCommand(
                "SELECT Nombre FROM Menu WHERE IdMenu IN (" + string.Join(",", aVerificar) + ") AND (Activo = 0 OR Disponible = 0)", cn, tx))
            using (SqlDataReader dr = cmd.ExecuteReader())
            {
                while (dr.Read())
                {
                    noDisponibles.Add(dr.GetString(0));
                }
            }
            if (noDisponibles.Count > 0)
            {
                throw new InvalidOperationException(string.Format(Idioma.Texto("Msg_PlatilloNoDisponible"), string.Join(", ", noDisponibles)));
            }
        }

        // Implementa la operación EsCancelado y procesa los parámetros recibidos para los componentes que utilizan esta clase.
        private static bool EsCancelado(string estado)
        {
            return string.Equals((estado ?? "").Trim(), EstadoCancelado, StringComparison.OrdinalIgnoreCase);
        }

        // Comprueba las condiciones necesarias y devuelve el resultado al componente que invoca el método.
        private static void ValidarItems(List<ItemPedido> items)
        {
            if (items == null || items.Count == 0)
            {
                throw new ArgumentException(Idioma.Texto("Msg_PedidoSinPlatillos"));
            }
            if (items.Any(i => i.Cantidad <= 0))
            {
                throw new ArgumentException(Idioma.Texto("Msg_CantidadPlatillo"));
            }
        }

        // Implementa la operación ParametrosPedido y procesa los parámetros recibidos para los componentes que utilizan esta clase.
        private void ParametrosPedido(SqlCommand cmd, List<ItemPedido> items)
        {
            cmd.Parameters.AddWithValue("@cli", NombreCliente ?? "");
            cmd.Parameters.AddWithValue("@menu", items[0].IdMenu);
            cmd.Parameters.AddWithValue("@cant", items.Sum(i => i.Cantidad));
            cmd.Parameters.AddWithValue("@pago", FormaPago ?? "");
            cmd.Parameters.AddWithValue("@instr", InstruccionesEspeciales ?? "");
            cmd.Parameters.AddWithValue("@estado", Estado ?? "Pendiente");
            cmd.Parameters.AddWithValue("@canal", string.IsNullOrWhiteSpace(Canal) ? "Salon" : Canal);
            cmd.Parameters.AddWithValue("@mesa", string.IsNullOrWhiteSpace(Mesa) ? (object)DBNull.Value : Mesa.Trim());
            SqlParameter total = cmd.Parameters.Add("@total", SqlDbType.Decimal);
            total.Precision = 18;
            total.Scale = 2;
            total.Value = items.Sum(i => i.Subtotal);
            cmd.Parameters.Add("@fecha", SqlDbType.Date).Value = Fecha.Date;
        }

        // Registra o envía la información recibida y coordina la operación con el servicio correspondiente.
        private void GuardarDetalle(SqlConnection cn, SqlTransaction tx, int idPedido, List<ItemPedido> items)
        {
            using (SqlCommand cmd = new SqlCommand("DELETE FROM PedidoDetalle WHERE IdPedido = @p", cn, tx))
            {
                cmd.Parameters.AddWithValue("@p", idPedido);
                cmd.ExecuteNonQuery();
            }

            foreach (ItemPedido item in items)
            {
                using (SqlCommand cmd = new SqlCommand(
                    "INSERT INTO PedidoDetalle (IdPedido, IdMenu, Cantidad, PrecioUnitario) VALUES (@p, @m, @c, @pu)", cn, tx))
                {
                    cmd.Parameters.AddWithValue("@p", idPedido);
                    cmd.Parameters.AddWithValue("@m", item.IdMenu);
                    cmd.Parameters.AddWithValue("@c", item.Cantidad);
                    SqlParameter pu = cmd.Parameters.Add("@pu", SqlDbType.Decimal);
                    pu.Precision = 18;
                    pu.Scale = 2;
                    pu.Value = item.PrecioUnitario;
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Implementa la operación LeerEstado y procesa los parámetros recibidos para los componentes que utilizan esta clase.
        private string LeerEstado(SqlConnection cn, SqlTransaction tx, int idPedido)
        {
            using (SqlCommand cmd = new SqlCommand("SELECT Estado FROM Pedido WITH (UPDLOCK) WHERE IdPedido = @p", cn, tx))
            {
                cmd.Parameters.AddWithValue("@p", idPedido);
                object r = cmd.ExecuteScalar();
                if (r == null)
                {
                    throw new InvalidOperationException(string.Format(Idioma.Texto("Msg_PedidoNoExiste"), idPedido));
                }
                return Convert.ToString(r);
            }
        }

        // Implementa la operación LeerDetalle y procesa los parámetros recibidos para los componentes que utilizan esta clase.
        private List<ItemPedido> LeerDetalle(SqlConnection cn, SqlTransaction tx, int idPedido)
        {
            List<ItemPedido> lista = new List<ItemPedido>();
            using (SqlCommand cmd = new SqlCommand(
                "SELECT d.IdMenu, m.Nombre, d.Cantidad, d.PrecioUnitario FROM PedidoDetalle d " +
                "INNER JOIN Menu m ON m.IdMenu = d.IdMenu WHERE d.IdPedido = @p ORDER BY d.IdDetalle", cn, tx))
            {
                cmd.Parameters.AddWithValue("@p", idPedido);
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new ItemPedido
                        {
                            IdMenu = dr.GetInt32(0),
                            Platillo = dr.GetString(1),
                            Cantidad = dr.GetInt32(2),
                            PrecioUnitario = dr.GetDecimal(3)
                        });
                    }
                }
            }
            return lista;
        }

        // Implementa la operación MismoDetalle y procesa los parámetros recibidos para los componentes que utilizan esta clase.
        private static bool MismoDetalle(List<ItemPedido> a, List<ItemPedido> b)
        {
            Func<List<ItemPedido>, Dictionary<int, int>> agrupar = l => l
                .GroupBy(i => i.IdMenu).ToDictionary(g => g.Key, g => g.Sum(i => i.Cantidad));
            Dictionary<int, int> x = agrupar(a);
            Dictionary<int, int> y = agrupar(b);
            return x.Count == y.Count && x.All(kv => y.ContainsKey(kv.Key) && y[kv.Key] == kv.Value);
        }

        #endregion
    }
}
