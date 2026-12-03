using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace CapaVistaUsuario
{
    /// <summary>
    /// Hace que los controles de un formulario se acomoden cuando cambia su tamaño.
    ///
    /// Toma como base la posicion y el tamaño de cada control tal como se diseñaron y,
    /// en cada cambio de tamaño, los recalcula en la misma proporcion que su contenedor.
    /// Los achica solo hasta el 75 % del diseño original: si la ventana es mas chica
    /// aparecen barras de desplazamiento, asi nada se superpone.
    /// </summary>
    public class CV_Escalado
    {
        private const float MinimoEscala = 0.75f;       // por debajo de esto aparecen barras de desplazamiento
        private const float MinimoLetra = 0.85f;
        private const float MaximoLetra = 1.25f;        // la letra crece hasta un 25 %
        private const float MaximoAnchoCampo = 2.5f;    // cajas de texto, combos y fechas
        private const float MaximoAnchoBoton = 1.6f;
        private const float MaximoAltoBoton = 1.5f;
        private const int AnchoMinimoColumna = 90;

        /// <summary>CV_Escalado: componente auxiliar de presentación que centraliza una funcionalidad reutilizable para los formularios y evita repetir su implementación en cada pantalla.</summary>
        private class Base
        {
            public Control Control;
            public Rectangle Limites;
            public Font Letra;
            public Size Contenedor;
        }

        private readonly Form formulario;
        private readonly Size tamanoBase;
        private readonly Font letraBase;
        private readonly List<Base> controles = new List<Base>();    // cada contenedor antes que sus hijos
        private readonly Dictionary<string, Font> letras = new Dictionary<string, Font>();
        private bool aplicando;

        private CV_Escalado(Form formulario)
        {
            this.formulario = formulario;
            tamanoBase = formulario.ClientSize;
            letraBase = formulario.Font;
            Registrar(formulario);

            // El escalado lo hace esta clase: se evita que WinForms vuelva a escalar al cambiar la letra.
            formulario.AutoScaleMode = AutoScaleMode.None;
            formulario.AutoScroll = true;
            formulario.Resize += (s, e) => Aplicar();
        }

        /// <summary>
        /// Registra el diseño actual del formulario. Llamar cuando ya esta armado (despues del Load)
        /// y antes de cambiarle el tamaño.
        /// </summary>
        public static void Adaptar(Form formulario)
        {
            new CV_Escalado(formulario);
        }

        /// <summary>Para ventanas de dialogo: se abren mas grandes y se pueden estirar.</summary>
        public static void Ampliar(Form dialogo, float factor = 1.3f)
        {
            dialogo.Shown += (s, e) =>
            {
                Adaptar(dialogo);
                Rectangle pantalla = Screen.FromControl(dialogo).WorkingArea;
                Size actual = dialogo.ClientSize;

                // Las pantallas sin borde (ingreso) tienen un diseño propio: solo se agrandan.
                if (dialogo.FormBorderStyle != FormBorderStyle.None)
                {
                    dialogo.FormBorderStyle = FormBorderStyle.Sizable;
                    dialogo.MaximizeBox = true;
                }
                dialogo.MaximumSize = Size.Empty;
                dialogo.ClientSize = new Size(
                    Math.Max(actual.Width, Math.Min((int)(actual.Width * factor), pantalla.Width * 9 / 10)),
                    Math.Max(actual.Height, Math.Min((int)(actual.Height * factor), pantalla.Height * 9 / 10)));
                dialogo.Location = new Point(
                    pantalla.X + (pantalla.Width - dialogo.Width) / 2,
                    pantalla.Y + (pantalla.Height - dialogo.Height) / 2);
            };
        }

        // Registra o genera la información correspondiente para que pueda ser utilizada por el resto de la aplicación.
        private void Registrar(Control contenedor)
        {
            foreach (Control control in contenedor.Controls)
            {
                if (control is ToolStrip || control is MdiClient)
                {
                    continue;
                }

                controles.Add(new Base
                {
                    Control = control,
                    Limites = control.Bounds,
                    Letra = control.Font,
                    Contenedor = contenedor.ClientSize
                });

                DataGridView grilla = control as DataGridView;
                PictureBox imagen = control as PictureBox;
                if (grilla != null)
                {
                    RellenarColumnas(grilla);
                }
                else if (imagen != null && imagen.SizeMode == PictureBoxSizeMode.Normal)
                {
                    imagen.SizeMode = PictureBoxSizeMode.Zoom;
                }
                else if (control is Panel || control is GroupBox || control is TabControl ||
                         (control is UserControl && !(control is BuscadorGrilla)))
                {
                    if (!(control is FlowLayoutPanel) && !(control is TableLayoutPanel))
                    {
                        Registrar(control);
                    }
                }
            }
        }

        // Las columnas ocupan todo el ancho de la grilla; si no entran, aparece el desplazamiento.
        private static void RellenarColumnas(DataGridView grilla)
        {
            if (grilla.AutoSizeColumnsMode != DataGridViewAutoSizeColumnsMode.Fill &&
                grilla.AutoSizeColumnsMode != DataGridViewAutoSizeColumnsMode.None &&
                grilla.AutoSizeColumnsMode != DataGridViewAutoSizeColumnsMode.AllCells)
            {
                return;
            }

            grilla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            foreach (DataGridViewColumn columna in grilla.Columns)
            {
                columna.MinimumWidth = AnchoMinimoColumna;
            }
            grilla.ColumnAdded += (s, e) => e.Column.MinimumWidth = AnchoMinimoColumna;
        }

        // Implementa la funcionalidad Aplicar que comparten los formularios de la aplicación.
        private void Aplicar()
        {
            if (aplicando || formulario.WindowState == FormWindowState.Minimized ||
                tamanoBase.Width <= 0 || tamanoBase.Height <= 0)
            {
                return;
            }

            aplicando = true;
            formulario.SuspendLayout();
            try
            {
                formulario.AutoScrollPosition = Point.Empty;

                float letra = Math.Min(
                    Factor(formulario.ClientSize.Width, tamanoBase.Width),
                    Factor(formulario.ClientSize.Height, tamanoBase.Height));
                letra = (float)Math.Round(Math.Max(MinimoLetra, Math.Min(letra, MaximoLetra)) * 20) / 20;

                formulario.Font = Letra(letraBase, letra);
                foreach (Base b in controles)
                {
                    b.Control.Font = Letra(b.Letra, letra);
                }

                foreach (Base b in controles)
                {
                    Ubicar(b, letra);
                }
            }
            finally
            {
                formulario.ResumeLayout(true);
                aplicando = false;
            }
        }

        // Implementa la funcionalidad Ubicar que comparten los formularios de la aplicación.
        private void Ubicar(Base b, float letra)
        {
            Control control = b.Control;
            Control contenedor = control.Parent;
            // Los controles acoplados (Dock) ya se acomodan solos.
            if (contenedor == null || control.Dock != DockStyle.None)
            {
                return;
            }

            float x = Factor(contenedor == formulario ? formulario.ClientSize.Width : contenedor.ClientSize.Width, b.Contenedor.Width);
            float y = Factor(contenedor == formulario ? formulario.ClientSize.Height : contenedor.ClientSize.Height, b.Contenedor.Height);

            float ancho = x;
            float alto = y;
            TextBoxBase texto = control as TextBoxBase;
            if (control is ButtonBase && !control.AutoSize)
            {
                ancho = Math.Min(x, MaximoAnchoBoton);
                alto = Math.Min(y, MaximoAltoBoton);
            }
            else if ((texto != null && !texto.Multiline) || control is ComboBox ||
                     control is DateTimePicker || control is NumericUpDown)
            {
                ancho = Math.Min(x, MaximoAnchoCampo);
                alto = 1f;      // el alto lo define la letra
            }
            else if (control is BuscadorGrilla)
            {
                alto = letra;
            }

            control.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            Rectangle r = b.Limites;
            control.SetBounds(
                (int)(r.X * x), (int)(r.Y * y),
                (int)(r.Width * ancho), (int)(r.Height * alto));
        }

        // Implementa la funcionalidad Factor que comparten los formularios de la aplicación.
        private static float Factor(int actual, int original)
        {
            return original <= 0 ? 1f : Math.Max(MinimoEscala, (float)actual / original);
        }

        // Implementa la funcionalidad Letra que comparten los formularios de la aplicación.
        private Font Letra(Font original, float factor)
        {
            string clave = original.FontFamily.Name + "|" + original.Size + "|" + original.Style + "|" + factor;
            Font fuente;
            if (!letras.TryGetValue(clave, out fuente))
            {
                fuente = factor == 1f ? original
                    : new Font(original.FontFamily, original.Size * factor, original.Style, original.Unit);
                letras[clave] = fuente;
            }
            return fuente;
        }
    }
}
