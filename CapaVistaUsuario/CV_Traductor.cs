using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using CapaComun;

namespace CapaVistaUsuario
{
    /// <summary>
    /// Traduce automaticamente todas las ventanas al idioma activo: titulos, etiquetas, botones,
    /// menus, encabezados de grillas y opciones fijas de los combos. No hace falta escribir codigo
    /// en cada formulario: alcanza con que la frase este registrada en CapaComun\IdiomaFrases.cs.
    /// No toca lo que escribe el usuario ni los datos que vienen de la base, salvo los valores fijos
    /// (estados, formas de pago, roles...), que se muestran traducidos sin cambiar lo guardado.
    /// </summary>
    public static class CV_Traductor
    {
        // Columnas de grilla y combos (por parte de su nombre) que contienen valores fijos.
        private static readonly string[] ColumnasConValores =
            { "Estado", "FormaPago", "Canal", "Tipo", "Rol", "Grupo", "Medida", "Mesa", "Funcionalidad" };
        private static readonly string[] CombosConValores = { "Estado", "FormaPago", "Medida", "Grupo", "Rol" };

        private static readonly ConditionalWeakTable<Control, object> vigilados = new ConditionalWeakTable<Control, object>();
        // Texto original de cada elemento: se traduce siempre desde el, para que al volver a un idioma
        // quede igual que antes aunque dos frases compartan la misma traduccion.
        private class Origen
        {
            public string Texto;
            public string Idioma;
            public string Mostrado;
        }

        private static readonly ConditionalWeakTable<object, Origen> origenes = new ConditionalWeakTable<object, Origen>();
        private static string idiomaAnterior = Idioma.Espanol;
        private static bool traduciendo;
        private static bool activo;

        // Implementa la funcionalidad Activar que comparten los formularios de la aplicación.
        public static void Activar()
        {
            if (activo)
            {
                return;
            }
            activo = true;
            idiomaAnterior = Idioma.Actual;
            // Cada ventana nueva se traduce apenas aparece, sea cual sea el formulario.
            Application.Idle += (s, e) =>
            {
                foreach (Form formulario in Application.OpenForms.Cast<Form>().ToList())
                {
                    Vigilar(formulario);
                }
            };
            Idioma.Cambiado += anterior =>
            {
                idiomaAnterior = anterior;
                foreach (Form formulario in Application.OpenForms.Cast<Form>().ToList())
                {
                    Vigilar(formulario);
                    Traducir(formulario);
                }
                idiomaAnterior = Idioma.Actual;
            };
        }

        /// <summary>
        /// Traduce el control y todo su contenido y queda atento a sus cambios y a lo que se le agregue.
        /// </summary>
        public static void Vigilar(Control control)
        {
            object marca;
            if (vigilados.TryGetValue(control, out marca))
            {
                return;
            }
            vigilados.Add(control, null);

            control.ControlAdded += (s, e) => Vigilar(e.Control);
            if (TieneTextoFijo(control))
            {
                control.TextChanged += (s, e) => TraducirTexto((Control)s);
            }

            DataGridView grilla = control as DataGridView;
            ComboBox combo = control as ComboBox;
            if (grilla != null)
            {
                grilla.DataBindingComplete += (s, e) => TraducirColumnas(grilla);
                grilla.ColumnAdded += (s, e) => TraducirColumna(e.Column);
                grilla.CellFormatting += TraducirCelda;
            }
            if (combo != null)
            {
                combo.DataSourceChanged += (s, e) => TraducirOpciones(combo);
                if (CombosConValores.Any(n => combo.Name.IndexOf(n, StringComparison.OrdinalIgnoreCase) >= 0))
                {
                    DibujarTraducido(combo);
                }
            }

            TraducirPropio(control);
            foreach (Control hijo in control.Controls.Cast<Control>().ToList())
            {
                Vigilar(hijo);
            }
        }

        // Obtiene o transforma la información necesaria y la devuelve al formulario que solicita el servicio.
        private static void Traducir(Control control)
        {
            TraducirPropio(control);
            foreach (Control hijo in control.Controls.Cast<Control>().ToList())
            {
                Traducir(hijo);
            }
        }

        // Obtiene o transforma la información necesaria y la devuelve al formulario que solicita el servicio.
        private static void TraducirPropio(Control control)
        {
            if (TieneTextoFijo(control))
            {
                TraducirTexto(control);
            }

            DataGridView grilla = control as DataGridView;
            ComboBox combo = control as ComboBox;
            ToolStrip barra = control as ToolStrip;
            if (grilla != null)
            {
                TraducirColumnas(grilla);
                grilla.Invalidate();        // vuelve a mostrar los valores de las celdas
            }
            else if (combo != null)
            {
                TraducirOpciones(combo);
                combo.Invalidate();
            }
            else if (barra != null)
            {
                TraducirMenu(barra.Items);
            }
        }

