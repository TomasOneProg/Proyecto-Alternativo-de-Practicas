using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using CapaLogicaNegocio.Ventas;

namespace CapaVistaUsuario.Ventas
{
    /// <summary>Administración de recetas con hasta 30 ingredientes, unidad y cantidad requerida.</summary>
    public class frmControlrecetas : Form
    {
        private readonly CN_ControlRecetas recetas = new CN_ControlRecetas();
        private readonly TextBox txtNombre = new TextBox();
        private readonly ComboBox cmbCantidadIngredientes = new ComboBox();
        private readonly ComboBox[] cmbIngredientes = new ComboBox[30];
        private readonly ComboBox[] cmbUnidades = new ComboBox[30];
        private readonly TextBox[] txtCantidades = new TextBox[30];
        private readonly Label[] lblIngredientes = new Label[30];
        private readonly DataGridView dgvRecetas = new DataGridView();
        private readonly DataGridView dgvDetalle = new DataGridView();
        private readonly Button btnGuardar = new Button();
        private readonly Button btnAgregar = new Button();
        private readonly Button btnEliminar = new Button();
        private readonly Panel pnlIngredientes = new Panel();
        private static readonly string[] Unidades = { "gr", "Kg", "Ml", "L", "Unidad", "Porciones", "Pack", "Bulto", "Pedazos" };

        public frmControlrecetas()
        {
            Name = "frmControlrecetas";
            Text = "Control de recetas";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(1050, 700);
            ClientSize = new Size(1180, 800);
            AutoScaleMode = AutoScaleMode.Font;

            Label lblNombre = new Label { Text = "Nombre de la receta:", AutoSize = true, Location = new Point(18, 20) };
            txtNombre.Name = "txtNombreReceta";
            txtNombre.Location = new Point(155, 16);
            txtNombre.Size = new Size(300, 24);
            txtNombre.MaxLength = 120;

            Label lblCantidad = new Label { Text = "Cantidad de ingredientes:", AutoSize = true, Location = new Point(18, 56) };
            cmbCantidadIngredientes.Name = "cantidadingredientes";
            cmbCantidadIngredientes.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCantidadIngredientes.Location = new Point(190, 52);
            cmbCantidadIngredientes.Size = new Size(80, 24);
            for (int i = 1; i <= 30; i++) cmbCantidadIngredientes.Items.Add(i);
            cmbCantidadIngredientes.SelectedIndexChanged += (s, e) => ActualizarIngredientes();

            Label lblColumnaIngrediente = new Label { Text = "Ingrediente", AutoSize = true, Font = new Font(Font, FontStyle.Bold), Location = new Point(130, 96) };
            Label lblColumnaUnidad = new Label { Text = "Tipo de cantidad", AutoSize = true, Font = new Font(Font, FontStyle.Bold), Location = new Point(395, 96) };
            Label lblColumnaCantidad = new Label { Text = "Cantidad requerida", AutoSize = true, Font = new Font(Font, FontStyle.Bold), Location = new Point(500, 96) };
            Label lblAyuda = new Label { Text = "Al elegir la cantidad, aparecerá una fila por cada ingrediente.", AutoSize = true, ForeColor = Color.DimGray, Location = new Point(18, 82) };

            pnlIngredientes.Location = new Point(18, 120);
            pnlIngredientes.Size = new Size(650, 538);
            pnlIngredientes.AutoScroll = true;
            for (int i = 0; i < 30; i++)
            {
                int indice = i;
                int y = 8 + i * 36;

                lblIngredientes[i] = new Label
                {
                    Text = "Ingrediente " + (i + 1) + ":",
                    AutoSize = true,
                    Location = new Point(4, y + 4)
                };

                cmbIngredientes[i] = new ComboBox
                {
                    Name = "Ingredientes" + (i + 1),
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    Location = new Point(112, y),
                    Size = new Size(260, 24),
                    Visible = false,
                    Enabled = false
                };

                cmbIngredientes[i].SelectedIndexChanged += (s, e) =>
                    AsignarUnidadProducto(indice);

                cmbUnidades[i] = new ComboBox
                {
                    Name = "TipoUnidad" + (i + 1),
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    Location = new Point(380, y),
                    Size = new Size(110, 24),
                    Visible = false,
                    Enabled = false
                };

                cmbUnidades[i].Items.AddRange(Unidades);

                txtCantidades[i] = new TextBox
                {
                    Name = "CantidadRequerida" + (i + 1),
                    Location = new Point(500, y),
                    Size = new Size(100, 24),
                    Visible = false,
                    Enabled = false
                };

                pnlIngredientes.Controls.AddRange(new Control[]
                {
                    lblIngredientes[i],
                    cmbIngredientes[i],
                    cmbUnidades[i],
                    txtCantidades[i]
                });

                lblIngredientes[i].Visible = false;
            }

            dgvRecetas.Name = "dgvRecetas";
            dgvRecetas.Location = new Point(690, 18);
            dgvRecetas.Size = new Size(470, 245);
            dgvRecetas.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvRecetas.ReadOnly = true;
            dgvRecetas.AllowUserToAddRows = false;
            dgvRecetas.AllowUserToDeleteRows = false;
            dgvRecetas.MultiSelect = false;
            dgvRecetas.RowHeadersVisible = false;
            dgvRecetas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRecetas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRecetas.SelectionChanged += (s, e) => CargarDetalleSeleccionado();

            Label lblDetalle = new Label { Text = "Ingredientes de la receta seleccionada", AutoSize = true, Location = new Point(690, 275) };
            dgvDetalle.Name = "dgvDetalleIngredientes";
            dgvDetalle.Location = new Point(690, 298);
            dgvDetalle.Size = new Size(470, 360);
            dgvDetalle.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvDetalle.ReadOnly = true;
            dgvDetalle.AllowUserToAddRows = false;
            dgvDetalle.AllowUserToDeleteRows = false;
            dgvDetalle.MultiSelect = false;
            dgvDetalle.RowHeadersVisible = false;
            dgvDetalle.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetalle.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            btnGuardar.Name = "btnGuardarRecetaNueva";
            btnGuardar.Text = "Guardar Receta Nueva";
            btnGuardar.Location = new Point(18, 680);
            btnGuardar.Size = new Size(190, 34);
            btnGuardar.Click += (s, e) => GuardarReceta();

            btnAgregar.Name = "btnAgregar";
            btnAgregar.Text = "Agregar";
            btnAgregar.Location = new Point(690, 680);
            btnAgregar.Size = new Size(120, 34);
            btnAgregar.Click += (s, e) => LimpiarFormulario();

            btnEliminar.Name = "btnEliminar";
            btnEliminar.Text = "Eliminar";
            btnEliminar.Location = new Point(820, 680);
            btnEliminar.Size = new Size(120, 34);
            btnEliminar.Click += (s, e) => EliminarReceta();

            Controls.AddRange(new Control[] { lblNombre, txtNombre, lblCantidad, cmbCantidadIngredientes, lblAyuda, lblColumnaIngrediente, lblColumnaUnidad, lblColumnaCantidad,
                pnlIngredientes, dgvRecetas, lblDetalle, dgvDetalle, btnGuardar, btnAgregar, btnEliminar });

            CargarProductos();
            CargarRecetas();
            ActualizarIngredientes();
        }

