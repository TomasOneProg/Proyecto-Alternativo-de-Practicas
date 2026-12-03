using System.Data;
using CapaAccesoDatos;
using System.Windows.Forms;



namespace CapaLogicaNegocio

{
    /// <summary>CN_LlenarCombos: implementa las reglas de negocio de LlenarCombos y conecta la interfaz con la capa de acceso a datos.</summary>
    public class CN_LlenarCombos
    {
        private CD_LlenarCombos llenar = new CD_LlenarCombos();

        public CN_LlenarCombos(ComboBox CMB, string NombreTabla, string CampoID, string CampoDescrip, string Condicion = "")
        {
            llenar.Tabla = NombreTabla;
            llenar.CampoId = CampoID;
            llenar.CampoDescrip = CampoDescrip;
            llenar.Condicion = Condicion;

            CMB.DataSource = llenar.CargarCMB();

            CMB.DisplayMember = CampoDescrip;
            CMB.ValueMember = CampoID;
            CMB.SelectedIndex = -1;
        }

        /*public CN_LlenarCombosPersonal(ComboBox CMB)
        {
            CMB.DataSource = llenar.CargarCMB();

            CMB.DisplayMember = "Apellido"+" "+"Nombre";
            CMB.ValueMember = "IdPersona";
            CMB.SelectedIndex = -1;
        }
        */
    }
}
