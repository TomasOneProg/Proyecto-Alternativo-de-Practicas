using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using CapaComun;
using CapaLogicaNegocio.Ventas;

namespace CapaVistaUsuario.Ventas
{
    /// <summary>Administración de recetas con hasta 30 ingredientes, unidad y cantidad requerida.</summary>
    public class frmControlrecetas : Form
    {
        private readonly CN_ControlRecetas recetas = new CN_ControlRecetas();
        private readonly TextBox txtNombre = new TextBox();
        private readonly Label lblNombre = new Label();
        private readonly Label lblCantidad = new Label();
        private readonly Label lblColumnaIngrediente = new Label();
        private readonly Label lblColumnaUnidad = new Label();
        private readonly Label lblColumnaCantidad = new Label();
        private readonly Label lblAyuda = new Label();
        private readonly Label lblDetalle = new Label();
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
            Text = T("Control de recetas", "Recipe management", "Controle de receitas");
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(1050, 700);
            ClientSize = new Size(1180, 800);
            AutoScaleMode = AutoScaleMode.Font;

            lblNombre.Text = T("Nombre de la receta:", "Recipe name:", "Nome da receita:");
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(18, 20);
            txtNombre.Name = "txtNombreReceta";
            txtNombre.Location = new Point(155, 16);
            txtNombre.Size = new Size(300, 24);
            txtNombre.MaxLength = 120;

            lblCantidad.Text = T("Cantidad de ingredientes:", "Number of ingredients:", "Quantidade de ingredientes:");
            lblCantidad.AutoSize = true;
            lblCantidad.Location = new Point(18, 56);
            cmbCantidadIngredientes.Name = "cantidadingredientes";
            cmbCantidadIngredientes.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCantidadIngredientes.Location = new Point(190, 52);
            cmbCantidadIngredientes.Size = new Size(80, 24);
            for (int i = 1; i <= 30; i++) cmbCantidadIngredientes.Items.Add(i);
            cmbCantidadIngredientes.SelectedIndexChanged += (s, e) => ActualizarIngredientes();

            lblColumnaIngrediente.Text = T("Ingrediente", "Ingredient", "Ingrediente");
            lblColumnaIngrediente.AutoSize = true;
            lblColumnaIngrediente.Font = new Font(Font, FontStyle.Bold);
            lblColumnaIngrediente.Location = new Point(130, 96);
            lblColumnaUnidad.Text = T("Tipo de cantidad", "Unit type", "Tipo de unidade");
            lblColumnaUnidad.AutoSize = true;
            lblColumnaUnidad.Font = new Font(Font, FontStyle.Bold);
            lblColumnaUnidad.Location = new Point(395, 96);
            lblColumnaCantidad.Text = T("Cantidad requerida", "Required quantity", "Quantidade necessária");
            lblColumnaCantidad.AutoSize = true;
            lblColumnaCantidad.Font = new Font(Font, FontStyle.Bold);
            lblColumnaCantidad.Location = new Point(500, 96);
            lblAyuda.Text = T("Al elegir la cantidad, aparecerá una fila por cada ingrediente.", "A row will appear for each selected ingredient.", "Ao escolher a quantidade, aparecerá uma linha para cada ingrediente.");
            lblAyuda.AutoSize = true;
            lblAyuda.ForeColor = Color.DimGray;
            lblAyuda.Location = new Point(18, 82);

