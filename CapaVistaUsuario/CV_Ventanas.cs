using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CapaComun;

namespace CapaVistaUsuario
{
    /// <summary>
    /// Administra las ventanas hijas del formulario principal (area gris):
    /// admite hasta cuatro abiertas y permite dividir el area entre ellas, arrastrandolas
    /// por la barra de titulo a un borde (mitad) o a una esquina (cuarto), o desde el menu "Ventana".
    /// </summary>
    public class CV_Ventanas
    {
        public const int Maximo = 4;
        private const int MargenBorde = 40;     // distancia al borde para que la ventana se encaje

        // Zonas como fraccion del area gris: asi se conservan al cambiar el tamaño del principal.
        private static readonly RectangleF Completa = new RectangleF(0f, 0f, 1f, 1f);
        private static readonly RectangleF Izquierda = new RectangleF(0f, 0f, .5f, 1f);
        private static readonly RectangleF Derecha = new RectangleF(.5f, 0f, .5f, 1f);
        private static readonly RectangleF Arriba = new RectangleF(0f, 0f, 1f, .5f);
        private static readonly RectangleF Abajo = new RectangleF(0f, .5f, 1f, .5f);
        private static readonly RectangleF ArribaIzquierda = new RectangleF(0f, 0f, .5f, .5f);
        private static readonly RectangleF ArribaDerecha = new RectangleF(.5f, 0f, .5f, .5f);
        private static readonly RectangleF AbajoIzquierda = new RectangleF(0f, .5f, .5f, .5f);
        private static readonly RectangleF AbajoDerecha = new RectangleF(.5f, .5f, .5f, .5f);

        private readonly Form principal;
        private readonly MdiClient area;
        private readonly Dictionary<Form, RectangleF> zonas = new Dictionary<Form, RectangleF>();
        private readonly VistaPrevia vista = new VistaPrevia();
        private Rectangle limitesAlArrastrar;
        private Form arrastrada;

        public CV_Ventanas(Form principal)
        {
            this.principal = principal;
            area = principal.Controls.OfType<MdiClient>().First();
            area.SizeChanged += (s, e) => Reacomodar();
        }

