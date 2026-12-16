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
    public class FrmReporteOcupacion : FrmBase
    {
        private static readonly CultureInfo CulturaAr = CultureInfo.GetCultureInfo("es-AR");

        private readonly ReporteServicio _reporteServicio;
        private ReporteOcupacionMorosidadDto _ultimoReporte;

        private Font _fuenteKpiTitulo;
        private Font _fuenteKpiValor;
        private Font _fuenteKpiSubtitulo;
        private Font _fuenteNegrita;

        private GroupBox grpFiltros;
        private Label lblActividad;
        private ComboBox cmbActividad;
        private CheckBox chkSoloConMorosos;
        private CheckBox chkSoloConCupos;
        private Label lblEstadoCuota;
        private ComboBox cmbEstadoCuota;
        private Label lblBusquedaCliente;
        private TextBox txtBusquedaCliente;
        private Button btnConsultar;
        private Button btnLimpiar;
        private Button btnExportarCsv;
        private ContextMenuStrip cmsExportarCsv;

        private GroupBox grpGlobales;
        private Label lblValInscriptosTotales;
        private Label lblSubInscriptosTotales;
        private Label lblValOcupacionGlobal;
        private Label lblSubOcupacionGlobal;
        private Label lblValClientesUnicos;
        private Label lblValActivos;
        private Label lblValMorosos;
        private Label lblValOtros;
        private Label lblValDeudaGlobal;
        private Label lblSubDeudaGlobal;
        private Label lblValMorosidadGlobal;

        private TabControl tabContenido;
        private TabPage tabActividades;
        private TabPage tabDetalle;

        private PanelGraficoOcupacion pnlGraficoActividades;
        private DataGridView dgvActividades;

        private Panel pnlBannerDetalle;
        private Label lblBannerDetalle;
        private DataGridView dgvDetalle;

        private Label lblEstado;

        public FrmReporteOcupacion(ReporteServicio reporteServicio)
        {
            _reporteServicio = reporteServicio;

            InitializeComponent();
            AplicarPermisos();
            if (SesionActual.Instancia.TienePermiso(CodigosPermiso.ReporteOcupacionVer))
            {
                CargarFiltrosDisponibles();
                ConsultarReporte();
            }
        }

        private void AplicarPermisos()
        {
            bool puedeVer = SesionActual.Instancia.TienePermiso(CodigosPermiso.ReporteOcupacionVer);
            bool puedeExportar = SesionActual.Instancia.TienePermiso(CodigosPermiso.ReporteOcupacionExportar);

            this.btnConsultar.Enabled = puedeVer;
            this.btnExportarCsv.Enabled = _ultimoReporte != null && puedeExportar;
        }

        private void InitializeComponent()
        {
            this.Text = "Reporte de ocupación y morosidad";
            this.Size = new Size(1080, 740);
            this.MinimumSize = new Size(980, 660);
            this.StartPosition = FormStartPosition.CenterParent;

            _fuenteKpiTitulo = new Font(this.Font.FontFamily, 8.25F, FontStyle.Regular);
            _fuenteKpiValor = new Font(this.Font.FontFamily, 11F, FontStyle.Bold);
            _fuenteKpiSubtitulo = new Font(this.Font.FontFamily, 7.5F, FontStyle.Italic);
            _fuenteNegrita = new Font(this.Font, FontStyle.Bold);

            InicializarPanelFiltros();
            InicializarPanelGlobales();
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
                Height = 264,
                Padding = new Padding(12, 10, 12, 6)
            };

            this.grpGlobales.Dock = DockStyle.Fill;
            this.grpFiltros.Dock = DockStyle.Top;
            this.grpFiltros.Height = 98;

            Panel separador = new Panel { Dock = DockStyle.Top, Height = 8 };

            pnlSuperior.Controls.Add(this.grpGlobales);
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

            // Fila 1: Filtros de actividades e indicadores globales
            this.lblActividad = new Label { Location = new Point(14, 24), Size = new Size(64, 20), Text = "Actividad:" };
            this.cmbActividad = new ComboBox
            {
                Location = new Point(82, 20),
                Size = new Size(210, 22),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            this.chkSoloConMorosos = new CheckBox
            {
                Location = new Point(312, 22),
                Size = new Size(195, 20),
                Text = "Solo actividades con morosos"
            };

            this.chkSoloConCupos = new CheckBox
            {
                Location = new Point(518, 22),
                Size = new Size(225, 20),
                Text = "Solo actividades con cupos disponibles"
            };

            // Fila 2: Filtros exclusivos del detalle de inscriptos
            this.lblEstadoCuota = new Label { Location = new Point(14, 58), Size = new Size(102, 20), Text = "Estado (detalle):" };
            this.cmbEstadoCuota = new ComboBox
            {
                Location = new Point(118, 54),
                Size = new Size(140, 22),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            this.cmbEstadoCuota.Items.Add("Todos");
            this.cmbEstadoCuota.Items.Add(EstadosCliente.Activo);
            this.cmbEstadoCuota.Items.Add(EstadosCliente.Vencido);
            this.cmbEstadoCuota.Items.Add(EstadosCliente.Pendiente);
            this.cmbEstadoCuota.Items.Add(EstadosCliente.SinCuota);
            this.cmbEstadoCuota.SelectedIndex = 0;

            this.lblBusquedaCliente = new Label { Location = new Point(274, 58), Size = new Size(176, 20), Text = "Buscar cliente (DNI o nombre):" };
            this.txtBusquedaCliente = new TextBox
            {
                Location = new Point(452, 54),
                Size = new Size(240, 22)
            };

            this.btnConsultar = new Button
            {
                Location = new Point(754, 20),
                Size = new Size(78, 26),
                Text = "Consultar"
            };
            this.btnConsultar.Click += new EventHandler(this.btnConsultar_Click);

            this.btnLimpiar = new Button
            {
                Location = new Point(838, 20),
                Size = new Size(70, 26),
                Text = "Limpiar"
            };
            this.btnLimpiar.Click += new EventHandler(this.btnLimpiar_Click);

            this.cmsExportarCsv = new ContextMenuStrip();
            this.cmsExportarCsv.Items.Add("Indicadores por actividad...", null, this.mnuExportarActividades_Click);
            this.cmsExportarCsv.Items.Add("Detalle de inscriptos...", null, this.mnuExportarDetalle_Click);

            this.btnExportarCsv = new Button
            {
                Location = new Point(754, 52),
                Size = new Size(154, 26),
                Text = "Exportar CSV ▾",
                Enabled = false
            };
            this.btnExportarCsv.Click += new EventHandler(this.btnExportarCsv_Click);

            this.grpFiltros.Controls.Add(this.lblActividad);
            this.grpFiltros.Controls.Add(this.cmbActividad);
            this.grpFiltros.Controls.Add(this.chkSoloConMorosos);
            this.grpFiltros.Controls.Add(this.chkSoloConCupos);
            this.grpFiltros.Controls.Add(this.lblEstadoCuota);
            this.grpFiltros.Controls.Add(this.cmbEstadoCuota);
            this.grpFiltros.Controls.Add(this.lblBusquedaCliente);
            this.grpFiltros.Controls.Add(this.txtBusquedaCliente);
            this.grpFiltros.Controls.Add(this.btnConsultar);
            this.grpFiltros.Controls.Add(this.btnLimpiar);
            this.grpFiltros.Controls.Add(this.btnExportarCsv);
        }

        private void InicializarPanelGlobales()
        {
            this.grpGlobales = new GroupBox
            {
                Text = "Indicadores globales (actividades seleccionadas — no afectados por los filtros de detalle)",
                BackColor = Color.FromArgb(240, 246, 252)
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

            tabla.Controls.Add(CrearTarjetaKpi("Total inscripciones", Color.FromArgb(30, 80, 140), out this.lblValInscriptosTotales, out this.lblSubInscriptosTotales), 0, 0);
            tabla.Controls.Add(CrearTarjetaKpi("Ocupación global", Color.FromArgb(30, 80, 140), out this.lblValOcupacionGlobal, out this.lblSubOcupacionGlobal), 1, 0);
            tabla.Controls.Add(CrearTarjetaKpi("Clientes únicos inscriptos", Color.FromArgb(40, 40, 40), out this.lblValClientesUnicos, out _), 2, 0);
            tabla.Controls.Add(CrearTarjetaKpi("Morosidad global", Color.FromArgb(165, 45, 45), out this.lblValMorosidadGlobal, out _), 3, 0);

            tabla.Controls.Add(CrearTarjetaKpi("Activos (únicos)", Color.FromArgb(25, 125, 65), out this.lblValActivos, out _), 0, 1);
            tabla.Controls.Add(CrearTarjetaKpi("Morosos (únicos)", Color.FromArgb(175, 40, 40), out this.lblValMorosos, out _), 1, 1);
            tabla.Controls.Add(CrearTarjetaKpi("Otros estados (únicos)", Color.FromArgb(140, 105, 30), out this.lblValOtros, out _), 2, 1);
            tabla.Controls.Add(CrearTarjetaKpi("Deuda global morosos", Color.FromArgb(150, 30, 30), out this.lblValDeudaGlobal, out this.lblSubDeudaGlobal), 3, 1);

            this.grpGlobales.Controls.Add(tabla);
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
            this.tabActividades = new TabPage("Ocupación por actividad");
            this.tabDetalle = new TabPage("Detalle de inscriptos (filtrado)");

            // Pestaña Actividades
            SplitContainer splitAct = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Horizontal,
                SplitterDistance = 215,
                Panel1MinSize = 140,
                Panel2MinSize = 120
            };

            this.pnlGraficoActividades = new PanelGraficoOcupacion
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            this.pnlGraficoActividades.Paint += new PaintEventHandler(this.pnlGraficoActividades_Paint);

            this.dgvActividades = CrearGrillaBase();
            this.dgvActividades.Columns.Add("colActNombre", "Actividad");
            this.dgvActividades.Columns.Add("colActCapacidad", "Capacidad");
            this.dgvActividades.Columns.Add("colActInscriptos", "Inscriptos");
            this.dgvActividades.Columns.Add("colActCupos", "Cupos disp.");
            this.dgvActividades.Columns.Add("colActOcupacion", "Ocupación (%)");
            this.dgvActividades.Columns.Add("colActActivos", "Activos");
            this.dgvActividades.Columns.Add("colActMorosos", "Morosos");
            this.dgvActividades.Columns.Add("colActOtros", "Otros");
            this.dgvActividades.Columns.Add("colActMorosidad", "Morosidad (%)");
            this.dgvActividades.Columns.Add("colActDeudaRef", "Deuda ref. morosos");

            this.dgvActividades.Columns["colActNombre"].FillWeight = 140;
            for (int i = 1; i < this.dgvActividades.Columns.Count; i++)
            {
                this.dgvActividades.Columns[i].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                this.dgvActividades.Columns[i].FillWeight = 85;
            }
            this.dgvActividades.Columns["colActDeudaRef"].FillWeight = 115;

            splitAct.Panel1.Padding = new Padding(6, 6, 6, 3);
            splitAct.Panel2.Padding = new Padding(6, 3, 6, 6);
            splitAct.Panel1.Controls.Add(this.pnlGraficoActividades);
            splitAct.Panel2.Controls.Add(this.dgvActividades);
            this.tabActividades.Controls.Add(splitAct);

            // Pestaña Detalle filtrado (visualmente diferenciada)
            this.pnlBannerDetalle = new Panel
            {
                Dock = DockStyle.Top,
                Height = 30,
                BackColor = Color.FromArgb(255, 250, 235),
                Padding = new Padding(8, 5, 8, 5)
            };

            this.lblBannerDetalle = new Label
            {
                Dock = DockStyle.Fill,
                ForeColor = Color.FromArgb(120, 85, 20),
                Font = _fuenteNegrita,
                Text = "Detalle filtrado de inscriptos"
            };
            this.pnlBannerDetalle.Controls.Add(this.lblBannerDetalle);

            this.dgvDetalle = CrearGrillaBase();
            this.dgvDetalle.Columns.Add("colDetActividad", "Actividad");
            this.dgvDetalle.Columns.Add("colDetDni", "DNI");
            this.dgvDetalle.Columns.Add("colDetCliente", "Cliente");
            this.dgvDetalle.Columns.Add("colDetEstado", "Estado cuota");
            this.dgvDetalle.Columns.Add("colDetVencimiento", "Vencimiento");
            this.dgvDetalle.Columns.Add("colDetSaldo", "Saldo cta. cte.");
            this.dgvDetalle.Columns.Add("colDetDeuda", "Deuda");

            this.dgvDetalle.Columns["colDetDni"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            this.dgvDetalle.Columns["colDetVencimiento"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            this.dgvDetalle.Columns["colDetSaldo"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            this.dgvDetalle.Columns["colDetDeuda"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            this.dgvDetalle.Columns["colDetCliente"].FillWeight = 140;

            Panel pnlContenedorDetalle = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(6)
            };
            pnlContenedorDetalle.Controls.Add(this.dgvDetalle);
            pnlContenedorDetalle.Controls.Add(this.pnlBannerDetalle);
            this.tabDetalle.Controls.Add(pnlContenedorDetalle);

            this.tabContenido.TabPages.Add(this.tabActividades);
            this.tabContenido.TabPages.Add(this.tabDetalle);
        }

        private static DataGridView CrearGrillaBase()
        {
            return new DataGridView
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
        }

        private void CargarFiltrosDisponibles()
        {
            this.cmbActividad.Items.Clear();
            this.cmbActividad.Items.Add(new OpcionActividadCombo(null, "Todas"));

            try
            {
                List<OpcionFiltroActividadDto> actividades = _reporteServicio.ObtenerActividadesParaFiltro();
                foreach (OpcionFiltroActividadDto act in actividades)
                {
                    this.cmbActividad.Items.Add(new OpcionActividadCombo(act.ActividadId, act.Nombre));
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
                MessageBox.Show(
                    "No se pudieron cargar las actividades para el filtro.",
                    "Reporte de ocupación y morosidad",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            this.cmbActividad.SelectedIndex = 0;
        }

        private void ConsultarReporte()
        {
            OpcionActividadCombo actSeleccionada = this.cmbActividad.SelectedItem as OpcionActividadCombo;
            string estadoSeleccionado = this.cmbEstadoCuota.SelectedIndex > 0
                ? this.cmbEstadoCuota.SelectedItem as string
                : null;
            string busqueda = string.IsNullOrWhiteSpace(this.txtBusquedaCliente.Text)
                ? null
                : this.txtBusquedaCliente.Text.Trim();

            FiltroReporteOcupacion filtro = new FiltroReporteOcupacion
            {
                ActividadId = actSeleccionada?.ActividadId,
                EstadoCuota = estadoSeleccionado,
                SoloConMorosos = this.chkSoloConMorosos.Checked,
                SoloConCuposDisponibles = this.chkSoloConCupos.Checked,
                BusquedaCliente = busqueda
            };

            this.btnConsultar.Enabled = false;
            this.Cursor = Cursors.WaitCursor;

            try
            {
                ReporteOcupacionMorosidadDto reporte = _reporteServicio.ObtenerReporteOcupacionMorosidad(filtro);

                if (reporte == null)
                {
                    LimpiarResultados("No posee permiso para consultar reportes de gestión.");
                    return;
                }

                _ultimoReporte = reporte;
                MostrarReporte(reporte, estadoSeleccionado, busqueda);
            }
            catch (InvalidOperationException ex)
            {
                Debug.WriteLine(ex.ToString());
                LimpiarResultados("Error de consistencia en los datos.");
                MessageBox.Show(
                    "No se pudo generar el reporte por inconsistencia en los datos:\n" + ex.Message,
                    "Reporte de ocupación y morosidad",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
                LimpiarResultados("Error al consultar el reporte.");
                MessageBox.Show(
                    "Ocurrió un error al consultar el reporte de ocupación y morosidad. Intente nuevamente.",
                    "Reporte de ocupación y morosidad",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
                this.btnConsultar.Enabled = SesionActual.Instancia.TienePermiso(CodigosPermiso.ReporteOcupacionVer);
            }
        }

        private void MostrarReporte(ReporteOcupacionMorosidadDto reporte, string estadoFiltro, string busquedaFiltro)
        {
            this.lblValInscriptosTotales.Text = reporte.TotalInscripciones.ToString("N0", CulturaAr);
            this.lblSubInscriptosTotales.Text = $"{reporte.TotalActividades} act. | Cupos disp.: {reporte.CuposDisponiblesTotales}";
            this.lblValOcupacionGlobal.Text = FormatearPorcentaje(reporte.PorcentajeOcupacionGlobal);
            this.lblSubOcupacionGlobal.Text = $"Capacidad total: {reporte.CapacidadTotal}";
            this.lblValClientesUnicos.Text = reporte.ClientesUnicosInscriptos.ToString("N0", CulturaAr);
            this.lblValMorosidadGlobal.Text = FormatearPorcentaje(reporte.PorcentajeMorosidadGlobal);
            this.lblValActivos.Text = reporte.ClientesUnicosActivos.ToString("N0", CulturaAr);
            this.lblValMorosos.Text = reporte.ClientesUnicosMorosos.ToString("N0", CulturaAr);
            this.lblValOtros.Text = reporte.ClientesUnicosOtros.ToString("N0", CulturaAr);
            this.lblValDeudaGlobal.Text = FormatearMoneda(reporte.DeudaGlobalMorososInscriptos);
            this.lblSubDeudaGlobal.Text = "Deduplicada por cliente moroso";

            this.dgvActividades.Rows.Clear();
            foreach (OcupacionActividadDto act in reporte.Actividades)
            {
                this.dgvActividades.Rows.Add(
                    act.Nombre,
                    act.CapacidadMaxima,
                    act.InscriptosTotales,
                    act.CuposDisponibles,
                    FormatearPorcentaje(act.PorcentajeOcupacion),
                    act.Activos,
                    act.Morosos,
                    act.Otros,
                    FormatearPorcentaje(act.PorcentajeMorosidad),
                    FormatearMoneda(act.DeudaReferencialMorosos));
            }

            this.dgvDetalle.Rows.Clear();
            foreach (DetalleInscriptoActividadDto det in reporte.DetalleInscriptos)
            {
                int idx = this.dgvDetalle.Rows.Add(
                    det.ActividadNombre,
                    det.Dni,
                    det.NombreCompleto,
                    det.EstadoCuota,
                    det.FechaVencimiento.HasValue ? det.FechaVencimiento.Value.ToString("dd/MM/yyyy") : "—",
                    FormatearMoneda(det.SaldoCuentaCorriente),
                    FormatearMoneda(det.Deuda));

                if (det.EstadoCuota == EstadosCliente.Vencido)
                {
                    this.dgvDetalle.Rows[idx].DefaultCellStyle.ForeColor = Color.DarkRed;
                }
            }

            bool hayFiltroDetalle = !string.IsNullOrWhiteSpace(estadoFiltro) || !string.IsNullOrWhiteSpace(busquedaFiltro);
            this.lblBannerDetalle.Text = hayFiltroDetalle
                ? $"Detalle filtrado ({reporte.DetalleInscriptos.Count} registro(s)) — Los filtros de estado y búsqueda no alteran los indicadores globales."
                : $"Detalle completo de inscriptos ({reporte.DetalleInscriptos.Count} registro(s)).";

            if (reporte.Actividades.Count == 0)
            {
                this.lblEstado.Text = $"Fecha de referencia: {reporte.FechaReferencia:dd/MM/yyyy} — No se encontraron actividades para los filtros aplicados.";
            }
            else if (reporte.DetalleInscriptos.Count == 0 && hayFiltroDetalle)
            {
                this.lblEstado.Text = $"Fecha de referencia: {reporte.FechaReferencia:dd/MM/yyyy} — {reporte.Actividades.Count} actividad(es) | Sin inscriptos coincidentes en el detalle filtrado.";
            }
            else
            {
                this.lblEstado.Text = $"Fecha de referencia: {reporte.FechaReferencia:dd/MM/yyyy} — {reporte.Actividades.Count} actividad(es) | {reporte.DetalleInscriptos.Count} registro(s) en detalle.";
            }

            this.btnExportarCsv.Enabled = SesionActual.Instancia.TienePermiso(CodigosPermiso.ReporteOcupacionExportar);
            this.pnlGraficoActividades.Invalidate();
        }

        private void LimpiarResultados(string mensajeEstado)
        {
            _ultimoReporte = null;
            this.btnExportarCsv.Enabled = false;
            this.lblValInscriptosTotales.Text = "—";
            this.lblSubInscriptosTotales.Text = string.Empty;
            this.lblValOcupacionGlobal.Text = "—";
            this.lblSubOcupacionGlobal.Text = string.Empty;
            this.lblValClientesUnicos.Text = "—";
            this.lblValMorosidadGlobal.Text = "—";
            this.lblValActivos.Text = "—";
            this.lblValMorosos.Text = "—";
            this.lblValOtros.Text = "—";
            this.lblValDeudaGlobal.Text = "—";
            this.lblSubDeudaGlobal.Text = string.Empty;
            this.lblBannerDetalle.Text = "Detalle filtrado de inscriptos";
            this.dgvActividades.Rows.Clear();
            this.dgvDetalle.Rows.Clear();
            this.lblEstado.Text = mensajeEstado ?? string.Empty;
            this.pnlGraficoActividades.Invalidate();
        }

        private void pnlGraficoActividades_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            Rectangle area = this.pnlGraficoActividades.ClientRectangle;
            if (area.Width < 120 || area.Height < 80)
            {
                return;
            }

            List<OcupacionActividadDto> actividades = _ultimoReporte?.Actividades;
            if (actividades == null || actividades.Count == 0)
            {
                DibujarMensajeVacio(g, area, "No hay actividades para graficar con los filtros seleccionados.");
                return;
            }

            int maxEscala = actividades.Max(a => Math.Max(a.CapacidadMaxima, a.InscriptosTotales));
            if (maxEscala <= 0)
            {
                DibujarMensajeVacio(g, area, "Las actividades seleccionadas no tienen capacidad ni inscriptos registrados.");
                return;
            }

            int margenIzq = 150;
            int margenDer = 185;
            int margenSup = 36;
            int margenInf = 14;
            int anchoUtil = Math.Max(50, area.Width - margenIzq - margenDer);
            int altoUtil = Math.Max(30, area.Height - margenSup - margenInf);

            using (Font fuenteTitulo = new Font(this.Font.FontFamily, 9F, FontStyle.Bold))
            using (Font fuenteItem = new Font(this.Font.FontFamily, 8F, FontStyle.Regular))
            using (Brush pincelFondoCap = new SolidBrush(Color.FromArgb(236, 240, 244)))
            using (Pen lapizCap = new Pen(Color.FromArgb(140, 150, 165), 1.5f) { DashStyle = DashStyle.Dash })
            using (Brush pincelActivos = new SolidBrush(Color.FromArgb(46, 152, 98)))
            using (Brush pincelMorosos = new SolidBrush(Color.FromArgb(205, 68, 68)))
            using (Brush pincelOtros = new SolidBrush(Color.FromArgb(215, 165, 55)))
            using (Brush pincelTexto = new SolidBrush(Color.FromArgb(55, 55, 55)))
            using (StringFormat formatoIzq = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter })
            using (StringFormat formatoVal = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center })
            {
                g.DrawString("Ocupación y composición por actividad", fuenteTitulo, pincelTexto, 12, 8);

                // Leyenda
                int leyendaX = Math.Max(290, area.Width - 320);
                g.FillRectangle(pincelActivos, leyendaX, 11, 11, 10);
                g.DrawString("Activos", fuenteItem, pincelTexto, leyendaX + 14, 9);
                g.FillRectangle(pincelMorosos, leyendaX + 70, 11, 11, 10);
                g.DrawString("Morosos", fuenteItem, pincelTexto, leyendaX + 84, 9);
                g.FillRectangle(pincelOtros, leyendaX + 148, 11, 11, 10);
                g.DrawString("Otros", fuenteItem, pincelTexto, leyendaX + 162, 9);
                g.DrawLine(lapizCap, leyendaX + 214, 16, leyendaX + 230, 16);
                g.DrawString("Capacidad", fuenteItem, pincelTexto, leyendaX + 234, 9);

                float altoFila = Math.Min(32f, altoUtil / (float)actividades.Count);
                float altoBarra = Math.Max(2f, Math.Min(22f, altoFila * 0.65f));

                for (int i = 0; i < actividades.Count; i++)
                {
                    OcupacionActividadDto act = actividades[i];
                    float y = margenSup + i * altoFila + (altoFila - altoBarra) / 2f;

                    g.DrawString(act.Nombre, fuenteItem, pincelTexto, new RectangleF(8, y - 2, margenIzq - 16, altoBarra + 4), formatoIzq);

                    float anchoCap = act.CapacidadMaxima > 0 ? (act.CapacidadMaxima / (float)maxEscala) * anchoUtil : 0f;
                    if (anchoCap > 0f)
                    {
                        g.FillRectangle(pincelFondoCap, margenIzq, y, anchoCap, altoBarra);
                    }

                    float xCursor = margenIzq;
                    float anchoActivos = (act.Activos / (float)maxEscala) * anchoUtil;
                    float anchoMorosos = (act.Morosos / (float)maxEscala) * anchoUtil;
                    float anchoOtros = (act.Otros / (float)maxEscala) * anchoUtil;

                    if (anchoActivos > 0f)
                    {
                        g.FillRectangle(pincelActivos, xCursor, y, anchoActivos, altoBarra);
                        xCursor += anchoActivos;
                    }
                    if (anchoMorosos > 0f)
                    {
                        g.FillRectangle(pincelMorosos, xCursor, y, anchoMorosos, altoBarra);
                        xCursor += anchoMorosos;
                    }
                    if (anchoOtros > 0f)
                    {
                        g.FillRectangle(pincelOtros, xCursor, y, anchoOtros, altoBarra);
                        xCursor += anchoOtros;
                    }

                    if (anchoCap > 0f)
                    {
                        float xCap = margenIzq + anchoCap;
                        g.DrawLine(lapizCap, xCap, y - 2, xCap, y + altoBarra + 2);
                    }

                    float xFin = Math.Max(xCursor, margenIzq + anchoCap);
                    string textoResumen = $"{act.InscriptosTotales}/{act.CapacidadMaxima} ({FormatearPorcentaje(act.PorcentajeOcupacion)})";
                    g.DrawString(textoResumen, fuenteItem, pincelTexto, new RectangleF(xFin + 8, y - 2, margenDer - 12, altoBarra + 4), formatoVal);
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
            if (this.cmbActividad.Items.Count > 0)
            {
                this.cmbActividad.SelectedIndex = 0;
            }
            this.chkSoloConMorosos.Checked = false;
            this.chkSoloConCupos.Checked = false;
            this.cmbEstadoCuota.SelectedIndex = 0;
            this.txtBusquedaCliente.Text = string.Empty;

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

        private void mnuExportarActividades_Click(object sender, EventArgs e)
        {
            if (_ultimoReporte == null)
            {
                return;
            }

            string nombreSugerido = $"reporte_ocupacion_actividades_{_ultimoReporte.FechaReferencia:yyyyMMdd}.csv";
            ExportarCsvConDialogo(
                "Exportar indicadores por actividad",
                nombreSugerido,
                ExportadorCsv.ExportarIndicadoresPorActividad);
        }

        private void mnuExportarDetalle_Click(object sender, EventArgs e)
        {
            if (_ultimoReporte == null)
            {
                return;
            }

            string nombreSugerido = $"reporte_ocupacion_detalle_inscriptos_{_ultimoReporte.FechaReferencia:yyyyMMdd}.csv";
            ExportarCsvConDialogo(
                "Exportar detalle de inscriptos",
                nombreSugerido,
                ExportadorCsv.ExportarDetalleInscriptos);
        }

        private void ExportarCsvConDialogo(
            string tituloDialogo,
            string nombreSugerido,
            Func<ReporteOcupacionMorosidadDto, string> generadorCsv)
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

        private sealed class OpcionActividadCombo
        {
            public int? ActividadId { get; }
            public string Texto { get; }

            public OpcionActividadCombo(int? actividadId, string texto)
            {
                ActividadId = actividadId;
                Texto = texto;
            }

            public override string ToString()
            {
                return Texto;
            }
        }

        private sealed class PanelGraficoOcupacion : Panel
        {
            public PanelGraficoOcupacion()
            {
                this.DoubleBuffered = true;
                this.ResizeRedraw = true;
            }
        }
    }
}
