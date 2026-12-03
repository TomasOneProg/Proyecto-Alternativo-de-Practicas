using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace CapaComun
{
    /*
     Traduce un texto ya escrito en pantalla (sin conocer su clave): lo busca entre las frases
     registradas en cualquier idioma y devuelve la misma frase en el idioma activo.
     Asi un control nuevo se traduce solo con registrar su frase en IdiomaFrases.cs.
    */
    public static partial class Idioma
    {
        /// <summary>
        /// Devuelve el texto en el idioma activo, o null si la frase no esta registrada.
        /// "desde" es el idioma en que probablemente esta escrito (el anterior al cambiar).
        /// </summary>
        public static string Traducir(string texto, string desde = Espanol)
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                return null;
            }

            // Se conservan los espacios y signos que rodean a la frase (por ejemplo "Nombre:").
            Match partes = Regex.Match(texto, @"^(\s*)(.*?)(\s*:?\s*)$", RegexOptions.Singleline);
            return BuscarFrase(texto, desde)
                ?? Rodear(partes, BuscarFrase(partes.Groups[2].Value, desde))
                ?? BuscarPlantilla(texto, desde)
                ?? BuscarPrefijo(texto, desde);
        }

        /// <summary>true si existe una frase con esa clave.</summary>
        public static bool Existe(string clave)
        {
            return recursos[Espanol].ContainsKey(clave);
        }

        /// <summary>Claves registradas en un idioma (para verificar que no falte ninguna traduccion).</summary>
        public static IEnumerable<string> Claves(string idioma)
        {
            return recursos[idioma].Keys;
        }

        // Implementa la operación Rodear y procesa los parámetros recibidos para los componentes que utilizan esta clase.
        private static string Rodear(Match partes, string frase)
        {
            return frase == null ? null : partes.Groups[1].Value + frase.TrimEnd(':') + partes.Groups[3].Value;
        }

        // Implementa la operación Orden y procesa los parámetros recibidos para los componentes que utilizan esta clase.
        private static IEnumerable<string> Orden(string desde)
        {
            return new[] { desde, Actual, Espanol, Ingles, Portugues }.Distinct().Where(recursos.ContainsKey);
        }

        // Obtiene la información necesaria y la prepara para el componente que la consume.
        private static string BuscarFrase(string frase, string desde)
        {
            if (frase.Length == 0)
            {
                return null;
            }
            foreach (string idioma in Orden(desde))
            {
                foreach (KeyValuePair<string, string> par in recursos[idioma])
                {
                    if (par.Value == frase)
                    {
                        return Texto(par.Key);
                    }
                }
            }
            return null;
        }

        // Frases con datos intercalados ("Resultados: {0}").
        private static string BuscarPlantilla(string texto, string desde)
        {
            foreach (string idioma in Orden(desde))
            {
                foreach (KeyValuePair<string, string> par in recursos[idioma])
                {
                    // Se exige una parte fija suficiente para no confundir datos con frases.
                    if (!par.Value.Contains("{0}") || Regex.Replace(par.Value, @"\{\d\}|\W", "").Length < 4)
                    {
                        continue;
                    }
                    string patron = "^" + Regex.Replace(Regex.Escape(par.Value), @"\\\{(\d)}", "(?<a$1>.*?)") + "$";
                    Match m = Regex.Match(texto, patron, RegexOptions.Singleline);
                    if (m.Success)
                    {
                        object[] datos = Enumerable.Range(0, 10).Select(i => (object)m.Groups["a" + i].Value).ToArray();
                        return string.Format(Texto(par.Key), datos);
                    }
                }
            }
            return null;
        }

        // Etiqueta seguida de un dato ("Total cobrado: $ 100").
        private static string BuscarPrefijo(string texto, string desde)
        {
            int corte = texto.IndexOf(": ", StringComparison.Ordinal);
            if (corte <= 0)
            {
                return null;
            }
            string etiqueta = BuscarFrase(texto.Substring(0, corte), desde)
                ?? BuscarFrase(texto.Substring(0, corte + 1), desde);
            return etiqueta == null ? null : etiqueta.TrimEnd(':') + texto.Substring(corte);
        }
    }
}