        private void CargarProductos()
        {
            DataTable productos = recetas.ProductosDisponibles();
            DataTable opciones = productos.Copy();

            opciones.Columns.Add("Etiqueta", typeof(string));

            foreach (DataRow fila in opciones.Rows)
            {
                string medida = Convert.ToString(fila["Medida"]);

                fila["Etiqueta"] = string.IsNullOrWhiteSpace(medida)
                    ? Convert.ToString(fila["Nombre"])
                    : Convert.ToString(fila["Nombre"]) + " (" + medida + ")";
            }

            foreach (ComboBox combo in cmbIngredientes)
            {
                combo.DataSource = opciones.Copy();
                combo.DisplayMember = "Etiqueta";
                combo.ValueMember = "IdProducto";
                combo.SelectedIndex = -1;
            }
        }

        private void ActualizarIngredientes()
        {
            int cantidad = cmbCantidadIngredientes.SelectedItem == null ? 0 : Convert.ToInt32(cmbCantidadIngredientes.SelectedItem);
            for (int i = 0; i < 30; i++)
            {
                bool activo = i < cantidad;
                lblIngredientes[i].Visible = activo;
                cmbIngredientes[i].Visible = cmbUnidades[i].Visible = txtCantidades[i].Visible = activo;
                cmbIngredientes[i].Enabled = cmbUnidades[i].Enabled = txtCantidades[i].Enabled = activo;
                if (!activo)
                {
                    cmbIngredientes[i].SelectedIndex = -1;
                    cmbUnidades[i].SelectedIndex = -1;
                    txtCantidades[i].Clear();
                }
            }
        }

        private void CargarRecetas()
        {
            dgvRecetas.DataSource = recetas.Listar();
            if (dgvRecetas.Columns.Contains("IdReceta")) dgvRecetas.Columns["IdReceta"].HeaderText = "ID";
            if (dgvRecetas.Columns.Contains("Nombre")) dgvRecetas.Columns["Nombre"].HeaderText = "Receta";
            if (dgvRecetas.Columns.Contains("CantidadIngredientes")) dgvRecetas.Columns["CantidadIngredientes"].HeaderText = "Cantidad de ingredientes";
            CargarDetalleSeleccionado();
        }


