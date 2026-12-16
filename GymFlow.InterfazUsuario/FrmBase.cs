using GymFlow.Dominio;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace GymFlow.InterfazUsuario
{
    public class FrmBase : Form
    {
        private StatusStrip _statusStripUsuario;
        private ToolStripStatusLabel _lblUsuarioActivo;
        private bool _barraInicializada;

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            InicializarBarraUsuario();
        }

        private void InicializarBarraUsuario()
        {
            if (_barraInicializada)
            {
                return;
            }

            _barraInicializada = true;

            _statusStripUsuario = new StatusStrip
            {
                SizingGrip = false,
                Dock = DockStyle.Bottom
            };

            _lblUsuarioActivo = new ToolStripStatusLabel
            {
                Spring = true,
                TextAlign = ContentAlignment.MiddleRight,
                ForeColor = Color.DimGray,
                Text = FormatearTextoUsuario()
            };

            _statusStripUsuario.Items.Add(_lblUsuarioActivo);

            // Asegura que la barra inferior nunca tape controles existentes
            int maxBottom = 0;
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl.Dock == DockStyle.None && ctrl.Bottom > maxBottom)
                {
                    maxBottom = ctrl.Bottom;
                }
            }

            int alturaBarra = 24;
            if (maxBottom > 0 && this.ClientSize.Height - alturaBarra < maxBottom + 8)
            {
                this.ClientSize = new Size(this.ClientSize.Width, maxBottom + alturaBarra + 12);
            }

            this.Controls.Add(_statusStripUsuario);
        }

        protected static string FormatearTextoUsuario()
        {
            Empleado emp = SesionActual.Instancia.EmpleadoActual;
            if (emp == null)
            {
                return "Sin sesión activa";
            }

            string nombreCompleto = ((emp.Apellido ?? string.Empty) + " " + (emp.Nombre ?? string.Empty)).Trim();
            string usuario = SesionActual.Instancia.NombreUsuario;
            return string.IsNullOrWhiteSpace(usuario)
                ? "Usuario: " + nombreCompleto
                : "Usuario: " + nombreCompleto + " (@" + usuario + ")";
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                this.Close();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
