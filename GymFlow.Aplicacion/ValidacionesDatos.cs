using System;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace GymFlow.Aplicacion
{
    public static class ValidacionesDatos
    {
        public const int LongitudMaximaNombre = 100;
        public const int LongitudMaximaTelefono = 30;
        public const int LongitudMaximaUsuario = 50;

        private static readonly Regex EspaciosMultiples = new Regex(@"\s+", RegexOptions.Compiled);
        private static readonly Regex RegexDni = new Regex("^[0-9]{7,8}$", RegexOptions.Compiled);
        private static readonly Regex RegexNombre = new Regex(@"^[\p{L}]+(?:[ '\-][\p{L}]+)*$", RegexOptions.Compiled);
        private static readonly Regex RegexTelefono = new Regex(@"^[0-9+\- ]+$", RegexOptions.Compiled);

        public static string NormalizarTexto(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                return string.Empty;
            }

            return EspaciosMultiples.Replace(texto.Trim(), " ");
        }

        public static bool EsDniValido(int dni)
        {
            return dni >= 1000000 && dni <= 99999999;
        }

        public static bool TryParseDni(string texto, out int dni)
        {
            dni = 0;

            if (string.IsNullOrWhiteSpace(texto))
            {
                return false;
            }

            string limpio = texto.Trim();
            if (!RegexDni.IsMatch(limpio))
            {
                return false;
            }

            return int.TryParse(limpio, NumberStyles.None, CultureInfo.InvariantCulture, out dni) && EsDniValido(dni);
        }

        public static bool EsNombreValido(string texto)
        {
            string normalizado = NormalizarTexto(texto);
            return normalizado.Length > 0
                && normalizado.Length <= LongitudMaximaNombre
                && RegexNombre.IsMatch(normalizado);
        }

        public static bool EsTelefonoValido(string telefono)
        {
            string valor = NormalizarTexto(telefono);

            if (valor.Length == 0)
            {
                return false;
            }

            return valor.Length <= LongitudMaximaTelefono
                && RegexTelefono.IsMatch(valor)
                && valor.Count(char.IsDigit) >= 7;
        }

        public static bool EsNombreUsuarioValido(string nombreUsuario)
        {
            string limpio = (nombreUsuario ?? string.Empty).Trim();
            return limpio.Length > 0
                && limpio.Length <= LongitudMaximaUsuario
                && !limpio.Any(char.IsWhiteSpace);
        }

        public static bool TryParseImportePositivo(string texto, out decimal importe, CultureInfo cultura = null)
        {
            importe = 0m;

            if (string.IsNullOrWhiteSpace(texto))
            {
                return false;
            }

            string limpio = texto.Trim();

            // Rechaza signos negativos, positivos explícitos y paréntesis contables
            if (limpio.Contains('-') || limpio.Contains('+') || limpio.Contains('(') || limpio.Contains(')'))
            {
                return false;
            }

            CultureInfo info = cultura ?? CultureInfo.CurrentCulture;
            return decimal.TryParse(limpio, NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands, info, out importe)
                && importe > 0m;
        }
    }
}