        // Las cajas de texto, listas y combos muestran datos: su contenido no se traduce.
        private static bool TieneTextoFijo(Control control)
        {
            return control is Form || control is Label || control is ButtonBase ||
                   control is GroupBox || control is TabPage;
        }

        // Devuelve el texto que corresponde mostrar en el idioma activo.
        private static string Traducido(object elemento, string actual)
        {
            Origen origen = origenes.GetOrCreateValue(elemento);
            if (origen.Mostrado == null || origen.Mostrado != actual)
            {
                // Texto nuevo (primera vez, o lo cambio el codigo del formulario).
                origen.Texto = actual;
                origen.Idioma = origen.Mostrado == null ? idiomaAnterior : Idioma.Actual;
            }
            origen.Mostrado = Idioma.Traducir(origen.Texto, origen.Idioma) ?? actual;
            return origen.Mostrado;
        }

        // Obtiene o transforma la información necesaria y la devuelve al formulario que solicita el servicio.
        private static void TraducirTexto(Control control)
        {
            if (traduciendo)
            {
                return;
            }
            string nuevo = Traducido(control, control.Text);
            if (nuevo == control.Text)
            {
                return;
            }
            traduciendo = true;
            try
            {
                control.Text = nuevo;
            }
            finally
            {
                traduciendo = false;
            }
        }

        // Obtiene o transforma la información necesaria y la devuelve al formulario que solicita el servicio.
        private static void TraducirMenu(ToolStripItemCollection elementos)
        {
            foreach (ToolStripItem elemento in elementos)
            {
                elemento.Text = Traducido(elemento, elemento.Text);
                ToolStripDropDownItem desplegable = elemento as ToolStripDropDownItem;
                if (desplegable != null)
                {
                    TraducirMenu(desplegable.DropDownItems);
                }
            }
        }

        // Obtiene o transforma la información necesaria y la devuelve al formulario que solicita el servicio.
        private static void TraducirColumnas(DataGridView grilla)
        {
            foreach (DataGridViewColumn columna in grilla.Columns)
            {
                TraducirColumna(columna);
            }
        }

        // El encabezado sale de la clave "Col_<columna de la base>"; si no la hay, se traduce el texto.
        private static void TraducirColumna(DataGridViewColumn columna)
        {
            string clave = "Col_" + (string.IsNullOrEmpty(columna.DataPropertyName) ? columna.Name : columna.DataPropertyName);
            columna.HeaderText = Idioma.Existe(clave)
                ? Idioma.Texto(clave)
                : Traducido(columna, columna.HeaderText);
        }

        // Solo cambia lo que se ve: el valor de la celda sigue siendo el guardado.
        private static void TraducirCelda(object sender, DataGridViewCellFormattingEventArgs e)
        {
            string guardado = e.Value as string;
            if (guardado == null || e.ColumnIndex < 0)
            {
                return;
            }
            DataGridViewColumn columna = ((DataGridView)sender).Columns[e.ColumnIndex];
            string nombre = string.IsNullOrEmpty(columna.DataPropertyName) ? columna.Name : columna.DataPropertyName;
            if (ColumnasConValores.Contains(nombre))
            {
                e.Value = Idioma.Valor(guardado);
                e.FormattingApplied = true;
            }
        }

        // El combo se dibuja traducido, pero sus elementos y su Text no cambian: el formulario
        // sigue leyendo y guardando el valor original.
        private static void DibujarTraducido(ComboBox combo)
        {
            combo.DrawMode = DrawMode.OwnerDrawFixed;
            combo.ItemHeight = combo.Font.Height + 2;
            combo.FontChanged += (s, e) => combo.ItemHeight = combo.Font.Height + 2;
            combo.DrawItem += (s, e) =>
            {
                e.DrawBackground();
                if (e.Index >= 0)
                {
                    Color color = combo.Enabled ? e.ForeColor : SystemColors.GrayText;
                    TextRenderer.DrawText(e.Graphics, Idioma.Valor(combo.GetItemText(combo.Items[e.Index])), e.Font,
                        e.Bounds, color, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
                }
                e.DrawFocusRectangle();
            };
        }

        // Combos armados con pares clave/texto (por ejemplo "Dia" / "Día"): se traduce solo lo que se ve.
        private static void TraducirOpciones(ComboBox combo)
        {
            KeyValuePair<string, string>[] opciones = combo.DataSource as KeyValuePair<string, string>[];
            if (opciones == null)
            {
                return;
            }
            KeyValuePair<string, string>[] nuevas = opciones
                .Select(o => new KeyValuePair<string, string>(o.Key, Idioma.Traducir(o.Value, idiomaAnterior) ?? o.Value))
                .ToArray();
            if (nuevas.SequenceEqual(opciones))
            {
                return;
            }
            int elegido = combo.SelectedIndex;
            combo.DataSource = nuevas;
            combo.DisplayMember = "Value";
            combo.ValueMember = "Key";
            if (elegido >= 0 && elegido < nuevas.Length)
            {
                combo.SelectedIndex = elegido;
            }
        }
    }
}
