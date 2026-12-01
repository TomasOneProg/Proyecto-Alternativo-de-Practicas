using System;
using System.Data;
using System.Globalization;
using CapaAccesoDatos;

namespace CapaAccesoDatos.Ventas
{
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

        public DataTable Mostrar()
        {
            return new clsEjecutarComando().Ejecutar(
                "SELECT m.*, r.Nombre AS NombreReceta FROM Menu m LEFT JOIN Recetas r ON r.IdReceta = m.IdReceta WHERE m.Activo = 1 ORDER BY m.Nombre");
        }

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

        public void CambiarDisponibilidad(int idMenu, bool disponible)
        {
            new clsEjecutarComando().EjecucionDirecta("UPDATE Menu SET Disponible = " + (disponible ? 1 : 0) + " WHERE IdMenu = " + idMenu);
        }

        public DataTable Categorias()
        {
            return new clsEjecutarComando().Ejecutar(
                "SELECT DISTINCT Categoria FROM Menu WHERE Activo = 1 AND ISNULL(Categoria, N'') <> N'' ORDER BY Categoria");
        }

        public int CantidadAfectados(string categoria)
        {
            string filtro = string.IsNullOrEmpty(categoria) ? "" : " AND Categoria = N'" + T(categoria) + "'";
            return Convert.ToInt32(new clsEjecutarComando().EjecutarEscalar("SELECT COUNT(*) FROM Menu WHERE Activo = 1" + filtro));
        }

        public int ActualizarPrecios(decimal porcentaje, string categoria)
        {
            string filtro = string.IsNullOrEmpty(categoria) ? "" : " AND Categoria = N'" + T(categoria) + "'";
            object r = new clsEjecutarComando().EjecutarEscalar(
                "UPDATE Menu SET Precio = ROUND(Precio * (1 + (" + Num(porcentaje) + ") / 100.0), 2) WHERE Activo = 1" + filtro +
                "; SELECT @@ROWCOUNT");
            return Convert.ToInt32(r);
        }

        public void EliminarMenu()
        {
            new clsEjecutarComando().EjecucionDirecta("UPDATE Menu SET Activo = 0 WHERE IdMenu=" + IdMenu);
        }

        private string T(string valor) { return (valor ?? "").Replace("'", "''"); }
        private string Num(decimal valor) { return valor.ToString(CultureInfo.InvariantCulture); }
    }
}