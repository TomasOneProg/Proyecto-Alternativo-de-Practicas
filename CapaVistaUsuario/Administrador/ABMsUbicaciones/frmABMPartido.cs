using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaLogicaNegocio;
using CapaLogicaNegocio.Administrador.ABMsUbicaciones;
using CapaVistaUsuario;

namespace CapaVistaUsuario.Administrador.ABMsUbicaciones
{
    /// <summary>frmABMPartido: formulario de la interfaz que permite gestionar la información correspondiente y comunica las acciones del usuario con la lógica de negocio.</summary>
    public partial class frmABMPartido : Form
    {
        //Cls_CPartidos CP = new Cls_CPartidos();
        CLN_Partido Parti = new CLN_Partido();
        public frmABMPartido()
        {
            InitializeComponent();
            BuscadorGrilla.Agregar(dataGridView1, "Partido");
        }

        // Implementa el comportamiento ABMPartido_Load utilizado por los formularios de la aplicación.
        private void ABMPartido_Load(object sender, EventArgs e)
        {
            //Revisar lo de la carga. Utilizar una lista para que tenga lo mismo que la base
            //cmbprovincia.DataSource = Cls_CProvincias.BaseProvincias;
            //cmbprovincia.DisplayMember = "NombreProvincia";
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.ReadOnly = true;
            dataGridView1.MultiSelect = false;
            dataGridView1.AllowUserToAddRows = false;
            try
            {
                dataGridView1.DataSource = Parti.MostrarPartido();
            }
            catch (Exception ex)
            {
                CV_ExcepcionBitacora.RegistrarYMostrar(ex, Name);
            }
        }

        // Implementa el comportamiento btnagregar_Click utilizado por los formularios de la aplicación.
        private void btnagregar_Click(object sender, EventArgs e)
        {

            try
            {
                PasarDatos(false);

                Parti.InsertarPartido();

                CV_Utiles.BloquearControles(this);
            }
            catch (Exception ex)
            {
                CV_ExcepcionBitacora.RegistrarYMostrar(ex, Name);
            }
        }

        // Implementa el comportamiento button4_Click utilizado por los formularios de la aplicación.
        private void button4_Click(object sender, EventArgs e)
        {

            this.Hide();
        }

        // Implementa el comportamiento button3_Click utilizado por los formularios de la aplicación.
        private void button3_Click(object sender, EventArgs e)
        {

            //Cls_CPartidos.BasePartidos.Remove(listBox1.SelectedValue.ToString());
        }
        // Implementa el comportamiento PasarDatos utilizado por los formularios de la aplicación.
        private void PasarDatos(bool origen)
        {
            if (origen == true)
            {
                Parti.IdPartido = Convert.ToInt32(lblID.Text);
            }
            else
            {
                Parti.IdPartido = Convert.ToInt32("0");
            }
            Parti.Partido = txtpartido.Text;
        }
    }
}
