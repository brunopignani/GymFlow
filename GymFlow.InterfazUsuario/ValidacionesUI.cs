using GymFlow.Aplicacion;
using System;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace GymFlow.InterfazUsuario
{
    internal static class ValidacionesUI
    {
        public static void AplicarSoloDigitos(TextBox textBox, int? maxLength = null)
        {
            if (textBox == null)
            {
                return;
            }

            if (maxLength.HasValue && maxLength.Value > 0)
            {
                textBox.MaxLength = maxLength.Value;
            }

            textBox.KeyPress += (sender, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
            };

            textBox.Leave += (sender, e) =>
            {
                string soloDigitos = new string((textBox.Text ?? string.Empty).Where(char.IsDigit).ToArray());
                if (maxLength.HasValue && soloDigitos.Length > maxLength.Value)
                {
                    soloDigitos = soloDigitos.Substring(0, maxLength.Value);
                }

                if (textBox.Text != soloDigitos)
                {
                    textBox.Text = soloDigitos;
                }
            };
        }

        public static void AplicarImporte(TextBox textBox)
        {
            if (textBox == null)
            {
                return;
            }

            char separador = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator[0];

            textBox.KeyPress += (sender, e) =>
            {
                if (char.IsControl(e.KeyChar) || char.IsDigit(e.KeyChar))
                {
                    return;
                }

                if (e.KeyChar == '.' || e.KeyChar == ',')
                {
                    if (e.KeyChar != separador)
                    {
                        e.KeyChar = separador;
                    }

                    string actual = textBox.Text ?? string.Empty;
                    string seleccion = textBox.SelectedText ?? string.Empty;
                    bool yaTiene = actual.Contains(separador) && !seleccion.Contains(separador);
                    if (yaTiene)
                    {
                        e.Handled = true;
                    }
                    return;
                }

                e.Handled = true;
            };

            textBox.Leave += (sender, e) =>
            {
                string texto = (textBox.Text ?? string.Empty).Trim();
                if (texto.Length == 0)
                {
                    textBox.Text = string.Empty;
                    return;
                }

                StringBuilder sb = new StringBuilder(texto.Length);
                bool yaSeparador = false;

                foreach (char c in texto)
                {
                    if (char.IsDigit(c))
                    {
                        sb.Append(c);
                    }
                    else if ((c == ',' || c == '.') && !yaSeparador)
                    {
                        sb.Append(separador);
                        yaSeparador = true;
                    }
                }

                string limpio = sb.ToString();
                if (textBox.Text != limpio)
                {
                    textBox.Text = limpio;
                }
            };
        }

        public static void AplicarSoloLetras(TextBox textBox, int? maxLength = null)
        {
            if (textBox == null)
            {
                return;
            }

            if (maxLength.HasValue && maxLength.Value > 0)
            {
                textBox.MaxLength = maxLength.Value;
            }

            textBox.KeyPress += (sender, e) =>
            {
                if (char.IsControl(e.KeyChar) || char.IsLetter(e.KeyChar) || e.KeyChar == ' ' || e.KeyChar == '\'' || e.KeyChar == '-')
                {
                    return;
                }

                e.Handled = true;
            };

            textBox.Leave += (sender, e) =>
            {
                string filtrado = new string((textBox.Text ?? string.Empty)
                    .Where(c => char.IsLetter(c) || c == ' ' || c == '\'' || c == '-')
                    .ToArray());
                string normalizado = ValidacionesDatos.NormalizarTexto(filtrado);
                if (textBox.Text != normalizado)
                {
                    textBox.Text = normalizado;
                }
            };
        }

        public static void AplicarTelefono(TextBox textBox, int maxLength = ValidacionesDatos.LongitudMaximaTelefono)
        {
            if (textBox == null)
            {
                return;
            }

            textBox.MaxLength = maxLength;

            textBox.KeyPress += (sender, e) =>
            {
                if (char.IsControl(e.KeyChar) || char.IsDigit(e.KeyChar) || e.KeyChar == ' ' || e.KeyChar == '+' || e.KeyChar == '-')
                {
                    return;
                }

                e.Handled = true;
            };

            textBox.Leave += (sender, e) =>
            {
                string filtrado = new string((textBox.Text ?? string.Empty)
                    .Where(c => char.IsDigit(c) || c == ' ' || c == '+' || c == '-')
                    .ToArray());
                string normalizado = ValidacionesDatos.NormalizarTexto(filtrado);
                if (textBox.Text != normalizado)
                {
                    textBox.Text = normalizado;
                }
            };
        }

        public static void AplicarNormalizacionTexto(TextBox textBox, int? maxLength = null)
        {
            if (textBox == null)
            {
                return;
            }

            if (maxLength.HasValue && maxLength.Value > 0)
            {
                textBox.MaxLength = maxLength.Value;
            }

            textBox.Leave += (sender, e) =>
            {
                string normalizado = ValidacionesDatos.NormalizarTexto(textBox.Text);
                if (textBox.Text != normalizado)
                {
                    textBox.Text = normalizado;
                }
            };
        }
    }
}
