using System;
using System.Collections.Generic;
using System.Data;
using CapaAccesoDatos.Ventas;

namespace CapaLogicaNegocio.Ventas
{
    /// <summary>Reglas de negocio del catalogo de recetas.</summary>
    public class CN_ControlRecetas
    {
        private readonly CD_ControlRecetas datos = new CD_ControlRecetas();
        // Obtiene la información necesaria mediante la capa de acceso a datos y la prepara para el componente que la consume.
        public DataTable Listar() { return datos.Listar(); }

        // Coordina la operación Detalle y procesa los parámetros recibidos para los componentes de la aplicación.
        public DataTable Detalle(int idReceta)
        {
            return datos.Detalle(idReceta);
        }

        // Coordina la operación ProductosDisponibles y procesa los parámetros recibidos para los componentes de la aplicación.
        public DataTable ProductosDisponibles() { return datos.ProductosDisponibles(); }

        // Valida y coordina el registro o inicio de la operación mediante la capa de acceso a datos.
        public void Insertar(string nombre, IList<int> ingredientes, IList<string> unidades, IList<decimal> cantidades)
        {
            if (string.IsNullOrWhiteSpace(nombre) || nombre.Trim().Length > 120)
                throw new InvalidOperationException("Escriba un nombre de receta de hasta 120 caracteres.");
            if (ingredientes == null || ingredientes.Count < 1 || ingredientes.Count > 30)
                throw new InvalidOperationException("Seleccione entre 1 y 30 ingredientes.");
            if (unidades == null || cantidades == null || unidades.Count != ingredientes.Count || cantidades.Count != ingredientes.Count)
                throw new InvalidOperationException("Complete la unidad y cantidad de cada ingrediente.");
            string[] validas = { "gr", "Kg", "Ml", "L", "Unidad", "Porciones", "Pack", "Bulto", "Pedazos" };
            DataTable productos = datos.ProductosDisponibles();
            for (int i = 0; i < ingredientes.Count; i++)
            {
                if (ingredientes[i] <= 0 || productos.Select("IdProducto = " + ingredientes[i]).Length == 0)
                    throw new InvalidOperationException("Seleccione un producto válido para el ingrediente " + (i + 1) + ".");
                if (Array.IndexOf(validas, unidades[i]) < 0)
                    throw new InvalidOperationException("Seleccione una unidad válida para el ingrediente " + (i + 1) + ".");
                if (cantidades[i] <= 0)
                    throw new InvalidOperationException("La cantidad requerida del ingrediente " + (i + 1) + " debe ser mayor que cero.");
            }
            datos.Insertar(nombre.Trim(), ingredientes, unidades, cantidades);
        }

        // Coordina la operación Eliminar y procesa los parámetros recibidos para los componentes de la aplicación.
        public void Eliminar(int idReceta)
        {
            if (idReceta <= 0) throw new InvalidOperationException("Seleccione una receta válida.");
            datos.Eliminar(idReceta);
        }
    }
}