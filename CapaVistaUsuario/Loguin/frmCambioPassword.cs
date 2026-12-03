using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaComun;
using CapaLogicaNegocio;
using CapaLogicaNegocio.Loguin;
using CapaVistaUsuario;

namespace CapaVistaUsuario.Loguin
{
    /// <summary>frmCambioPassword: formulario de la interfaz que permite consultar o gestionar la información de su módulo y coordina las acciones con la lógica de negocio.</summary>
    public partial class frmCambioPassword : Form
    {
        /// <summary>true cuando se abre desde el ingreso por una contraseña temporal: el cambio es obligatorio.</summary>
        public bool Forzado { get; set; }

        public frmCambioPassword()
        {
            InitializeComponent();
        }
        // Inicializa el formulario y prepara los controles y dependencias que participan en la operación.
        private void frmCambioPassword_Load(object sender, EventArgs e)
        {
            txtPassActual.UseSystemPasswordChar = true;
            txtPassNueva.UseSystemPasswordChar = true;
            txtPassNueva1.UseSystemPasswordChar = true;

            lblUsuario.Text = UserCache.Usuario;

            if (Forzado)
            {
                Text = Idioma.Texto("CambioObligatorio");
                Shown += (origen, args) => MessageBox.Show(Idioma.Texto("Msg_CambioObligatorio"), Text);
            }

        }

        // Implementa el comportamiento btnCambiar_Click utilizado por la interfaz de la aplicación.
        private void btnCambiar_Click(object sender, EventArgs e)
        {
            CL_clsCambioPass CP = new CL_clsCambioPass();
            try
            {
                CP.CambioPass(UserCache.Usuario, txtPassActual.Text, txtPassNueva.Text, txtPassNueva1.Text);
                if (Forzado)
                {
                    MessageBox.Show(Idioma.Texto("Msg_CambioObligatorioOk"), Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DialogResult = DialogResult.OK;
                    Close();
                    return;
                }
                MessageBox.Show(Idioma.Texto("Msg_CambioPassExitoso"), Idioma.Texto("Titulo_CambioExitoso"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Exclamation);

                Application.Exit();

            }
            catch (Exception ex)
            {
                CV_ExcepcionBitacora.RegistrarYMostrar(ex, Name, Idioma.Texto("Titulo_ErrorCambio"));
            }
        }

        // Implementa el comportamiento btnCancelar_Click utilizado por la interfaz de la aplicación.
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }
    }
}
