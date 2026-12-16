using System.Drawing;
using System.Windows.Forms;

namespace GymFlow.InterfazUsuario
{
    internal static class EstiloGrillaUI
    {
        public static readonly Color ColorFilaAlterna = Color.FromArgb(245, 248, 252);
        public static readonly Color ColorTextoVerde = Color.FromArgb(22, 128, 57);
        public static readonly Color ColorTextoRojo = Color.FromArgb(185, 28, 28);
        public static readonly Color ColorTextoAmbar = Color.FromArgb(180, 83, 9);

        public static void Aplicar(DataGridView dgv, params string[] columnasAlineadasDerecha)
        {
            if (dgv == null)
            {
                return;
            }

            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = ColorFilaAlterna;

            if (columnasAlineadasDerecha == null)
            {
                return;
            }

            foreach (string nombreCol in columnasAlineadasDerecha)
            {
                if (!string.IsNullOrWhiteSpace(nombreCol) && dgv.Columns.Contains(nombreCol))
                {
                    dgv.Columns[nombreCol].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
            }
        }
    }
}