        private void CargarDetalleSeleccionado()
        {
            if (dgvRecetas.CurrentRow == null || !dgvRecetas.Columns.Contains("IdReceta"))
            {
                dgvDetalle.DataSource = null;
                return;
            }

            try
            {
                int id = Convert.ToInt32(dgvRecetas.CurrentRow.Cells["IdReceta"].Value);
                dgvDetalle.DataSource = recetas.Detalle(id);

                if (dgvDetalle.Columns.Contains("Numero"))
                    dgvDetalle.Columns["Numero"].HeaderText = "N°";
                if (dgvDetalle.Columns.Contains("Producto"))
                    dgvDetalle.Columns["Producto"].HeaderText = "Ingrediente";
                if (dgvDetalle.Columns.Contains("Unidad"))
                    dgvDetalle.Columns["Unidad"].HeaderText = "Tipo de cantidad";
                if (dgvDetalle.Columns.Contains("Cantidad"))
                    dgvDetalle.Columns["Cantidad"].HeaderText = "Cantidad requerida";
            }
            catch (Exception ex)
            {
                dgvDetalle.DataSource = null;
                MessageBox.Show(
                    "No se pudieron cargar los detalles. " + ex.Message,
                    Text,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void GuardarReceta()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtNombre.Text)) throw new InvalidOperationException("Escriba el nombre de la receta.");
                if (cmbCantidadIngredientes.SelectedItem == null) throw new InvalidOperationException("Seleccione entre 1 y 30 ingredientes.");
                int cantidad = Convert.ToInt32(cmbCantidadIngredientes.SelectedItem);
                List<int> productos = new List<int>();
                List<string> unidades = new List<string>();
                List<decimal> cantidades = new List<decimal>();
                for (int i = 0; i < cantidad; i++)
                {
                    if (cmbIngredientes[i].SelectedIndex < 0 || cmbIngredientes[i].SelectedValue == null)
                        throw new InvalidOperationException("Seleccione el producto del ingrediente " + (i + 1) + ".");
                    if (cmbUnidades[i].SelectedIndex < 0)
                        throw new InvalidOperationException("Seleccione el tipo de unidad del ingrediente " + (i + 1) + ".");
                    decimal valor;
                    if (!decimal.TryParse(txtCantidades[i].Text.Trim().Replace(',', '.'), NumberStyles.Number,
                        CultureInfo.InvariantCulture, out valor) || valor <= 0)
                        throw new InvalidOperationException("Ingrese una cantidad mayor que cero para el ingrediente " + (i + 1) + ".");
                    productos.Add(Convert.ToInt32(cmbIngredientes[i].SelectedValue));
                    unidades.Add(Convert.ToString(cmbUnidades[i].SelectedItem));
                    cantidades.Add(valor);
                }
                recetas.Insertar(txtNombre.Text, productos, unidades, cantidades);
                MessageBox.Show("La receta se guardó correctamente.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarFormulario();
                CargarRecetas();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo guardar la receta: " + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarFormulario()
        {
            txtNombre.Clear();
            cmbCantidadIngredientes.SelectedIndex = -1;
            foreach (ComboBox combo in cmbIngredientes) combo.SelectedIndex = -1;
            foreach (ComboBox combo in cmbUnidades) combo.SelectedIndex = -1;
            foreach (TextBox caja in txtCantidades) caja.Clear();
            ActualizarIngredientes();
            txtNombre.Focus();
        }

        private void EliminarReceta()
        {
            if (dgvRecetas.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una receta para eliminar.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            int id = Convert.ToInt32(dgvRecetas.CurrentRow.Cells["IdReceta"].Value);
            string nombre = Convert.ToString(dgvRecetas.CurrentRow.Cells["Nombre"].Value);
            if (MessageBox.Show("¿Desea eliminar la receta \"" + nombre + "\"?", Text,
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try { recetas.Eliminar(id); CargarRecetas(); }
            catch (Exception ex) { MessageBox.Show("No se pudo eliminar la receta: " + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void AsignarUnidadProducto(int indice)
        {
            if (cmbIngredientes[indice].SelectedIndex < 0 ||
                cmbIngredientes[indice].SelectedItem == null)
            {
                cmbUnidades[indice].SelectedIndex = -1;
                return;
            }

            DataRowView producto = cmbIngredientes[indice].SelectedItem as DataRowView;

            if (producto == null || !producto.Row.Table.Columns.Contains("Medida"))
            {
                cmbUnidades[indice].SelectedIndex = -1;
                return;
            }

            string medidaProducto = Convert.ToString(producto["Medida"]).Trim();

            int indiceUnidad = -1;

            for (int i = 0; i < cmbUnidades[indice].Items.Count; i++)
            {
                string unidadDisponible = Convert.ToString(cmbUnidades[indice].Items[i]);

                if (string.Equals(
                        unidadDisponible,
                        medidaProducto,
                        StringComparison.OrdinalIgnoreCase))
                {
                    indiceUnidad = i;
                    break;
                }
            }

            cmbUnidades[indice].SelectedIndex = indiceUnidad;
        }
    }
}