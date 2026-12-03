using System;
using System.Globalization;
using System.Windows.Forms;
using CapaComun;
using CapaLogicaNegocio;
using CapaLogicaNegocio.Compras;
using CapaVistaUsuario;

namespace CapaVistaUsuario.Compras
{
    /// <summary>frmStock: formulario de la interfaz que permite consultar o gestionar la información de su módulo y coordina las acciones con la lógica de negocio.</summary>
    public partial class frmStock : Form
    {
        CN_Stock Stk = new CN_Stock();
        private readonly CV_Obligatorios obligatorios = new CV_Obligatorios();

        // Campos nuevos del alcance: stock minimo/maximo (alertas) e historial de movimientos.
        private Label lblMinimo;
        private Label lblMaximo;
        private TextBox txtMinimo;
        private TextBox txtMaximo;
        private Button btnHistorial;
        private Label lblProveedorLote;
        private ComboBox cmbProveedorLote;
        private System.Data.DataTable productos;

        public frmStock()
        {
            InitializeComponent();
            CrearCamposStock();
            BuscadorGrilla.Agregar(dgvStock, "NumeroLote");
        }

        // Implementa el comportamiento CrearCamposStock utilizado por la interfaz de la aplicación.
        private void CrearCamposStock()
        {
            lblMinimo = new Label { AutoSize = true, Location = new System.Drawing.Point(360, 291) };
            txtMinimo = new TextBox { Name = "txtStockMinimo", Location = new System.Drawing.Point(470, 288), Size = new System.Drawing.Size(70, 20) };
            lblMaximo = new Label { AutoSize = true, Location = new System.Drawing.Point(548, 291) };
            txtMaximo = new TextBox { Name = "txtStockMaximo", Location = new System.Drawing.Point(610, 288), Size = new System.Drawing.Size(70, 20) };
            btnHistorial = new Button { Name = "btnHistorial", Location = new System.Drawing.Point(120, 320), Size = new System.Drawing.Size(150, 26) };
            btnHistorial.Click += btnHistorial_Click;
            lblProveedorLote = new Label { Name = "lblProveedorLote", AutoSize = true, Location = new System.Drawing.Point(360, 323) };
            cmbProveedorLote = new ComboBox
            {
                Name = "cmbProveedorLote",
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new System.Drawing.Point(470, 320),
                Size = new System.Drawing.Size(200, 21)
            };
            Controls.AddRange(new Control[] { lblMinimo, txtMinimo, lblMaximo, txtMaximo, btnHistorial, lblProveedorLote, cmbProveedorLote });

            // Al elegir el producto se propone su proveedor, que se puede cambiar (el lote puede venir de otro).
            cmbProducto.SelectedIndexChanged += (origen, args) =>
            {
                if (!cmbProducto.Enabled || cmbProducto.SelectedValue == null || productos == null) return;
                System.Data.DataRow[] filas = productos.Select("IdProducto = " + Convert.ToInt32(cmbProducto.SelectedValue));
                if (filas.Length > 0) cmbProveedorLote.SelectedValue = Convert.ToInt32(filas[0]["IdProveedor"]);
            };
        }

        // Muestra el historial de movimientos del producto del lote elegido (o de todos).
        private void btnHistorial_Click(object sender, EventArgs e)
        {
            int idProducto = 0;
            string nombre = "";
            if (Convert.ToInt32(lblID.Text) != 0 && cmbProducto.SelectedValue != null)
            {
                idProducto = Convert.ToInt32(cmbProducto.SelectedValue);
                nombre = cmbProducto.Text;
            }
            using (frmHistorialStock historial = new frmHistorialStock(idProducto, nombre))
            {
                CV_Escalado.Ampliar(historial);
                historial.ShowDialog(this);
            }
        }

