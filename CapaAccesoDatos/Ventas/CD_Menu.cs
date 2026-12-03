using System;
using System.Data;
using System.Globalization;
using CapaAccesoDatos;

namespace CapaAccesoDatos.Ventas
{
    /// <summary>CD_Menu: implementa la funcionalidad de Menu y sirve de apoyo a los componentes de la aplicación que la necesitan.</summary>
    public class CD_Menu
    {
        public int IdMenu { get; set; }
        public int IdReceta { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Categoria { get; set; }
        public decimal Precio { get; set; }
        public string Region { get; set; }
        public string Temporada { get; set; }
        public int Popularidad { get; set; }
        public int TiempoPreparacion { get; set; }
        public string TipoEvento { get; set; }

        // Consulta la información solicitada y la entrega al componente que utiliza esta clase.
        public DataTable Mostrar()
        {
            return new clsEjecutarComando().Ejecutar(
                "SELECT m.*, r.Nombre AS NombreReceta FROM Menu m LEFT JOIN Recetas r ON r.IdReceta = m.IdReceta WHERE m.Activo = 1 ORDER BY m.Nombre");
        }

        // Registra o envía la información recibida y coordina la operación con el servicio correspondiente.
        public void InsertarMenu()
        {
            string popularidad = Popularidad >= 1 && Popularidad <= 5 ? Popularidad.ToString() : "NULL";
            string receta = IdReceta > 0 ? IdReceta.ToString() : "NULL";
            string sql = "INSERT INTO Menu (Nombre, Descripcion, Categoria, Precio, Region, Temporada, Popularidad, TiempoPreparacion, TipoEvento, IdReceta) VALUES (" +
                "N'" + T(Nombre) + "',N'" + T(Descripcion) + "',N'" + T(Categoria) + "'," + Num(Precio) + ",N'" +
                T(Region) + "',N'" + T(Temporada) + "'," + popularidad + "," + TiempoPreparacion + ",N'" +
                T(TipoEvento) + "'," + receta + ")";
            new clsEjecutarComando().EjecucionDirecta(sql);
        }

        // Actualiza los datos o el estado indicado y mantiene la información relacionada sincronizada.
        public void ModificarMenu()
        {
            string popularidad = Popularidad >= 1 && Popularidad <= 5 ? Popularidad.ToString() : "NULL";
            string receta = IdReceta > 0 ? IdReceta.ToString() : "NULL";
            string sql = "UPDATE Menu SET Nombre=N'" + T(Nombre) + "', Descripcion=N'" + T(Descripcion) +
                "', Categoria=N'" + T(Categoria) + "', Precio=" + Num(Precio) + ", Region=N'" + T(Region) +
                "', Temporada=N'" + T(Temporada) + "', Popularidad=" + popularidad + ", TiempoPreparacion=" +
                TiempoPreparacion + ", TipoEvento=N'" + T(TipoEvento) + "', IdReceta=" + receta +
                " WHERE IdMenu=" + IdMenu;
            new clsEjecutarComando().EjecucionDirecta(sql);
        }

        // Actualiza los datos o el estado indicado y mantiene la información relacionada sincronizada.
        public void CambiarDisponibilidad(int idMenu, bool disponible)
        {
            new clsEjecutarComando().EjecucionDirecta("UPDATE Menu SET Disponible = " + (disponible ? 1 : 0) + " WHERE IdMenu = " + idMenu);
        }

        // Implementa la operación Categorias y procesa los parámetros recibidos para los componentes que utilizan esta clase.
        public DataTable Categorias()
        {
            return new clsEjecutarComando().Ejecutar(
                "SELECT DISTINCT Categoria FROM Menu WHERE Activo = 1 AND ISNULL(Categoria, N'') <> N'' ORDER BY Categoria");
        }

        // Implementa la operación CantidadAfectados y procesa los parámetros recibidos para los componentes que utilizan esta clase.
        public int CantidadAfectados(string categoria)
        {
            string filtro = string.IsNullOrEmpty(categoria) ? "" : " AND Categoria = N'" + T(categoria) + "'";
            return Convert.ToInt32(new clsEjecutarComando().EjecutarEscalar("SELECT COUNT(*) FROM Menu WHERE Activo = 1" + filtro));
        }

        // Actualiza los datos o el estado indicado y mantiene la información relacionada sincronizada.
        public int ActualizarPrecios(decimal porcentaje, string categoria)
        {
            string filtro = string.IsNullOrEmpty(categoria) ? "" : " AND Categoria = N'" + T(categoria) + "'";
            object r = new clsEjecutarComando().EjecutarEscalar(
                "UPDATE Menu SET Precio = ROUND(Precio * (1 + (" + Num(porcentaje) + ") / 100.0), 2) WHERE Activo = 1" + filtro +
                "; SELECT @@ROWCOUNT");
            return Convert.ToInt32(r);
        }

        // Implementa la operación EliminarMenu y procesa los parámetros recibidos para los componentes que utilizan esta clase.
        public void EliminarMenu()
        {
            new clsEjecutarComando().EjecucionDirecta("UPDATE Menu SET Activo = 0 WHERE IdMenu=" + IdMenu);
        }

        // Implementa la operación T y procesa los parámetros recibidos para los componentes que utilizan esta clase.
        private string T(string valor) { return (valor ?? "").Replace("'", "''"); }
        // Implementa la operación Num y procesa los parámetros recibidos para los componentes que utilizan esta clase.
        private string Num(decimal valor) { return valor.ToString(CultureInfo.InvariantCulture); }
    }
}