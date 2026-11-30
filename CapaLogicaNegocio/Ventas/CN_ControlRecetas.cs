using System;
using System.Collections.Generic;
using System.Data;
using CapaAccesoDatos.Ventas;

namespace CapaLogicaNegocio.Ventas
{
    /// <summary>Reglas de negocio para el catalogo independiente de recetas.</summary>
    public class CN_ControlRecetas
    {
        private readonly CD_ControlRecetas datos = new CD_ControlRecetas();

        public DataTable Listar() { return datos.Listar(); }
        public DataTable ProductosDisponibles() { return datos.ProductosDisponibles(); }

        public void Insertar(string nombre, IList<int> ingredientes)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new InvalidOperationException("Escriba el nombre de la receta.");
            if (nombre.Trim().Length > 120)
                throw new InvalidOperationException("El nombre no puede superar los 120 caracteres.");
            if (ingredientes == null || ingredientes.Count < 1 || ingredientes.Count > 30)
                throw new InvalidOperationException("Seleccione entre 1 y 30 ingredientes.");

            HashSet<int> unicos = new HashSet<int>();
            foreach (int id in ingredientes)
            {
                if (id <= 0 || !unicos.Add(id))
                    throw new InvalidOperationException("Seleccione productos válidos y no repita ingredientes.");
            }

            DataTable productos = datos.ProductosDisponibles();
            foreach (int id in ingredientes)
            {
                DataRow[] encontrados = productos.Select("IdProducto = " + id);
                if (encontrados.Length == 0)
                    throw new InvalidOperationException("Uno de los productos seleccionados ya no está disponible.");
            }

            datos.Insertar(nombre.Trim(), new List<int>(ingredientes).ToArray());
        }

        public void Eliminar(int idReceta)
        {
            if (idReceta <= 0) throw new InvalidOperationException("Seleccione una receta válida.");
            datos.Eliminar(idReceta);
        }
    }
}
