using GymFlow.Aplicacion;
using GymFlow.Dominio;
using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

namespace GymFlow.InterfazUsuario
{
    internal static class ExportadorPdfUI
    {
        public static void GuardarComprobantePdf(IWin32Window owner, Comprobante comprobante, Cliente cliente)
        {
            if (comprobante == null || cliente == null)
            {
                MessageBox.Show(owner, "No hay un comprobante válido seleccionado para exportar.", "Exportar PDF", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string numeroSeguro = LimpiarNombreArchivo(string.IsNullOrWhiteSpace(comprobante.Numero) ? "Comprobante" : comprobante.Numero);
            string nombreSugerido = numeroSeguro + "_" + cliente.Dni + ".pdf";

            using (SaveFileDialog dialogo = new SaveFileDialog())
            {
                dialogo.Title = "Guardar comprobante en PDF";
                dialogo.Filter = "Archivo PDF (*.pdf)|*.pdf";
                dialogo.DefaultExt = "pdf";
                dialogo.AddExtension = true;
                dialogo.FileName = nombreSugerido;

                if (dialogo.ShowDialog(owner) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    ExportadorPdfComprobante.GuardarPdf(dialogo.FileName, comprobante, cliente);

                    DialogResult abrir = MessageBox.Show(
                        owner,
                        "El comprobante se guardó correctamente en:\n" + dialogo.FileName + "\n\n¿Desea abrir el PDF ahora?",
                        "Exportar PDF",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Information);

                    if (abrir == DialogResult.Yes)
                    {
                        Process.Start(new ProcessStartInfo(dialogo.FileName) { UseShellExecute = true });
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.ToString());
                    MessageBox.Show(owner, "No se pudo generar o guardar el archivo PDF. Intente nuevamente.", "Exportar PDF", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private static string LimpiarNombreArchivo(string nombre)
        {
            char[] invalidos = Path.GetInvalidFileNameChars();
            foreach (char c in invalidos)
            {
                nombre = nombre.Replace(c, '_');
            }
            return nombre;
        }
    }
}
