using System;
using System.Windows.Forms;
using CapaComun;
using CapaLogicaNegocio;
using CapaLogicaNegocio.Compras;
using CapaVistaUsuario;

namespace CapaVistaUsuario.Compras
{
    /// <summary>frmProducto: formulario de la interfaz que permite consultar o gestionar la información de su módulo y coordina las acciones con la lógica de negocio.</summary>
    public partial class frmProducto : Form
    {
        CN_Producto Prod = new CN_Producto();
        private readonly CV_Obligatorios obligatorios = new CV_Obligatorios();

        public frmProducto()
        {
            InitializeComponent();

            BuscadorGrilla.Agregar(dgvProducto, "Nombre", "Marca", "Categoria");
        }

        // Inicializa el formulario y prepara los controles y dependencias que participan en la operación.
        private void frmProducto_Load(object sender, EventArgs e)
        {
            dgvProducto.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducto.ReadOnly = true;
            dgvProducto.MultiSelect = false;
            dgvProducto.AllowUserToAddRows = false;

            AplicarIdioma();
            CargarCombos();
            MostrarProductos();
            CV_Utiles.BloquearControles(this);
            CV_Botonera.btnFormularios(this, btnCancelar);
            CV_ABM_Permisos.AplicarModoLectura(this, PermisosSistema.Productos);
        }

        #region METODOS
        // Implementa el comportamiento AplicarIdioma utilizado por la interfaz de la aplicación.
        private void AplicarIdioma()
        {
            this.Text = Idioma.Texto("Prod_Titulo");
            lblNombre.Text = Idioma.Texto("Nombre");
            lblDescripcion.Text = Idioma.Texto("Descripcion");
            lblMarca.Text = Idioma.Texto("Marca");
            lblCategoria.Text = Idioma.Texto("Categoria");
            lblMedida.Text = Idioma.Texto("Medida");
            lblProveedor.Text = Idioma.Texto("Proveedor");
            btnAgregar.Text = Idioma.Texto("Btn_Agregar");
            btnModificar.Text = Idioma.Texto("Btn_Modificar");
            btnGuardar.Text = Idioma.Texto("Btn_Guardar");
            btnGuardaCambios.Text = Idioma.Texto("Btn_GuardarCambios");
            btnEliminar.Text = Idioma.Texto("Btn_Eliminar");
            btnCancelar.Text = Idioma.Texto("Btn_Cancelar");
            btnSalir.Text = Idioma.Texto("Btn_Salir");
        }

        // Obtiene y presenta la información necesaria para el funcionamiento del formulario.
        private void CargarCombos()
        {
            new CN_LlenarCombos(cmbProveedor, "Proveedor", "IdProveedor", "Nombre", "Activo = 1");
        }

        // Obtiene y presenta la información necesaria para el funcionamiento del formulario.
        private void MostrarProductos()
        {
            dgvProducto.DataSource = Prod.MostrarProducto();
        }

        // Implementa el comportamiento DatosValidos utilizado por la interfaz de la aplicación.
        private bool DatosValidos()
        {
            // Obligatorios todos menos la descripcion.
            if (!obligatorios.Validar(txtNombre, txtMarca, txtCategoria, cmbMedida, cmbProveedor))
            {
                return false;
            }
            return true;
        }

        // Caracteres no permitidos, cantidad invalida o producto repetido: se marca el campo y se explica.
        private void MarcarProductoInvalido(string mensaje)
        {
            Control campo = txtNombre;
            obligatorios.Marcar(campo);
            MessageBox.Show(mensaje, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            campo.Select();
        }

        // Prepara o transfiere los datos entre los controles y los objetos de negocio utilizados por el formulario.
        private void PasarDatos(bool modificar)
        {
            Prod.IdProducto = modificar ? Convert.ToInt32(lblID.Text) : 0;
            Prod.Nombre = txtNombre.Text.Trim();
            Prod.Descripcion = txtDescripcion.Text.Trim();
            Prod.Marca = txtMarca.Text.Trim();
            Prod.Categoria = txtCategoria.Text.Trim();
            Prod.Medida = cmbMedida.Text.Trim();
            Prod.IdProveedor = Convert.ToInt32(cmbProveedor.SelectedValue);
        }
        #endregion

        #region BOTONES
        // Implementa el comportamiento btnAgregar_Click utilizado por la interfaz de la aplicación.
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            CV_Utiles.DesbloquearControles(this);
            CV_Utiles.LimpiarControles(this);
            cmbProveedor.SelectedIndex = -1;
            lblID.Text = "0";
            CV_Botonera.btnFormularios(this, btnAgregar);
            txtNombre.Select();
        }

