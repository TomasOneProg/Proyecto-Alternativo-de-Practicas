using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace CapaVistaUsuario
{
    /// <summary>CV_Validar_Mail: utilidad de presentación que centraliza validaciones y comportamientos reutilizables de los formularios.</summary>
    class CV_Validar_Mail
    {
        private string correo;

        public string Correo
        {
            set
            {
                correo = value;
            }
        }

        // Implementa el comportamiento Valid utilizado por el formulario y sus controles.
        public  bool Valid()
        {
            String validacion;
            validacion = @"^(?("")("".+?(?<!\\)""@)|(([0-9a-z]((\.(?!\.))|[-!#\$%&'\*\+/=\?\^`\{\}\|~\w])*)(?<=[0-9a-z])@))" +
             @"(?(\[)(\[(\d{1,3}\.){3}\d{1,3}\])|(([0-9a-z][-\w]*[0-9a-z]*\.)+[a-z0-9][\-a-z0-9]{0,22}[a-z0-9]))$";

            //validacion = "\\w+([-+.']\\w+)*@\\w+([-.]\\w+)*\\.\\w+([-.]\\w+)*";
            if (Regex.IsMatch(correo, validacion))
            {
                if (Regex.Replace(correo, validacion, String.Empty).Length == 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }

    }
}