        // Avisa los lotes cuya existencia llego al minimo configurado.
        private void MostrarAlertaStockBajo()
        {
            System.Data.DataTable bajos = Stk.LotesBajoMinimo();
            if (bajos.Rows.Count == 0) return;
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.AppendLine(Idioma.Texto("Stock_AlertaBajo"));
            foreach (System.Data.DataRow fila in bajos.Rows)
            {
                sb.AppendLine("- " + fila["Producto"] + " (" + fila["NumeroLote"] + "): " + fila["Cantidad"] +
                    " / " + Idioma.Texto("StockMinimoCorto") + " " + fila["StockMinimo"]);
            }
            MessageBox.Show(sb.ToString().TrimEnd(), Idioma.Texto("Stock_AlertaTitulo"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // Resalta en la grilla los lotes bajo el minimo (rojo) o por encima del maximo (amarillo).
        private void dgvStock_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || !dgvStock.Columns.Contains("StockMinimo")) return;
            DataGridViewRow fila = dgvStock.Rows[e.RowIndex];
            decimal cant;
            int min, max;
            if (!decimal.TryParse(Convert.ToString(fila.Cells["Cantidad"].Value), out cant)) return;
            int.TryParse(Convert.ToString(fila.Cells["StockMinimo"].Value), out min);
            int.TryParse(Convert.ToString(fila.Cells["StockMaximo"].Value), out max);
            if (min > 0 && cant <= min)
            {
                e.CellStyle.BackColor = System.Drawing.Color.FromArgb(255, 200, 200);
                e.CellStyle.ForeColor = System.Drawing.Color.Black;
            }
            else if (max > 0 && cant > max)
            {
                e.CellStyle.BackColor = System.Drawing.Color.FromArgb(255, 245, 180);
                e.CellStyle.ForeColor = System.Drawing.Color.Black;
            }
        }

        // Inicializa el formulario y prepara los controles y dependencias que participan en la operación.
        private void frmStock_Load(object sender, EventArgs e)
        {
            dgvStock.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStock.ReadOnly = true;
            dgvStock.MultiSelect = false;
            dgvStock.AllowUserToAddRows = false;

            dgvStock.CellFormatting += dgvStock_CellFormatting;

            AplicarIdioma();
            CargarCombos();
            MostrarStock();
            CV_Utiles.BloquearControles(this);
            CV_Botonera.btnFormularios(this, btnCancelar);
            CV_ABM_Permisos.AplicarModoLectura(this, PermisosSistema.Stock);
            MostrarAlertaStockBajo();
        }

        #region METODOS
        // Implementa el comportamiento AplicarIdioma utilizado por la interfaz de la aplicación.
        private void AplicarIdioma()
        {
            this.Text = Idioma.Texto("Stock_Titulo");
            lblProducto.Text = Idioma.Texto("Producto");
            lblNumeroLote.Text = Idioma.Texto("NumeroLote");
            lblCantidad.Text = Idioma.Texto("Cantidad");
            lblVencimiento.Text = Idioma.Texto("Vencimiento");
            lblPrecio.Text = Idioma.Texto("Precio");
            lblMinimo.Text = Idioma.Texto("StockMinimo");
            lblMaximo.Text = Idioma.Texto("StockMaximo");
            lblProveedorLote.Text = Idioma.Texto("Proveedor");
            btnHistorial.Text = Idioma.Texto("Btn_Historial");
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
            new CN_LlenarCombos(cmbProducto, "Producto", "IdProducto", "Nombre", "Activo = 1");
            new CN_LlenarCombos(cmbProveedorLote, "Proveedor", "IdProveedor", "Nombre", "Activo = 1");
            productos = new CapaLogicaNegocio.Compras.CN_Producto().MostrarProducto();
        }

        // Obtiene y presenta la información necesaria para el funcionamiento del formulario.
        private void MostrarStock()
        {
            dgvStock.DataSource = Stk.MostrarStock();
        }

        // Ademas de los obligatorios: cantidad positiva y el minimo no puede superar al maximo.
        private bool DatosValidos()
        {
            // Todos los campos son obligatorios.
            if (!obligatorios.Validar(cmbProducto, txtNumeroLote, txtCantidad, dtpVencimiento, txtPrecio, cmbProveedorLote))
            {
                return false;
            }
            decimal cant;
            if (!TryParseDecimalUsuario(txtCantidad.Text, out cant) || cant < 0m)
            {
                obligatorios.Marcar(txtCantidad);
                MessageBox.Show(Idioma.Texto("Msg_CantidadInvalida"));
                txtCantidad.Select();
                return false;
            }
            decimal precio;
            if (!TryParseDecimalUsuario(txtPrecio.Text, out precio) || precio < 0m)
            {
                obligatorios.Marcar(txtPrecio);
                MessageBox.Show(Idioma.Texto("Msg_PrecioInvalido"));
                txtPrecio.Select();
                return false;
            }

            // Minimo y maximo son opcionales (vacio o 0 = sin alerta); el maximo no puede ser menor que el minimo.
            int min = 0, max = 0;
            bool minOk = txtMinimo.Text.Trim().Length == 0 || (int.TryParse(txtMinimo.Text.Trim(), out min) && min >= 0);
            bool maxOk = txtMaximo.Text.Trim().Length == 0 || (int.TryParse(txtMaximo.Text.Trim(), out max) && max >= 0);
            if (!minOk || !maxOk || (max > 0 && max < min))
            {
                if (!minOk || (max > 0 && max < min)) obligatorios.Marcar(txtMinimo);
                if (!maxOk || (max > 0 && max < min)) obligatorios.Marcar(txtMaximo);
                MessageBox.Show(Idioma.Texto("Msg_MinMaxInvalido"));
                txtMinimo.Select();
                return false;
            }
            return true;
        }

        // Acepta coma o punto como separador decimal, sin depender de la cultura de Windows.
        // Ejemplos: 2,5 / 2.5 / 1.234,5 / 1,234.5.
        private bool TryParseDecimalUsuario(string texto, out decimal valor)
        {
            valor = 0m;
            if (string.IsNullOrWhiteSpace(texto)) return false;

            string numero = texto.Trim().Replace(" ", "");
            int ultimaComa = numero.LastIndexOf(',');
            int ultimoPunto = numero.LastIndexOf('.');
            if (ultimaComa >= 0 && ultimoPunto >= 0)
            {
                char separadorDecimal = ultimaComa > ultimoPunto ? ',' : '.';
                char separadorMiles = separadorDecimal == ',' ? '.' : ',';
                numero = numero.Replace(separadorMiles.ToString(), "");
                numero = numero.Replace(separadorDecimal, '.');
            }
            else if (ultimaComa >= 0)
            {
                numero = numero.Replace(',', '.');
            }

            return decimal.TryParse(numero, NumberStyles.Number, CultureInfo.InvariantCulture, out valor);
        }

        // Prepara o transfiere los datos entre los controles y los objetos de negocio utilizados por el formulario.
        private void PasarDatos(bool modificar)
        {
            Stk.IdStock = modificar ? Convert.ToInt32(lblID.Text) : 0;
            Stk.IdProducto = Convert.ToInt32(cmbProducto.SelectedValue);
            Stk.NumeroLote = txtNumeroLote.Text.Trim();
            decimal cantidad;
            if (!TryParseDecimalUsuario(txtCantidad.Text, out cantidad))
                throw new FormatException(Idioma.Texto("Msg_CantidadInvalida"));
            Stk.Cantidad = cantidad;
            Stk.FechaVencimiento = dtpVencimiento.Value;
            decimal precio;
            if (!TryParseDecimalUsuario(txtPrecio.Text, out precio))
                throw new FormatException(Idioma.Texto("Msg_PrecioInvalido"));
            Stk.Precio = precio;
            Stk.IdProveedor = Convert.ToInt32(cmbProveedorLote.SelectedValue);
            Stk.StockMinimo = txtMinimo.Text.Trim().Length == 0 ? 0 : Convert.ToInt32(txtMinimo.Text.Trim());
            Stk.StockMaximo = txtMaximo.Text.Trim().Length == 0 ? 0 : Convert.ToInt32(txtMaximo.Text.Trim());
        }
        #endregion

        #region BOTONES
        // Implementa el comportamiento btnAgregar_Click utilizado por la interfaz de la aplicación.
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            CV_Utiles.DesbloquearControles(this);
            CV_Utiles.LimpiarControles(this);
            cmbProducto.SelectedIndex = -1;
            cmbProveedorLote.SelectedIndex = -1;
            txtCantidad.Text = "0";
            txtPrecio.Text = "0";
            txtMinimo.Text = "0";
            txtMaximo.Text = "0";
            lblID.Text = "0";
            CV_Botonera.btnFormularios(this, btnAgregar);
            cmbProducto.Select();
        }

