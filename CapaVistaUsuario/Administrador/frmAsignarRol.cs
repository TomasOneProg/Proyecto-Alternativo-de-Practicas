using System;
using System.Windows.Forms;
using CapaComun;
using CapaLogicaNegocio;
using CapaVistaUsuario;
using CapaLogicaNegocio.Administrador;

namespace CapaVistaUsuario.Administrador
{
    /// <summary>frmAsignarRol: formulario de administración que presenta los datos al usuario y coordina las acciones con la capa de lógica de negocio.</summary>
    public partial class frmAsignarRol : Form
    {
        CN_UsuariosGrupos Roles = new CN_UsuariosGrupos();

        public frmAsignarRol()
        {
            InitializeComponent();
            BuscadorGrilla.Agregar(dgvUsuarios, "Usuario", "Grupo");
        }

        // Inicializa el formulario y prepara los controles y dependencias que participan en la operación.
        private void frmAsignarRol_Load(object sender, EventArgs e)
        {
            dgvUsuarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsuarios.ReadOnly = true;
            dgvUsuarios.MultiSelect = false;
            dgvUsuarios.AllowUserToAddRows = false;

            this.Text = Idioma.Texto("AsignarRol_Titulo");
            lblRol.Text = Idioma.Texto("RolUsuario");
            btnGuardar.Text = Idioma.Texto("Btn_GuardarRol");
            btnSalir.Text = Idioma.Texto("Btn_Salir");

            new CN_LlenarCombos(cmbGrupo, "Grupos", "IdGrupo", "Grupo");
            MostrarUsuarios();
        }

        // Obtiene y presenta la información necesaria para el funcionamiento del formulario.
        private void MostrarUsuarios()
        {
            dgvUsuarios.DataSource = Roles.MostrarUsuariosConRol();
        }

        // Implementa el comportamiento dgvUsuarios_CellClick utilizado por el formulario y sus controles.
        private void dgvUsuarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvUsuarios.SelectedRows.Count == 0) return;
            var fila = dgvUsuarios.SelectedRows[0];
            lblIdUsuario.Text = fila.Cells["IdUsuario"].Value.ToString();
            if (fila.Cells["IdGrupo"].Value != DBNull.Value && fila.Cells["IdGrupo"].Value != null)
            {
                cmbGrupo.SelectedValue = Convert.ToInt32(fila.Cells["IdGrupo"].Value);
            }
            else
            {
                cmbGrupo.SelectedIndex = -1;
            }
        }

        // Implementa el comportamiento btnGuardar_Click utilizado por el formulario y sus controles.
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (Convert.ToInt32(lblIdUsuario.Text) == 0)
            {
                MessageBox.Show(Idioma.Texto("Msg_SeleccioneUsuario"));
                return;
            }
            if (cmbGrupo.SelectedValue == null)
            {
                MessageBox.Show(Idioma.Texto("Msg_SeleccioneRol"));
                return;
            }
            try
            {
                Roles.IdUsuario = Convert.ToInt32(lblIdUsuario.Text);
                Roles.IdGrupo = Convert.ToInt32(cmbGrupo.SelectedValue);
                Roles.AsignarGrupo();
                new CL_clsBitacora("Asignación de rol",
                    "Usuario " + lblIdUsuario.Text + " -> " + cmbGrupo.Text, "frmAsignarRol");
                MessageBox.Show(Idioma.Texto("Msg_RolGuardado"));
                MostrarUsuarios();
            }
            catch (Exception ex)
            {
                CV_ExcepcionBitacora.RegistrarYMostrar(ex, Name);
            }
        }

        // Implementa el comportamiento btnSalir_Click utilizado por el formulario y sus controles.
        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
