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
        private ReporteOcupacionAsistenciasDto _ultimoReporte;

        private Font _fuenteKpiTitulo;
        private Font _fuenteKpiValor;
        private Font _fuenteKpiSubtitulo;
        private Font _fuenteNegrita;

        private GroupBox grpFiltros;
        private Label lblDesde;
        private DateTimePicker dtpDesde;
        private Label lblHasta;
        private DateTimePicker dtpHasta;
        private Label lblActividad;
        private ComboBox cmbActividad;
        private CheckBox chkSoloConCupos;
        private Label lblDiasRiesgo;
        private NumericUpDown nudDiasRiesgo;
        private Button btnConsultar;
        private Button btnLimpiar;
        private Button btnExportarCsv;
        private ContextMenuStrip cmsExportarCsv;

        private GroupBox grpGlobales;
        private Label lblValOcupacion;
        private Label lblSubOcupacion;
        private Label lblValInscriptos;
        private Label lblSubInscriptos;
        private Label lblValPermitidos;
        private Label lblSubPermitidos;
        private Label lblValDenegados;
        private Label lblSubDenegados;
        private Label lblValRiesgo;
        private Label lblSubRiesgo;

        private TabControl tabContenido;
        private TabPage tabOcupacion;
        private TabPage tabAsistencias;
        private TabPage tabRiesgo;

        private PanelGraficoOcupacion pnlGraficoActividades;
        private DataGridView dgvActividades;

        private DataGridView dgvFranjas;
        private DataGridView dgvPorDia;
        private DataGridView dgvDenegados;

        private Label lblBannerRiesgo;
        private DataGridView dgvRiesgo;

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
            this.Text = "Reporte de ocupación y asistencias";
            this.Size = new Size(1080, 740);
            this.MinimumSize = new Size(980, 660);
            this.StartPosition = FormStartPosition.CenterParent;

            _fuenteKpiTitulo = new Font(this.Font.FontFamily, 8.25F, FontStyle.Regular);
            _fuenteKpiValor = new Font(this.Font.FontFamily, 11.5F, FontStyle.Bold);
            _fuenteKpiSubtitulo = new Font(this.Font.FontFamily, 7.5F, FontStyle.Italic);
            _fuenteNegrita = new Font(this.Font, FontStyle.Bold);

            InicializarPanelFiltros();
            InicializarPanelGlobales();
            InicializarContenido();

            this.lblEstado = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 24,
                Padding = new Padding(12, 4, 12, 4),
                ForeColor = Color.DimGray,
                TextAlign = ContentAlignment.MiddleLeft,
                Text = string.Empty
            };

            Panel pnlSuperior = new Panel
            {
                Dock = DockStyle.Top,
                Height = 192,
                Padding = new Padding(12, 10, 12, 6)
            };

            this.grpFiltros.Dock = DockStyle.Top;
            this.grpFiltros.Height = 86;
            Panel sep = new Panel { Dock = DockStyle.Top, Height = 6 };
            this.grpGlobales.Dock = DockStyle.Fill;

            pnlSuperior.Controls.Add(this.grpGlobales);
            pnlSuperior.Controls.Add(sep);
            pnlSuperior.Controls.Add(this.grpFiltros);

            Panel pnlCentral = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(12, 0, 12, 4)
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
            this.grpFiltros = new GroupBox
            {
                Text = "Filtros",
                Location = new Point(12, 10),
                Size = new Size(1040, 86),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            this.lblDesde = new Label { Text = "Desde:", Location = new Point(14, 24), Size = new Size(46, 20) };
            this.dtpDesde = new DateTimePicker
            {
                Location = new Point(62, 20),
                Size = new Size(115, 22),
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today.AddDays(-30)
            };

            this.lblHasta = new Label { Text = "Hasta:", Location = new Point(188, 24), Size = new Size(42, 20) };
            this.dtpHasta = new DateTimePicker
            {
                Location = new Point(234, 20),
                Size = new Size(115, 22),
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today
            };

            this.lblActividad = new Label { Text = "Actividad:", Location = new Point(365, 24), Size = new Size(60, 20) };
            this.cmbActividad = new ComboBox
            {
                Location = new Point(428, 20),
                Size = new Size(200, 22),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            this.chkSoloConCupos = new CheckBox
            {
                Text = "Solo con cupos disponibles",
                Location = new Point(14, 52),
                Size = new Size(185, 22)
            };

            this.lblDiasRiesgo = new Label
            {
                Text = "Riesgo de abandono (días sin asistir):",
                Location = new Point(220, 54),
                Size = new Size(210, 20)
            };

            this.nudDiasRiesgo = new NumericUpDown
            {
                Location = new Point(432, 51),
                Size = new Size(65, 22),
                Minimum = 1,
                Maximum = 180,
                Value = 15
            };

            this.btnConsultar = new Button
            {
                Text = "Consultar",
                Location = new Point(665, 22),
                Size = new Size(105, 30),
                Font = _fuenteNegrita
            };
            this.btnConsultar.Click += new EventHandler(this.btnConsultar_Click);

            this.btnLimpiar = new Button
            {
                Text = "Limpiar",
                Location = new Point(780, 22),
                Size = new Size(95, 30)
            };
            this.btnLimpiar.Click += new EventHandler(this.btnLimpiar_Click);

            this.btnExportarCsv = new Button
            {
                Text = "Exportar CSV ▾",
                Location = new Point(885, 22),
                Size = new Size(135, 30),
                Enabled = false
            };
            this.btnExportarCsv.Click += new EventHandler(this.btnExportarCsv_Click);

            this.cmsExportarCsv = new ContextMenuStrip();
            ToolStripMenuItem itemExpOcupacion = new ToolStripMenuItem("Ocupación por actividad (.csv)");
            itemExpOcupacion.Click += (s, e) => ExportarCsvSeccion("ocupacion_actividades", r => ExportadorCsv.ExportarOcupacionActividades(r));
            ToolStripMenuItem itemExpAsistencias = new ToolStripMenuItem("Asistencias, franjas y denegados (.csv)");
            itemExpAsistencias.Click += (s, e) => ExportarCsvSeccion("asistencias_horarios", r => ExportadorCsv.ExportarAsistenciasYDenegados(r));
            ToolStripMenuItem itemExpRiesgo = new ToolStripMenuItem("Socios en riesgo de abandono (.csv)");
            itemExpRiesgo.Click += (s, e) => ExportarCsvSeccion("riesgo_abandono", r => ExportadorCsv.ExportarSociosRiesgoAbandono(r));
            this.cmsExportarCsv.Items.AddRange(new ToolStripItem[] { itemExpOcupacion, itemExpAsistencias, itemExpRiesgo });

            this.grpFiltros.Controls.AddRange(new Control[]
            {
                this.lblDesde, this.dtpDesde,
                this.lblHasta, this.dtpHasta,
                this.lblActividad, this.cmbActividad,
                this.chkSoloConCupos,
                this.lblDiasRiesgo, this.nudDiasRiesgo,
                this.btnConsultar, this.btnLimpiar, this.btnExportarCsv
            });
        }

        private void InicializarPanelGlobales()
        {
            this.grpGlobales = new GroupBox
            {
                Text = "Indicadores globales",
                Location = new Point(12, 102),
                Size = new Size(1040, 82),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            TableLayoutPanel tabla = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 5,
                RowCount = 1,
                Padding = new Padding(6, 4, 6, 4)
            };

            for (int i = 0; i < 5; i++)
            {
                tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            }
            tabla.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            tabla.Controls.Add(CrearTarjetaKpi("Ocupación global", out this.lblValOcupacion, out this.lblSubOcupacion, Color.FromArgb(24, 92, 168)), 0, 0);
            tabla.Controls.Add(CrearTarjetaKpi("Inscriptos / Capacidad", out this.lblValInscriptos, out this.lblSubInscriptos, Color.FromArgb(40, 60, 90)), 1, 0);
            tabla.Controls.Add(CrearTarjetaKpi("Ingresos permitidos", out this.lblValPermitidos, out this.lblSubPermitidos, EstiloGrillaUI.ColorTextoVerde), 2, 0);
            tabla.Controls.Add(CrearTarjetaKpi("Accesos denegados", out this.lblValDenegados, out this.lblSubDenegados, EstiloGrillaUI.ColorTextoRojo), 3, 0);
            tabla.Controls.Add(CrearTarjetaKpi("En riesgo de abandono", out this.lblValRiesgo, out this.lblSubRiesgo, EstiloGrillaUI.ColorTextoAmbar), 4, 0);

            this.grpGlobales.Controls.Add(tabla);
        }

        private Panel CrearTarjetaKpi(string titulo, out Label lblValor, out Label lblSubtitulo, Color colorValor)
        {
            Panel panel = new Panel
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(248, 250, 252),
                Margin = new Padding(4),
                Padding = new Padding(6, 3, 6, 3)
            };

            Label lblTit = new Label
            {
                Text = titulo,
                Font = _fuenteKpiTitulo,
                ForeColor = Color.DimGray,
                Dock = DockStyle.Top,
                Height = 16
            };

            lblValor = new Label
            {
                Text = "—",
                Font = _fuenteKpiValor,
                ForeColor = colorValor,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };

            lblSubtitulo = new Label
            {
                Text = string.Empty,
                Font = _fuenteKpiSubtitulo,
                ForeColor = Color.Gray,
                Dock = DockStyle.Bottom,
                Height = 14
            };

            panel.Controls.Add(lblValor);
            panel.Controls.Add(lblSubtitulo);
            panel.Controls.Add(lblTit);
            return panel;
        }

        private void InicializarContenido()
        {
            this.tabContenido = new TabControl
            {
                Location = new Point(12, 192),
                Size = new Size(1040, 460),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            // Pestaña 1: Ocupación por actividad
            this.tabOcupacion = new TabPage("Ocupación por actividad");
            SplitContainer splitOcup = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Horizontal,
                SplitterDistance = 200
            };

            this.pnlGraficoActividades = new PanelGraficoOcupacion { Dock = DockStyle.Fill, BackColor = Color.White };
            this.dgvActividades = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, MultiSelect = false };
            this.dgvActividades.Columns.Add("colActNombre", "Actividad");
            this.dgvActividades.Columns.Add("colActCapacidad", "Capacidad máx.");
            this.dgvActividades.Columns.Add("colActInscriptos", "Inscriptos");
            this.dgvActividades.Columns.Add("colActDisponibles", "Cupos disponibles");
            this.dgvActividades.Columns.Add("colActPorc", "% Ocupación");
            EstiloGrillaUI.Aplicar(this.dgvActividades, "colActCapacidad", "colActInscriptos", "colActDisponibles", "colActPorc");

            splitOcup.Panel1.Controls.Add(this.pnlGraficoActividades);
            splitOcup.Panel2.Controls.Add(this.dgvActividades);
            this.tabOcupacion.Controls.Add(splitOcup);

            // Pestaña 2: Asistencias y horarios
            this.tabAsistencias = new TabPage("Asistencias y horarios");
            SplitContainer splitAsisVert = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Horizontal,
                SplitterDistance = 210
            };

            SplitContainer splitAsisSup = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                SplitterDistance = 480
            };

            GroupBox grpFranjas = new GroupBox { Text = "Asistencias por franja horaria", Dock = DockStyle.Fill };
            this.dgvFranjas = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, MultiSelect = false };
            this.dgvFranjas.Columns.Add("colFranja", "Franja horaria");
            this.dgvFranjas.Columns.Add("colFranjaTotal", "Total");
            this.dgvFranjas.Columns.Add("colFranjaPerm", "Permitidos");
            this.dgvFranjas.Columns.Add("colFranjaDen", "Denegados");
            EstiloGrillaUI.Aplicar(this.dgvFranjas, "colFranjaTotal", "colFranjaPerm", "colFranjaDen");
            grpFranjas.Controls.Add(this.dgvFranjas);

            GroupBox grpDias = new GroupBox { Text = "Asistencias por día", Dock = DockStyle.Fill };
            this.dgvPorDia = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, MultiSelect = false };
            this.dgvPorDia.Columns.Add("colDiaFecha", "Fecha");
            this.dgvPorDia.Columns.Add("colDiaTotal", "Total");
            this.dgvPorDia.Columns.Add("colDiaPerm", "Permitidos");
            this.dgvPorDia.Columns.Add("colDiaDen", "Denegados");
            EstiloGrillaUI.Aplicar(this.dgvPorDia, "colDiaTotal", "colDiaPerm", "colDiaDen");
            grpDias.Controls.Add(this.dgvPorDia);

            splitAsisSup.Panel1.Controls.Add(grpFranjas);
            splitAsisSup.Panel2.Controls.Add(grpDias);

            GroupBox grpDenegados = new GroupBox { Text = "Accesos denegados en el período", Dock = DockStyle.Fill };
            this.dgvDenegados = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, MultiSelect = false };
            this.dgvDenegados.Columns.Add("colDenFecha", "Fecha y hora");
            this.dgvDenegados.Columns.Add("colDenDni", "DNI ingresado");
            this.dgvDenegados.Columns.Add("colDenSocio", "Socio");
            this.dgvDenegados.Columns.Add("colDenMotivo", "Motivo");
            EstiloGrillaUI.Aplicar(this.dgvDenegados, "colDenDni");
            grpDenegados.Controls.Add(this.dgvDenegados);

            splitAsisVert.Panel1.Controls.Add(splitAsisSup);
            splitAsisVert.Panel2.Controls.Add(grpDenegados);
            this.tabAsistencias.Controls.Add(splitAsisVert);

            // Pestaña 3: Riesgo de abandono
            this.tabRiesgo = new TabPage("Riesgo de abandono");
            this.lblBannerRiesgo = new Label
            {
                Dock = DockStyle.Top,
                Height = 28,
                Padding = new Padding(6, 6, 6, 4),
                ForeColor = Color.FromArgb(146, 64, 14),
                BackColor = Color.FromArgb(255, 251, 235),
                Text = "Socios con cuota activa sin ingresos permitidos en los últimos 15 días."
            };
            this.dgvRiesgo = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, MultiSelect = false };
            this.dgvRiesgo.Columns.Add("colRiesgoDni", "DNI");
            this.dgvRiesgo.Columns.Add("colRiesgoSocio", "Socio");
            this.dgvRiesgo.Columns.Add("colRiesgoTel", "Teléfono");
            this.dgvRiesgo.Columns.Add("colRiesgoUltima", "Última asistencia");
            this.dgvRiesgo.Columns.Add("colRiesgoDias", "Días sin asistir");
            this.dgvRiesgo.Columns.Add("colRiesgoVenc", "Vencimiento cuota");
            EstiloGrillaUI.Aplicar(this.dgvRiesgo, "colRiesgoDni", "colRiesgoDias");

            this.tabRiesgo.Controls.Add(this.dgvRiesgo);
            this.tabRiesgo.Controls.Add(this.lblBannerRiesgo);

            this.tabContenido.TabPages.Add(this.tabOcupacion);
            this.tabContenido.TabPages.Add(this.tabAsistencias);
            this.tabContenido.TabPages.Add(this.tabRiesgo);
        }

        private void CargarFiltrosDisponibles()
        {
            this.cmbActividad.Items.Clear();
            this.cmbActividad.Items.Add(new ItemComboActividad { Id = null, Texto = "Todas las actividades" });

            try
            {
                List<OpcionFiltroActividadDto> actividades = _reporteServicio.ObtenerActividadesParaFiltro() ?? new List<OpcionFiltroActividadDto>();
                foreach (OpcionFiltroActividadDto act in actividades)
                {
                    this.cmbActividad.Items.Add(new ItemComboActividad { Id = act.ActividadId, Texto = act.Nombre });
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
            }

            this.cmbActividad.SelectedIndex = 0;
        }

        private void ConsultarReporte()
        {
            if (this.dtpDesde.Value.Date > this.dtpHasta.Value.Date)
            {
                MessageBox.Show(this, "La fecha 'Desde' no puede ser posterior a la fecha 'Hasta'.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ItemComboActividad actSel = this.cmbActividad.SelectedItem as ItemComboActividad;
            FiltroReporteOcupacionAsistencias filtro = new FiltroReporteOcupacionAsistencias
            {
                Desde = this.dtpDesde.Value.Date,
                Hasta = this.dtpHasta.Value.Date,
                DiasRiesgoAbandono = (int)this.nudDiasRiesgo.Value,
                ActividadId = actSel?.Id,
                SoloConCuposDisponibles = this.chkSoloConCupos.Checked
            };

            this.btnConsultar.Enabled = false;
            this.Cursor = Cursors.WaitCursor;

            try
            {
                ReporteOcupacionAsistenciasDto reporte = _reporteServicio.ObtenerReporteOcupacionAsistencias(filtro);
                _ultimoReporte = reporte;

                if (reporte == null)
                {
                    LimpiarVista();
                    this.lblEstado.Text = "No posee permisos para consultar este reporte.";
                    return;
                }

                RenderizarReporte(reporte);
                this.btnExportarCsv.Enabled = SesionActual.Instancia.TienePermiso(CodigosPermiso.ReporteOcupacionExportar);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
                LimpiarVista();
                MessageBox.Show(this, "No se pudo consultar el reporte de ocupación y asistencias.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
                this.btnConsultar.Enabled = SesionActual.Instancia.TienePermiso(CodigosPermiso.ReporteOcupacionVer);
            }
        }

        private void RenderizarReporte(ReporteOcupacionAsistenciasDto reporte)
        {
            this.lblValOcupacion.Text = reporte.PorcentajeOcupacionGlobal.HasValue
                ? reporte.PorcentajeOcupacionGlobal.Value.ToString("N1", CulturaAr) + " %"
                : "N/A";
            this.lblSubOcupacion.Text = reporte.TotalActividades + " actividades";

            this.lblValInscriptos.Text = reporte.TotalInscripciones + " / " + reporte.CapacidadTotal;
            this.lblSubInscriptos.Text = reporte.CuposDisponiblesTotales + " cupos libres";

            this.lblValPermitidos.Text = reporte.TotalPermitidos.ToString(CulturaAr);
            this.lblSubPermitidos.Text = "de " + reporte.TotalAsistencias + " intentos";

            this.lblValDenegados.Text = reporte.TotalDenegados.ToString(CulturaAr);
            this.lblSubDenegados.Text = reporte.Desde.ToString("dd/MM") + " al " + reporte.Hasta.ToString("dd/MM");

            this.lblValRiesgo.Text = reporte.TotalEnRiesgoAbandono.ToString(CulturaAr);
            this.lblSubRiesgo.Text = "de " + reporte.TotalSociosActivos + " socios activos";

            // 1. Ocupación
            this.dgvActividades.Rows.Clear();
            foreach (OcupacionActividadDto act in reporte.Actividades)
            {
                this.dgvActividades.Rows.Add(
                    act.Nombre,
                    act.CapacidadMaxima,
                    act.InscriptosTotales,
                    act.CuposDisponibles,
                    act.PorcentajeOcupacion.HasValue ? act.PorcentajeOcupacion.Value.ToString("N1", CulturaAr) + " %" : "N/A");
            }
            this.pnlGraficoActividades.ActualizarDatos(reporte.Actividades);

            // 2. Asistencias y horarios
            this.dgvFranjas.Rows.Clear();
            foreach (AsistenciasPorFranjaDto fr in reporte.AsistenciasPorFranja)
            {
                this.dgvFranjas.Rows.Add(fr.Franja, fr.Total, fr.Permitidos, fr.Denegados);
            }

            this.dgvPorDia.Rows.Clear();
            foreach (AsistenciasPorDiaDto dia in reporte.AsistenciasPorDia)
            {
                this.dgvPorDia.Rows.Add(dia.Fecha.ToString("dd/MM/yyyy", CulturaAr), dia.Total, dia.Permitidos, dia.Denegados);
            }

            this.dgvDenegados.Rows.Clear();
            foreach (AccesoDenegadoDto den in reporte.AccesosDenegados)
            {
                int idx = this.dgvDenegados.Rows.Add(
                    den.FechaHora.ToString("dd/MM/yyyy HH:mm", CulturaAr),
                    den.DniIngresado,
                    den.NombreSocio,
                    den.Motivo);
                this.dgvDenegados.Rows[idx].Cells["colDenMotivo"].Style.ForeColor = EstiloGrillaUI.ColorTextoRojo;
            }

            // 3. Riesgo de abandono
            this.lblBannerRiesgo.Text = "Socios con cuota activa sin ingresos permitidos en los últimos " + reporte.DiasRiesgoAbandono + " días (" + reporte.SociosEnRiesgo.Count + " detectados).";
            this.dgvRiesgo.Rows.Clear();
            foreach (SocioRiesgoAbandonoDto socio in reporte.SociosEnRiesgo)
            {
                this.dgvRiesgo.Rows.Add(
                    socio.Dni,
                    socio.NombreCompleto,
                    string.IsNullOrWhiteSpace(socio.Telefono) ? "—" : socio.Telefono,
                    socio.UltimaAsistencia.HasValue ? socio.UltimaAsistencia.Value.ToString("dd/MM/yyyy HH:mm", CulturaAr) : "Sin registros",
                    socio.DiasSinAsistir.HasValue ? socio.DiasSinAsistir.Value.ToString(CulturaAr) : "Sin registros",
                    socio.FechaVencimientoCuota.HasValue ? socio.FechaVencimientoCuota.Value.ToString("dd/MM/yyyy", CulturaAr) : "—");
            }

            this.lblEstado.Text = "Actualizado al " + DateTime.Now.ToString("dd/MM/yyyy HH:mm", CulturaAr)
                + " | Período de asistencias: " + reporte.Desde.ToString("dd/MM/yyyy") + " al " + reporte.Hasta.ToString("dd/MM/yyyy");
        }

        private void LimpiarVista()
        {
            this.dgvActividades.Rows.Clear();
            this.dgvFranjas.Rows.Clear();
            this.dgvPorDia.Rows.Clear();
            this.dgvDenegados.Rows.Clear();
            this.dgvRiesgo.Rows.Clear();
            this.pnlGraficoActividades.ActualizarDatos(new List<OcupacionActividadDto>());
            this.btnExportarCsv.Enabled = false;
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            ConsultarReporte();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            this.dtpDesde.Value = DateTime.Today.AddDays(-30);
            this.dtpHasta.Value = DateTime.Today;
            if (this.cmbActividad.Items.Count > 0)
            {
                this.cmbActividad.SelectedIndex = 0;
            }
            this.chkSoloConCupos.Checked = false;
            this.nudDiasRiesgo.Value = 15;
            ConsultarReporte();
        }

        private void btnExportarCsv_Click(object sender, EventArgs e)
        {
            if (_ultimoReporte == null)
            {
                return;
            }

            this.cmsExportarCsv.Show(this.btnExportarCsv, new Point(0, this.btnExportarCsv.Height));
        }

        private void ExportarCsvSeccion(string sufijo, Func<ReporteOcupacionAsistenciasDto, string> generador)
        {
            if (_ultimoReporte == null)
            {
                return;
            }

            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Title = "Exportar reporte a CSV";
                dlg.Filter = "Archivo CSV (*.csv)|*.csv";
                dlg.DefaultExt = "csv";
                dlg.FileName = sufijo + "_" + DateTime.Today.ToString("yyyyMMdd") + ".csv";

                if (dlg.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    string contenido = generador(_ultimoReporte);
                    ExportadorCsv.GuardarArchivo(dlg.FileName, contenido);
                    MessageBox.Show(this, "Archivo CSV exportado correctamente en:\n" + dlg.FileName, this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.ToString());
                    MessageBox.Show(this, "No se pudo exportar el archivo CSV.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _fuenteKpiTitulo?.Dispose();
                _fuenteKpiValor?.Dispose();
                _fuenteKpiSubtitulo?.Dispose();
                _fuenteNegrita?.Dispose();
            }
            base.Dispose(disposing);
        }

        private sealed class ItemComboActividad
        {
            public int? Id { get; set; }
            public string Texto { get; set; }
            public override string ToString() => Texto;
        }

        private sealed class PanelGraficoOcupacion : Panel
        {
            private List<OcupacionActividadDto> _datos = new List<OcupacionActividadDto>();

            public PanelGraficoOcupacion()
            {
                this.DoubleBuffered = true;
            }

            public void ActualizarDatos(List<OcupacionActividadDto> datos)
            {
                _datos = datos ?? new List<OcupacionActividadDto>();
                this.Invalidate();
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                if (_datos.Count == 0)
                {
                    using (Brush b = new SolidBrush(Color.Gray))
                    {
                        g.DrawString("Sin actividades para graficar.", this.Font, b, 20, 20);
                    }
                    return;
                }

                int margenIzq = 170;
                int margenDer = 75;
                int margenSup = 16;
                int anchoDisp = Math.Max(60, this.ClientSize.Width - margenIzq - margenDer);
                int alturaFila = Math.Max(22, Math.Min(32, (this.ClientSize.Height - margenSup - 10) / Math.Max(1, _datos.Count)));

                using (Brush brushFondo = new SolidBrush(Color.FromArgb(235, 240, 246)))
                using (Brush brushBarra = new SolidBrush(Color.FromArgb(37, 99, 235)))
                using (Brush brushTexto = new SolidBrush(Color.FromArgb(30, 41, 59)))
                {
                    for (int i = 0; i < _datos.Count; i++)
                    {
                        OcupacionActividadDto item = _datos[i];
                        int y = margenSup + i * alturaFila;
                        int altoBarra = Math.Max(12, alturaFila - 8);
                        decimal porc = item.PorcentajeOcupacion ?? 0m;
                        int anchoBarra = (int)Math.Round(anchoDisp * Math.Min(100m, Math.Max(0m, porc)) / 100m);

                        g.DrawString(item.Nombre, this.Font, brushTexto, new RectangleF(10, y, margenIzq - 16, altoBarra + 4));
                        g.FillRectangle(brushFondo, margenIzq, y, anchoDisp, altoBarra);
                        if (anchoBarra > 0)
                        {
                            g.FillRectangle(brushBarra, margenIzq, y, anchoBarra, altoBarra);
                        }
                        g.DrawString(porc.ToString("N0", CulturaAr) + "%", this.Font, brushTexto, margenIzq + anchoDisp + 8, y);
                    }
                }
            }
        }
    }
}
