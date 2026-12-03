using CapaComun;
using System;
using System.Data;
using CapaAccesoDatos.Ventas;

namespace CapaLogicaNegocio.Ventas
{
    /// <summary>CN_Menu: implementa la funcionalidad de Menu y conecta los componentes de la aplicación con las operaciones compartidas o de acceso a datos.</summary>
    public class CN_Menu
    {
        private CD_Menu menu = new CD_Menu();

        #region PROPERTIES
        public int IdMenu { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Categoria { get; set; }
        public int IdReceta { get; set; }
        public decimal Precio { get; set; }
        public string Region { get; set; }
        public string Temporada { get; set; }
        public int Popularidad { get; set; }
        public int TiempoPreparacion { get; set; }
        public string TipoEvento { get; set; }
        #endregion

        #region METODOS
        // Obtiene la información necesaria y la prepara para el componente que la consume.
        public DataTable MostrarMenu()
        {
            return menu.Mostrar();
        }

        // Valida y coordina el registro de la información mediante los componentes correspondientes.
        public void InsertarMenu()
        {
            PasarDatos();
            menu.InsertarMenu();
        }

        // Aplica la actualización solicitada y mantiene sincronizada la información relacionada.
        public void ModificarMenu()
        {
            PasarDatos();
            menu.ModificarMenu();
        }

        // Aplica la actualización solicitada y mantiene sincronizada la información relacionada.
        public void CambiarDisponibilidad(int idMenu, bool disponible)
        {
            menu.CambiarDisponibilidad(idMenu, disponible);
        }

        // Implementa la operación Categorias y procesa los parámetros recibidos para los componentes que utilizan esta clase.
        public DataTable Categorias()
        {
            return menu.Categorias();
        }

        // Implementa la operación CantidadAfectados y procesa los parámetros recibidos para los componentes que utilizan esta clase.
        public int CantidadAfectados(string categoria)
        {
            return menu.CantidadAfectados(categoria);
        }

        /// <summary>Actualizacion masiva de precios: de -90% a +300%.</summary>
        public int ActualizarPrecios(decimal porcentaje, string categoria)
        {
            if (porcentaje == 0 || porcentaje < -90 || porcentaje > 300)
            {
                throw new InvalidOperationException(Idioma.Texto("Msg_PorcentajeInvalido"));
            }
            return menu.ActualizarPrecios(porcentaje, categoria);
        }

        // Implementa la operación EliminarMenu y procesa los parámetros recibidos para los componentes que utilizan esta clase.
        public void EliminarMenu()
        {
            menu.IdMenu = IdMenu;
            menu.EliminarMenu();
        }

        // Implementa la operación PasarDatos y procesa los parámetros recibidos para los componentes que utilizan esta clase.
        private void PasarDatos()
        {
            menu.IdMenu = IdMenu;
            menu.Nombre = Nombre;
            menu.Descripcion = Descripcion;
            menu.Categoria = Categoria;
            menu.IdReceta = IdReceta;
            menu.Precio = Precio;
            menu.Region = Region;
            menu.Temporada = Temporada;
            menu.Popularidad = Popularidad;
            menu.TiempoPreparacion = TiempoPreparacion;
            menu.TipoEvento = TipoEvento;
        }
        #endregion
    }
}
