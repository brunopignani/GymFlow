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
        public void Inicializar_BaseVacia_CreaTiposCuotaCatalogoYGruposExactos()
        {
            DatosEnMemoria datos = new DatosEnMemoria();
            InicializadorDatosServicio servicio = CrearServicio(datos);

            servicio.Inicializar();

            Assert.AreEqual(1, datos.TransaccionesIniciadas);
            Assert.AreEqual(1, datos.Confirmadas);
            Assert.AreEqual(0, datos.Revertidas);

            // Tipos de movimiento
            CollectionAssert.AreEquivalent(
                new[] { NombresTipoMovimiento.Debito, NombresTipoMovimiento.Credito },
                datos.Tipos.Select(t => t.Nombre).ToList());

            // Cuota base
            Cuota mensual = datos.Cuotas.Single();
            Assert.AreEqual(CuotaServicio.NombreCuotaMensual, mensual.Nombre);
            Assert.AreEqual(15000m, mensual.Precio);

            // Módulos, formularios y 16 acciones
            CollectionAssert.AreEquivalent(
                new[] { "Mostrador", "Gestión", "Finanzas", "Seguridad", "Reportes" },
                datos.Modulos.Select(m => m.Nombre).ToList());
            Assert.AreEqual(16, datos.Formularios.Count);
            Assert.AreEqual(16, datos.Acciones.Count);

            string[] todosLosCodigos =
            {
                CodigosPermiso.ClientesGestionar,
                CodigosPermiso.ActividadesGestionar,
                CodigosPermiso.InscripcionesGestionar,
                CodigosPermiso.AutoingresoUsar,
                CodigosPermiso.CobroRegistrar,
                CodigosPermiso.CuentaCorrienteVer,
                CodigosPermiso.NotaCreditoEmitir,
                CodigosPermiso.AjusteCuentaRegistrar,
                CodigosPermiso.DebitoMensualEmitir,
                CodigosPermiso.MorososBaja,
                CodigosPermiso.UsuariosGestionar,
                CodigosPermiso.GruposGestionar,
                CodigosPermiso.CuotaEditarPrecio,
                CodigosPermiso.AuditoriaVer,
                CodigosPermiso.RespaldoGestionar,
                CodigosPermiso.ReportesVer
            };
            CollectionAssert.AreEquivalent(todosLosCodigos, datos.Acciones.Select(a => a.Codigo).ToList());

            // Grupos base
            Assert.AreEqual(2, datos.Grupos.Count);

            Grupo administrador = datos.Grupos.Single(g => g.Nombre == NombresGrupo.Administrador);
            Assert.AreEqual(EstadosGrupo.Activo, administrador.Estado);
            CollectionAssert.AreEquivalent(todosLosCodigos, administrador.ObtenerCodigosPermiso().ToList());

            Grupo recepcionista = datos.Grupos.Single(g => g.Nombre == NombresGrupo.Recepcionista);
            Assert.AreEqual(EstadosGrupo.Activo, recepcionista.Estado);
            string[] codigosRecepcionista =
            {
                CodigosPermiso.ClientesGestionar,
                CodigosPermiso.ActividadesGestionar,
                CodigosPermiso.InscripcionesGestionar,
                CodigosPermiso.AutoingresoUsar,
                CodigosPermiso.CobroRegistrar,
                CodigosPermiso.CuentaCorrienteVer,
                CodigosPermiso.DebitoMensualEmitir,
                CodigosPermiso.MorososBaja
            };
            CollectionAssert.AreEquivalent(codigosRecepcionista, recepcionista.ObtenerCodigosPermiso().ToList());

            // No crea ningún usuario administrador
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
            Assert.AreEqual(5, datos.Modulos.Count);
            Assert.AreEqual(16, datos.Formularios.Count);
            Assert.AreEqual(16, datos.Acciones.Count);
            Assert.AreEqual(2, datos.Grupos.Count);
            Assert.AreEqual(16, datos.Grupos.Single(g => g.Nombre == NombresGrupo.Administrador).Acciones.Count);
            Assert.AreEqual(8, datos.Grupos.Single(g => g.Nombre == NombresGrupo.Recepcionista).Acciones.Count);
        }

        [TestMethod]
        public void Inicializar_ConModificacionesManuales_NoSobrescribePrecioNiGruposExistentes()
        {
            DatosEnMemoria datos = new DatosEnMemoria();
            InicializadorDatosServicio servicio = CrearServicio(datos);

            servicio.Inicializar();

            // Modificación manual del precio de cuota
            Cuota mensual = datos.Cuotas.Single();
            mensual.Precio = 27500m;

            // Modificación manual de Recepcionista (se quita una acción y se desactiva)
            Grupo recepcionista = datos.Grupos.Single(g => g.Nombre == NombresGrupo.Recepcionista);
            Accion quitar = recepcionista.Acciones.Single(a => a.Codigo == CodigosPermiso.MorososBaja);
            recepcionista.Acciones.Remove(quitar);
            recepcionista.Estado = EstadosGrupo.Inactivo;

            // Modificación manual de Administrador (se quita una acción)
            Grupo administrador = datos.Grupos.Single(g => g.Nombre == NombresGrupo.Administrador);
            Accion quitarAdmin = administrador.Acciones.Single(a => a.Codigo == CodigosPermiso.AutoingresoUsar);
            administrador.Acciones.Remove(quitarAdmin);

            // Re-ejecución
            servicio.Inicializar();

            Assert.AreEqual(27500m, datos.Cuotas.Single().Precio);
            Assert.AreEqual(EstadosGrupo.Inactivo, recepcionista.Estado);
            Assert.AreEqual(7, recepcionista.Acciones.Count);
            Assert.IsFalse(recepcionista.Acciones.Any(a => a.Codigo == CodigosPermiso.MorososBaja));
            Assert.AreEqual(15, administrador.Acciones.Count);
            Assert.IsFalse(administrador.Acciones.Any(a => a.Codigo == CodigosPermiso.AutoingresoUsar));
        }

        [TestMethod]
        public void Inicializar_AccionReportesNueva_SeAsignaAAdministradorSoloAlCrearseYRespetaQuitaManual()
        {
            DatosEnMemoria datos = new DatosEnMemoria();
            InicializadorDatosServicio servicio = CrearServicio(datos);

            // Base ya existente con grupo Administrador previo sin el módulo Reportes ni REPORTES_VER
            datos.Grupos.Add(new Grupo
            {
                Id = 1,
                Nombre = NombresGrupo.Administrador,
                Descripcion = "Acceso completo al sistema",
                Estado = EstadosGrupo.Activo
            });

            servicio.Inicializar();

            Grupo administrador = datos.Grupos.Single(g => g.Nombre == NombresGrupo.Administrador);
            Accion accionReportes = administrador.Acciones.SingleOrDefault(a => a.Codigo == CodigosPermiso.ReportesVer);
            Assert.IsNotNull(accionReportes);
            Assert.AreEqual("Consultar reportes de gestión", accionReportes.Nombre);

            Modulo moduloReportes = datos.Modulos.Single(m => m.Nombre == "Reportes");
            Formulario formReportes = datos.Formularios.Single(f => f.ModuloId == moduloReportes.Id);
            Assert.AreEqual("Reportes de gestión", formReportes.Nombre);

            // Quita manual posterior del permiso REPORTES_VER al grupo Administrador
            administrador.Acciones.Remove(accionReportes);

            // Al re-ejecutar, la acción ya existe y no debe volver a reasignarse
            servicio.Inicializar();

            Assert.IsFalse(administrador.Acciones.Any(a => a.Codigo == CodigosPermiso.ReportesVer));
            Assert.AreEqual(1, datos.Acciones.Count(a => a.Codigo == CodigosPermiso.ReportesVer));
        }
    }
}
