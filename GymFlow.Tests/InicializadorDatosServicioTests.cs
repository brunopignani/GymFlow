using GymFlow.Aplicacion;
using GymFlow.Dominio;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Linq;

namespace GymFlow.Tests
{
    [TestClass]
    public class InicializadorDatosServicioTests
    {
        private static readonly string[] TodosLosCodigosAtomicos =
        {
            CodigosPermiso.InscripcionesVer,
            CodigosPermiso.InscripcionesAlta,
            CodigosPermiso.InscripcionesBaja,
            CodigosPermiso.AutoingresoUsar,
            CodigosPermiso.ClientesVer,
            CodigosPermiso.ClientesAlta,
            CodigosPermiso.ClientesModificar,
            CodigosPermiso.ClientesBaja,
            CodigosPermiso.ActividadesVer,
            CodigosPermiso.ActividadesAlta,
            CodigosPermiso.ActividadesModificar,
            CodigosPermiso.ActividadesBaja,
            CodigosPermiso.CuotaVer,
            CodigosPermiso.CuotaEditarPrecio,
            CodigosPermiso.CobroRegistrar,
            CodigosPermiso.CuentaCorrienteVer,
            CodigosPermiso.NotaCreditoEmitir,
            CodigosPermiso.AjusteCuentaRegistrar,
            CodigosPermiso.DebitoMensualEmitir,
            CodigosPermiso.MorososBaja,
            CodigosPermiso.ReporteOcupacionVer,
            CodigosPermiso.ReporteOcupacionExportar,
            CodigosPermiso.ReporteFinancieroVer,
            CodigosPermiso.ReporteFinancieroExportar,
            CodigosPermiso.UsuariosVer,
            CodigosPermiso.UsuariosAlta,
            CodigosPermiso.UsuariosModificar,
            CodigosPermiso.UsuariosBaja,
            CodigosPermiso.UsuariosReactivar,
            CodigosPermiso.UsuariosResetearClave,
            CodigosPermiso.UsuariosAsignarPermisos,
            CodigosPermiso.GruposVer,
            CodigosPermiso.GruposAlta,
            CodigosPermiso.GruposModificar,
            CodigosPermiso.GruposCambiarEstado,
            CodigosPermiso.GruposEliminar,
            CodigosPermiso.GruposAsignarPermisos,
            CodigosPermiso.AuditoriaSesionesVer,
            CodigosPermiso.AuditoriaClientesVer,
            CodigosPermiso.RespaldoGenerar,
            CodigosPermiso.RespaldoRestaurar
        };

        private static readonly string[] CodigosRecepcionistaAtomicos =
        {
            CodigosPermiso.InscripcionesVer,
            CodigosPermiso.InscripcionesAlta,
            CodigosPermiso.InscripcionesBaja,
            CodigosPermiso.AutoingresoUsar,
            CodigosPermiso.ClientesVer,
            CodigosPermiso.ClientesAlta,
            CodigosPermiso.ClientesModificar,
            CodigosPermiso.ClientesBaja,
            CodigosPermiso.ActividadesVer,
            CodigosPermiso.ActividadesAlta,
            CodigosPermiso.ActividadesModificar,
            CodigosPermiso.ActividadesBaja,
            CodigosPermiso.CuotaVer,
            CodigosPermiso.CobroRegistrar,
            CodigosPermiso.CuentaCorrienteVer,
            CodigosPermiso.DebitoMensualEmitir,
            CodigosPermiso.MorososBaja
        };

        private static InicializadorDatosServicio CrearServicio(DatosEnMemoria datos)
        {
            return new InicializadorDatosServicio(
                new TipoMovimientoRepositorioEnMemoria(datos),
                new CuotaRepositorioEnMemoria(datos),
                new AccionRepositorioEnMemoria(datos),
                new GrupoRepositorioEnMemoria(datos),
                new TransaccionEnMemoria(datos));
        }