        /// <summary>Abre la ventana ocupando todo el area gris. Si ya hay cuatro, avisa y no la abre.</summary>
        public void Abrir(Form ventana)
        {
            if (Abiertas().Count >= Maximo)
            {
                ventana.Dispose();
                MessageBox.Show(Idioma.Texto("Msg_MaximoVentanas"), Idioma.Texto("Ventana"),
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            ventana.MdiParent = principal;
            ventana.StartPosition = FormStartPosition.Manual;
            ventana.FormBorderStyle = FormBorderStyle.Sizable;
            ventana.MaximizeBox = true;
            ventana.MinimizeBox = true;
            ventana.MaximumSize = Size.Empty;
            ventana.MinimumSize = Size.Empty;
            ventana.Show();
            if (ventana.IsDisposed)
            {
                return;     // el propio formulario se cerro al cargar
            }

            CV_Escalado.Adaptar(ventana);
            ventana.ResizeBegin += AlEmpezarArrastre;
            ventana.Move += AlMover;
            ventana.ResizeEnd += AlSoltar;
            ventana.Resize += AlCambiarTamano;
            ventana.FormClosed += (s, e) =>
            {
                zonas.Remove(ventana);
                vista.Hide();
            };
            Encajar(ventana, Completa);
        }

        /// <summary>La ventana activa ocupa toda el area.</summary>
        public void PantallaCompleta()
        {
            Form activa = principal.ActiveMdiChild;
            if (activa != null)
            {
                Encajar(activa, Completa);
            }
        }

        // Implementa el comportamiento DosColumnas utilizado por la interfaz de la aplicación.
        public void DosColumnas()
        {
            Distribuir(Izquierda, Derecha);
        }

        // Implementa el comportamiento DosFilas utilizado por la interfaz de la aplicación.
        public void DosFilas()
        {
            Distribuir(Arriba, Abajo);
        }

        // Implementa el comportamiento TresVentanas utilizado por la interfaz de la aplicación.
        public void TresVentanas()
        {
            Distribuir(Izquierda, ArribaDerecha, AbajoDerecha);
        }

        // Implementa el comportamiento CuatroVentanas utilizado por la interfaz de la aplicación.
        public void CuatroVentanas()
        {
            Distribuir(ArribaIzquierda, ArribaDerecha, AbajoIzquierda, AbajoDerecha);
        }

        // Implementa el comportamiento Abiertas utilizado por la interfaz de la aplicación.
        private List<Form> Abiertas()
        {
            return principal.MdiChildren.Where(f => !f.IsDisposed && f.Visible).ToList();
        }

        // Reparte las ventanas abiertas en las zonas, empezando por la activa.
        private void Distribuir(params RectangleF[] destino)
        {
            Form activa = principal.ActiveMdiChild;
            List<Form> ventanas = Abiertas().OrderBy(f => f == activa ? 0 : 1).ToList();
            for (int i = 0; i < ventanas.Count; i++)
            {
                Encajar(ventanas[i], destino[i % destino.Length]);
            }
            if (activa != null)
            {
                activa.Activate();
            }
        }

        // Implementa el comportamiento Encajar utilizado por la interfaz de la aplicación.
        private void Encajar(Form ventana, RectangleF zona)
        {
            zonas[ventana] = zona;
            if (ventana.WindowState != FormWindowState.Normal)
            {
                ventana.WindowState = FormWindowState.Normal;
            }
            ventana.Bounds = EnArea(zona);
        }

        // Implementa el comportamiento EnArea utilizado por la interfaz de la aplicación.
        private Rectangle EnArea(RectangleF zona)
        {
            Size total = area.ClientSize;
            int x = (int)(zona.X * total.Width);
            int y = (int)(zona.Y * total.Height);
            return new Rectangle(x, y,
                (int)(zona.Right * total.Width) - x,
                (int)(zona.Bottom * total.Height) - y);
        }

        // Implementa el comportamiento Reacomodar utilizado por la interfaz de la aplicación.
        private void Reacomodar()
        {
            if (principal.WindowState == FormWindowState.Minimized || area.ClientSize.Width <= 0)
            {
                return;
            }
            foreach (KeyValuePair<Form, RectangleF> par in zonas.ToList())
            {
                if (!par.Key.IsDisposed && par.Key.WindowState == FormWindowState.Normal)
                {
                    par.Key.Bounds = EnArea(par.Value);
                }
            }
        }

        // El boton maximizar de Windows se convierte en "pantalla completa" sin tapar la division de las demas.
        private void AlCambiarTamano(object sender, EventArgs e)
        {
            Form ventana = (Form)sender;
            if (ventana.WindowState == FormWindowState.Maximized)
            {
                principal.BeginInvoke(new Action(() =>
                {
                    if (!ventana.IsDisposed)
                    {
                        Encajar(ventana, Completa);
                    }
                }));
            }
        }

        // Implementa el comportamiento AlEmpezarArrastre utilizado por la interfaz de la aplicación.
        private void AlEmpezarArrastre(object sender, EventArgs e)
        {
            arrastrada = (Form)sender;
            limitesAlArrastrar = arrastrada.Bounds;
        }

        // Mientras se arrastra se muestra sombreado el lugar donde va a quedar la ventana.
        private void AlMover(object sender, EventArgs e)
        {
            if (sender != arrastrada || arrastrada.Size != limitesAlArrastrar.Size ||
                Control.MouseButtons != MouseButtons.Left)
            {
                return;
            }

            RectangleF? zona = ZonaEn(area.PointToClient(Cursor.Position));
            if (zona == null)
            {
                vista.Hide();
                return;
            }

            vista.Bounds = area.RectangleToScreen(EnArea(zona.Value));
            if (!vista.Visible)
            {
                vista.Show(principal);
            }
        }

        // Implementa el comportamiento AlSoltar utilizado por la interfaz de la aplicación.
        private void AlSoltar(object sender, EventArgs e)
        {
            Form ventana = (Form)sender;
            arrastrada = null;
            vista.Hide();

            if (ventana.Size != limitesAlArrastrar.Size)
            {
                zonas.Remove(ventana);      // la estiraron a mano: queda libre
                return;
            }
            if (ventana.Location == limitesAlArrastrar.Location)
            {
                return;
            }

            Point cursor = area.PointToClient(Cursor.Position);
            RectangleF? zona = ZonaEn(cursor);
            if (zona != null)
            {
                Encajar(ventana, zona.Value);
            }
            else if (zonas.Remove(ventana))
            {
                // Se saco de su lugar: vuelve a ser una ventana flotante bajo el cursor.
                Size libre = new Size(area.ClientSize.Width * 3 / 5, area.ClientSize.Height * 3 / 4);
                ventana.Bounds = new Rectangle(
                    Math.Max(0, Math.Min(cursor.X - libre.Width / 2, area.ClientSize.Width - libre.Width)),
                    Math.Max(0, Math.Min(cursor.Y - 10, area.ClientSize.Height - libre.Height)),
                    libre.Width, libre.Height);
            }
        }

        // Implementa el comportamiento ZonaEn utilizado por la interfaz de la aplicación.
        private RectangleF? ZonaEn(Point p)
        {
            Size total = area.ClientSize;
            bool izquierda = p.X <= MargenBorde;
            bool derecha = p.X >= total.Width - MargenBorde;
            bool superior = p.Y <= total.Height / 4;
            bool inferior = p.Y >= total.Height * 3 / 4;

            if (izquierda)
            {
                return superior ? ArribaIzquierda : inferior ? AbajoIzquierda : Izquierda;
            }
            if (derecha)
            {
                return superior ? ArribaDerecha : inferior ? AbajoDerecha : Derecha;
            }
            if (p.Y <= MargenBorde / 2)
            {
                return Completa;
            }
            if (p.Y >= total.Height - MargenBorde)
            {
                return Abajo;
            }
            return null;
        }

        // Rectangulo translucido que no toma el foco ni los clics.
        private class VistaPrevia : Form
        {
            public VistaPrevia()
            {
                FormBorderStyle = FormBorderStyle.None;
                ShowInTaskbar = false;
                StartPosition = FormStartPosition.Manual;
                BackColor = SystemColors.Highlight;
                Opacity = 0.3;
            }

            protected override bool ShowWithoutActivation
            {
                get { return true; }
            }

            protected override CreateParams CreateParams
            {
                get
                {
                    const int WS_EX_TRANSPARENT = 0x20;
                    const int WS_EX_NOACTIVATE = 0x08000000;
                    CreateParams parametros = base.CreateParams;
                    parametros.ExStyle |= WS_EX_TRANSPARENT | WS_EX_NOACTIVATE;
                    return parametros;
                }
            }
        }
    }
}
