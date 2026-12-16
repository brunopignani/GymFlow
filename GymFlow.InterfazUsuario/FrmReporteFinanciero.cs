using GymFlow.Aplicacion;
using GymFlow.Dominio;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace GymFlow.InterfazUsuario
{
    public class FrmReporteFinanciero : FrmBase
    {
        private static readonly CultureInfo CulturaAr = CultureInfo.GetCultureInfo("es-AR");

        private readonly ReporteServicio _reporteServicio;
        private ReporteFinancieroDto _ultimoReporte;
        private ReporteMorosidadYVencimientosDto _ultimoMorosidad;
        private string _ultimoEmpleadoFiltroTexto;

        private Font _fuenteKpiTitulo;
        private Font _fuenteKpiValor;
        private Font _fuenteKpiSubtitulo;
        private Font _fuenteNegrita;

        private GroupBox grpFiltros;
        private Label lblDesde;
        private DateTimePicker dtpDesde;
        private Label lblHasta;
        private DateTimePicker dtpHasta;
        private Label lblMetodoPago;
        private ComboBox cmbMetodoPago;
        private Label lblEmpleado;
        private ComboBox cmbEmpleado;
        private Button btnConsultar;
        private Button btnLimpiar;
        private Button btnExportarCsv;
        private ContextMenuStrip cmsExportarCsv;
        private Label lblNotaFiltros;

        private GroupBox grpKpis;
        private Label lblValFacturadoBruto;
        private Label lblValNotasCredito;
        private Label lblValFacturadoNeto;
        private Label lblValRecaudado;
        private Label lblValAjustesDebito;
        private Label lblValAjustesCredito;
        private Label lblValRelacion;
        private Label lblSubRelacion;
        private Label lblValSubtotalMetodos;

        private TabControl tabContenido;
        private TabPage tabEvolucion;
        private TabPage tabMetodosPago;
        private TabPage tabMorosidad;
        private TabPage tabProximos;

        private PanelGraficoFinanciero pnlGraficoEvolucion;
        private DataGridView dgvEvolucion;

        private PanelGraficoFinanciero pnlGraficoMetodos;
        private DataGridView dgvMetodosPago;
        private Label lblSubtotalMetodosDetalle;

        private Label lblResumenMorosidad;
        private DataGridView dgvTramosMorosidad;
        private DataGridView dgvMorosos;

        private Label lblResumenProximos;
        private DataGridView dgvProximos;

        private Label lblEstado;

        public FrmReporteFinanciero(ReporteServicio reporteServicio)
        {
            _reporteServicio = reporteServicio;

            InitializeComponent();
            AplicarPermisos();
            if (SesionActual.Instancia.TienePermiso(CodigosPermiso.ReporteFinancieroVer))
            {
                CargarFiltrosDisponibles();
                ConsultarReporte();
            }
        }

        private void AplicarPermisos()
        {
            bool puedeVer = SesionActual.Instancia.TienePermiso(CodigosPermiso.ReporteFinancieroVer);
            bool puedeExportar = SesionActual.Instancia.TienePermiso(CodigosPermiso.ReporteFinancieroExportar);

            this.btnConsultar.Enabled = puedeVer;
            this.btnExportarCsv.Enabled = _ultimoReporte != null && puedeExportar;
        }

        private void InitializeComponent()
        {
            this.Text = "Reporte financiero";
            this.Size = new Size(1060, 720);
            this.MinimumSize = new Size(960, 650);
            this.StartPosition = FormStartPosition.CenterParent;

            _fuenteKpiTitulo = new Font(this.Font.FontFamily, 8.25F, FontStyle.Regular);
            _fuenteKpiValor = new Font(this.Font.FontFamily, 11F, FontStyle.Bold);
            _fuenteKpiSubtitulo = new Font(this.Font.FontFamily, 7.5F, FontStyle.Italic);
            _fuenteNegrita = new Font(this.Font, FontStyle.Bold);

            InicializarPanelFiltros();
            InicializarPanelKpis();
            InicializarContenido();

            this.lblEstado = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 26,
                Padding = new Padding(12, 4, 12, 4),
                ForeColor = Color.DimGray,
                TextAlign = ContentAlignment.MiddleLeft
            };

            Panel pnlSuperior = new Panel
            {
                Dock = DockStyle.Top,
                Height = 256,
                Padding = new Padding(12, 10, 12, 6)
            };

            this.grpKpis.Dock = DockStyle.Fill;
            this.grpFiltros.Dock = DockStyle.Top;
            this.grpFiltros.Height = 98;

            Panel separador = new Panel { Dock = DockStyle.Top, Height = 8 };

            pnlSuperior.Controls.Add(this.grpKpis);
            pnlSuperior.Controls.Add(separador);
            pnlSuperior.Controls.Add(this.grpFiltros);

            Panel pnlCentral = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(12, 0, 12, 6)
            };
            this.tabContenido.Dock = DockStyle.Fill;
            pnlCentral.Controls.Add(this.tabContenido);

            this.Controls.Add(pnlCentral);
            this.Controls.Add(pnlSuperior);
            this.Controls.Add(this.lblEstado);
            this.AcceptButton = this.btnConsultar;
        }

        private void InicializarPanelFiltros()
        {
            this.grpFiltros = new GroupBox { Text = "Filtros" };

            DateTime hoy = DateTime.Today;
            DateTime desdeInicial = new DateTime(hoy.Year, hoy.Month, 1).AddMonths(-5);

            this.lblDesde = new Label { Location = new Point(12, 24), Size = new Size(44, 20), Text = "Desde:" };
            this.dtpDesde = new DateTimePicker
            {
                Location = new Point(58, 20),
                Size = new Size(98, 22),
                Format = DateTimePickerFormat.Short,
                Value = desdeInicial
            };

            this.lblHasta = new Label { Location = new Point(162, 24), Size = new Size(40, 20), Text = "Hasta:" };
            this.dtpHasta = new DateTimePicker
            {
                Location = new Point(204, 20),
                Size = new Size(98, 22),
                Format = DateTimePickerFormat.Short,
                Value = hoy
            };

            this.lblMetodoPago = new Label { Location = new Point(310, 24), Size = new Size(86, 20), Text = "Medio de pago:" };
            this.cmbMetodoPago = new ComboBox
            {
                Location = new Point(398, 20),
                Size = new Size(120, 22),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            this.lblEmpleado = new Label { Location = new Point(526, 24), Size = new Size(62, 20), Text = "Empleado:" };
            this.cmbEmpleado = new ComboBox
            {
                Location = new Point(590, 20),
                Size = new Size(145, 22),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            this.btnConsultar = new Button
            {
                Location = new Point(745, 18),
                Size = new Size(74, 26),
                Text = "Consultar"
            };
            this.btnConsultar.Click += new EventHandler(this.btnConsultar_Click);

            this.btnLimpiar = new Button
            {
                Location = new Point(823, 18),
                Size = new Size(66, 26),
                Text = "Limpiar"
            };
            this.btnLimpiar.Click += new EventHandler(this.btnLimpiar_Click);

            this.cmsExportarCsv = new ContextMenuStrip();
            this.cmsExportarCsv.Items.Add("Resumen de indicadores...", null, this.mnuExportarResumen_Click);
            this.cmsExportarCsv.Items.Add("Evolución mensual...", null, this.mnuExportarEvolucion_Click);
            this.cmsExportarCsv.Items.Add("Desglose por medios de pago...", null, this.mnuExportarMetodosPago_Click);
            this.cmsExportarCsv.Items.Add(new ToolStripSeparator());
            this.cmsExportarCsv.Items.Add("Morosidad y antigüedad...", null, this.mnuExportarMorosidad_Click);
            this.cmsExportarCsv.Items.Add("Próximos vencimientos (7 días)...", null, this.mnuExportarProximos_Click);

            this.btnExportarCsv = new Button
            {
                Location = new Point(745, 52),
                Size = new Size(144, 26),
                Text = "Exportar CSV ▾",
                Enabled = false
            };
            this.btnExportarCsv.Click += new EventHandler(this.btnExportarCsv_Click);

            this.lblNotaFiltros = new Label
            {
                Location = new Point(12, 54),
                Size = new Size(725, 34),
                ForeColor = Color.DimGray,
                Text = "Nota: 'Medio de pago' filtra solo el desglose y su subtotal. 'Empleado' filtra recaudación y ajustes (sin alterar facturación global)."
            };

            this.grpFiltros.Controls.Add(this.lblDesde);
            this.grpFiltros.Controls.Add(this.dtpDesde);
            this.grpFiltros.Controls.Add(this.lblHasta);
            this.grpFiltros.Controls.Add(this.dtpHasta);
            this.grpFiltros.Controls.Add(this.lblMetodoPago);
            this.grpFiltros.Controls.Add(this.cmbMetodoPago);
            this.grpFiltros.Controls.Add(this.lblEmpleado);
            this.grpFiltros.Controls.Add(this.cmbEmpleado);
            this.grpFiltros.Controls.Add(this.btnConsultar);
            this.grpFiltros.Controls.Add(this.btnLimpiar);
            this.grpFiltros.Controls.Add(this.btnExportarCsv);
            this.grpFiltros.Controls.Add(this.lblNotaFiltros);
        }

        private void InicializarPanelKpis()
        {
            this.grpKpis = new GroupBox
            {
                Text = "Indicadores financieros del período",
                BackColor = Color.FromArgb(245, 248, 252)
            };

            TableLayoutPanel tabla = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 2,
                Padding = new Padding(8, 4, 8, 6)
            };

            for (int c = 0; c < 4; c++)
            {
                tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            }
            for (int r = 0; r < 2; r++)
            {
                tabla.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            }

            tabla.Controls.Add(CrearTarjetaKpi("Facturado bruto", Color.FromArgb(30, 80, 140), out this.lblValFacturadoBruto, out _), 0, 0);
            tabla.Controls.Add(CrearTarjetaKpi("Notas de crédito", Color.FromArgb(160, 70, 30), out this.lblValNotasCredito, out _), 1, 0);
            tabla.Controls.Add(CrearTarjetaKpi("Facturado neto", Color.FromArgb(20, 55, 105), out this.lblValFacturadoNeto, out _), 2, 0);
            tabla.Controls.Add(CrearTarjetaKpi("Recaudado", Color.FromArgb(25, 115, 65), out this.lblValRecaudado, out _), 3, 0);

            tabla.Controls.Add(CrearTarjetaKpi("Ajustes (Débito)", Color.FromArgb(95, 75, 130), out this.lblValAjustesDebito, out _), 0, 1);
            tabla.Controls.Add(CrearTarjetaKpi("Ajustes (Crédito)", Color.FromArgb(75, 105, 130), out this.lblValAjustesCredito, out _), 1, 1);
            tabla.Controls.Add(CrearTarjetaKpi("Relación recaud./fact.", Color.FromArgb(40, 40, 40), out this.lblValRelacion, out this.lblSubRelacion), 2, 1);
            tabla.Controls.Add(CrearTarjetaKpi("Subtotal medios de pago", Color.FromArgb(30, 100, 100), out this.lblValSubtotalMetodos, out _), 3, 1);

            this.grpKpis.Controls.Add(tabla);
        }

        private Panel CrearTarjetaKpi(string titulo, Color colorValor, out Label lblValor, out Label lblSubtitulo)
        {
            Panel tarjeta = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(4),
                Padding = new Padding(8, 4, 8, 4),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblTitulo = new Label
            {
                Dock = DockStyle.Top,
                Height = 16,
                Text = titulo,
                ForeColor = Color.DimGray,
                Font = _fuenteKpiTitulo
            };

            lblValor = new Label
            {
                Dock = DockStyle.Top,
                Height = 22,
                Text = "—",
                ForeColor = colorValor,
                Font = _fuenteKpiValor
            };

            lblSubtitulo = new Label
            {
                Dock = DockStyle.Fill,
                Text = string.Empty,
                ForeColor = Color.Gray,
                Font = _fuenteKpiSubtitulo
            };

            tarjeta.Controls.Add(lblSubtitulo);
            tarjeta.Controls.Add(lblValor);
            tarjeta.Controls.Add(lblTitulo);
            return tarjeta;
        }

        private void InicializarContenido()
        {
            this.tabContenido = new TabControl();
            this.tabEvolucion = new TabPage("Evolución mensual (Facturación vs Recaudación)");
            this.tabMetodosPago = new TabPage("Recaudación por medio de pago");

            // Pestaña Evolución mensual
            SplitContainer splitEvolucion = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Horizontal,
                SplitterDistance = 215,
                Panel1MinSize = 150,
                Panel2MinSize = 120
            };

            this.pnlGraficoEvolucion = new PanelGraficoFinanciero
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            this.pnlGraficoEvolucion.Paint += new PaintEventHandler(this.pnlGraficoEvolucion_Paint);

            this.dgvEvolucion = CrearGrillaBase();
            this.dgvEvolucion.Columns.Add("colPeriodo", "Período");
            this.dgvEvolucion.Columns.Add("colBruto", "Facturado bruto");
            this.dgvEvolucion.Columns.Add("colNc", "Notas de crédito");
            this.dgvEvolucion.Columns.Add("colNeto", "Facturado neto");
            this.dgvEvolucion.Columns.Add("colRecaudado", "Recaudado");
            this.dgvEvolucion.Columns.Add("colAjDeb", "Ajustes débito");
            this.dgvEvolucion.Columns.Add("colAjCred", "Ajustes crédito");

            for (int i = 1; i < this.dgvEvolucion.Columns.Count; i++)
            {
                this.dgvEvolucion.Columns[i].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            splitEvolucion.Panel1.Padding = new Padding(6, 6, 6, 3);
            splitEvolucion.Panel2.Padding = new Padding(6, 3, 6, 6);
            splitEvolucion.Panel1.Controls.Add(this.pnlGraficoEvolucion);
            splitEvolucion.Panel2.Controls.Add(this.dgvEvolucion);
            this.tabEvolucion.Controls.Add(splitEvolucion);

            // Pestaña Medios de pago
            SplitContainer splitMetodos = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Horizontal,
                SplitterDistance = 205,
                Panel1MinSize = 140,
                Panel2MinSize = 120
            };

            this.pnlGraficoMetodos = new PanelGraficoFinanciero
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            this.pnlGraficoMetodos.Paint += new PaintEventHandler(this.pnlGraficoMetodos_Paint);

            this.lblSubtotalMetodosDetalle = new Label
            {
                Dock = DockStyle.Top,
                Height = 22,
                Font = _fuenteNegrita,
                ForeColor = Color.FromArgb(30, 100, 100),
                Text = string.Empty
            };

            this.dgvMetodosPago = CrearGrillaBase();
            this.dgvMetodosPago.Columns.Add("colMetodo", "Medio de pago");
            this.dgvMetodosPago.Columns.Add("colCantidad", "Cant. recibos");
            this.dgvMetodosPago.Columns.Add("colImporte", "Importe total");
            this.dgvMetodosPago.Columns.Add("colParticipacion", "Participación (%)");
            this.dgvMetodosPago.Columns["colCantidad"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            this.dgvMetodosPago.Columns["colImporte"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            this.dgvMetodosPago.Columns["colParticipacion"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            splitMetodos.Panel1.Padding = new Padding(6, 6, 6, 3);
            splitMetodos.Panel2.Padding = new Padding(6, 3, 6, 6);
            splitMetodos.Panel1.Controls.Add(this.pnlGraficoMetodos);
            splitMetodos.Panel2.Controls.Add(this.dgvMetodosPago);
            splitMetodos.Panel2.Controls.Add(this.lblSubtotalMetodosDetalle);
            this.tabMetodosPago.Controls.Add(splitMetodos);

            this.tabContenido.TabPages.Add(this.tabEvolucion);
            this.tabContenido.TabPages.Add(this.tabMetodosPago);

            // Pestaña Morosidad y antigüedad
            this.tabMorosidad = new TabPage("Morosidad y antigüedad");
            this.lblResumenMorosidad = new Label
            {
                Dock = DockStyle.Top,
                Height = 26,
                Padding = new Padding(6, 5, 6, 3),
                Font = _fuenteNegrita,
                ForeColor = EstiloGrillaUI.ColorTextoRojo,
                BackColor = Color.FromArgb(254, 242, 242),
                Text = string.Empty
            };

            SplitContainer splitMorosidad = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Horizontal,
                SplitterDistance = 130,
                Panel1MinSize = 100,
                Panel2MinSize = 120
            };

            this.dgvTramosMorosidad = CrearGrillaBase();
            this.dgvTramosMorosidad.Columns.Add("colTramo", "Tramo de atraso");
            this.dgvTramosMorosidad.Columns.Add("colTramoCant", "Clientes");
            this.dgvTramosMorosidad.Columns.Add("colTramoDeuda", "Deuda total");
            EstiloGrillaUI.Aplicar(this.dgvTramosMorosidad, "colTramoCant", "colTramoDeuda");

            this.dgvMorosos = CrearGrillaBase();
            this.dgvMorosos.Columns.Add("colMorDni", "DNI");
            this.dgvMorosos.Columns.Add("colMorSocio", "Socio");
            this.dgvMorosos.Columns.Add("colMorTel", "Teléfono");
            this.dgvMorosos.Columns.Add("colMorEstado", "Estado");
            this.dgvMorosos.Columns.Add("colMorVenc", "Vencimiento");
            this.dgvMorosos.Columns.Add("colMorDias", "Días atraso");
            this.dgvMorosos.Columns.Add("colMorTramo", "Tramo");
            this.dgvMorosos.Columns.Add("colMorSaldo", "Saldo adeudado");
            this.dgvMorosos.Columns.Add("colMorInsc", "Inscripto");
            EstiloGrillaUI.Aplicar(this.dgvMorosos, "colMorDni", "colMorDias", "colMorSaldo");

            splitMorosidad.Panel1.Padding = new Padding(6, 4, 6, 3);
            splitMorosidad.Panel2.Padding = new Padding(6, 3, 6, 6);
            splitMorosidad.Panel1.Controls.Add(this.dgvTramosMorosidad);
            splitMorosidad.Panel2.Controls.Add(this.dgvMorosos);
            this.tabMorosidad.Controls.Add(splitMorosidad);
            this.tabMorosidad.Controls.Add(this.lblResumenMorosidad);

            // Pestaña Próximos vencimientos (7 días)
            this.tabProximos = new TabPage("Próximos vencimientos (7 días)");
            this.lblResumenProximos = new Label
            {
                Dock = DockStyle.Top,
                Height = 26,
                Padding = new Padding(6, 5, 6, 3),
                Font = _fuenteNegrita,
                ForeColor = EstiloGrillaUI.ColorTextoAmbar,
                BackColor = Color.FromArgb(255, 251, 235),
                Text = string.Empty
            };

            this.dgvProximos = CrearGrillaBase();
            this.dgvProximos.Columns.Add("colProxDni", "DNI");
            this.dgvProximos.Columns.Add("colProxSocio", "Socio");
            this.dgvProximos.Columns.Add("colProxTel", "Teléfono");
            this.dgvProximos.Columns.Add("colProxVenc", "Vencimiento");
            this.dgvProximos.Columns.Add("colProxDias", "Días restantes");
            this.dgvProximos.Columns.Add("colProxSaldo", "Saldo actual");
            EstiloGrillaUI.Aplicar(this.dgvProximos, "colProxDni", "colProxDias", "colProxSaldo");

            Panel pnlProx = new Panel { Dock = DockStyle.Fill, Padding = new Padding(6) };
            pnlProx.Controls.Add(this.dgvProximos);
            this.tabProximos.Controls.Add(pnlProx);
            this.tabProximos.Controls.Add(this.lblResumenProximos);

            this.tabContenido.TabPages.Add(this.tabMorosidad);
            this.tabContenido.TabPages.Add(this.tabProximos);
        }

        private static DataGridView CrearGrillaBase()
        {
            DataGridView dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = SystemColors.Window
            };
            EstiloGrillaUI.Aplicar(dgv);
            return dgv;
        }

        private void CargarFiltrosDisponibles()
        {
            this.cmbMetodoPago.Items.Clear();
            this.cmbMetodoPago.Items.Add("Todos");

            this.cmbEmpleado.Items.Clear();
            this.cmbEmpleado.Items.Add(new OpcionEmpleadoCombo(null, "Todos"));

            try
            {
                FiltrosFinancierosDto filtros = _reporteServicio.ObtenerFiltrosFinancieros();
                if (filtros != null)
                {
                    foreach (string metodo in filtros.MetodosPago)
                    {
                        this.cmbMetodoPago.Items.Add(metodo);
                    }

                    foreach (OpcionFiltroEmpleadoDto empleado in filtros.Empleados)
                    {
                        this.cmbEmpleado.Items.Add(new OpcionEmpleadoCombo(empleado.EmpleadoId, empleado.NombreCompleto));
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
                MessageBox.Show(
                    "No se pudieron cargar los filtros disponibles.",
                    "Reporte financiero",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            this.cmbMetodoPago.SelectedIndex = 0;
            this.cmbEmpleado.SelectedIndex = 0;
        }

        private void ConsultarReporte()
        {
            DateTime desde = this.dtpDesde.Value.Date;
            DateTime hasta = this.dtpHasta.Value.Date;

            if (desde > hasta)
            {
                MessageBox.Show(
                    "La fecha 'Desde' no puede ser posterior a la fecha 'Hasta'.",
                    "Reporte financiero",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string metodoSeleccionado = this.cmbMetodoPago.SelectedIndex > 0
                ? this.cmbMetodoPago.SelectedItem as string
                : null;
            OpcionEmpleadoCombo empleadoSeleccionado = this.cmbEmpleado.SelectedItem as OpcionEmpleadoCombo;

            FiltroReporteFinanciero filtro = new FiltroReporteFinanciero
            {
                Desde = desde,
                Hasta = hasta,
                MetodoPago = metodoSeleccionado,
                EmpleadoId = empleadoSeleccionado?.EmpleadoId
            };

            this.btnConsultar.Enabled = false;
            this.Cursor = Cursors.WaitCursor;

            try
            {
                ReporteFinancieroDto reporte = _reporteServicio.ObtenerReporteFinanciero(filtro);

                if (reporte == null)
                {
                    LimpiarResultados("No posee permiso para consultar reportes de gestión.");
                    return;
                }

                _ultimoReporte = reporte;
                _ultimoMorosidad = _reporteServicio.ObtenerReporteMorosidadYVencimientos();
                _ultimoEmpleadoFiltroTexto = empleadoSeleccionado?.EmpleadoId.HasValue == true
                    ? empleadoSeleccionado.Texto
                    : null;
                MostrarReporte(reporte);
                MostrarMorosidadYVencimientos(_ultimoMorosidad);
            }
            catch (ArgumentException ex)
            {
                LimpiarResultados("Filtros inválidos.");
                MessageBox.Show(ex.Message, "Reporte financiero", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException ex)
            {
                Debug.WriteLine(ex.ToString());
                LimpiarResultados("Error de consistencia en los datos.");
                MessageBox.Show(
                    "No se pudo generar el reporte por inconsistencia en los datos:\n" + ex.Message,
                    "Reporte financiero",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
                LimpiarResultados("Error al consultar el reporte.");
                MessageBox.Show(
                    "Ocurrió un error al consultar el reporte financiero. Intente nuevamente.",
                    "Reporte financiero",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
                this.btnConsultar.Enabled = SesionActual.Instancia.TienePermiso(CodigosPermiso.ReporteFinancieroVer);
            }
        }

        private void MostrarReporte(ReporteFinancieroDto reporte)
        {
            this.lblValFacturadoBruto.Text = FormatearMoneda(reporte.FacturadoBruto);
            this.lblValNotasCredito.Text = FormatearMoneda(reporte.NotasCredito);
            this.lblValFacturadoNeto.Text = FormatearMoneda(reporte.FacturadoNeto);
            this.lblValRecaudado.Text = FormatearMoneda(reporte.Recaudado);
            this.lblValAjustesDebito.Text = FormatearMoneda(reporte.AjustesDebito);
            this.lblValAjustesCredito.Text = FormatearMoneda(reporte.AjustesCredito);
            this.lblValRelacion.Text = FormatearPorcentaje(reporte.RelacionRecaudacionFacturacion);
            this.lblValSubtotalMetodos.Text = FormatearMoneda(reporte.SubtotalRecaudadoMetodosPago);

            if (reporte.EmpleadoIdFiltro.HasValue)
            {
                this.lblSubRelacion.Text = "No aplica con filtro de empleado";
            }
            else if (!reporte.RelacionRecaudacionFacturacion.HasValue)
            {
                this.lblSubRelacion.Text = "Sin facturación bruta en el período";
            }
            else
            {
                this.lblSubRelacion.Text = "Recaudado / Facturado bruto";
            }

            this.dgvEvolucion.Rows.Clear();
            foreach (EvolucionMensualFinancieraDto mes in reporte.EvolucionMensual)
            {
                this.dgvEvolucion.Rows.Add(
                    mes.Periodo,
                    FormatearMoneda(mes.FacturadoBruto),
                    FormatearMoneda(mes.NotasCredito),
                    FormatearMoneda(mes.FacturadoNeto),
                    FormatearMoneda(mes.Recaudado),
                    FormatearMoneda(mes.AjustesDebito),
                    FormatearMoneda(mes.AjustesCredito));
            }

            this.dgvMetodosPago.Rows.Clear();
            foreach (RecaudacionPorMetodoPagoDto item in reporte.RecaudacionPorMetodoPago)
            {
                this.dgvMetodosPago.Rows.Add(
                    item.MetodoPago,
                    item.CantidadRecibos,
                    FormatearMoneda(item.ImporteTotal),
                    FormatearPorcentaje(item.PorcentajeParticipacion));
            }

            this.lblSubtotalMetodosDetalle.Text = string.IsNullOrWhiteSpace(reporte.MetodoPagoFiltro)
                ? "Subtotal recaudado (todos los medios): " + FormatearMoneda(reporte.SubtotalRecaudadoMetodosPago)
                : $"Subtotal recaudado ({reporte.MetodoPagoFiltro}): {FormatearMoneda(reporte.SubtotalRecaudadoMetodosPago)}";

            bool sinMovimientos = reporte.FacturadoBruto == 0m
                && reporte.NotasCredito == 0m
                && reporte.Recaudado == 0m
                && reporte.AjustesDebito == 0m
                && reporte.AjustesCredito == 0m;

            this.lblEstado.Text = sinMovimientos
                ? $"Período {reporte.Desde:dd/MM/yyyy} a {reporte.Hasta:dd/MM/yyyy} — No se registraron movimientos financieros."
                : $"Período {reporte.Desde:dd/MM/yyyy} a {reporte.Hasta:dd/MM/yyyy} — {reporte.EvolucionMensual.Count} mes(es) analizado(s).";

            this.btnExportarCsv.Enabled = SesionActual.Instancia.TienePermiso(CodigosPermiso.ReporteFinancieroExportar);
            this.pnlGraficoEvolucion.Invalidate();
            this.pnlGraficoMetodos.Invalidate();
        }

        private void MostrarMorosidadYVencimientos(ReporteMorosidadYVencimientosDto datos)
        {
            this.dgvTramosMorosidad.Rows.Clear();
            this.dgvMorosos.Rows.Clear();
            this.dgvProximos.Rows.Clear();

            if (datos == null)
            {
                this.lblResumenMorosidad.Text = string.Empty;
                this.lblResumenProximos.Text = string.Empty;
                return;
            }

            this.lblResumenMorosidad.Text = $"Morosidad global (inscriptos y no inscriptos): {datos.TotalMorosos} socio(s) | Deuda total: {FormatearMoneda(datos.DeudaTotal)}";

            foreach (TramoMorosidadDto tramo in datos.ResumenPorTramo)
            {
                int idx = this.dgvTramosMorosidad.Rows.Add(
                    tramo.Tramo,
                    tramo.CantidadClientes,
                    FormatearMoneda(tramo.DeudaTotal));
                if (tramo.Tramo == "+60 días" && tramo.CantidadClientes > 0)
                {
                    this.dgvTramosMorosidad.Rows[idx].DefaultCellStyle.ForeColor = EstiloGrillaUI.ColorTextoRojo;
                    this.dgvTramosMorosidad.Rows[idx].DefaultCellStyle.Font = _fuenteNegrita;
                }
            }

            foreach (MorosoDetalleDto m in datos.Morosos)
            {
                int idx = this.dgvMorosos.Rows.Add(
                    m.Dni,
                    m.NombreCompleto,
                    string.IsNullOrWhiteSpace(m.Telefono) ? "—" : m.Telefono,
                    m.EstadoCuota,
                    m.FechaVencimiento.HasValue ? m.FechaVencimiento.Value.ToString("dd/MM/yyyy", CulturaAr) : "—",
                    m.DiasAtraso,
                    m.Tramo,
                    FormatearMoneda(m.SaldoAdeudado),
                    m.TieneInscripciones ? "Sí" : "No");

                if (m.Tramo == "+60 días")
                {
                    this.dgvMorosos.Rows[idx].DefaultCellStyle.BackColor = Color.FromArgb(254, 226, 226);
                    this.dgvMorosos.Rows[idx].Cells["colMorTramo"].Style.ForeColor = EstiloGrillaUI.ColorTextoRojo;
                    this.dgvMorosos.Rows[idx].Cells["colMorTramo"].Style.Font = _fuenteNegrita;
                }

                if (m.SaldoAdeudado > 0m)
                {
                    this.dgvMorosos.Rows[idx].Cells["colMorSaldo"].Style.ForeColor = EstiloGrillaUI.ColorTextoRojo;
                }
            }

            this.lblResumenProximos.Text = $"Cuotas activas que vencen en los próximos 7 días (al {datos.FechaReferencia:dd/MM/yyyy}): {datos.TotalProximosVencimientos} socio(s)";

            foreach (ProximoVencimientoDto p in datos.ProximosVencimientos)
            {
                int idx = this.dgvProximos.Rows.Add(
                    p.Dni,
                    p.NombreCompleto,
                    string.IsNullOrWhiteSpace(p.Telefono) ? "—" : p.Telefono,
                    p.FechaVencimiento.ToString("dd/MM/yyyy", CulturaAr),
                    p.DiasRestantes,
                    FormatearMoneda(p.SaldoActual));

                if (p.DiasRestantes <= 2)
                {
                    this.dgvProximos.Rows[idx].DefaultCellStyle.BackColor = Color.FromArgb(254, 243, 199);
                    this.dgvProximos.Rows[idx].Cells["colProxDias"].Style.ForeColor = EstiloGrillaUI.ColorTextoAmbar;
                    this.dgvProximos.Rows[idx].Cells["colProxDias"].Style.Font = _fuenteNegrita;
                }
            }
        }

        private void LimpiarResultados(string mensajeEstado)
        {
            _ultimoReporte = null;
            _ultimoMorosidad = null;
            _ultimoEmpleadoFiltroTexto = null;
            this.btnExportarCsv.Enabled = false;
            this.lblValFacturadoBruto.Text = "—";
            this.lblValNotasCredito.Text = "—";
            this.lblValFacturadoNeto.Text = "—";
            this.lblValRecaudado.Text = "—";
            this.lblValAjustesDebito.Text = "—";
            this.lblValAjustesCredito.Text = "—";
            this.lblValRelacion.Text = "—";
            this.lblSubRelacion.Text = string.Empty;
            this.lblValSubtotalMetodos.Text = "—";
            this.lblSubtotalMetodosDetalle.Text = string.Empty;
            this.lblResumenMorosidad.Text = string.Empty;
            this.lblResumenProximos.Text = string.Empty;
            this.dgvEvolucion.Rows.Clear();
            this.dgvMetodosPago.Rows.Clear();
            this.dgvTramosMorosidad.Rows.Clear();
            this.dgvMorosos.Rows.Clear();
            this.dgvProximos.Rows.Clear();
            this.lblEstado.Text = mensajeEstado ?? string.Empty;
            this.pnlGraficoEvolucion.Invalidate();
            this.pnlGraficoMetodos.Invalidate();
        }

        private void pnlGraficoEvolucion_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            Rectangle area = this.pnlGraficoEvolucion.ClientRectangle;
            if (area.Width < 120 || area.Height < 80)
            {
                return;
            }

            List<EvolucionMensualFinancieraDto> meses = _ultimoReporte?.EvolucionMensual;
            if (meses == null || meses.Count == 0)
            {
                DibujarMensajeVacio(g, area, "No hay datos de evolución mensual para mostrar.");
                return;
            }

            decimal maxValor = meses.Max(m => Math.Max(m.FacturadoBruto, m.Recaudado));
            if (maxValor <= 0m)
            {
                DibujarMensajeVacio(g, area, "No hay importes facturados ni recaudados en el período seleccionado.");
                return;
            }

            int margenIzq = 86;
            int margenDer = 20;
            int margenSup = 36;
            int margenInf = 34;

            Rectangle plot = new Rectangle(
                margenIzq,
                margenSup,
                Math.Max(40, area.Width - margenIzq - margenDer),
                Math.Max(40, area.Height - margenSup - margenInf));

            using (Font fuenteTitulo = new Font(this.Font.FontFamily, 9F, FontStyle.Bold))
            using (Font fuenteEje = new Font(this.Font.FontFamily, 7.5F, FontStyle.Regular))
            using (Pen lapizGrilla = new Pen(Color.FromArgb(232, 236, 240), 1))
            using (Pen lapizEje = new Pen(Color.Gray, 1))
            using (Brush pincelFact = new SolidBrush(Color.FromArgb(52, 118, 194)))
            using (Brush pincelRec = new SolidBrush(Color.FromArgb(46, 152, 98)))
            using (Brush pincelTexto = new SolidBrush(Color.FromArgb(55, 55, 55)))
            using (StringFormat formatoDer = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center })
            using (StringFormat formatoCentro = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Near })
            {
                g.DrawString("Evolución mensual: Facturado bruto vs Recaudado", fuenteTitulo, pincelTexto, 12, 8);

                // Leyenda
                int leyendaX = Math.Max(320, area.Width - 235);
                g.FillRectangle(pincelFact, leyendaX, 11, 12, 10);
                g.DrawString("Facturado bruto", fuenteEje, pincelTexto, leyendaX + 16, 9);
                g.FillRectangle(pincelRec, leyendaX + 112, 11, 12, 10);
                g.DrawString("Recaudado", fuenteEje, pincelTexto, leyendaX + 128, 9);

                // Grilla horizontal (4 divisiones)
                int pasos = 4;
                for (int i = 0; i <= pasos; i++)
                {
                    float y = plot.Bottom - (plot.Height * i / (float)pasos);
                    decimal val = maxValor * i / pasos;
                    g.DrawLine(lapizGrilla, plot.Left, y, plot.Right, y);
                    g.DrawString(FormatearMonedaCorta(val), fuenteEje, pincelTexto, new RectangleF(4, y - 9, margenIzq - 10, 18), formatoDer);
                }

                g.DrawLine(lapizEje, plot.Left, plot.Top, plot.Left, plot.Bottom);
                g.DrawLine(lapizEje, plot.Left, plot.Bottom, plot.Right, plot.Bottom);

                float anchoGrupo = plot.Width / (float)meses.Count;
                float anchoBarra = Math.Max(4f, Math.Min(26f, (anchoGrupo - 10f) / 2f));

                for (int i = 0; i < meses.Count; i++)
                {
                    EvolucionMensualFinancieraDto mes = meses[i];
                    float centroX = plot.Left + anchoGrupo * i + anchoGrupo / 2f;

                    float altoFact = (float)(mes.FacturadoBruto / maxValor) * plot.Height;
                    float altoRec = (float)(mes.Recaudado / maxValor) * plot.Height;

                    float xFact = centroX - anchoBarra - 1.5f;
                    float xRec = centroX + 1.5f;

                    if (altoFact > 0f)
                    {
                        g.FillRectangle(pincelFact, xFact, plot.Bottom - altoFact, anchoBarra, altoFact);
                    }

                    if (altoRec > 0f)
                    {
                        g.FillRectangle(pincelRec, xRec, plot.Bottom - altoRec, anchoBarra, altoRec);
                    }

                    // Etiqueta X (saltear algunas si hay muchos meses)
                    int salto = meses.Count > 12 ? (int)Math.Ceiling(meses.Count / 12.0) : 1;
                    if (i % salto == 0 || i == meses.Count - 1)
                    {
                        g.DrawString(mes.Periodo, fuenteEje, pincelTexto, new RectangleF(centroX - 30, plot.Bottom + 5, 60, 18), formatoCentro);
                    }
                }
            }
        }

        private void pnlGraficoMetodos_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            Rectangle area = this.pnlGraficoMetodos.ClientRectangle;
            if (area.Width < 120 || area.Height < 80)
            {
                return;
            }

            List<RecaudacionPorMetodoPagoDto> items = _ultimoReporte?.RecaudacionPorMetodoPago;
            if (items == null || items.Count == 0 || items.All(i => i.ImporteTotal <= 0m))
            {
                DibujarMensajeVacio(g, area, "No hay recaudación por medio de pago para los filtros seleccionados.");
                return;
            }

            decimal maxValor = items.Max(i => i.ImporteTotal);
            Color[] paleta =
            {
                Color.FromArgb(46, 152, 98),
                Color.FromArgb(52, 118, 194),
                Color.FromArgb(215, 130, 45),
                Color.FromArgb(128, 86, 165),
                Color.FromArgb(60, 155, 165)
            };

            int margenIzq = 140;
            int margenDer = 175;
            int margenSup = 34;
            int margenInf = 14;
            int anchoUtil = Math.Max(40, area.Width - margenIzq - margenDer);
            int altoUtil = Math.Max(30, area.Height - margenSup - margenInf);

            using (Font fuenteTitulo = new Font(this.Font.FontFamily, 9F, FontStyle.Bold))
            using (Font fuenteItem = new Font(this.Font.FontFamily, 8.25F, FontStyle.Regular))
            using (Brush pincelTexto = new SolidBrush(Color.FromArgb(55, 55, 55)))
            using (StringFormat formatoIzq = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter })
            using (StringFormat formatoVal = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center })
            {
                g.DrawString("Recaudación por medio de pago", fuenteTitulo, pincelTexto, 12, 8);

                float altoFila = Math.Min(34f, altoUtil / (float)items.Count);
                float altoBarra = Math.Max(2f, Math.Min(22f, altoFila * 0.65f));

                for (int i = 0; i < items.Count; i++)
                {
                    RecaudacionPorMetodoPagoDto item = items[i];
                    float y = margenSup + i * altoFila + (altoFila - altoBarra) / 2f;
                    float anchoBarra = maxValor > 0m ? (float)(item.ImporteTotal / maxValor) * anchoUtil : 0f;

                    g.DrawString(item.MetodoPago, fuenteItem, pincelTexto, new RectangleF(8, y - 2, margenIzq - 16, altoBarra + 4), formatoIzq);

                    using (Brush pincelBarra = new SolidBrush(paleta[i % paleta.Length]))
                    {
                        if (anchoBarra > 0f)
                        {
                            g.FillRectangle(pincelBarra, margenIzq, y, Math.Max(2f, anchoBarra), altoBarra);
                        }
                    }

                    string textoVal = $"{FormatearMoneda(item.ImporteTotal)} ({FormatearPorcentaje(item.PorcentajeParticipacion)})";
                    g.DrawString(textoVal, fuenteItem, pincelTexto, new RectangleF(margenIzq + anchoBarra + 8, y - 2, margenDer - 12, altoBarra + 4), formatoVal);
                }
            }
        }

        private void DibujarMensajeVacio(Graphics g, Rectangle area, string mensaje)
        {
            using (Font fuente = new Font(this.Font.FontFamily, 9.5F, FontStyle.Italic))
            using (Brush pincel = new SolidBrush(Color.Gray))
            using (StringFormat formato = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            })
            {
                g.DrawString(mensaje, fuente, pincel, area, formato);
            }
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);

            if (disposing)
            {
                _fuenteKpiTitulo?.Dispose();
                _fuenteKpiValor?.Dispose();
                _fuenteKpiSubtitulo?.Dispose();
                _fuenteNegrita?.Dispose();
                cmsExportarCsv?.Dispose();
            }
        }

        private static string FormatearMoneda(decimal valor)
        {
            return valor.ToString("C2", CulturaAr);
        }

        private static string FormatearMonedaCorta(decimal valor)
        {
            return valor.ToString("C0", CulturaAr);
        }

        private static string FormatearPorcentaje(decimal? valor)
        {
            return valor.HasValue
                ? valor.Value.ToString("N2", CulturaAr) + " %"
                : "N/A";
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            ConsultarReporte();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            DateTime hoy = DateTime.Today;
            this.dtpDesde.Value = new DateTime(hoy.Year, hoy.Month, 1).AddMonths(-5);
            this.dtpHasta.Value = hoy;
            if (this.cmbMetodoPago.Items.Count > 0)
            {
                this.cmbMetodoPago.SelectedIndex = 0;
            }
            if (this.cmbEmpleado.Items.Count > 0)
            {
                this.cmbEmpleado.SelectedIndex = 0;
            }

            ConsultarReporte();
        }

        private void btnExportarCsv_Click(object sender, EventArgs e)
        {
            if (_ultimoReporte == null)
            {
                MessageBox.Show(
                    "No hay un reporte cargado para exportar.",
                    "Exportar CSV",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            this.cmsExportarCsv.Show(this.btnExportarCsv, new Point(0, this.btnExportarCsv.Height));
        }

        private void mnuExportarResumen_Click(object sender, EventArgs e)
        {
            if (_ultimoReporte == null)
            {
                return;
            }

            string nombreSugerido = $"reporte_financiero_resumen_{_ultimoReporte.Desde:yyyyMMdd}_{_ultimoReporte.Hasta:yyyyMMdd}.csv";
            ExportarCsvConDialogo(
                "Exportar resumen de indicadores financieros",
                nombreSugerido,
                r => ExportadorCsv.ExportarResumenFinanciero(r, _ultimoEmpleadoFiltroTexto));
        }

        private void mnuExportarEvolucion_Click(object sender, EventArgs e)
        {
            if (_ultimoReporte == null)
            {
                return;
            }

            string nombreSugerido = $"reporte_financiero_evolucion_mensual_{_ultimoReporte.Desde:yyyyMMdd}_{_ultimoReporte.Hasta:yyyyMMdd}.csv";
            ExportarCsvConDialogo(
                "Exportar evolución mensual financiera",
                nombreSugerido,
                ExportadorCsv.ExportarEvolucionMensual);
        }

        private void mnuExportarMetodosPago_Click(object sender, EventArgs e)
        {
            if (_ultimoReporte == null)
            {
                return;
            }

            string nombreSugerido = $"reporte_financiero_medios_pago_{_ultimoReporte.Desde:yyyyMMdd}_{_ultimoReporte.Hasta:yyyyMMdd}.csv";
            ExportarCsvConDialogo(
                "Exportar desglose por medios de pago",
                nombreSugerido,
                ExportadorCsv.ExportarDesgloseMetodosPago);
        }

        private void mnuExportarMorosidad_Click(object sender, EventArgs e)
        {
            if (_ultimoMorosidad == null)
            {
                return;
            }

            string nombreSugerido = $"reporte_morosidad_global_{_ultimoMorosidad.FechaReferencia:yyyyMMdd}.csv";
            ExportarCsvTextoConDialogo(
                "Exportar morosidad y antigüedad",
                nombreSugerido,
                ExportadorCsv.ExportarMorosidadGlobal(_ultimoMorosidad));
        }

        private void mnuExportarProximos_Click(object sender, EventArgs e)
        {
            if (_ultimoMorosidad == null)
            {
                return;
            }

            string nombreSugerido = $"reporte_proximos_vencimientos_{_ultimoMorosidad.FechaReferencia:yyyyMMdd}.csv";
            ExportarCsvTextoConDialogo(
                "Exportar próximos vencimientos (7 días)",
                nombreSugerido,
                ExportadorCsv.ExportarProximosVencimientos(_ultimoMorosidad));
        }

        private void ExportarCsvTextoConDialogo(string tituloDialogo, string nombreSugerido, string contenido)
        {
            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Title = tituloDialogo;
                dlg.Filter = "Archivo CSV (*.csv)|*.csv";
                dlg.DefaultExt = "csv";
                dlg.FileName = nombreSugerido;

                if (dlg.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    ExportadorCsv.GuardarArchivo(dlg.FileName, contenido);
                    MessageBox.Show(this, "Archivo CSV exportado correctamente en:\n" + dlg.FileName, "Exportar CSV", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.ToString());
                    MessageBox.Show(this, "No se pudo exportar el archivo CSV.", "Exportar CSV", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ExportarCsvConDialogo(
            string tituloDialogo,
            string nombreSugerido,
            Func<ReporteFinancieroDto, string> generadorCsv)
        {
            if (_ultimoReporte == null)
            {
                MessageBox.Show(
                    "No hay un reporte cargado para exportar.",
                    "Exportar CSV",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog dialogo = new SaveFileDialog
            {
                Title = tituloDialogo,
                Filter = "Archivos CSV (*.csv)|*.csv|Todos los archivos (*.*)|*.*",
                DefaultExt = "csv",
                AddExtension = true,
                OverwritePrompt = true,
                RestoreDirectory = true,
                FileName = nombreSugerido
            })
            {
                if (dialogo.ShowDialog(this) != DialogResult.OK || string.IsNullOrWhiteSpace(dialogo.FileName))
                {
                    return;
                }

                try
                {
                    string contenido = generadorCsv(_ultimoReporte);
                    ExportadorCsv.GuardarArchivo(dialogo.FileName, contenido);

                    this.lblEstado.Text = "CSV exportado correctamente: " + dialogo.FileName;
                    MessageBox.Show(
                        "Archivo CSV exportado correctamente:\n" + dialogo.FileName,
                        "Exportar CSV",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (UnauthorizedAccessException ex)
                {
                    Debug.WriteLine(ex.ToString());
                    MessageBox.Show(
                        "No se tiene permiso para escribir en la ubicación seleccionada:\n" + ex.Message,
                        "Error al exportar CSV",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
                catch (IOException ex)
                {
                    Debug.WriteLine(ex.ToString());
                    MessageBox.Show(
                        "No se pudo guardar el archivo CSV. Verifique que no esté abierto en otra aplicación:\n" + ex.Message,
                        "Error al exportar CSV",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.ToString());
                    MessageBox.Show(
                        "Ocurrió un error inesperado al exportar el archivo CSV. Intente nuevamente.",
                        "Error al exportar CSV",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private sealed class OpcionEmpleadoCombo
        {
            public int? EmpleadoId { get; }
            public string Texto { get; }

            public OpcionEmpleadoCombo(int? empleadoId, string texto)
            {
                EmpleadoId = empleadoId;
                Texto = texto;
            }

            public override string ToString()
            {
                return Texto;
            }
        }

        private sealed class PanelGraficoFinanciero : Panel
        {
            public PanelGraficoFinanciero()
            {
                this.DoubleBuffered = true;
                this.ResizeRedraw = true;
            }
        }
    }
}