        [TestMethod]
        public void Inicializar_BaseVacia_CreaTiposCuotaCatalogo41AccionesYGruposExactos()
        {
            DatosEnMemoria datos = new DatosEnMemoria();
            InicializadorDatosServicio servicio = CrearServicio(datos);

            servicio.Inicializar();

            Assert.AreEqual(1, datos.TransaccionesIniciadas);
            Assert.AreEqual(1, datos.Confirmadas);
            Assert.AreEqual(0, datos.Revertidas);

            CollectionAssert.AreEquivalent(
                new[] { NombresTipoMovimiento.Debito, NombresTipoMovimiento.Credito },
                datos.Tipos.Select(t => t.Nombre).ToList());

            Cuota mensual = datos.Cuotas.Single();
            Assert.AreEqual(CuotaServicio.NombreCuotaMensual, mensual.Nombre);
            Assert.AreEqual(15000m, mensual.Precio);

            CollectionAssert.AreEquivalent(
                new[] { "Gestión", "Finanzas", "Seguridad", "Reportes" },
                datos.Modulos.Select(m => m.Nombre).ToList());
            Assert.AreEqual(17, datos.Formularios.Count);
            Assert.AreEqual(41, datos.Acciones.Count);
            CollectionAssert.AreEquivalent(TodosLosCodigosAtomicos, datos.Acciones.Select(a => a.Codigo).ToList());

            Assert.AreEqual(2, datos.Grupos.Count);

            Grupo administrador = datos.Grupos.Single(g => g.Nombre == NombresGrupo.Administrador);
            Assert.AreEqual(EstadosGrupo.Activo, administrador.Estado);
            CollectionAssert.AreEquivalent(TodosLosCodigosAtomicos, administrador.ObtenerCodigosPermiso().ToList());

            Grupo recepcionista = datos.Grupos.Single(g => g.Nombre == NombresGrupo.Recepcionista);
            Assert.AreEqual(EstadosGrupo.Activo, recepcionista.Estado);
            CollectionAssert.AreEquivalent(CodigosRecepcionistaAtomicos, recepcionista.ObtenerCodigosPermiso().ToList());

            Assert.AreEqual(0, datos.Usuarios.Count);
            Assert.AreEqual(0, datos.Empleados.Count);
        }

        [TestMethod]
        public void Inicializar_EjecutadoDosVeces_EsIdempotenteYNoDuplica()
        {
            DatosEnMemoria datos = new DatosEnMemoria();
            InicializadorDatosServicio servicio = CrearServicio(datos);

            servicio.Inicializar();
            servicio.Inicializar();

            Assert.AreEqual(2, datos.Tipos.Count);
            Assert.AreEqual(1, datos.Cuotas.Count);
            Assert.AreEqual(4, datos.Modulos.Count);
            Assert.AreEqual(17, datos.Formularios.Count);
            Assert.AreEqual(41, datos.Acciones.Count);
            Assert.AreEqual(2, datos.Grupos.Count);
            Assert.AreEqual(41, datos.Grupos.Single(g => g.Nombre == NombresGrupo.Administrador).Acciones.Count);
            Assert.AreEqual(17, datos.Grupos.Single(g => g.Nombre == NombresGrupo.Recepcionista).Acciones.Count);
        }

        [TestMethod]
        public void Inicializar_ConModificacionesManuales_RespetaPrecioYRecepcionistaYSincronizaAdmin()
        {
            DatosEnMemoria datos = new DatosEnMemoria();
            InicializadorDatosServicio servicio = CrearServicio(datos);

            servicio.Inicializar();

            Cuota mensual = datos.Cuotas.Single();
            mensual.Precio = 27500m;

            Grupo recepcionista = datos.Grupos.Single(g => g.Nombre == NombresGrupo.Recepcionista);
            Accion quitar = recepcionista.Acciones.Single(a => a.Codigo == CodigosPermiso.MorososBaja);
            recepcionista.Acciones.Remove(quitar);
            recepcionista.Estado = EstadosGrupo.Inactivo;

            Grupo administrador = datos.Grupos.Single(g => g.Nombre == NombresGrupo.Administrador);
            Accion quitarAdmin = administrador.Acciones.Single(a => a.Codigo == CodigosPermiso.AutoingresoUsar);
            administrador.Acciones.Remove(quitarAdmin);

            servicio.Inicializar();

            Assert.AreEqual(27500m, datos.Cuotas.Single().Precio);
            Assert.AreEqual(EstadosGrupo.Inactivo, recepcionista.Estado);
            Assert.AreEqual(16, recepcionista.Acciones.Count);
            Assert.IsFalse(recepcionista.Acciones.Any(a => a.Codigo == CodigosPermiso.MorososBaja));
            Assert.AreEqual(41, administrador.Acciones.Count);
            Assert.IsTrue(administrador.Acciones.Any(a => a.Codigo == CodigosPermiso.AutoingresoUsar));
        }

