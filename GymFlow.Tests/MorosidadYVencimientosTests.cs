using GymFlow.Aplicacion;
using GymFlow.Dominio;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;

namespace GymFlow.Tests
{
    [TestClass]
    public class MorosidadYVencimientosTests
    {
        private static ReporteServicio CrearReporteServicio(DatosEnMemoria datos, ContextoUsuarioEnMemoria contexto = null)
        {
            return new ReporteServicio(
                new ReporteRepositorioEnMemoria(datos),
                contexto ?? ContextoUsuarioEnMemoria.ConPermisos(CodigosPermiso.ReporteFinancieroVer));
        }

        [TestMethod]
        public void ObtenerReporteMorosidadYVencimientos_EvaluaTodosLosClientesConYSinInscripcionesYClasificaPorTramo()
        {
            DateTime hoy = new DateTime(2026, 12, 16);
            DatosEnMemoria datos = new DatosEnMemoria();
            datos.Tipos.Add(new TipoMovimiento { Id = 1, Nombre = NombresTipoMovimiento.Debito });
            datos.Tipos.Add(new TipoMovimiento { Id = 2, Nombre = NombresTipoMovimiento.Credito });
            datos.Actividades.Add(new Actividad { Id = 1, Nombre = "Funcional", CapacidadMaxima = 20 });

            // Cliente 1: Vencido hace 10 días (1 a 30 días), SIN inscripciones, deuda 15000
            datos.Clientes.Add(new Cliente { Id = 1, Dni = 30111111, Nombre = "Ana", Apellido = "Uno", Telefono = "3415000001" });
            datos.CuotasCliente.Add(new CuotaCliente { Id = 1, ClienteId = 1, CuotaId = 1, FechaVencimiento = hoy.AddDays(-10) });
            datos.Cuentas.Add(new CuentaCorriente { Id = 1, ClienteId = 1 });
            datos.AgregarMovimiento(1, NombresTipoMovimiento.Debito, 15000m, new NotaVenta { Numero = "NV-00000001", FechaEmision = hoy.AddDays(-40), Total = 15000m });

            // Cliente 2: Vencido hace 45 días (31 a 60 días), CON inscripción, deuda 30000
            datos.Clientes.Add(new Cliente { Id = 2, Dni = 30222222, Nombre = "Bruno", Apellido = "Dos", Telefono = "3415000002" });
            datos.CuotasCliente.Add(new CuotaCliente { Id = 2, ClienteId = 2, CuotaId = 1, FechaVencimiento = hoy.AddDays(-45) });
            datos.Inscripciones.Add(new Inscripcion { ClienteId = 2, ActividadId = 1 });
            datos.Cuentas.Add(new CuentaCorriente { Id = 2, ClienteId = 2 });
            datos.AgregarMovimiento(2, NombresTipoMovimiento.Debito, 30000m, new NotaVenta { Numero = "NV-00000002", FechaEmision = hoy.AddDays(-75), Total = 30000m });

            // Cliente 3: Vencido hace 75 días (+60 días), SIN inscripción, deuda 45000
            datos.Clientes.Add(new Cliente { Id = 3, Dni = 30333333, Nombre = "Carla", Apellido = "Tres", Telefono = "3415000003" });
            datos.CuotasCliente.Add(new CuotaCliente { Id = 3, ClienteId = 3, CuotaId = 1, FechaVencimiento = hoy.AddDays(-75) });
            datos.Cuentas.Add(new CuentaCorriente { Id = 3, ClienteId = 3 });
            datos.AgregarMovimiento(3, NombresTipoMovimiento.Debito, 45000m, new NotaVenta { Numero = "NV-00000003", FechaEmision = hoy.AddDays(-105), Total = 45000m });

            // Cliente 4: Pendiente (sin vencimiento) con saldo > 0
            datos.Clientes.Add(new Cliente { Id = 4, Dni = 30444444, Nombre = "Diego", Apellido = "Cuatro", Telefono = "3415000004" });
            datos.CuotasCliente.Add(new CuotaCliente { Id = 4, ClienteId = 4, CuotaId = 1, FechaVencimiento = null });
            datos.Cuentas.Add(new CuentaCorriente { Id = 4, ClienteId = 4 });
            datos.AgregarMovimiento(4, NombresTipoMovimiento.Debito, 10000m, new NotaVenta { Numero = "NV-00000004", FechaEmision = hoy.AddDays(-5), Total = 10000m });

            // Cliente 5: Activo que vence en 2 días (DEBE aparecer en Próximos vencimientos)
            datos.Clientes.Add(new Cliente { Id = 5, Dni = 30555555, Nombre = "Elena", Apellido = "Cinco", Telefono = "3415000005" });
            datos.CuotasCliente.Add(new CuotaCliente { Id = 5, ClienteId = 5, CuotaId = 1, FechaVencimiento = hoy.AddDays(2) });

            // Cliente 6: Activo que vence en 20 días (NO debe aparecer en Morosos ni en Próximos vencimientos)
            datos.Clientes.Add(new Cliente { Id = 6, Dni = 30666666, Nombre = "Franco", Apellido = "Seis", Telefono = "3415000006" });
            datos.CuotasCliente.Add(new CuotaCliente { Id = 6, ClienteId = 6, CuotaId = 1, FechaVencimiento = hoy.AddDays(20) });

            ReporteServicio servicio = CrearReporteServicio(datos);
            ReporteMorosidadYVencimientosDto rep = servicio.ObtenerReporteMorosidadYVencimientos(hoy);

            Assert.IsNotNull(rep);
            Assert.AreEqual(4, rep.TotalMorosos);
            Assert.AreEqual(100000m, rep.DeudaTotal);

            // Ordenado por saldo DESC: Cliente 3 (45000), Cliente 2 (30000), Cliente 1 (15000), Cliente 4 (10000)
            Assert.AreEqual(3, rep.Morosos[0].ClienteId);
            Assert.AreEqual("+60 días", rep.Morosos[0].Tramo);
            Assert.IsFalse(rep.Morosos[0].TieneInscripciones);

            Assert.AreEqual(2, rep.Morosos[1].ClienteId);
            Assert.AreEqual("31 a 60 días", rep.Morosos[1].Tramo);
            Assert.IsTrue(rep.Morosos[1].TieneInscripciones);

            Assert.AreEqual(1, rep.Morosos[2].ClienteId);
            Assert.AreEqual("1 a 30 días", rep.Morosos[2].Tramo);
            Assert.IsFalse(rep.Morosos[2].TieneInscripciones);

            Assert.AreEqual(4, rep.Morosos[3].ClienteId);
            Assert.AreEqual("Pendiente con saldo", rep.Morosos[3].Tramo);

            Assert.AreEqual(1, rep.ResumenPorTramo.Single(t => t.Tramo == "1 a 30 días").CantidadClientes);
            Assert.AreEqual(1, rep.ResumenPorTramo.Single(t => t.Tramo == "31 a 60 días").CantidadClientes);
            Assert.AreEqual(1, rep.ResumenPorTramo.Single(t => t.Tramo == "+60 días").CantidadClientes);
            Assert.AreEqual(1, rep.ResumenPorTramo.Single(t => t.Tramo == "Pendiente con saldo").CantidadClientes);

            // Próximos vencimientos (ventana 0..7 días): solo Cliente 5
            Assert.AreEqual(1, rep.TotalProximosVencimientos);
            Assert.AreEqual(5, rep.ProximosVencimientos[0].ClienteId);
            Assert.AreEqual(2, rep.ProximosVencimientos[0].DiasRestantes);
        }

