using GymFlow.Aplicacion;
using GymFlow.Dominio;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace GymFlow.InterfazUsuario
{
    public class FrmPrincipal : Form
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly UsuarioServicio _usuarioServicio;
        private readonly Dictionary<ToolStripMenuItem, string[]> _permisosPorItem = new Dictionary<ToolStripMenuItem, string[]>();
        private bool _logoutRegistrado;

        private MenuStrip menuPrincipal;
        private ToolStripMenuItem menuGestion;
        private ToolStripMenuItem menuFinanzas;
        private ToolStripMenuItem menuReportes;
        private ToolStripMenuItem menuSeguridad;
        private Label lblBienvenida;
        private Label lblSinPermisos;
        private StatusStrip statusPrincipal;
        private ToolStripStatusLabel lblStatusInfo;

        public FrmPrincipal(IServiceProvider serviceProvider, UsuarioServicio usuarioServicio)
        {
            _serviceProvider = serviceProvider;
            _usuarioServicio = usuarioServicio;

            InitializeComponent();
            SesionActual.Instancia.PermisosActualizados += OnPermisosActualizados;
            this.FormClosed += FrmPrincipal_FormClosed;
            AplicarPermisosMenu();
        }

        private void InitializeComponent()
        {
            this.menuPrincipal = new MenuStrip();
            this.lblBienvenida = new Label();
            this.lblSinPermisos = new Label();

            this.menuGestion = new ToolStripMenuItem("Gestión");
            this.menuGestion.DropDownItems.Add(CrearItem("Autoingreso", new EventHandler(this.itemAutoingreso_Click), CodigosPermiso.AutoingresoUsar));
            this.menuGestion.DropDownItems.Add(CrearItem(
                "Inscripción a actividades",
                new EventHandler(this.itemInscripciones_Click),
                CodigosPermiso.InscripcionesVer,
                CodigosPermiso.InscripcionesAlta,
                CodigosPermiso.InscripcionesBaja));
            this.menuGestion.DropDownItems.Add(new ToolStripSeparator());
            this.menuGestion.DropDownItems.Add(CrearItem(
                "Clientes",
                new EventHandler(this.itemClientes_Click),
                CodigosPermiso.ClientesVer,
                CodigosPermiso.ClientesAlta,
                CodigosPermiso.ClientesModificar,
                CodigosPermiso.ClientesBaja));
            this.menuGestion.DropDownItems.Add(CrearItem(
                "Actividades",
                new EventHandler(this.itemActividades_Click),
                CodigosPermiso.ActividadesVer,
                CodigosPermiso.ActividadesAlta,
                CodigosPermiso.ActividadesModificar,
                CodigosPermiso.ActividadesBaja));

            this.menuFinanzas = new ToolStripMenuItem("Finanzas");
            this.menuFinanzas.DropDownItems.Add(CrearItem("Registrar cobro", new EventHandler(this.itemCobro_Click), CodigosPermiso.CobroRegistrar));
            this.menuFinanzas.DropDownItems.Add(CrearItem("Cuenta corriente", new EventHandler(this.itemCuentaCorriente_Click), CodigosPermiso.CuentaCorrienteVer));
            this.menuFinanzas.DropDownItems.Add(CrearItem("Nota de crédito", new EventHandler(this.itemNotaCredito_Click), CodigosPermiso.NotaCreditoEmitir));
            this.menuFinanzas.DropDownItems.Add(CrearItem("Ajuste de cuenta", new EventHandler(this.itemAjusteCuenta_Click), CodigosPermiso.AjusteCuentaRegistrar));
            this.menuFinanzas.DropDownItems.Add(new ToolStripSeparator());
            this.menuFinanzas.DropDownItems.Add(CrearItem("Débito mensual", new EventHandler(this.itemDebitoMensual_Click), CodigosPermiso.DebitoMensualEmitir));
            this.menuFinanzas.DropDownItems.Add(CrearItem("Baja por morosidad", new EventHandler(this.itemBajaMorosos_Click), CodigosPermiso.MorososBaja));
            this.menuFinanzas.DropDownItems.Add(new ToolStripSeparator());
            this.menuFinanzas.DropDownItems.Add(CrearItem(
                "Precio de cuota mensual",
                new EventHandler(this.itemPrecioCuota_Click),
                CodigosPermiso.CuotaVer,
                CodigosPermiso.CuotaEditarPrecio));

            this.menuReportes = new ToolStripMenuItem("Reportes");
            this.menuReportes.DropDownItems.Add(CrearItem(
                "Ocupación y asistencias",
                new EventHandler(this.itemReporteOcupacion_Click),
                CodigosPermiso.ReporteOcupacionVer,
                CodigosPermiso.ReporteOcupacionExportar));
            this.menuReportes.DropDownItems.Add(CrearItem(
                "Reporte financiero",
                new EventHandler(this.itemReporteFinanciero_Click),
                CodigosPermiso.ReporteFinancieroVer,
                CodigosPermiso.ReporteFinancieroExportar));

            this.menuSeguridad = new ToolStripMenuItem("Seguridad");
            this.menuSeguridad.DropDownItems.Add(CrearItem(
                "Usuarios",
                new EventHandler(this.itemUsuarios_Click),
                CodigosPermiso.UsuariosVer,
                CodigosPermiso.UsuariosAlta,
                CodigosPermiso.UsuariosModificar,
                CodigosPermiso.UsuariosBaja,
                CodigosPermiso.UsuariosReactivar,
                CodigosPermiso.UsuariosResetearClave,
                CodigosPermiso.UsuariosAsignarPermisos));
            this.menuSeguridad.DropDownItems.Add(CrearItem(
                "Grupos",
                new EventHandler(this.itemGrupos_Click),
                CodigosPermiso.GruposVer,
                CodigosPermiso.GruposAlta,
                CodigosPermiso.GruposModificar,
                CodigosPermiso.GruposCambiarEstado,
                CodigosPermiso.GruposEliminar,
                CodigosPermiso.GruposAsignarPermisos));
            this.menuSeguridad.DropDownItems.Add(CrearItem(
                "Auditoría",
                new EventHandler(this.itemAuditoria_Click),
                CodigosPermiso.AuditoriaSesionesVer,
                CodigosPermiso.AuditoriaClientesVer));
            this.menuSeguridad.DropDownItems.Add(CrearItem(
                "Resguardo y restauración",
                new EventHandler(this.itemRespaldo_Click),
                CodigosPermiso.RespaldoGenerar,
                CodigosPermiso.RespaldoRestaurar));
            this.menuSeguridad.DropDownItems.Add(new ToolStripSeparator());
            this.menuSeguridad.DropDownItems.Add(CrearItem("Cambiar contraseña", new EventHandler(this.itemCambiarClave_Click)));
            this.menuSeguridad.DropDownItems.Add(CrearItem("Cerrar sesión", new EventHandler(this.itemCerrarSesion_Click)));

            this.menuPrincipal.Items.Add(this.menuGestion);
            this.menuPrincipal.Items.Add(this.menuFinanzas);
            this.menuPrincipal.Items.Add(this.menuReportes);
            this.menuPrincipal.Items.Add(this.menuSeguridad);

            this.lblBienvenida.Location = new Point(30, 60);
            this.lblBienvenida.Size = new Size(680, 30);
            this.lblBienvenida.Text = "Sesión iniciada: " + SesionActual.Instancia.EmpleadoActual.Apellido + " " + SesionActual.Instancia.EmpleadoActual.Nombre;
            this.lblBienvenida.Font = new Font(this.lblBienvenida.Font, FontStyle.Bold);

            this.lblSinPermisos.Location = new Point(30, 140);
            this.lblSinPermisos.Size = new Size(680, 50);
            this.lblSinPermisos.TextAlign = ContentAlignment.MiddleCenter;
            this.lblSinPermisos.ForeColor = Color.DarkRed;
            this.lblSinPermisos.Text = "No posee permisos asignados. Contacte a un administrador.";
            this.lblSinPermisos.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.lblSinPermisos.Visible = false;

            this.statusPrincipal = new StatusStrip { SizingGrip = false, Dock = DockStyle.Bottom };
            string nombreCompleto = (SesionActual.Instancia.EmpleadoActual.Apellido + " " + SesionActual.Instancia.EmpleadoActual.Nombre).Trim();
            string usuarioNombre = SesionActual.Instancia.NombreUsuario;
            this.lblStatusInfo = new ToolStripStatusLabel
            {
                Spring = true,
                TextAlign = ContentAlignment.MiddleRight,
                ForeColor = Color.DimGray,
                Text = "Usuario: " + nombreCompleto + " (@" + usuarioNombre + ")  |  Fecha: " + DateTime.Today.ToString("dd/MM/yyyy")
            };
            this.statusPrincipal.Items.Add(this.lblStatusInfo);

            this.Text = "GymFlow";
            this.Size = new Size(760, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MainMenuStrip = this.menuPrincipal;

            this.Controls.Add(this.menuPrincipal);
            this.Controls.Add(this.lblBienvenida);
            this.Controls.Add(this.lblSinPermisos);
            this.Controls.Add(this.statusPrincipal);
        }

        private ToolStripMenuItem CrearItem(string texto, EventHandler manejador, params string[] codigosPermiso)
        {
            ToolStripMenuItem item = new ToolStripMenuItem(texto);
            item.Click += manejador;
            if (codigosPermiso != null && codigosPermiso.Length > 0)
            {
                _permisosPorItem[item] = codigosPermiso;
            }
            return item;
        }

        private void OnPermisosActualizados()
        {
            if (this.IsDisposed)
            {
                return;
            }

            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action(AplicarPermisosMenu));
                return;
            }

            AplicarPermisosMenu();
        }

        private void FrmPrincipal_FormClosed(object sender, FormClosedEventArgs e)
        {
            RegistrarLogoutSiCorresponde();
            SesionActual.Instancia.PermisosActualizados -= OnPermisosActualizados;
        }

        private void RegistrarLogoutSiCorresponde()
        {
            if (_logoutRegistrado || SesionActual.Instancia.EmpleadoActual == null)
            {
                return;
            }

            _logoutRegistrado = true;

            try
            {
                _usuarioServicio.RegistrarLogout();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
            }
        }

        private void AplicarPermisosMenu()
        {
            foreach (KeyValuePair<ToolStripMenuItem, string[]> par in _permisosPorItem)
            {
                par.Key.Visible = SesionActual.Instancia.TieneAlgunPermiso(par.Value);
            }

            ActualizarVisibilidadContenedor(this.menuGestion);
            ActualizarVisibilidadContenedor(this.menuFinanzas);
            ActualizarVisibilidadContenedor(this.menuReportes);
            ActualizarVisibilidadContenedor(this.menuSeguridad);

            this.lblSinPermisos.Visible = SesionActual.Instancia.Permisos.Count == 0;
        }

        private static void ActualizarVisibilidadContenedor(ToolStripMenuItem contenedor)
        {
            bool vioItemVisible = false;
            ToolStripSeparator ultimoSeparadorVisible = null;
            bool tieneAccionVisible = false;

            foreach (ToolStripItem item in contenedor.DropDownItems)
            {
                if (item is ToolStripSeparator separador)
                {
                    bool mostrarSeparador = vioItemVisible && ultimoSeparadorVisible == null;
                    separador.Visible = mostrarSeparador;
                    if (mostrarSeparador)
                    {
                        ultimoSeparadorVisible = separador;
                    }
                }
                else if (item.Available)
                {
                    vioItemVisible = true;
                    tieneAccionVisible = true;
                    ultimoSeparadorVisible = null;
                }
            }

            if (ultimoSeparadorVisible != null)
            {
                ultimoSeparadorVisible.Visible = false;
            }

            contenedor.Visible = tieneAccionVisible;
        }

        private void Abrir<T>() where T : Form
        {
            using (T formulario = _serviceProvider.GetRequiredService<T>())
            {
                formulario.ShowDialog(this);
            }
        }

        private void itemClientes_Click(object sender, EventArgs e)
        {
            Abrir<FrmClientes>();
        }

        private void itemAutoingreso_Click(object sender, EventArgs e)
        {
            Abrir<FrmAutoingreso>();
        }

        private void itemActividades_Click(object sender, EventArgs e)
        {
            Abrir<FrmActividades>();
        }

        private void itemPrecioCuota_Click(object sender, EventArgs e)
        {
            Abrir<FrmPrecioCuota>();
        }

        private void itemInscripciones_Click(object sender, EventArgs e)
        {
            Abrir<FrmInscripciones>();
        }

        private void itemBajaMorosos_Click(object sender, EventArgs e)
        {
            Abrir<FrmBajaMorosos>();
        }

        private void itemCuentaCorriente_Click(object sender, EventArgs e)
        {
            Abrir<FrmCuentaCorriente>();
        }

        private void itemCobro_Click(object sender, EventArgs e)
        {
            Abrir<FrmCobro>();
        }

        private void itemDebitoMensual_Click(object sender, EventArgs e)
        {
            Abrir<FrmDebitoMensual>();
        }

        private void itemNotaCredito_Click(object sender, EventArgs e)
        {
            Abrir<FrmNotaCredito>();
        }

        private void itemAjusteCuenta_Click(object sender, EventArgs e)
        {
            Abrir<FrmAjusteCuenta>();
        }

        private void itemUsuarios_Click(object sender, EventArgs e)
        {
            Abrir<FrmUsuarios>();
        }

        private void itemGrupos_Click(object sender, EventArgs e)
        {
            Abrir<FrmGrupos>();
        }

        private void itemAuditoria_Click(object sender, EventArgs e)
        {
            Abrir<FrmAuditoria>();
        }

        private void itemReporteFinanciero_Click(object sender, EventArgs e)
        {
            Abrir<FrmReporteFinanciero>();
        }

        private void itemReporteOcupacion_Click(object sender, EventArgs e)
        {
            Abrir<FrmReporteOcupacion>();
        }

        private void itemRespaldo_Click(object sender, EventArgs e)
        {
            Abrir<FrmRespaldo>();
        }

        public void CerrarSesionPostRestauracion()
        {
            _logoutRegistrado = true;
            SesionActual.Instancia.CerrarSesion();
            this.Close();
        }

        private void itemCambiarClave_Click(object sender, EventArgs e)
        {
            Abrir<FrmCambiarClave>();
        }

        private void itemCerrarSesion_Click(object sender, EventArgs e)
        {
            RegistrarLogoutSiCorresponde();
            SesionActual.Instancia.CerrarSesion();
            this.Close();
        }
    }
}
