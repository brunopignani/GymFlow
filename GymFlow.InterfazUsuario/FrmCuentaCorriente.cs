using GymFlow.Aplicacion;
using GymFlow.Dominio;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace GymFlow.InterfazUsuario
{
    public class FrmCuentaCorriente : FrmBase
    {
        private readonly ClienteServicio _clienteServicio;
        private readonly CuentaCorrienteServicio _cuentaCorrienteServicio;

        private Cliente _clienteCargado;
        private List<Movimiento> _movimientosMostrados = new List<Movimiento>();

        private Label lblDni;
        private TextBox txtDni;
        private Button btnBuscar;
        private Label lblCliente;
        private Label lblSaldo;
        private DataGridView dgvMovimientos;
        private Label lblMensaje;
        private Button btnGuardarPdf;
        private ErrorProvider errorProvider;

        public FrmCuentaCorriente(ClienteServicio clienteServicio, CuentaCorrienteServicio cuentaCorrienteServicio)
        {
            _clienteServicio = clienteServicio;
            _cuentaCorrienteServicio = cuentaCorrienteServicio;

            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.lblDni = new Label();
            this.txtDni = new TextBox();
            this.btnBuscar = new Button();
            this.lblCliente = new Label();
            this.lblSaldo = new Label();
            this.dgvMovimientos = new DataGridView();
            this.lblMensaje = new Label();
            this.btnGuardarPdf = new Button();
            this.errorProvider = new ErrorProvider(this);

            this.lblDni.Location = new Point(20, 23);
            this.lblDni.Size = new Size(40, 20);
            this.lblDni.Text = "DNI:";

            this.txtDni.Location = new Point(70, 20);
            this.txtDni.Size = new Size(120, 20);
            ValidacionesUI.AplicarSoloDigitos(this.txtDni, 8);

            this.btnBuscar.Location = new Point(200, 18);
            this.btnBuscar.Size = new Size(80, 25);
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.Click += new EventHandler(this.btnBuscar_Click);

            this.lblCliente.Location = new Point(20, 60);
            this.lblCliente.Size = new Size(760, 20);
            this.lblCliente.Text = string.Empty;

            this.lblSaldo.Location = new Point(20, 85);
            this.lblSaldo.Size = new Size(760, 20);
            this.lblSaldo.Text = string.Empty;
            this.lblSaldo.Font = new Font(this.lblSaldo.Font, FontStyle.Bold);

            this.dgvMovimientos.Location = new Point(20, 120);
            this.dgvMovimientos.Size = new Size(760, 260);
            this.dgvMovimientos.ReadOnly = true;
            this.dgvMovimientos.AllowUserToAddRows = false;
            this.dgvMovimientos.RowHeadersVisible = false;
            this.dgvMovimientos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvMovimientos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMovimientos.Columns.Add("colFecha", "Fecha");
            this.dgvMovimientos.Columns.Add("colTipo", "Tipo");
            this.dgvMovimientos.Columns.Add("colComprobante", "Comprobante");
            this.dgvMovimientos.Columns.Add("colNumeroComprobante", "N° Comprobante");
            this.dgvMovimientos.Columns.Add("colMedioPago", "Medio de pago");
            this.dgvMovimientos.Columns.Add("colMotivo", "Motivo");
            this.dgvMovimientos.Columns.Add("colImporte", "Importe");
            this.dgvMovimientos.Columns["colFecha"].FillWeight = 75;
            this.dgvMovimientos.Columns["colTipo"].FillWeight = 65;
            this.dgvMovimientos.Columns["colComprobante"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            this.dgvMovimientos.Columns["colNumeroComprobante"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            this.dgvMovimientos.Columns["colMedioPago"].FillWeight = 90;
            this.dgvMovimientos.Columns["colMotivo"].FillWeight = 130;
            this.dgvMovimientos.Columns["colImporte"].FillWeight = 80;
            EstiloGrillaUI.Aplicar(this.dgvMovimientos, "colImporte");
            this.dgvMovimientos.MultiSelect = false;
            this.dgvMovimientos.SelectionChanged += new EventHandler(this.dgvMovimientos_SelectionChanged);

            this.lblMensaje.Location = new Point(20, 394);
            this.lblMensaje.Size = new Size(590, 20);
            this.lblMensaje.Text = string.Empty;

            this.btnGuardarPdf.Location = new Point(630, 388);
            this.btnGuardarPdf.Size = new Size(150, 28);
            this.btnGuardarPdf.Text = "Guardar PDF";
            this.btnGuardarPdf.Enabled = false;
            this.btnGuardarPdf.Click += new EventHandler(this.btnGuardarPdf_Click);

            this.Text = "Cuenta corriente";
            this.Size = new Size(820, 470);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.AcceptButton = this.btnBuscar;
            this.Shown += (s, e) => { this.txtDni.Focus(); this.txtDni.SelectAll(); };

            this.Controls.Add(this.lblDni);
            this.Controls.Add(this.txtDni);
            this.Controls.Add(this.btnBuscar);
            this.Controls.Add(this.lblCliente);
            this.Controls.Add(this.lblSaldo);
            this.Controls.Add(this.dgvMovimientos);
            this.Controls.Add(this.lblMensaje);
            this.Controls.Add(this.btnGuardarPdf);
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            this.errorProvider.Clear();
            LimpiarResultados();

            int dni;

            if (!ValidacionesDatos.TryParseDni(this.txtDni.Text, out dni))
            {
                this.errorProvider.SetError(this.txtDni, "Ingrese un DNI válido de 7 u 8 dígitos.");
                this.txtDni.SelectAll();
                this.txtDni.Focus();
                return;
            }

            this.btnBuscar.Enabled = false;
            this.Cursor = Cursors.WaitCursor;

            try
            {
                Cliente cliente = _clienteServicio.GetClienteByDNI(dni);

                if (cliente == null)
                {
                    this.lblMensaje.Text = "No existe un cliente con ese DNI.";
                    return;
                }

                _clienteCargado = cliente;
                this.lblCliente.Text = cliente.Apellido + " " + cliente.Nombre + " (DNI " + cliente.Dni + ")";

                ResumenCuentaCorriente resumen = _cuentaCorrienteServicio.ConsultarCuentaCorriente(cliente.Id);

                if (resumen == null)
                {
                    this.lblMensaje.Text = "El cliente no tiene cuenta corriente.";
                    return;
                }

                this.lblSaldo.Text = "Saldo (débitos - créditos): " + resumen.Saldo.ToString("N2");
                this.lblSaldo.ForeColor = resumen.Saldo > 0m ? EstiloGrillaUI.ColorTextoRojo : EstiloGrillaUI.ColorTextoVerde;

                _movimientosMostrados = resumen.Movimientos
                    .OrderByDescending(m => m.Fecha)
                    .ThenByDescending(m => m.Id)
                    .ToList();

                foreach (Movimiento movimiento in _movimientosMostrados)
                {
                    string tipoMov = movimiento.TipoMovimiento.Nombre;
                    int idx = this.dgvMovimientos.Rows.Add(
                        movimiento.Fecha.ToString("dd/MM/yyyy"),
                        tipoMov,
                        DescribirComprobante(movimiento.Comprobante),
                        movimiento.Comprobante?.Numero ?? "—",
                        DescribirMedioPago(movimiento.Comprobante),
                        DescribirMotivo(movimiento.Comprobante),
                        movimiento.Importe.ToString("N2"));

                    Color colorTipo = string.Equals(tipoMov, NombresTipoMovimiento.Credito, StringComparison.OrdinalIgnoreCase)
                        ? EstiloGrillaUI.ColorTextoVerde
                        : EstiloGrillaUI.ColorTextoRojo;
                    this.dgvMovimientos.Rows[idx].Cells["colTipo"].Style.ForeColor = colorTipo;
                    this.dgvMovimientos.Rows[idx].Cells["colImporte"].Style.ForeColor = colorTipo;
                }

                if (resumen.Movimientos.Count == 0)
                {
                    this.lblMensaje.Text = "La cuenta corriente no tiene movimientos.";
                }

                ActualizarEstadoGuardarPdf();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
                LimpiarResultados();
                MessageBox.Show("No se pudo consultar la cuenta corriente. Intente nuevamente.", "Cuenta corriente", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
                this.btnBuscar.Enabled = true;
            }
        }

        private void LimpiarResultados()
        {
            _clienteCargado = null;
            _movimientosMostrados.Clear();
            this.lblCliente.Text = string.Empty;
            this.lblSaldo.Text = string.Empty;
            this.lblMensaje.Text = string.Empty;
            this.dgvMovimientos.Rows.Clear();
            this.btnGuardarPdf.Enabled = false;
        }

        private Movimiento MovimientoSeleccionado()
        {
            if (this.dgvMovimientos.CurrentRow == null)
            {
                return null;
            }

            int idx = this.dgvMovimientos.CurrentRow.Index;
            if (idx < 0 || idx >= _movimientosMostrados.Count)
            {
                return null;
            }

            return _movimientosMostrados[idx];
        }

        private void ActualizarEstadoGuardarPdf()
        {
            Movimiento mov = MovimientoSeleccionado();
            this.btnGuardarPdf.Enabled = _clienteCargado != null && mov != null && mov.Comprobante != null;
        }

        private void dgvMovimientos_SelectionChanged(object sender, EventArgs e)
        {
            ActualizarEstadoGuardarPdf();
        }

        private void btnGuardarPdf_Click(object sender, EventArgs e)
        {
            Movimiento mov = MovimientoSeleccionado();
            if (_clienteCargado == null || mov == null || mov.Comprobante == null)
            {
                return;
            }

            ExportadorPdfUI.GuardarComprobantePdf(this, mov.Comprobante, _clienteCargado);
        }

        private string DescribirComprobante(Comprobante comprobante)
        {
            string tipo = "Comprobante";

            if (comprobante is ReciboPago)
            {
                tipo = "Recibo de pago";
            }
            else if (comprobante is NotaVenta)
            {
                tipo = "Nota de venta";
            }
            else if (comprobante is NotaCredito)
            {
                tipo = "Nota de crédito";
            }
            else if (comprobante is AjusteCuenta)
            {
                tipo = "Ajuste de cuenta";
            }

            return tipo;
        }

        private string DescribirMotivo(Comprobante comprobante)
        {
            NotaCredito notaCredito = comprobante as NotaCredito;

            if (notaCredito != null && !string.IsNullOrEmpty(notaCredito.Motivo))
            {
                return notaCredito.Motivo;
            }

            AjusteCuenta ajuste = comprobante as AjusteCuenta;

            if (ajuste != null && !string.IsNullOrEmpty(ajuste.Motivo))
            {
                return ajuste.Motivo;
            }

            return "—";
        }

        private string DescribirMedioPago(Comprobante comprobante)
        {
            ReciboPago recibo = comprobante as ReciboPago;

            if (recibo == null || string.IsNullOrWhiteSpace(recibo.MetodoPago))
            {
                return "—";
            }

            return recibo.MetodoPago;
        }
    }
}