        [TestMethod]
        public void ObtenerReporteMorosidadYVencimientos_SinPermisoFinanciero_RetornaNull()
        {
            DatosEnMemoria datos = DatosEnMemoria.CrearBase();
            ReporteServicio servicio = CrearReporteServicio(datos, ContextoUsuarioEnMemoria.ConPermisos(CodigosPermiso.ReporteOcupacionVer));

            Assert.IsNull(servicio.ObtenerReporteMorosidadYVencimientos());
        }

        [TestMethod]
        public void ExportadorCsv_MorosidadYProximosVencimientos_ProtegeContraCsvInjection()
        {
            ReporteMorosidadYVencimientosDto rep = new ReporteMorosidadYVencimientosDto();
            rep.Morosos.Add(new MorosoDetalleDto
            {
                Dni = 30111111,
                NombreCompleto = "=HYPERLINK(\"http://x\")",
                Telefono = "+3415000001",
                EstadoCuota = EstadosCliente.Vencido,
                FechaVencimiento = new DateTime(2026, 10, 1),
                DiasAtraso = 76,
                Tramo = "+60 días",
                SaldoAdeudado = 30000m,
                TieneInscripciones = false
            });
            rep.ProximosVencimientos.Add(new ProximoVencimientoDto
            {
                Dni = 30555555,
                NombreCompleto = "@Alerta",
                Telefono = "-3415000005",
                FechaVencimiento = new DateTime(2026, 12, 18),
                DiasRestantes = 2,
                SaldoActual = 0m
            });

            string csvMorosidad = ExportadorCsv.ExportarMorosidadGlobal(rep);
            string csvProximos = ExportadorCsv.ExportarProximosVencimientos(rep);

            Assert.IsTrue(csvMorosidad.Contains("'=HYPERLINK"));
            Assert.IsTrue(csvMorosidad.Contains("'+60 días"));
            Assert.IsTrue(csvProximos.Contains("'@Alerta"));
            Assert.IsTrue(csvProximos.Contains("'-3415000005"));
        }
    }
}