        [TestMethod]
        public void Inicializar_ConCodigosObsoletos_LimpiaObsoletosYReasignaRecepcionistaYAdmin()
        {
            DatosEnMemoria datos = new DatosEnMemoria();
            Modulo modGestion = new Modulo { Id = 1, Nombre = "Gestión" };
            Formulario formClientes = new Formulario { Id = 1, Nombre = "Gestionar clientes", ModuloId = 1, Modulo = modGestion };
            modGestion.Formularios.Add(formClientes);
            Modulo modReportes = new Modulo { Id = 2, Nombre = "Reportes" };
            Formulario formReportesViejo = new Formulario { Id = 2, Nombre = "Reportes de gestión", ModuloId = 2, Modulo = modReportes };
            modReportes.Formularios.Add(formReportesViejo);

            Accion viejaClientes = new Accion { Id = 1, Codigo = "CLIENTES_GESTIONAR", Nombre = "Gestionar clientes", FormularioId = 1, Formulario = formClientes };
            Accion viejaReportes = new Accion { Id = 2, Codigo = "REPORTES_VER", Nombre = "Consultar reportes", FormularioId = 2, Formulario = formReportesViejo };
            formClientes.Acciones.Add(viejaClientes);
            formReportesViejo.Acciones.Add(viejaReportes);

            datos.Modulos.Add(modGestion);
            datos.Modulos.Add(modReportes);
            datos.Formularios.Add(formClientes);
            datos.Formularios.Add(formReportesViejo);
            datos.Acciones.Add(viejaClientes);
            datos.Acciones.Add(viejaReportes);

            Grupo admin = new Grupo { Id = 1, Nombre = NombresGrupo.Administrador, Estado = EstadosGrupo.Activo };
            admin.Acciones.Add(viejaClientes);
            admin.Acciones.Add(viejaReportes);
            Grupo recep = new Grupo { Id = 2, Nombre = NombresGrupo.Recepcionista, Estado = EstadosGrupo.Activo };
            recep.Acciones.Add(viejaClientes);
            datos.Grupos.Add(admin);
            datos.Grupos.Add(recep);

            Usuario usr = new Usuario { Id = 1, Nombre = "op", Estado = EstadosUsuario.Activo };
            usr.AccionesDirectas.Add(viejaClientes);
            datos.Usuarios.Add(usr);

            InicializadorDatosServicio servicio = CrearServicio(datos);
            servicio.Inicializar();

            Assert.AreEqual(41, datos.Acciones.Count);
            Assert.IsFalse(datos.Acciones.Any(a => a.Codigo == "CLIENTES_GESTIONAR" || a.Codigo == "REPORTES_VER"));
            Assert.IsFalse(datos.Formularios.Any(f => f.Nombre == "Reportes de gestión"));
            Assert.AreEqual(17, datos.Formularios.Count);
            Assert.AreEqual(0, usr.AccionesDirectas.Count);
            CollectionAssert.AreEquivalent(TodosLosCodigosAtomicos, admin.ObtenerCodigosPermiso().ToList());
            CollectionAssert.AreEquivalent(CodigosRecepcionistaAtomicos, recep.ObtenerCodigosPermiso().ToList());
        }

        [TestMethod]
        public void Inicializar_ConFormulariosEnModuloAnterior_ReasignaYEliminaMostradorVacio()
        {
            DatosEnMemoria datos = new DatosEnMemoria();
            Modulo mostrador = new Modulo { Id = 1, Nombre = "Mostrador" };
            Modulo gestion = new Modulo { Id = 2, Nombre = "Gestión" };
            Formulario formAuto = new Formulario { Id = 1, Nombre = "Autoingreso", ModuloId = 1, Modulo = mostrador };
            Formulario formCuota = new Formulario { Id = 2, Nombre = "Precio de cuota mensual", ModuloId = 2, Modulo = gestion };
            mostrador.Formularios.Add(formAuto);
            gestion.Formularios.Add(formCuota);
            Accion accAuto = new Accion { Id = 1, Codigo = CodigosPermiso.AutoingresoUsar, Nombre = "Validar autoingreso", FormularioId = 1, Formulario = formAuto };
            Accion accCuota = new Accion { Id = 2, Codigo = CodigosPermiso.CuotaVer, Nombre = "Consultar precio", FormularioId = 2, Formulario = formCuota };
            formAuto.Acciones.Add(accAuto);
            formCuota.Acciones.Add(accCuota);

            datos.Modulos.Add(mostrador);
            datos.Modulos.Add(gestion);
            datos.Formularios.Add(formAuto);
            datos.Formularios.Add(formCuota);
            datos.Acciones.Add(accAuto);
            datos.Acciones.Add(accCuota);

            InicializadorDatosServicio servicio = CrearServicio(datos);
            servicio.Inicializar();

            Assert.AreEqual(4, datos.Modulos.Count);
            Assert.IsFalse(datos.Modulos.Any(m => m.Nombre == "Mostrador"));
            Assert.AreEqual(17, datos.Formularios.Count);
            Assert.AreEqual(41, datos.Acciones.Count);
            Assert.AreEqual("Gestión", datos.Formularios.Single(f => f.Nombre == "Autoingreso").Modulo.Nombre);
            Assert.AreEqual("Finanzas", datos.Formularios.Single(f => f.Nombre == "Precio de cuota mensual").Modulo.Nombre);
        }
    }
}