        // Implementa el comportamiento btnGuardar_Click utilizado por la interfaz de la aplicación.
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!DatosValidos()) return;
            try
            {
                PasarDatos(false);
                Stk.InsertarStock();
                new CL_clsBitacora("Ingreso de Stock", "Lote: " + txtNumeroLote.Text.Trim(), "frmStock");
                MessageBox.Show(Idioma.Texto("Msg_GuardadoOk"), Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                MostrarStock();
                CV_Botonera.btnFormularios(this, btnGuardar);
                CV_Utiles.BloquearControles(this);
                CV_Utiles.LimpiarControles(this);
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
            cmbProducto.Select();
        }

        // Implementa el comportamiento btnGuardaCambios_Click utilizado por la interfaz de la aplicación.
        private void btnGuardaCambios_Click(object sender, EventArgs e)
        {
            if (!DatosValidos()) return;
            try
            {
                PasarDatos(true);
                Stk.ModificarStock();
                new CL_clsBitacora("Modificación de Stock", "Modifica id " + lblID.Text, "frmStock");
                MessageBox.Show(Idioma.Texto("Msg_GuardadoOk"), Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                MostrarStock();
                CV_Botonera.btnFormularios(this, btnGuardaCambios);
                CV_Utiles.BloquearControles(this);
                CV_Utiles.LimpiarControles(this);
                lblID.Text = "0";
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
                Stk.IdStock = Convert.ToInt32(lblID.Text);
                Stk.EliminarStock();
                new CL_clsBitacora("Baja de Stock", "Baja id " + lblID.Text, "frmStock");
                MessageBox.Show(Idioma.Texto("Msg_BajaOk"), Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                MostrarStock();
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

        // Implementa el comportamiento dgvStock_CellClick utilizado por la interfaz de la aplicación.
        private void dgvStock_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            CargarSeleccion();
        }

        /// <summary>Llena los campos con el registro seleccionado en la grilla.</summary>
        private void CargarSeleccion()
        {
            if (dgvStock.SelectedRows.Count == 0) return;
            var f = dgvStock.SelectedRows[0];
            lblID.Text = f.Cells["IdStock"].Value.ToString();
            if (f.Cells["IdProducto"].Value != DBNull.Value && f.Cells["IdProducto"].Value != null)
            {
                cmbProducto.SelectedValue = Convert.ToInt32(f.Cells["IdProducto"].Value);
            }
            txtNumeroLote.Text = f.Cells["NumeroLote"].Value.ToString();
            txtCantidad.Text = f.Cells["Cantidad"].Value.ToString();
            if (f.Cells["FechaVencimiento"].Value != DBNull.Value && f.Cells["FechaVencimiento"].Value != null)
            {
                dtpVencimiento.Value = Convert.ToDateTime(f.Cells["FechaVencimiento"].Value);
            }
            txtPrecio.Text = f.Cells["Precio"].Value.ToString();
            if (f.Cells["IdProveedor"].Value != DBNull.Value && f.Cells["IdProveedor"].Value != null)
            {
                cmbProveedorLote.SelectedValue = Convert.ToInt32(f.Cells["IdProveedor"].Value);
            }
            else
            {
                cmbProveedorLote.SelectedIndex = -1;
            }
            txtMinimo.Text = f.Cells["StockMinimo"].Value.ToString();
            txtMaximo.Text = f.Cells["StockMaximo"].Value.ToString();
        }
    }
}
