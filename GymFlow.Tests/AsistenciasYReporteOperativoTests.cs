using GymFlow.Aplicacion;
using GymFlow.Dominio;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;

namespace GymFlow.Tests
{
    [TestClass]
    public class AsistenciasYReporteOperativoTests
    {
        private static ReporteServicio CrearReporteServicio(DatosEnMemoria datos, ContextoUsuarioEnMemoria contexto = null)
        {
            return new ReporteServicio(
                new ReporteRepositorioEnMemoria(datos),
                contexto ?? ContextoUsuarioEnMemoria.ConPermisos(CodigosPermiso.ReporteOcupacionVer));
        }

        [TestMethod]
        public void ObtenerReporteOcupacionAsistencias_CalculaFranjasDiasDenegadosYRiesgoAbandono()
        {
            DateTime hoy = new DateTime(2026, 12, 16);
            DatosEnMemoria datos = new DatosEnMemoria();
            datos.Actividades.Add(new Actividad { Id = 1, Nombre = "Funcional", CapacidadMaxima = 20 });
            datos.Actividades.Add(new Actividad { Id = 2, Nombre = "Yoga", CapacidadMaxima = 10 });

            // Socio 1: Activo y asiste recientemente (NO en riesgo)
            datos.Clientes.Add(new Cliente { Id = 1, Dni = 30111222, Nombre = "Sofía", Apellido = "Gómez", Telefono = "3415000001" });
            datos.CuotasCliente.Add(new CuotaCliente { Id = 1, ClienteId = 1, CuotaId = 1, FechaVencimiento = hoy.AddDays(12) });
            datos.Inscripciones.Add(new Inscripcion { ClienteId = 1, ActividadId = 1 });

            // Socio 2: Activo pero última visita hace 20 días (EN RIESGO)
            datos.Clientes.Add(new Cliente { Id = 2, Dni = 30222333, Nombre = "Tomás", Apellido = "López", Telefono = "3415000002" });
            datos.CuotasCliente.Add(new CuotaCliente { Id = 2, ClienteId = 2, CuotaId = 1, FechaVencimiento = hoy.AddDays(15) });

            // Socio 3: Activo sin ninguna visita registrada (EN RIESGO)
            datos.Clientes.Add(new Cliente { Id = 3, Dni = 30333444, Nombre = "Camila", Apellido = "Díaz", Telefono = "3415000003" });
            datos.CuotasCliente.Add(new CuotaCliente { Id = 3, ClienteId = 3, CuotaId = 1, FechaVencimiento = hoy.AddDays(20) });

            // Socio 4: Vencido (no cuenta como socio activo en riesgo)
            datos.Clientes.Add(new Cliente { Id = 4, Dni = 30444555, Nombre = "Pedro", Apellido = "Moroso", Telefono = "3415000004" });
            datos.CuotasCliente.Add(new CuotaCliente { Id = 4, ClienteId = 4, CuotaId = 1, FechaVencimiento = hoy.AddDays(-10) });

            // Asistencias en distintas franjas
            datos.Asistencias.Add(new Asistencia { Id = 1, FechaHora = hoy.AddDays(-2).AddHours(9), DniIngresado = 30111222, ClienteId = 1, Resultado = ResultadosAsistencia.Permitido, Motivo = "Cuota vigente" });
            datos.Asistencias.Add(new Asistencia { Id = 2, FechaHora = hoy.AddDays(-2).AddHours(17), DniIngresado = 30444555, ClienteId = 4, Resultado = ResultadosAsistencia.Denegado, Motivo = "Cuota vencida" });
            datos.Asistencias.Add(new Asistencia { Id = 3, FechaHora = hoy.AddDays(-1).AddHours(20), DniIngresado = 99999999, ClienteId = null, Resultado = ResultadosAsistencia.Denegado, Motivo = "Socio no encontrado" });
            datos.Asistencias.Add(new Asistencia { Id = 4, FechaHora = hoy.AddDays(-20).AddHours(13), DniIngresado = 30222333, ClienteId = 2, Resultado = ResultadosAsistencia.Permitido, Motivo = "Cuota vigente" });

            ReporteServicio servicio = CrearReporteServicio(datos);
            ReporteOcupacionAsistenciasDto rep = servicio.ObtenerReporteOcupacionAsistencias(
                new FiltroReporteOcupacionAsistencias { Desde = hoy.AddDays(-30), Hasta = hoy, DiasRiesgoAbandono = 15 },
                hoy);

            Assert.IsNotNull(rep);
            Assert.AreEqual(2, rep.TotalActividades);
            Assert.AreEqual(30, rep.CapacidadTotal);
            Assert.AreEqual(1, rep.TotalInscripciones);

            Assert.AreEqual(4, rep.TotalAsistencias);
            Assert.AreEqual(2, rep.TotalPermitidos);
            Assert.AreEqual(2, rep.TotalDenegados);
            Assert.AreEqual(3, rep.AsistenciasPorDia.Count);
            Assert.AreEqual(1, rep.AsistenciasPorFranja.Single(f => f.Franja == "Mañana (06–12)").Permitidos);
            Assert.AreEqual(1, rep.AsistenciasPorFranja.Single(f => f.Franja == "Mediodía (12–15)").Permitidos);
            Assert.AreEqual(1, rep.AsistenciasPorFranja.Single(f => f.Franja == "Tarde (15–19)").Denegados);
            Assert.AreEqual(1, rep.AsistenciasPorFranja.Single(f => f.Franja == "Noche (19–23)").Denegados);

            Assert.AreEqual(2, rep.AccesosDenegados.Count);
            Assert.IsTrue(rep.AccesosDenegados.Any(d => d.NombreSocio == "No registrado" && d.Motivo == "Socio no encontrado"));

            Assert.AreEqual(3, rep.TotalSociosActivos);
            Assert.AreEqual(2, rep.TotalEnRiesgoAbandono);
            Assert.IsTrue(rep.SociosEnRiesgo.Any(s => s.ClienteId == 2 && s.DiasSinAsistir == 20));
            Assert.IsTrue(rep.SociosEnRiesgo.Any(s => s.ClienteId == 3 && s.UltimaAsistencia == null));
        }

