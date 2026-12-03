using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using CapaComun;

namespace Pruebas
{
    /// <summary>
    /// Controlan que ningun texto quede sin traducir cuando se agregan pantallas o elementos nuevos.
    /// Leen el codigo fuente, por eso deben ejecutarse dentro de la carpeta del proyecto.
    /// </summary>
    public static class PruebasIdioma
    {
        // Textos que no se traducen: nombres de idiomas, marca y rotulos que el programa reemplaza.
        private static readonly string[] SinTraducir =
            { "Español", "English", "Português", "By KUVO", "Form1", "lblSesion", "menuStrip1", "groupBox1" };

        // Implementa la operación Agregar utilizada por el punto de entrada o las pruebas del proyecto.
        public static void Agregar(Action<string, string, Action> add)
        {
            add("PU-IDI-005", "Un valor guardado se muestra traducido y un dato libre queda igual", () =>
            {
                try
                {
                    Idioma.Establecer(Idioma.Ingles);
                    Afirmar.Igual("Pending", Idioma.Valor("Pendiente"), "estado");
                    Afirmar.Igual("Cash", Idioma.Valor("Efectivo"), "forma de pago");
                    Afirmar.Igual("Distribuidora Sur", Idioma.Valor("Distribuidora Sur"), "dato libre");
                    Afirmar.Verdadero(Idioma.ValoresQueContienen("pend").Contains("Pendiente"), "buscar 'pend'");
                }
                finally
                {
                    Idioma.Establecer(Idioma.Espanol);
                }
                Afirmar.Igual("Pendiente", Idioma.Valor("Pendiente"), "en español queda como se guarda");
            });

            add("PU-IDI-001", "Cada frase esta en español, ingles y portugues", () =>
            {
                string[] es = Idioma.Claves(Idioma.Espanol).ToArray();
                foreach (string idioma in new[] { Idioma.Ingles, Idioma.Portugues })
                {
                    string[] faltan = es.Except(Idioma.Claves(idioma)).ToArray();
                    Afirmar.Verdadero(faltan.Length == 0, "faltan en '" + idioma + "': " + string.Join(", ", faltan));
                }
            });

            add("PU-IDI-002", "Todo texto del diseñador de los formularios tiene traduccion", () =>
            {
                List<string> faltan = new List<string>();
                foreach (string archivo in Fuentes("*.Designer.cs"))
                {
                    foreach (Match m in Regex.Matches(File.ReadAllText(archivo),
                        "\\.(?:Text|HeaderText) = \"((?:[^\"\\\\]|\\\\.)*)\";"))
                    {
                        string texto = Regex.Unescape(m.Groups[1].Value);
                        // Se omiten simbolos, numeros y botones de una letra.
                        if (texto.Count(char.IsLetter) > 1 && !SinTraducir.Contains(texto) && Idioma.Traducir(texto) == null)
                        {
                            faltan.Add(Path.GetFileName(archivo) + ": \"" + texto + "\"");
                        }
                    }
                }
                Afirmar.Verdadero(faltan.Count == 0,
                    "agregar en CapaComun\\IdiomaFrases.cs -> " + string.Join(" | ", faltan.Distinct()));
            });

            add("PU-IDI-003", "Toda clave usada con Idioma.Texto existe", () =>
            {
                string[] faltan = Fuentes("*.cs")
                    .SelectMany(a => Regex.Matches(File.ReadAllText(a), "Idioma\\.Texto\\(\"([^\"]+)\"\\)")
                        .Cast<Match>().Select(m => m.Groups[1].Value))
                    // Las claves que terminan en "_" se completan en ejecucion (por ejemplo "Canal_" + canal).
                    .Where(clave => !clave.EndsWith("_") && !Idioma.Existe(clave))
                    .Distinct().ToArray();
                Afirmar.Verdadero(faltan.Length == 0, "claves inexistentes: " + string.Join(", ", faltan));
            });

            add("PU-IDI-004", "Un texto en pantalla se traduce y vuelve al español", () =>
            {
                try
                {
                    Idioma.Establecer(Idioma.Ingles);
                    Afirmar.Igual("Suppliers Management", Idioma.Traducir("Gestión de Proveedores"), "al ingles");
                    Idioma.Establecer(Idioma.Espanol);
                    Afirmar.Igual("Gestión de Proveedores", Idioma.Traducir("Suppliers Management", Idioma.Ingles), "de vuelta");
                    Afirmar.Igual(null, Idioma.Traducir("Distribuidora Sur"), "un dato no se toca");
                }
                finally
                {
                    Idioma.Establecer(Idioma.Espanol);
                }
            });
        }

        // Implementa la operación Fuentes utilizada por el punto de entrada o las pruebas del proyecto.
        private static IEnumerable<string> Fuentes(string patron)
        {
            DirectoryInfo carpeta = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
            while (carpeta != null && !File.Exists(Path.Combine(carpeta.FullName, "SistemaLoguin.sln")))
            {
                carpeta = carpeta.Parent;
            }
            Afirmar.Verdadero(carpeta != null, "no se encontro la carpeta del proyecto");

            return new[] { "CapaVistaUsuario", "CapaLogicaNegocio", "CapaAccesoDatos" }
                .SelectMany(c => Directory.GetFiles(Path.Combine(carpeta.FullName, c), patron, SearchOption.AllDirectories))
                .Where(a => a.IndexOf("\\obj\\", StringComparison.OrdinalIgnoreCase) < 0);
        }
    }
}