            pnlIngredientes.Location = new Point(18, 120);
            pnlIngredientes.Size = new Size(650, 538);
            pnlIngredientes.AutoScroll = true;
            for (int i = 0; i < 30; i++)
            {
                int indice = i;
                int y = 8 + i * 36;

                lblIngredientes[i] = new Label
                {
                    Text = T("Ingrediente ", "Ingredient ", "Ingrediente ") + (i + 1) + ":",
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

            lblDetalle.Text = T("Ingredientes de la receta seleccionada", "Ingredients in the selected recipe", "Ingredientes da receita selecionada");
            lblDetalle.AutoSize = true;
            lblDetalle.Location = new Point(690, 275);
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
            btnGuardar.Text = T("Guardar Receta Nueva", "Save new recipe", "Salvar nova receita");
            btnGuardar.Location = new Point(18, 680);
            btnGuardar.Size = new Size(190, 34);
            btnGuardar.Click += (s, e) => GuardarReceta();

            btnAgregar.Name = "btnAgregar";
            btnAgregar.Text = T("Agregar", "Add", "Adicionar");
            btnAgregar.Location = new Point(690, 680);
            btnAgregar.Size = new Size(120, 34);
            btnAgregar.Click += (s, e) => LimpiarFormulario();

            btnEliminar.Name = "btnEliminar";
            btnEliminar.Text = T("Eliminar", "Delete", "Excluir");
            btnEliminar.Location = new Point(820, 680);
            btnEliminar.Size = new Size(120, 34);
            btnEliminar.Click += (s, e) => EliminarReceta();

            Controls.AddRange(new Control[] { lblNombre, txtNombre, lblCantidad, cmbCantidadIngredientes, lblAyuda, lblColumnaIngrediente, lblColumnaUnidad, lblColumnaCantidad,
                pnlIngredientes, dgvRecetas, lblDetalle, dgvDetalle, btnGuardar, btnAgregar, btnEliminar });

            Activated += (s, e) => AplicarIdioma();
            AplicarIdioma();
            CargarProductos();
            CargarRecetas();
            ActualizarIngredientes();
        }

        // Implementa el comportamiento T utilizado por el formulario y sus controles.
        private static string T(string es, string en, string pt)
        {
            return Idioma.Actual == Idioma.Ingles ? en :
                Idioma.Actual == Idioma.Portugues ? pt : es;
        }

        // Implementa el comportamiento AplicarIdioma utilizado por el formulario y sus controles.
        private void AplicarIdioma()
        {
            Text = T("Control de recetas", "Recipe management", "Controle de receitas");
            lblNombre.Text = T("Nombre de la receta:", "Recipe name:", "Nome da receita:");
            lblCantidad.Text = T("Cantidad de ingredientes:", "Number of ingredients:", "Quantidade de ingredientes:");
            lblColumnaIngrediente.Text = T("Ingrediente", "Ingredient", "Ingrediente");
            lblColumnaUnidad.Text = T("Tipo de cantidad", "Unit type", "Tipo de unidade");
            lblColumnaCantidad.Text = T("Cantidad requerida", "Required quantity", "Quantidade necessária");
            lblAyuda.Text = T("Al elegir la cantidad, aparecerá una fila por cada ingrediente.", "A row will appear for each selected ingredient.", "Ao escolher a quantidade, aparecerá uma linha para cada ingrediente.");
            lblDetalle.Text = T("Ingredientes de la receta seleccionada", "Ingredients in the selected recipe", "Ingredientes da receita selecionada");
            btnGuardar.Text = T("Guardar Receta Nueva", "Save new recipe", "Salvar nova receita");
            btnAgregar.Text = T("Agregar", "Add", "Adicionar");
            btnEliminar.Text = T("Eliminar", "Delete", "Excluir");
            for (int i = 0; i < lblIngredientes.Length; i++)
                if (lblIngredientes[i] != null)
                    lblIngredientes[i].Text = T("Ingrediente ", "Ingredient ", "Ingrediente ") + (i + 1) + ":";
            if (dgvRecetas.Columns.Contains("Nombre")) dgvRecetas.Columns["Nombre"].HeaderText = T("Receta", "Recipe", "Receita");
            if (dgvRecetas.Columns.Contains("CantidadIngredientes")) dgvRecetas.Columns["CantidadIngredientes"].HeaderText = T("Cantidad de ingredientes", "Number of ingredients", "Quantidade de ingredientes");
            if (dgvDetalle.Columns.Contains("Numero")) dgvDetalle.Columns["Numero"].HeaderText = T("N°", "No.", "N.º");
            if (dgvDetalle.Columns.Contains("Producto")) dgvDetalle.Columns["Producto"].HeaderText = T("Ingrediente", "Ingredient", "Ingrediente");
            if (dgvDetalle.Columns.Contains("Unidad")) dgvDetalle.Columns["Unidad"].HeaderText = T("Tipo de cantidad", "Unit type", "Tipo de unidade");
            if (dgvDetalle.Columns.Contains("Cantidad")) dgvDetalle.Columns["Cantidad"].HeaderText = T("Cantidad requerida", "Required quantity", "Quantidade necessária");
        }

        // Obtiene y presenta la información necesaria para el funcionamiento del formulario.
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

        // Implementa el comportamiento ActualizarIngredientes utilizado por el formulario y sus controles.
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

        // Obtiene y presenta la información necesaria para el funcionamiento del formulario.
        private void CargarRecetas()
        {
            dgvRecetas.DataSource = recetas.Listar();
            if (dgvRecetas.Columns.Contains("IdReceta")) dgvRecetas.Columns["IdReceta"].HeaderText = "ID";
            if (dgvRecetas.Columns.Contains("Nombre")) dgvRecetas.Columns["Nombre"].HeaderText = T("Receta", "Recipe", "Receita");
            if (dgvRecetas.Columns.Contains("CantidadIngredientes")) dgvRecetas.Columns["CantidadIngredientes"].HeaderText = T("Cantidad de ingredientes", "Number of ingredients", "Quantidade de ingredientes");
            CargarDetalleSeleccionado();
        }


        // Obtiene y presenta la información necesaria para el funcionamiento del formulario.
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
                    dgvDetalle.Columns["Producto"].HeaderText = T("Ingrediente", "Ingredient", "Ingrediente");
                if (dgvDetalle.Columns.Contains("Unidad"))
                    dgvDetalle.Columns["Unidad"].HeaderText = T("Tipo de cantidad", "Unit type", "Tipo de unidade");
                if (dgvDetalle.Columns.Contains("Cantidad"))
                    dgvDetalle.Columns["Cantidad"].HeaderText = T("Cantidad requerida", "Required quantity", "Quantidade necessária");
            }
            catch (Exception ex)
            {
                dgvDetalle.DataSource = null;
                MessageBox.Show(
                    T("No se pudieron cargar los detalles. ", "Could not load the details. ", "Não foi possível carregar os detalhes. ") + ex.Message,
                    Text,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        // Implementa el comportamiento GuardarReceta utilizado por el formulario y sus controles.
        private void GuardarReceta()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtNombre.Text)) throw new InvalidOperationException(T("Escriba el nombre de la receta.", "Enter the recipe name.", "Digite o nome da receita."));
                if (cmbCantidadIngredientes.SelectedItem == null) throw new InvalidOperationException(T("Seleccione entre 1 y 30 ingredientes.", "Select between 1 and 30 ingredients.", "Selecione entre 1 e 30 ingredientes."));
                int cantidad = Convert.ToInt32(cmbCantidadIngredientes.SelectedItem);
                List<int> productos = new List<int>();
                List<string> unidades = new List<string>();
                List<decimal> cantidades = new List<decimal>();
                for (int i = 0; i < cantidad; i++)
                {
                    if (cmbIngredientes[i].SelectedIndex < 0 || cmbIngredientes[i].SelectedValue == null)
                        throw new InvalidOperationException(T("Seleccione el producto del ingrediente ", "Select the product for ingredient ", "Selecione o produto do ingrediente ") + (i + 1) + ".");
                    if (cmbUnidades[i].SelectedIndex < 0)
                        throw new InvalidOperationException(T("Seleccione el tipo de unidad del ingrediente ", "Select the unit type for ingredient ", "Selecione o tipo de unidade do ingrediente ") + (i + 1) + ".");
                    decimal valor;
                    if (!decimal.TryParse(txtCantidades[i].Text.Trim().Replace(',', '.'), NumberStyles.Number,
                        CultureInfo.InvariantCulture, out valor) || valor <= 0)
                        throw new InvalidOperationException(T("Ingrese una cantidad mayor que cero para el ingrediente ", "Enter a quantity greater than zero for ingredient ", "Digite uma quantidade maior que zero para o ingrediente ") + (i + 1) + ".");
                    productos.Add(Convert.ToInt32(cmbIngredientes[i].SelectedValue));
                    unidades.Add(Convert.ToString(cmbUnidades[i].SelectedItem));
                    cantidades.Add(valor);
                }
                recetas.Insertar(txtNombre.Text, productos, unidades, cantidades);
                MessageBox.Show(T("La receta se guardó correctamente.", "The recipe was saved successfully.", "A receita foi salva com sucesso."), Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarFormulario();
                CargarRecetas();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(T("No se pudo guardar la receta: ", "Could not save the recipe: ", "Não foi possível salvar a receita: ") + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Prepara o transfiere los datos entre los controles y los objetos de negocio utilizados por el formulario.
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

        // Implementa el comportamiento EliminarReceta utilizado por el formulario y sus controles.
        private void EliminarReceta()
        {
            if (dgvRecetas.CurrentRow == null)
            {
                MessageBox.Show(T("Seleccione una receta para eliminar.", "Select a recipe to delete.", "Selecione uma receita para excluir."), Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            int id = Convert.ToInt32(dgvRecetas.CurrentRow.Cells["IdReceta"].Value);
            string nombre = Convert.ToString(dgvRecetas.CurrentRow.Cells["Nombre"].Value);
            if (MessageBox.Show(T("¿Desea eliminar la receta \"", "Do you want to delete the recipe \"", "Deseja excluir a receita \"") + nombre + "\"?", Text,
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try { recetas.Eliminar(id); CargarRecetas(); }
            catch (Exception ex) { MessageBox.Show(T("No se pudo eliminar la receta: ", "Could not delete the recipe: ", "Não foi possível excluir a receita: ") + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        // Implementa el comportamiento AsignarUnidadProducto utilizado por el formulario y sus controles.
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