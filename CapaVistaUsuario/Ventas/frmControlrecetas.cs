using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using CapaLogicaNegocio.Ventas;

namespace CapaVistaUsuario.Ventas
{
    /// <summary>Alta y baja de recetas con hasta 30 productos activos.</summary>
    public class frmControlrecetas : Form
    {
        private readonly CN_ControlRecetas recetas = new CN_ControlRecetas();
        private readonly TextBox txtNombre = new TextBox();
        private readonly ComboBox cmbCantidadIngredientes = new ComboBox();
        private readonly ComboBox[] cmbIngredientes = new ComboBox[30];
        private readonly Label[] lblIngredientes = new Label[30];
        private readonly DataGridView dgvRecetas = new DataGridView();
        private readonly Button btnGuardar = new Button();
        private readonly Button btnAgregar = new Button();
        private readonly Button btnEliminar = new Button();
        private readonly Panel pnlIngredientes = new Panel();

        public frmControlrecetas()
        {
            Name = "frmControlrecetas";
            Text = "Control de recetas";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(900, 650);
            ClientSize = new Size(1100, 760);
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

            pnlIngredientes.Location = new Point(18, 88);
            pnlIngredientes.Size = new Size(500, 390);
            pnlIngredientes.AutoScroll = true;
            for (int i = 0; i < 30; i++)
            {
                lblIngredientes[i] = new Label {
                    Text = "Ingrediente " + (i + 1) + ":",
                    AutoSize = true,
                    Location = new Point(4, 8 + i * 34)
                };
                cmbIngredientes[i] = new ComboBox {
                    Name = "Ingredientes" + (i + 1),
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    Location = new Point(115, 4 + i * 34),
                    Size = new Size(350, 24),
                    Visible = false,
                    Enabled = false
                };
                pnlIngredientes.Controls.Add(lblIngredientes[i]);
                pnlIngredientes.Controls.Add(cmbIngredientes[i]);
                lblIngredientes[i].Visible = false;
            }

            dgvRecetas.Name = "dgvRecetas";
            dgvRecetas.Location = new Point(535, 18);
            dgvRecetas.Size = new Size(545, 460);
            dgvRecetas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvRecetas.ReadOnly = true;
            dgvRecetas.AllowUserToAddRows = false;
            dgvRecetas.AllowUserToDeleteRows = false;
            dgvRecetas.MultiSelect = false;
            dgvRecetas.RowHeadersVisible = false;
            dgvRecetas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRecetas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            btnGuardar.Name = "btnGuardarRecetaNueva";
            btnGuardar.Text = "Guardar Receta Nueva";
            btnGuardar.Location = new Point(18, 495);
            btnGuardar.Size = new Size(190, 34);
            btnGuardar.Click += (s, e) => GuardarReceta();

            btnAgregar.Name = "btnAgregar";
            btnAgregar.Text = "Agregar";
            btnAgregar.Location = new Point(535, 495);
            btnAgregar.Size = new Size(120, 34);
            btnAgregar.Click += (s, e) => LimpiarFormulario();

            btnEliminar.Name = "btnEliminar";
            btnEliminar.Text = "Eliminar";
            btnEliminar.Location = new Point(665, 495);
            btnEliminar.Size = new Size(120, 34);
            btnEliminar.Click += (s, e) => EliminarReceta();

            Controls.AddRange(new Control[] { lblNombre, txtNombre, lblCantidad, cmbCantidadIngredientes,
                pnlIngredientes, dgvRecetas, btnGuardar, btnAgregar, btnEliminar });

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
            int cantidad = cmbCantidadIngredientes.SelectedItem == null
                ? 0 : Convert.ToInt32(cmbCantidadIngredientes.SelectedItem);
            for (int i = 0; i < 30; i++)
            {
                bool activo = i < cantidad;
                lblIngredientes[i].Visible = activo;
                cmbIngredientes[i].Visible = activo;
                cmbIngredientes[i].Enabled = activo;
                if (!activo) cmbIngredientes[i].SelectedIndex = -1;
            }
        }

        private void CargarRecetas()
        {
            dgvRecetas.DataSource = recetas.Listar();
            if (dgvRecetas.Columns.Contains("IdReceta"))
                dgvRecetas.Columns["IdReceta"].HeaderText = "ID";
            if (dgvRecetas.Columns.Contains("Nombre"))
                dgvRecetas.Columns["Nombre"].HeaderText = "Receta";
            if (dgvRecetas.Columns.Contains("CantidadIngredientes"))
                dgvRecetas.Columns["CantidadIngredientes"].HeaderText = "Ingredientes";
        }

        private void GuardarReceta()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtNombre.Text))
                    throw new InvalidOperationException("Escriba el nombre de la receta.");
                if (cmbCantidadIngredientes.SelectedItem == null)
                    throw new InvalidOperationException("Seleccione una cantidad de ingredientes entre 1 y 30.");

                int cantidad = Convert.ToInt32(cmbCantidadIngredientes.SelectedItem);
                List<int> seleccionados = new List<int>();
                for (int i = 0; i < cantidad; i++)
                {
                    if (cmbIngredientes[i].SelectedValue == null || cmbIngredientes[i].SelectedIndex < 0)
                        throw new InvalidOperationException("Seleccione un producto para el ingrediente " + (i + 1) + ".");
                    seleccionados.Add(Convert.ToInt32(cmbIngredientes[i].SelectedValue));
                }

                recetas.Insertar(txtNombre.Text, seleccionados);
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
            try
            {
                recetas.Eliminar(id);
                CargarRecetas();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo eliminar la receta: " + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
