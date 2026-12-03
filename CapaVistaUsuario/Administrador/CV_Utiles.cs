using System.Windows.Forms;

namespace CapaVistaUsuario
{
    /// <summary>CV_Utiles: utilidad de presentación reutilizable por los formularios para centralizar comportamientos de la interfaz.</summary>
    class CV_Utiles
    {
        // Modifica el estado de los controles para mantener la interfaz en el modo de trabajo correspondiente.
        public static void BloquearControles(Form FRM)
        {
            Recorrer(FRM.Controls, Bloquear);
        }

        // Modifica el estado de los controles para mantener la interfaz en el modo de trabajo correspondiente.
        public static void DesbloquearControles(Form FRM)
        {
            Recorrer(FRM.Controls, Desbloquear);
        }

        // Modifica el estado de los controles para mantener la interfaz en el modo de trabajo correspondiente.
        public static void LimpiarControles(Form FRM)
        {
            Recorrer(FRM.Controls, Limpiar);
        }

        // Aplica la accion a los controles del formulario y a los de sus GroupBox / Panel.
        private static void Recorrer(Control.ControlCollection controles, System.Action<Control> accion)
        {
            foreach (Control c in controles)
            {
                accion(c);
                if (c is GroupBox | c is Panel)
                {
                    foreach (Control h in c.Controls)
                    {
                        accion(h);
                    }
                }
            }
        }

        // Modifica el estado de los controles para mantener la interfaz en el modo de trabajo correspondiente.
        private static void Bloquear(Control c)
        {
            if (c is TextBox || c is ComboBox || c is DateTimePicker)
            {
                c.Enabled = false;
            }
        }

        // Modifica el estado de los controles para mantener la interfaz en el modo de trabajo correspondiente.
        private static void Desbloquear(Control c)
        {
            if (c is TextBox || c is ComboBox || c is DateTimePicker)
            {
                c.Enabled = true;
            }
        }

        // Modifica el estado de los controles para mantener la interfaz en el modo de trabajo correspondiente.
        private static void Limpiar(Control c)
        {
            if (c is TextBox)
            {
                ((TextBox)c).Text = null;
            }
            if (c is ComboBox)
            {
                ((ComboBox)c).Text = null;
            }

            // Las fechas obligatorias con casilla (fecha de nacimiento) vuelven a quedar sin elegir.
            DateTimePicker fecha = c as DateTimePicker;
            if (fecha != null && fecha.ShowCheckBox)
            {
                CV_Edad.Establecer(fecha, null);
            }
        }
    }
}
