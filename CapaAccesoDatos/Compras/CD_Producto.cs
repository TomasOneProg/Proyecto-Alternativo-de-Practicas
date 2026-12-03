using System.Data;
using CapaAccesoDatos;

namespace CapaAccesoDatos.Compras
{
    /// <summary>CD_Producto: concentra las consultas y operaciones de persistencia de Producto y comunica la aplicación con SQL Server.</summary>
    public class CD_Producto
    {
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
        // Consulta la información necesaria y la devuelve al componente que la solicita a través de la capa de acceso a datos.
        public DataTable Mostrar()
        {
            string sSql = "SELECT * FROM Producto WHERE Activo = 1 ORDER BY Nombre";
            clsEjecutarComando Ejecutar = new clsEjecutarComando();
            return Ejecutar.Ejecutar(sSql);
        }

        /// <summary>Hay otro producto activo con el mismo nombre, marca y medida.</summary>
        public bool Duplicado()
        {
            string sSql = "SELECT 1 FROM Producto WHERE Activo = 1 AND IdProducto <> " + IdProducto +
                " AND Nombre = N'" + T(Nombre) + "' AND ISNULL(Marca, N'') = N'" + T(Marca) +
                "' AND ISNULL(Medida, N'') = N'" + T(Medida) + "'";
            return new clsEjecutarComando().Ejecutar(sSql).Rows.Count > 0;
        }

        // Registra la información recibida y coordina su persistencia en la capa de acceso a datos.
        public void InsertarProducto()
        {
            string sSql = "INSERT INTO Producto (Nombre, Descripcion, Marca, Categoria, Medida, IdProveedor) VALUES (" +
                "N'" + T(Nombre) + "',N'" + T(Descripcion) + "',N'" + T(Marca) + "',N'" + T(Categoria) + "',N'" +
                T(Medida) + "'," + IdProveedor + ")";
            new clsEjecutarComando().EjecucionDirecta(sSql);
        }

        // Actualiza los datos o el estado indicado y mantiene sincronizada la información relacionada.
        public void ModificarProducto()
        {
            string sSql = "UPDATE Producto SET " +
                "Nombre='" + T(Nombre) + "', Descripcion='" + T(Descripcion) + "', Marca='" + T(Marca) +
                "', Categoria='" + T(Categoria) + "', Medida='" + T(Medida) + "', IdProveedor=" + IdProveedor + " " +
                "WHERE IdProducto=" + IdProducto;
            clsEjecutarComando Ejecutar = new clsEjecutarComando();
            Ejecutar.Ejecutar(sSql);
        }

        // Implementa la operación EliminarProducto dentro de la capa de acceso a datos y procesa los parámetros recibidos para los componentes que la utilizan.
        public void EliminarProducto()
        {
            string sSql = "UPDATE Producto SET Activo = 0 WHERE IdProducto=" + IdProducto;
            clsEjecutarComando Ejecutar = new clsEjecutarComando();
            Ejecutar.Ejecutar(sSql);
        }

        // Implementa la operación T dentro de la capa de acceso a datos y procesa los parámetros recibidos para los componentes que la utilizan.
        private string T(string valor)
        {
            return (valor ?? "").Replace("'", "''");
        }
        #endregion
    }
}