        // Alta: valida en pantalla y despues la capa de negocio vuelve a validar (duplicados, caracteres permitidos).
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!DatosValidos()) return;
            try
            {
                PasarDatos(false);
                Prod.InsertarProducto();
                new CL_clsBitacora("Alta de Producto", "Alta: " + txtNombre.Text.Trim(), "frmProducto");
                MessageBox.Show(Idioma.Texto("Msg_GuardadoOk"), Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                MostrarProductos();
                CV_Botonera.btnFormularios(this, btnGuardar);
                CV_Utiles.BloquearControles(this);
                CV_Utiles.LimpiarControles(this);
            }
            catch (InvalidOperationException ex)
            {
                MarcarProductoInvalido(ex.Message);
            }
            catch (Exception ex)
            {
                CV_ExcepcionBitacora.RegistrarYMostrar(ex, Name);
            }
        }

        // Implementa el comportamiento btnModificar_Click utilizado por la interfaz de la aplicación.
        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (Convert.ToInt32(lblID.Text) == 0)
            {
                MessageBox.Show(Idioma.Texto("Msg_SeleccioneRegistro"));
                return;
            }
            CargarSeleccion();
            CV_Utiles.DesbloquearControles(this);
            CV_Botonera.btnFormularios(this, btnModificar);
            txtNombre.Select();
        }

        // Implementa el comportamiento btnGuardaCambios_Click utilizado por la interfaz de la aplicación.
        private void btnGuardaCambios_Click(object sender, EventArgs e)
        {
            if (!DatosValidos()) return;
            try
            {
                PasarDatos(true);
                Prod.ModificarProducto();
                new CL_clsBitacora("Modificación de Producto", "Modifica id " + lblID.Text, "frmProducto");
                MessageBox.Show(Idioma.Texto("Msg_GuardadoOk"), Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                MostrarProductos();
                CV_Botonera.btnFormularios(this, btnGuardaCambios);
                CV_Utiles.BloquearControles(this);
                CV_Utiles.LimpiarControles(this);
                lblID.Text = "0";
            }
            catch (InvalidOperationException ex)
            {
                MarcarProductoInvalido(ex.Message);
            }
            catch (Exception ex)
            {
                CV_ExcepcionBitacora.RegistrarYMostrar(ex, Name);
            }
        }

        // Implementa el comportamiento btnCancelar_Click utilizado por la interfaz de la aplicación.
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            CV_Botonera.btnFormularios(this, btnCancelar);
            CV_Utiles.BloquearControles(this);
            CV_Utiles.LimpiarControles(this);
            lblID.Text = "0";
        }

        // Implementa el comportamiento btnEliminar_Click utilizado por la interfaz de la aplicación.
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (Convert.ToInt32(lblID.Text) == 0)
            {
                MessageBox.Show(Idioma.Texto("Msg_SeleccioneRegistro"));
                return;
            }
            DialogResult r = MessageBox.Show(Idioma.Texto("Msg_ConfirmEliminar"),
                Idioma.Texto("Btn_Eliminar"), MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (r == DialogResult.OK)
            {
                Prod.IdProducto = Convert.ToInt32(lblID.Text);
                Prod.EliminarProducto();
                new CL_clsBitacora("Baja de Producto", "Baja id " + lblID.Text, "frmProducto");
                MessageBox.Show(Idioma.Texto("Msg_BajaOk"), Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                MostrarProductos();
                CV_Utiles.LimpiarControles(this);
                lblID.Text = "0";
            }
        }

        // Implementa el comportamiento btnSalir_Click utilizado por la interfaz de la aplicación.
        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        #endregion

        // Implementa el comportamiento dgvProducto_CellClick utilizado por la interfaz de la aplicación.
        private void dgvProducto_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            CargarSeleccion();
        }

        /// <summary>Llena los campos con el registro seleccionado en la grilla.</summary>
        private void CargarSeleccion()
        {
            if (dgvProducto.SelectedRows.Count == 0) return;
            var f = dgvProducto.SelectedRows[0];
            lblID.Text = f.Cells["IdProducto"].Value.ToString();
            txtNombre.Text = f.Cells["Nombre"].Value.ToString();
            txtDescripcion.Text = f.Cells["Descripcion"].Value.ToString();
            txtMarca.Text = f.Cells["Marca"].Value.ToString();
            txtCategoria.Text = f.Cells["Categoria"].Value.ToString();
            cmbMedida.Text = f.Cells["Medida"].Value.ToString();
            if (f.Cells["IdProveedor"].Value != DBNull.Value && f.Cells["IdProveedor"].Value != null)
            {
                cmbProveedor.SelectedValue = Convert.ToInt32(f.Cells["IdProveedor"].Value);
            }
        }
    }
}