        [TestMethod]
        public void ExportadorCsv_OcupacionAsistenciasYRiesgo_ProtegeContraCsvInjection()
        {
            ReporteOcupacionAsistenciasDto rep = new ReporteOcupacionAsistenciasDto();
            rep.Actividades.Add(new OcupacionActividadDto { Nombre = "=SUM(A1:A2)", CapacidadMaxima = 10, InscriptosTotales = 5, CuposDisponibles = 5, PorcentajeOcupacion = 50m });
            rep.AccesosDenegados.Add(new AccesoDenegadoDto { FechaHora = new DateTime(2026, 12, 16, 18, 30, 0), DniIngresado = 30111222, NombreSocio = "+cmd|test", Motivo = "@alert" });
            rep.SociosEnRiesgo.Add(new SocioRiesgoAbandonoDto { Dni = 30222333, NombreCompleto = "-Malicioso", Telefono = "3415000001", UltimaAsistencia = null, DiasSinAsistir = null });

            string csvOcup = ExportadorCsv.ExportarOcupacionActividades(rep);
            string csvAsis = ExportadorCsv.ExportarAsistenciasYDenegados(rep);
            string csvRiesgo = ExportadorCsv.ExportarSociosRiesgoAbandono(rep);

            Assert.IsTrue(csvOcup.Contains("'=SUM(A1:A2)"));
            Assert.IsTrue(csvAsis.Contains("'+cmd|test"));
            Assert.IsTrue(csvAsis.Contains("'@alert"));
            Assert.IsTrue(csvRiesgo.Contains("'-Malicioso"));
            Assert.IsTrue(csvRiesgo.Contains("Sin registros"));
        }
    }
}
