using GymFlow.Abstracciones;
using GymFlow.Aplicacion;
using GymFlow.Dominio;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GymFlow.Tests
{
    [TestClass]
    public class ReporteServicioTests
    {
        private static ReporteServicio CrearServicio(DatosEnMemoria datos, IContextoUsuarioActual contexto)
        {
            return new ReporteServicio(new ReporteRepositorioEnMemoria(datos), contexto);
        }

        private static DatosEnMemoria CrearDatosBase()
        {
            DatosEnMemoria datos = new DatosEnMemoria();
            datos.Tipos.Add(new TipoMovimiento { Id = 1, Nombre = NombresTipoMovimiento.Debito });
            datos.Tipos.Add(new TipoMovimiento { Id = 2, Nombre = NombresTipoMovimiento.Credito });
            datos.Empleados.Add(new Empleado { Id = 10, Dni = 20111222, Nombre = "Laura", Apellido = "Gómez" });
            datos.Empleados.Add(new Empleado { Id = 11, Dni = 20333444, Nombre = "Carlos", Apellido = "Benítez" });
            datos.Cuotas.Add(new Cuota { Id = 1, Nombre = "Mensual", Precio = 15000m });
            return datos;
        }

        #region Autorización

        [TestMethod]
        public void TodosLosMetodos_SinSesion_NoAutorizanYNoDevuelvenDatos()
        {
            DatosEnMemoria datos = CrearDatosBase();
            datos.Actividades.Add(new Actividad { Id = 1, Nombre = "Yoga", CapacidadMaxima = 10 });
            ReporteServicio servicio = CrearServicio(datos, ContextoUsuarioEnMemoria.NoAutenticado());

            Assert.IsNull(servicio.ObtenerReporteFinanciero(new FiltroReporteFinanciero
            {
                Desde = new DateTime(2026, 1, 1),
                Hasta = new DateTime(2026, 1, 31)
            }));
            Assert.IsNull(servicio.ObtenerReporteOcupacionMorosidad(new FiltroReporteOcupacion()));

            FiltrosFinancierosDto filtros = servicio.ObtenerFiltrosFinancieros();
            Assert.AreEqual(0, filtros.MetodosPago.Count);
            Assert.AreEqual(0, filtros.Empleados.Count);

            Assert.AreEqual(0, servicio.ObtenerActividadesParaFiltro().Count);
        }

        [TestMethod]
        public void TodosLosMetodos_SinPermisoReportesVer_NoAutorizanYNoDevuelvenDatos()
        {
            DatosEnMemoria datos = CrearDatosBase();
            datos.Actividades.Add(new Actividad { Id = 1, Nombre = "Yoga", CapacidadMaxima = 10 });
            ReporteServicio servicio = CrearServicio(
                datos,
                ContextoUsuarioEnMemoria.ConPermisos(CodigosPermiso.CuentaCorrienteVer));

            Assert.IsNull(servicio.ObtenerReporteFinanciero(new FiltroReporteFinanciero
            {
                Desde = new DateTime(2026, 1, 1),
                Hasta = new DateTime(2026, 1, 31)
            }));
            Assert.IsNull(servicio.ObtenerReporteOcupacionMorosidad(new FiltroReporteOcupacion()));

            FiltrosFinancierosDto filtros = servicio.ObtenerFiltrosFinancieros();
            Assert.AreEqual(0, filtros.MetodosPago.Count);
            Assert.AreEqual(0, filtros.Empleados.Count);

            Assert.AreEqual(0, servicio.ObtenerActividadesParaFiltro().Count);
        }

        [TestMethod]
        public void TodosLosMetodos_ConPermisoReportesVer_EjecutanCorrectamente()
        {
            DatosEnMemoria datos = CrearDatosBase();
            datos.Actividades.Add(new Actividad { Id = 1, Nombre = "Pilates", CapacidadMaxima = 15 });
            datos.AgregarMovimiento(100, NombresTipoMovimiento.Credito, 15000m, new ReciboPago
            {
                FechaEmision = new DateTime(2026, 3, 10),
                Total = 15000m,
                MetodoPago = "Efectivo",
                EmpleadoId = 10
            });

            ReporteServicio servicio = CrearServicio(
                datos,
                ContextoUsuarioEnMemoria.ConPermisos(CodigosPermiso.ReporteFinancieroVer, CodigosPermiso.ReporteOcupacionVer));

            ReporteFinancieroDto financiero = servicio.ObtenerReporteFinanciero(new FiltroReporteFinanciero
            {
                Desde = new DateTime(2026, 3, 1),
                Hasta = new DateTime(2026, 3, 31)
            });
            Assert.IsNotNull(financiero);
            Assert.AreEqual(15000m, financiero.Recaudado);

            ReporteOcupacionMorosidadDto ocupacion = servicio.ObtenerReporteOcupacionMorosidad(new FiltroReporteOcupacion());
            Assert.IsNotNull(ocupacion);
            Assert.AreEqual(1, ocupacion.TotalActividades);

            FiltrosFinancierosDto filtros = servicio.ObtenerFiltrosFinancieros();
            CollectionAssert.AreEqual(new[] { "Efectivo" }, filtros.MetodosPago);
            Assert.AreEqual(2, filtros.Empleados.Count);

            List<OpcionFiltroActividadDto> actividades = servicio.ObtenerActividadesParaFiltro();
            Assert.AreEqual(1, actividades.Count);
            Assert.AreEqual("Pilates", actividades[0].Nombre);
        }

        #endregion

        #region Reporte Financiero

        [TestMethod]
        public void Financiero_CalculaBrutoNotasCreditoNetoRecaudadoYNoDuplicaComprobanteTotal()
        {
            DatosEnMemoria datos = CrearDatosBase();
            datos.AgregarMovimiento(100, NombresTipoMovimiento.Debito, 20000m, new NotaVenta
            {
                FechaEmision = new DateTime(2026, 5, 5),
                Total = 20000m,
                CuotaClienteId = 1,
                Periodo = new DateTime(2026, 5, 1)
            });
            datos.AgregarMovimiento(100, NombresTipoMovimiento.Credito, 4000m, new NotaCredito
            {
                FechaEmision = new DateTime(2026, 5, 6),
                Total = 4000m,
                Motivo = "Descuento",
                NotaVentaId = 1
            });
            datos.AgregarMovimiento(100, NombresTipoMovimiento.Credito, 12000m, new ReciboPago
            {
                FechaEmision = new DateTime(2026, 5, 10),
                Total = 12000m,
                MetodoPago = "Transferencia",
                EmpleadoId = 10
            });

            ReporteServicio servicio = CrearServicio(datos, ContextoUsuarioEnMemoria.ConPermisos(CodigosPermiso.ReporteFinancieroVer, CodigosPermiso.ReporteOcupacionVer));
            ReporteFinancieroDto reporte = servicio.ObtenerReporteFinanciero(new FiltroReporteFinanciero
            {
                Desde = new DateTime(2026, 5, 1),
                Hasta = new DateTime(2026, 5, 31)
            });

            Assert.AreEqual(20000m, reporte.FacturadoBruto);
            Assert.AreEqual(4000m, reporte.NotasCredito);
            Assert.AreEqual(16000m, reporte.FacturadoNeto);
            Assert.AreEqual(12000m, reporte.Recaudado);
            Assert.AreEqual(60m, reporte.RelacionRecaudacionFacturacion);
        }

        [TestMethod]
        public void Financiero_AjustesDebitoYCredito_SeSeparanYNoAlteranFacturadoNeto()
        {
            DatosEnMemoria datos = CrearDatosBase();
            datos.AgregarMovimiento(100, NombresTipoMovimiento.Debito, 10000m, new NotaVenta
            {
                FechaEmision = new DateTime(2026, 6, 1),
                Total = 10000m
            });
            datos.AgregarMovimiento(100, NombresTipoMovimiento.Debito, 2500m, new AjusteCuenta
            {
                FechaEmision = new DateTime(2026, 6, 2),
                Total = 2500m,
                Motivo = "Recargo",
                EmpleadoId = 10
            });
            datos.AgregarMovimiento(100, NombresTipoMovimiento.Credito, 1500m, new AjusteCuenta
            {
                FechaEmision = new DateTime(2026, 6, 3),
                Total = 1500m,
                Motivo = "Bonificación",
                EmpleadoId = 11
            });

            ReporteServicio servicio = CrearServicio(datos, ContextoUsuarioEnMemoria.ConPermisos(CodigosPermiso.ReporteFinancieroVer, CodigosPermiso.ReporteOcupacionVer));
            ReporteFinancieroDto reporte = servicio.ObtenerReporteFinanciero(new FiltroReporteFinanciero
            {
                Desde = new DateTime(2026, 6, 1),
                Hasta = new DateTime(2026, 6, 30)
            });

            Assert.AreEqual(10000m, reporte.FacturadoBruto);
            Assert.AreEqual(10000m, reporte.FacturadoNeto);
            Assert.AreEqual(2500m, reporte.AjustesDebito);
            Assert.AreEqual(1500m, reporte.AjustesCredito);
            Assert.AreEqual(0m, reporte.Recaudado);
        }

        [TestMethod]
        public void Financiero_EvolucionMensual_OrdenadaCronologicamente()
        {
            DatosEnMemoria datos = CrearDatosBase();
            // Cargados desordenados entre 2025 y 2026
            datos.AgregarMovimiento(100, NombresTipoMovimiento.Debito, 15000m, new NotaVenta
            {
                FechaEmision = new DateTime(2026, 2, 10),
                Total = 15000m
            });
            datos.AgregarMovimiento(100, NombresTipoMovimiento.Debito, 12000m, new NotaVenta
            {
                FechaEmision = new DateTime(2025, 12, 5),
                Total = 12000m
            });
            datos.AgregarMovimiento(100, NombresTipoMovimiento.Credito, 8000m, new ReciboPago
            {
                FechaEmision = new DateTime(2026, 1, 15),
                Total = 8000m,
                MetodoPago = "Efectivo",
                EmpleadoId = 10
            });

            ReporteServicio servicio = CrearServicio(datos, ContextoUsuarioEnMemoria.ConPermisos(CodigosPermiso.ReporteFinancieroVer, CodigosPermiso.ReporteOcupacionVer));
            ReporteFinancieroDto reporte = servicio.ObtenerReporteFinanciero(new FiltroReporteFinanciero
            {
                Desde = new DateTime(2025, 12, 1),
                Hasta = new DateTime(2026, 2, 28)
            });

            Assert.AreEqual(3, reporte.EvolucionMensual.Count);
            Assert.AreEqual("2025-12", reporte.EvolucionMensual[0].Periodo);
            Assert.AreEqual(12000m, reporte.EvolucionMensual[0].FacturadoBruto);
            Assert.AreEqual("2026-01", reporte.EvolucionMensual[1].Periodo);
            Assert.AreEqual(8000m, reporte.EvolucionMensual[1].Recaudado);
            Assert.AreEqual("2026-02", reporte.EvolucionMensual[2].Periodo);
            Assert.AreEqual(15000m, reporte.EvolucionMensual[2].FacturadoBruto);
        }

        [TestMethod]
        public void Financiero_DesglosePorMediosDePagoYFiltroMetodoPago_NoAlteraKpisGlobales()
        {
            DatosEnMemoria datos = CrearDatosBase();
            datos.AgregarMovimiento(100, NombresTipoMovimiento.Debito, 30000m, new NotaVenta
            {
                FechaEmision = new DateTime(2026, 4, 1),
                Total = 30000m
            });
            datos.AgregarMovimiento(100, NombresTipoMovimiento.Credito, 10000m, new ReciboPago
            {
                FechaEmision = new DateTime(2026, 4, 5),
                Total = 10000m,
                MetodoPago = "Efectivo",
                EmpleadoId = 10
            });
            datos.AgregarMovimiento(100, NombresTipoMovimiento.Credito, 5000m, new ReciboPago
            {
                FechaEmision = new DateTime(2026, 4, 6),
                Total = 5000m,
                MetodoPago = "Efectivo",
                EmpleadoId = 10
            });
            datos.AgregarMovimiento(100, NombresTipoMovimiento.Credito, 15000m, new ReciboPago
            {
                FechaEmision = new DateTime(2026, 4, 7),
                Total = 15000m,
                MetodoPago = "Tarjeta",
                EmpleadoId = 11
            });

            ReporteServicio servicio = CrearServicio(datos, ContextoUsuarioEnMemoria.ConPermisos(CodigosPermiso.ReporteFinancieroVer, CodigosPermiso.ReporteOcupacionVer));

            // Sin filtro de método de pago
            ReporteFinancieroDto sinFiltro = servicio.ObtenerReporteFinanciero(new FiltroReporteFinanciero
            {
                Desde = new DateTime(2026, 4, 1),
                Hasta = new DateTime(2026, 4, 30)
            });

            Assert.AreEqual(2, sinFiltro.RecaudacionPorMetodoPago.Count);
            Assert.AreEqual(30000m, sinFiltro.SubtotalRecaudadoMetodosPago);
            Assert.AreEqual(50m, sinFiltro.RecaudacionPorMetodoPago[0].PorcentajeParticipacion);

            // Con filtro de método de pago: solo cambia desglose y subtotal; participación se calcula sobre la recaudación total
            ReporteFinancieroDto conFiltro = servicio.ObtenerReporteFinanciero(new FiltroReporteFinanciero
            {
                Desde = new DateTime(2026, 4, 1),
                Hasta = new DateTime(2026, 4, 30),
                MetodoPago = "Efectivo"
            });

            Assert.AreEqual(30000m, conFiltro.FacturadoBruto);
            Assert.AreEqual(30000m, conFiltro.Recaudado);
            Assert.AreEqual(100m, conFiltro.RelacionRecaudacionFacturacion);
            Assert.AreEqual(1, conFiltro.RecaudacionPorMetodoPago.Count);
            Assert.AreEqual("Efectivo", conFiltro.RecaudacionPorMetodoPago[0].MetodoPago);
            Assert.AreEqual(2, conFiltro.RecaudacionPorMetodoPago[0].CantidadRecibos);
            Assert.AreEqual(15000m, conFiltro.SubtotalRecaudadoMetodosPago);
            Assert.AreEqual(50m, conFiltro.RecaudacionPorMetodoPago[0].PorcentajeParticipacion);
        }

        [TestMethod]
        public void Financiero_FiltroEmpleado_FiltraRecaudadoYAjustesYAnulaRelacionRecaudacionFacturacion()
        {
            DatosEnMemoria datos = CrearDatosBase();
            datos.AgregarMovimiento(100, NombresTipoMovimiento.Debito, 20000m, new NotaVenta
            {
                FechaEmision = new DateTime(2026, 7, 1),
                Total = 20000m
            });
            datos.AgregarMovimiento(100, NombresTipoMovimiento.Credito, 2000m, new NotaCredito
            {
                FechaEmision = new DateTime(2026, 7, 2),
                Total = 2000m
            });
            datos.AgregarMovimiento(100, NombresTipoMovimiento.Credito, 9000m, new ReciboPago
            {
                FechaEmision = new DateTime(2026, 7, 3),
                Total = 9000m,
                MetodoPago = "Efectivo",
                EmpleadoId = 10
            });
            datos.AgregarMovimiento(100, NombresTipoMovimiento.Credito, 6000m, new ReciboPago
            {
                FechaEmision = new DateTime(2026, 7, 4),
                Total = 6000m,
                MetodoPago = "Tarjeta",
                EmpleadoId = 11
            });
            datos.AgregarMovimiento(100, NombresTipoMovimiento.Debito, 1000m, new AjusteCuenta
            {
                FechaEmision = new DateTime(2026, 7, 5),
                Total = 1000m,
                Motivo = "Ajuste emp 10",
                EmpleadoId = 10
            });
            datos.AgregarMovimiento(100, NombresTipoMovimiento.Credito, 500m, new AjusteCuenta
            {
                FechaEmision = new DateTime(2026, 7, 6),
                Total = 500m,
                Motivo = "Ajuste emp 11",
                EmpleadoId = 11
            });

            ReporteServicio servicio = CrearServicio(datos, ContextoUsuarioEnMemoria.ConPermisos(CodigosPermiso.ReporteFinancieroVer, CodigosPermiso.ReporteOcupacionVer));
            ReporteFinancieroDto reporte = servicio.ObtenerReporteFinanciero(new FiltroReporteFinanciero
            {
                Desde = new DateTime(2026, 7, 1),
                Hasta = new DateTime(2026, 7, 31),
                EmpleadoId = 10
            });

            Assert.AreEqual(20000m, reporte.FacturadoBruto);
            Assert.AreEqual(2000m, reporte.NotasCredito);
            Assert.AreEqual(18000m, reporte.FacturadoNeto);
            Assert.AreEqual(9000m, reporte.Recaudado);
            Assert.AreEqual(1000m, reporte.AjustesDebito);
            Assert.AreEqual(0m, reporte.AjustesCredito);
            Assert.IsNull(reporte.RelacionRecaudacionFacturacion);
            Assert.AreEqual(1, reporte.RecaudacionPorMetodoPago.Count);
            Assert.AreEqual("Efectivo", reporte.RecaudacionPorMetodoPago[0].MetodoPago);
            Assert.AreEqual(9000m, reporte.SubtotalRecaudadoMetodosPago);
        }

        [TestMethod]
        public void Financiero_RelacionRecaudacionFacturacion_SuperiorAl100PorCiento()
        {
            DatosEnMemoria datos = CrearDatosBase();
            datos.AgregarMovimiento(100, NombresTipoMovimiento.Debito, 10000m, new NotaVenta
            {
                FechaEmision = new DateTime(2026, 8, 1),
                Total = 10000m
            });
            datos.AgregarMovimiento(100, NombresTipoMovimiento.Credito, 15000m, new ReciboPago
            {
                FechaEmision = new DateTime(2026, 8, 5),
                Total = 15000m,
                MetodoPago = "Efectivo",
                EmpleadoId = 10
            });

            ReporteServicio servicio = CrearServicio(datos, ContextoUsuarioEnMemoria.ConPermisos(CodigosPermiso.ReporteFinancieroVer, CodigosPermiso.ReporteOcupacionVer));
            ReporteFinancieroDto reporte = servicio.ObtenerReporteFinanciero(new FiltroReporteFinanciero
            {
                Desde = new DateTime(2026, 8, 1),
                Hasta = new DateTime(2026, 8, 31)
            });

            Assert.AreEqual(150m, reporte.RelacionRecaudacionFacturacion);
        }

        [TestMethod]
        public void Financiero_DenominadorCero_DevuelveRelacionNull()
        {
            DatosEnMemoria datos = CrearDatosBase();
            datos.AgregarMovimiento(100, NombresTipoMovimiento.Credito, 15000m, new ReciboPago
            {
                FechaEmision = new DateTime(2026, 8, 5),
                Total = 15000m,
                MetodoPago = "Efectivo",
                EmpleadoId = 10
            });

            ReporteServicio servicio = CrearServicio(datos, ContextoUsuarioEnMemoria.ConPermisos(CodigosPermiso.ReporteFinancieroVer, CodigosPermiso.ReporteOcupacionVer));
            ReporteFinancieroDto reporte = servicio.ObtenerReporteFinanciero(new FiltroReporteFinanciero
            {
                Desde = new DateTime(2026, 8, 1),
                Hasta = new DateTime(2026, 8, 31)
            });

            Assert.AreEqual(0m, reporte.FacturadoBruto);
            Assert.AreEqual(15000m, reporte.Recaudado);
            Assert.IsNull(reporte.RelacionRecaudacionFacturacion);
        }

        [TestMethod]
        public void Financiero_RangoSinMovimientos_DevuelveTotalesEnCeroYMesesEnCero()
        {
            DatosEnMemoria datos = CrearDatosBase();
            datos.AgregarMovimiento(100, NombresTipoMovimiento.Debito, 10000m, new NotaVenta
            {
                FechaEmision = new DateTime(2026, 1, 10),
                Total = 10000m
            });

            ReporteServicio servicio = CrearServicio(datos, ContextoUsuarioEnMemoria.ConPermisos(CodigosPermiso.ReporteFinancieroVer, CodigosPermiso.ReporteOcupacionVer));
            ReporteFinancieroDto reporte = servicio.ObtenerReporteFinanciero(new FiltroReporteFinanciero
            {
                Desde = new DateTime(2026, 9, 15),
                Hasta = new DateTime(2026, 11, 5)
            });

            Assert.AreEqual(0m, reporte.FacturadoBruto);
            Assert.AreEqual(0m, reporte.NotasCredito);
            Assert.AreEqual(0m, reporte.FacturadoNeto);
            Assert.AreEqual(0m, reporte.Recaudado);
            Assert.AreEqual(0m, reporte.AjustesDebito);
            Assert.AreEqual(0m, reporte.AjustesCredito);
            Assert.IsNull(reporte.RelacionRecaudacionFacturacion);
            Assert.AreEqual(0, reporte.RecaudacionPorMetodoPago.Count);

            Assert.AreEqual(3, reporte.EvolucionMensual.Count);
            CollectionAssert.AreEqual(
                new[] { "2026-09", "2026-10", "2026-11" },
                reporte.EvolucionMensual.Select(m => m.Periodo).ToList());
            foreach (EvolucionMensualFinancieraDto mes in reporte.EvolucionMensual)
            {
                Assert.AreEqual(0m, mes.FacturadoBruto);
                Assert.AreEqual(0m, mes.NotasCredito);
                Assert.AreEqual(0m, mes.FacturadoNeto);
                Assert.AreEqual(0m, mes.Recaudado);
                Assert.AreEqual(0m, mes.AjustesDebito);
                Assert.AreEqual(0m, mes.AjustesCredito);
            }
        }

        [TestMethod]
        public void Financiero_EvolucionMensual_IncluyeMesesIntermediosSinMovimientosEnPeriodosParciales()
        {
            DatosEnMemoria datos = CrearDatosBase();
            datos.AgregarMovimiento(100, NombresTipoMovimiento.Debito, 10000m, new NotaVenta
            {
                FechaEmision = new DateTime(2025, 11, 20),
                Total = 10000m
            });
            datos.AgregarMovimiento(100, NombresTipoMovimiento.Credito, 7500m, new ReciboPago
            {
                FechaEmision = new DateTime(2026, 2, 5),
                Total = 7500m,
                MetodoPago = "Efectivo",
                EmpleadoId = 10
            });

            ReporteServicio servicio = CrearServicio(datos, ContextoUsuarioEnMemoria.ConPermisos(CodigosPermiso.ReporteFinancieroVer, CodigosPermiso.ReporteOcupacionVer));
            ReporteFinancieroDto reporte = servicio.ObtenerReporteFinanciero(new FiltroReporteFinanciero
            {
                Desde = new DateTime(2025, 11, 15),
                Hasta = new DateTime(2026, 2, 10)
            });

            CollectionAssert.AreEqual(
                new[] { "2025-11", "2025-12", "2026-01", "2026-02" },
                reporte.EvolucionMensual.Select(m => m.Periodo).ToList());
            Assert.AreEqual(10000m, reporte.EvolucionMensual[0].FacturadoBruto);
            Assert.AreEqual(0m, reporte.EvolucionMensual[1].FacturadoBruto);
            Assert.AreEqual(0m, reporte.EvolucionMensual[1].Recaudado);
            Assert.AreEqual(0m, reporte.EvolucionMensual[2].FacturadoBruto);
            Assert.AreEqual(0m, reporte.EvolucionMensual[2].Recaudado);
            Assert.AreEqual(7500m, reporte.EvolucionMensual[3].Recaudado);
        }

        [TestMethod]
        public void Financiero_ParticipacionMetodoPago_RespetaFiltroEmpleadoEnDenominador()
        {
            DatosEnMemoria datos = CrearDatosBase();
            datos.AgregarMovimiento(100, NombresTipoMovimiento.Credito, 10000m, new ReciboPago
            {
                FechaEmision = new DateTime(2026, 4, 5),
                Total = 10000m,
                MetodoPago = "Efectivo",
                EmpleadoId = 10
            });
            datos.AgregarMovimiento(100, NombresTipoMovimiento.Credito, 10000m, new ReciboPago
            {
                FechaEmision = new DateTime(2026, 4, 6),
                Total = 10000m,
                MetodoPago = "Tarjeta",
                EmpleadoId = 10
            });
            datos.AgregarMovimiento(100, NombresTipoMovimiento.Credito, 20000m, new ReciboPago
            {
                FechaEmision = new DateTime(2026, 4, 7),
                Total = 20000m,
                MetodoPago = "Transferencia",
                EmpleadoId = 11
            });

            ReporteServicio servicio = CrearServicio(datos, ContextoUsuarioEnMemoria.ConPermisos(CodigosPermiso.ReporteFinancieroVer, CodigosPermiso.ReporteOcupacionVer));
            ReporteFinancieroDto reporte = servicio.ObtenerReporteFinanciero(new FiltroReporteFinanciero
            {
                Desde = new DateTime(2026, 4, 1),
                Hasta = new DateTime(2026, 4, 30),
                EmpleadoId = 10,
                MetodoPago = "Efectivo"
            });

            // Para empleado 10: recaudación total = $20.000 ($10.000 Efectivo + $10.000 Tarjeta)
            Assert.AreEqual(20000m, reporte.Recaudado);
            Assert.AreEqual(10000m, reporte.SubtotalRecaudadoMetodosPago);
            Assert.AreEqual(1, reporte.RecaudacionPorMetodoPago.Count);
            Assert.AreEqual(50m, reporte.RecaudacionPorMetodoPago[0].PorcentajeParticipacion);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Financiero_DesdePosteriorAHasta_LanzaArgumentException()
        {
            DatosEnMemoria datos = CrearDatosBase();
            ReporteServicio servicio = CrearServicio(datos, ContextoUsuarioEnMemoria.ConPermisos(CodigosPermiso.ReporteFinancieroVer, CodigosPermiso.ReporteOcupacionVer));

            servicio.ObtenerReporteFinanciero(new FiltroReporteFinanciero
            {
                Desde = new DateTime(2026, 10, 15),
                Hasta = new DateTime(2026, 10, 10)
            });
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void Financiero_TipoMovimientoDesconocido_LanzaInvalidOperationException()
        {
            DatosEnMemoria datos = CrearDatosBase();
            datos.Tipos.Add(new TipoMovimiento { Id = 99, Nombre = "DESCONOCIDO" });
            datos.AgregarMovimiento(100, "DESCONOCIDO", 5000m, new AjusteCuenta
            {
                FechaEmision = new DateTime(2026, 10, 5),
                Total = 5000m,
                Motivo = "Error",
                EmpleadoId = 10
            });

            ReporteServicio servicio = CrearServicio(datos, ContextoUsuarioEnMemoria.ConPermisos(CodigosPermiso.ReporteFinancieroVer, CodigosPermiso.ReporteOcupacionVer));

            servicio.ObtenerReporteFinanciero(new FiltroReporteFinanciero
            {
                Desde = new DateTime(2026, 10, 1),
                Hasta = new DateTime(2026, 10, 31)
            });
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void Financiero_TipoComprobanteDesconocido_LanzaInvalidOperationException()
        {
            DatosEnMemoria datos = CrearDatosBase();
            datos.Movimientos.Add(new Movimiento
            {
                Id = 1,
                Fecha = new DateTime(2026, 10, 5),
                Importe = 5000m,
                TipoMovimientoId = 1,
                ComprobanteId = 999,
                CuentaCorrienteId = 100
            });

            ReporteServicio servicio = CrearServicio(datos, ContextoUsuarioEnMemoria.ConPermisos(CodigosPermiso.ReporteFinancieroVer, CodigosPermiso.ReporteOcupacionVer));
            servicio.ObtenerReporteFinanciero(new FiltroReporteFinanciero
            {
                Desde = new DateTime(2026, 10, 1),
                Hasta = new DateTime(2026, 10, 31)
            });
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void Financiero_NotaVentaConCredito_LanzaInvalidOperationException()
        {
            DatosEnMemoria datos = CrearDatosBase();
            datos.AgregarMovimiento(100, NombresTipoMovimiento.Credito, 10000m, new NotaVenta
            {
                FechaEmision = new DateTime(2026, 10, 5),
                Total = 10000m
            });

            ReporteServicio servicio = CrearServicio(datos, ContextoUsuarioEnMemoria.ConPermisos(CodigosPermiso.ReporteFinancieroVer, CodigosPermiso.ReporteOcupacionVer));
            servicio.ObtenerReporteFinanciero(new FiltroReporteFinanciero
            {
                Desde = new DateTime(2026, 10, 1),
                Hasta = new DateTime(2026, 10, 31)
            });
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void Financiero_ReciboPagoConDebito_LanzaInvalidOperationException()
        {
            DatosEnMemoria datos = CrearDatosBase();
            datos.AgregarMovimiento(100, NombresTipoMovimiento.Debito, 10000m, new ReciboPago
            {
                FechaEmision = new DateTime(2026, 10, 5),
                Total = 10000m,
                MetodoPago = "Efectivo",
                EmpleadoId = 10
            });

            ReporteServicio servicio = CrearServicio(datos, ContextoUsuarioEnMemoria.ConPermisos(CodigosPermiso.ReporteFinancieroVer, CodigosPermiso.ReporteOcupacionVer));
            servicio.ObtenerReporteFinanciero(new FiltroReporteFinanciero
            {
                Desde = new DateTime(2026, 10, 1),
                Hasta = new DateTime(2026, 10, 31)
            });
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void Financiero_NotaCreditoConDebito_LanzaInvalidOperationException()
        {
            DatosEnMemoria datos = CrearDatosBase();
            datos.AgregarMovimiento(100, NombresTipoMovimiento.Debito, 2000m, new NotaCredito
            {
                FechaEmision = new DateTime(2026, 10, 5),
                Total = 2000m,
                Motivo = "Error"
            });

            ReporteServicio servicio = CrearServicio(datos, ContextoUsuarioEnMemoria.ConPermisos(CodigosPermiso.ReporteFinancieroVer, CodigosPermiso.ReporteOcupacionVer));
            servicio.ObtenerReporteFinanciero(new FiltroReporteFinanciero
            {
                Desde = new DateTime(2026, 10, 1),
                Hasta = new DateTime(2026, 10, 31)
            });
        }

        #endregion

        #region Reporte Ocupación y Morosidad

        [TestMethod]
        public void Ocupacion_UltimaCuotaPorMayorIdYFechaVencimientoNull_ReutilizaDeterminarEstadoCuota()
        {
            DateTime fechaRef = new DateTime(2026, 11, 20);
            DatosEnMemoria datos = CrearDatosBase();
            datos.Actividades.Add(new Actividad { Id = 1, Nombre = "Crossfit", CapacidadMaxima = 10 });

            // Cliente 1: cuota Id=1 vencida, cuota Id=5 vigente (igual a fechaRef) -> ACTIVO (ignora Estado persistido)
            datos.Clientes.Add(new Cliente { Id = 1, Dni = 10000001, Nombre = "Ana", Apellido = "Alvarez" });
            datos.CuotasCliente.Add(new CuotaCliente { Id = 1, ClienteId = 1, CuotaId = 1, FechaVencimiento = fechaRef.AddDays(-10), Estado = "VENCIDO" });
            datos.CuotasCliente.Add(new CuotaCliente { Id = 5, ClienteId = 1, CuotaId = 1, FechaVencimiento = fechaRef, Estado = "VENCIDO" });

            // Cliente 2: cuota Id=2 vigente, cuota Id=6 con FechaVencimiento null -> PENDIENTE (Otros)
            datos.Clientes.Add(new Cliente { Id = 2, Dni = 10000002, Nombre = "Bruno", Apellido = "Baez" });
            datos.CuotasCliente.Add(new CuotaCliente { Id = 2, ClienteId = 2, CuotaId = 1, FechaVencimiento = fechaRef.AddDays(30), Estado = "ACTIVO" });
            datos.CuotasCliente.Add(new CuotaCliente { Id = 6, ClienteId = 2, CuotaId = 1, FechaVencimiento = null, Estado = "ACTIVO" });

            // Cliente 3: cuota Id=7 vencida (ayer) -> VENCIDO (Moroso)
            datos.Clientes.Add(new Cliente { Id = 3, Dni = 10000003, Nombre = "Carla", Apellido = "Castro" });
            datos.CuotasCliente.Add(new CuotaCliente { Id = 7, ClienteId = 3, CuotaId = 1, FechaVencimiento = fechaRef.AddDays(-1), Estado = "ACTIVO" });

            // Cliente 4: sin cuota -> SIN CUOTA (Otros)
            datos.Clientes.Add(new Cliente { Id = 4, Dni = 10000004, Nombre = "Diego", Apellido = "Diaz" });

            datos.Inscripciones.Add(new Inscripcion { Id = 1, ActividadId = 1, ClienteId = 1 });
            datos.Inscripciones.Add(new Inscripcion { Id = 2, ActividadId = 1, ClienteId = 2 });
            datos.Inscripciones.Add(new Inscripcion { Id = 3, ActividadId = 1, ClienteId = 3 });
            datos.Inscripciones.Add(new Inscripcion { Id = 4, ActividadId = 1, ClienteId = 4 });

            ReporteServicio servicio = CrearServicio(datos, ContextoUsuarioEnMemoria.ConPermisos(CodigosPermiso.ReporteFinancieroVer, CodigosPermiso.ReporteOcupacionVer));
            ReporteOcupacionMorosidadDto reporte = servicio.ObtenerReporteOcupacionMorosidad(new FiltroReporteOcupacion(), fechaRef);

            OcupacionActividadDto act = reporte.Actividades.Single();
            Assert.AreEqual(4, act.InscriptosTotales);
            Assert.AreEqual(1, act.Activos);
            Assert.AreEqual(1, act.Morosos);
            Assert.AreEqual(2, act.Otros);
            Assert.AreEqual(act.InscriptosTotales, act.Activos + act.Morosos + act.Otros);
            Assert.AreEqual(6, act.CuposDisponibles);
            Assert.AreEqual(40m, act.PorcentajeOcupacion);
            Assert.AreEqual(25m, act.PorcentajeMorosidad);

            Assert.AreEqual(EstadosCliente.Activo, act.Inscriptos.Single(i => i.ClienteId == 1).EstadoCuota);
            Assert.AreEqual(EstadosCliente.Pendiente, act.Inscriptos.Single(i => i.ClienteId == 2).EstadoCuota);
            Assert.IsNull(act.Inscriptos.Single(i => i.ClienteId == 2).FechaVencimiento);
            Assert.AreEqual(EstadosCliente.Vencido, act.Inscriptos.Single(i => i.ClienteId == 3).EstadoCuota);
            Assert.AreEqual(EstadosCliente.SinCuota, act.Inscriptos.Single(i => i.ClienteId == 4).EstadoCuota);
        }

        [TestMethod]
        public void Ocupacion_MorosoEnVariasActividadesYSaldoAFavor_NoDuplicaDeudaGlobal()
        {
            DateTime fechaRef = new DateTime(2026, 11, 20);
            DatosEnMemoria datos = CrearDatosBase();
            datos.Actividades.Add(new Actividad { Id = 1, Nombre = "Musculación", CapacidadMaxima = 20 });
            datos.Actividades.Add(new Actividad { Id = 2, Nombre = "Spinning", CapacidadMaxima = 10 });

            // Cliente 1: moroso con deuda de $12.000, inscripto en AMBAS actividades
            datos.Clientes.Add(new Cliente { Id = 1, Dni = 20000001, Nombre = "Juan", Apellido = "Perez" });
            datos.Cuentas.Add(new CuentaCorriente { Id = 101, ClienteId = 1 });
            datos.CuotasCliente.Add(new CuotaCliente { Id = 1, ClienteId = 1, CuotaId = 1, FechaVencimiento = fechaRef.AddDays(-5) });
            datos.AgregarMovimiento(101, NombresTipoMovimiento.Debito, 15000m, new NotaVenta { FechaEmision = fechaRef.AddDays(-20), Total = 15000m });
            datos.AgregarMovimiento(101, NombresTipoMovimiento.Credito, 3000m, new ReciboPago { FechaEmision = fechaRef.AddDays(-10), Total = 3000m, MetodoPago = "Efectivo", EmpleadoId = 10 });

            // Cliente 2: moroso con saldo a favor (-$5.000) -> Deuda = $0
            datos.Clientes.Add(new Cliente { Id = 2, Dni = 20000002, Nombre = "Lucia", Apellido = "Lopez" });
            datos.Cuentas.Add(new CuentaCorriente { Id = 102, ClienteId = 2 });
            datos.CuotasCliente.Add(new CuotaCliente { Id = 2, ClienteId = 2, CuotaId = 1, FechaVencimiento = fechaRef.AddDays(-2) });
            datos.AgregarMovimiento(102, NombresTipoMovimiento.Debito, 10000m, new NotaVenta { FechaEmision = fechaRef.AddDays(-20), Total = 10000m });
            datos.AgregarMovimiento(102, NombresTipoMovimiento.Credito, 15000m, new ReciboPago { FechaEmision = fechaRef.AddDays(-10), Total = 15000m, MetodoPago = "Efectivo", EmpleadoId = 10 });

            datos.Inscripciones.Add(new Inscripcion { Id = 1, ActividadId = 1, ClienteId = 1 });
            datos.Inscripciones.Add(new Inscripcion { Id = 2, ActividadId = 2, ClienteId = 1 });
            datos.Inscripciones.Add(new Inscripcion { Id = 3, ActividadId = 1, ClienteId = 2 });

            ReporteServicio servicio = CrearServicio(datos, ContextoUsuarioEnMemoria.ConPermisos(CodigosPermiso.ReporteFinancieroVer, CodigosPermiso.ReporteOcupacionVer));
            ReporteOcupacionMorosidadDto reporte = servicio.ObtenerReporteOcupacionMorosidad(new FiltroReporteOcupacion(), fechaRef);

            Assert.AreEqual(3, reporte.TotalInscripciones);
            Assert.AreEqual(2, reporte.ClientesUnicosInscriptos);
            Assert.AreEqual(2, reporte.ClientesUnicosMorosos);
            // Deuda global deduplicada: $12.000 (Juan) + $0 (Lucia con saldo a favor) = $12.000 (NO $24.000 ni $7.000)
            Assert.AreEqual(12000m, reporte.DeudaGlobalMorososInscriptos);

            DetalleInscriptoActividadDto lucia = reporte.DetalleInscriptos.Single(d => d.ClienteId == 2);
            Assert.AreEqual(-5000m, lucia.SaldoCuentaCorriente);
            Assert.AreEqual(0m, lucia.Deuda);
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void Ocupacion_TipoMovimientoDesconocidoEnSaldo_LanzaInvalidOperationException()
        {
            DateTime fechaRef = new DateTime(2026, 11, 20);
            DatosEnMemoria datos = CrearDatosBase();
            datos.Tipos.Add(new TipoMovimiento { Id = 77, Nombre = "OTRO_TIPO" });
            datos.Actividades.Add(new Actividad { Id = 1, Nombre = "Yoga", CapacidadMaxima = 10 });
            datos.Clientes.Add(new Cliente { Id = 1, Dni = 30000001, Nombre = "Ana", Apellido = "Paz" });
            datos.Cuentas.Add(new CuentaCorriente { Id = 101, ClienteId = 1 });
            datos.Inscripciones.Add(new Inscripcion { Id = 1, ActividadId = 1, ClienteId = 1 });
            datos.AgregarMovimiento(101, "OTRO_TIPO", 1000m, new AjusteCuenta { FechaEmision = fechaRef, Total = 1000m, EmpleadoId = 10 });

            ReporteServicio servicio = CrearServicio(datos, ContextoUsuarioEnMemoria.ConPermisos(CodigosPermiso.ReporteFinancieroVer, CodigosPermiso.ReporteOcupacionVer));
            servicio.ObtenerReporteOcupacionMorosidad(new FiltroReporteOcupacion(), fechaRef);
        }

        [TestMethod]
        public void Ocupacion_CapacidadCeroCapacidadExcedidaYActividadSinInscriptos()
        {
            DateTime fechaRef = new DateTime(2026, 11, 20);
            DatosEnMemoria datos = CrearDatosBase();
            datos.Actividades.Add(new Actividad { Id = 1, Nombre = "A - Sin cupo", CapacidadMaxima = 0 });
            datos.Actividades.Add(new Actividad { Id = 2, Nombre = "B - Excedida", CapacidadMaxima = 2 });
            datos.Actividades.Add(new Actividad { Id = 3, Nombre = "C - Vacía", CapacidadMaxima = 10 });

            datos.Clientes.Add(new Cliente { Id = 1, Dni = 111, Nombre = "Uno", Apellido = "Test" });
            datos.Clientes.Add(new Cliente { Id = 2, Dni = 222, Nombre = "Dos", Apellido = "Test" });
            datos.Clientes.Add(new Cliente { Id = 3, Dni = 333, Nombre = "Tres", Apellido = "Test" });
            datos.CuotasCliente.Add(new CuotaCliente { Id = 1, ClienteId = 1, CuotaId = 1, FechaVencimiento = fechaRef.AddDays(5) });
            datos.CuotasCliente.Add(new CuotaCliente { Id = 2, ClienteId = 2, CuotaId = 1, FechaVencimiento = fechaRef.AddDays(5) });
            datos.CuotasCliente.Add(new CuotaCliente { Id = 3, ClienteId = 3, CuotaId = 1, FechaVencimiento = fechaRef.AddDays(5) });

            datos.Inscripciones.Add(new Inscripcion { Id = 1, ActividadId = 1, ClienteId = 1 });
            datos.Inscripciones.Add(new Inscripcion { Id = 2, ActividadId = 2, ClienteId = 1 });
            datos.Inscripciones.Add(new Inscripcion { Id = 3, ActividadId = 2, ClienteId = 2 });
            datos.Inscripciones.Add(new Inscripcion { Id = 4, ActividadId = 2, ClienteId = 3 });

            ReporteServicio servicio = CrearServicio(datos, ContextoUsuarioEnMemoria.ConPermisos(CodigosPermiso.ReporteFinancieroVer, CodigosPermiso.ReporteOcupacionVer));
            ReporteOcupacionMorosidadDto reporte = servicio.ObtenerReporteOcupacionMorosidad(new FiltroReporteOcupacion(), fechaRef);

            OcupacionActividadDto capCero = reporte.Actividades.Single(a => a.ActividadId == 1);
            Assert.IsNull(capCero.PorcentajeOcupacion);
            Assert.AreEqual(0, capCero.CuposDisponibles);

            OcupacionActividadDto excedida = reporte.Actividades.Single(a => a.ActividadId == 2);
            Assert.AreEqual(150m, excedida.PorcentajeOcupacion);
            Assert.AreEqual(0, excedida.CuposDisponibles);

            OcupacionActividadDto vacia = reporte.Actividades.Single(a => a.ActividadId == 3);
            Assert.AreEqual(0, vacia.InscriptosTotales);
            Assert.AreEqual(10, vacia.CuposDisponibles);
            Assert.AreEqual(0m, vacia.PorcentajeOcupacion);
            Assert.IsNull(vacia.PorcentajeMorosidad);
        }

        [TestMethod]
        public void Ocupacion_SinInscriptosEnNingunaActividad_EvitaConsultasDeCuotasYSaldos()
        {
            DatosEnMemoria datos = CrearDatosBase();
            datos.Actividades.Add(new Actividad { Id = 1, Nombre = "Natación", CapacidadMaxima = 12 });

            ReporteRepositorioEnMemoria repo = new ReporteRepositorioEnMemoria(datos);
            ReporteServicio servicio = new ReporteServicio(repo, ContextoUsuarioEnMemoria.ConPermisos(CodigosPermiso.ReporteFinancieroVer, CodigosPermiso.ReporteOcupacionVer));

            ReporteOcupacionMorosidadDto reporte = servicio.ObtenerReporteOcupacionMorosidad(new FiltroReporteOcupacion());

            Assert.AreEqual(1, reporte.TotalActividades);
            Assert.AreEqual(0, reporte.TotalInscripciones);
            Assert.AreEqual(0m, reporte.Actividades[0].PorcentajeOcupacion);
            Assert.IsNull(reporte.Actividades[0].PorcentajeMorosidad);
            Assert.AreEqual(0, repo.LlamadasObtenerUltimaCuota);
            Assert.AreEqual(0, repo.LlamadasObtenerTotalesMovimientos);
        }

        [TestMethod]
        public void Ocupacion_FiltrosCombinados_FiltranActividadesYDetalleCorrectamente()
        {
            DateTime fechaRef = new DateTime(2026, 11, 20);
            DatosEnMemoria datos = CrearDatosBase();
            datos.Actividades.Add(new Actividad { Id = 1, Nombre = "Boxeo", CapacidadMaxima = 5 });
            datos.Actividades.Add(new Actividad { Id = 2, Nombre = "Zumba", CapacidadMaxima = 1 });
            datos.Actividades.Add(new Actividad { Id = 3, Nombre = "Yoga", CapacidadMaxima = 10 });

            // Cliente 1: moroso
            datos.Clientes.Add(new Cliente { Id = 1, Dni = 40111222, Nombre = "Marcos", Apellido = "Mendez" });
            datos.CuotasCliente.Add(new CuotaCliente { Id = 1, ClienteId = 1, CuotaId = 1, FechaVencimiento = fechaRef.AddDays(-10) });

            // Cliente 2: activo
            datos.Clientes.Add(new Cliente { Id = 2, Dni = 40333444, Nombre = "Sofia", Apellido = "Silva" });
            datos.CuotasCliente.Add(new CuotaCliente { Id = 2, ClienteId = 2, CuotaId = 1, FechaVencimiento = fechaRef.AddDays(10) });

            // Boxeo: tiene cupos (3 disp) y moroso (Marcos) + activo (Sofia)
            datos.Inscripciones.Add(new Inscripcion { Id = 1, ActividadId = 1, ClienteId = 1 });
            datos.Inscripciones.Add(new Inscripcion { Id = 2, ActividadId = 1, ClienteId = 2 });

            // Zumba: llena (0 cupos disp) y moroso (Marcos)
            datos.Inscripciones.Add(new Inscripcion { Id = 3, ActividadId = 2, ClienteId = 1 });

            // Yoga: tiene cupos (9 disp), solo activo (Sofia)
            datos.Inscripciones.Add(new Inscripcion { Id = 4, ActividadId = 3, ClienteId = 2 });

            ReporteServicio servicio = CrearServicio(datos, ContextoUsuarioEnMemoria.ConPermisos(CodigosPermiso.ReporteFinancieroVer, CodigosPermiso.ReporteOcupacionVer));

            ReporteOcupacionMorosidadDto reporte = servicio.ObtenerReporteOcupacionMorosidad(new FiltroReporteOcupacion
            {
                ActividadId = 1,
                EstadoCuota = EstadosCliente.Vencido,
                SoloConMorosos = true,
                SoloConCuposDisponibles = true,
                BusquedaCliente = "mendez"
            }, fechaRef);

            Assert.AreEqual(1, reporte.Actividades.Count);
            Assert.AreEqual(1, reporte.Actividades[0].ActividadId);
            Assert.AreEqual(2, reporte.Actividades[0].InscriptosTotales);
            Assert.AreEqual(1, reporte.Actividades[0].Inscriptos.Count);
            Assert.AreEqual("Mendez", reporte.Actividades[0].Inscriptos[0].Apellido);
            Assert.AreEqual(1, reporte.DetalleInscriptos.Count);
            Assert.AreEqual(40111222, reporte.DetalleInscriptos[0].Dni);
        }

        [TestMethod]
        public void Ocupacion_EstadoCuotaYBusquedaCliente_FiltranSoloDetalleSinAlterarIndicadoresGlobalesNiPorActividad()
        {
            DateTime fechaRef = new DateTime(2026, 11, 20);
            DatosEnMemoria datos = CrearDatosBase();
            datos.Actividades.Add(new Actividad { Id = 1, Nombre = "Boxeo", CapacidadMaxima = 10 });
            datos.Actividades.Add(new Actividad { Id = 2, Nombre = "Yoga", CapacidadMaxima = 10 });

            // Cliente 1: moroso con deuda de $15.000 inscripto en Boxeo y Yoga
            datos.Clientes.Add(new Cliente { Id = 1, Dni = 50111222, Nombre = "Marcos", Apellido = "Mendez" });
            datos.Cuentas.Add(new CuentaCorriente { Id = 101, ClienteId = 1 });
            datos.CuotasCliente.Add(new CuotaCliente { Id = 1, ClienteId = 1, CuotaId = 1, FechaVencimiento = fechaRef.AddDays(-10) });
            datos.AgregarMovimiento(101, NombresTipoMovimiento.Debito, 15000m, new NotaVenta { FechaEmision = fechaRef.AddDays(-20), Total = 15000m });

            // Cliente 2: activo sin deuda inscripto en Boxeo
            datos.Clientes.Add(new Cliente { Id = 2, Dni = 50333444, Nombre = "Sofia", Apellido = "Silva" });
            datos.Cuentas.Add(new CuentaCorriente { Id = 102, ClienteId = 2 });
            datos.CuotasCliente.Add(new CuotaCliente { Id = 2, ClienteId = 2, CuotaId = 1, FechaVencimiento = fechaRef.AddDays(10) });

            // Cliente 3: pendiente inscripto en Yoga
            datos.Clientes.Add(new Cliente { Id = 3, Dni = 50555666, Nombre = "Tomas", Apellido = "Torres" });
            datos.CuotasCliente.Add(new CuotaCliente { Id = 3, ClienteId = 3, CuotaId = 1, FechaVencimiento = null });

            datos.Inscripciones.Add(new Inscripcion { Id = 1, ActividadId = 1, ClienteId = 1 });
            datos.Inscripciones.Add(new Inscripcion { Id = 2, ActividadId = 1, ClienteId = 2 });
            datos.Inscripciones.Add(new Inscripcion { Id = 3, ActividadId = 2, ClienteId = 1 });
            datos.Inscripciones.Add(new Inscripcion { Id = 4, ActividadId = 2, ClienteId = 3 });

            ReporteServicio servicio = CrearServicio(datos, ContextoUsuarioEnMemoria.ConPermisos(CodigosPermiso.ReporteFinancieroVer, CodigosPermiso.ReporteOcupacionVer));

            ReporteOcupacionMorosidadDto sinFiltrosDetalle = servicio.ObtenerReporteOcupacionMorosidad(new FiltroReporteOcupacion(), fechaRef);
            ReporteOcupacionMorosidadDto conFiltroDetalle = servicio.ObtenerReporteOcupacionMorosidad(new FiltroReporteOcupacion
            {
                EstadoCuota = EstadosCliente.Activo,
                BusquedaCliente = "Silva"
            }, fechaRef);

            // Los indicadores globales deben permanecer idénticos al filtrar solo por EstadoCuota / BusquedaCliente
            Assert.AreEqual(sinFiltrosDetalle.TotalActividades, conFiltroDetalle.TotalActividades);
            Assert.AreEqual(sinFiltrosDetalle.CapacidadTotal, conFiltroDetalle.CapacidadTotal);
            Assert.AreEqual(sinFiltrosDetalle.TotalInscripciones, conFiltroDetalle.TotalInscripciones);
            Assert.AreEqual(sinFiltrosDetalle.CuposDisponiblesTotales, conFiltroDetalle.CuposDisponiblesTotales);
            Assert.AreEqual(sinFiltrosDetalle.PorcentajeOcupacionGlobal, conFiltroDetalle.PorcentajeOcupacionGlobal);
            Assert.AreEqual(3, conFiltroDetalle.ClientesUnicosInscriptos);
            Assert.AreEqual(1, conFiltroDetalle.ClientesUnicosActivos);
            Assert.AreEqual(1, conFiltroDetalle.ClientesUnicosMorosos);
            Assert.AreEqual(1, conFiltroDetalle.ClientesUnicosOtros);
            Assert.AreEqual(sinFiltrosDetalle.PorcentajeMorosidadGlobal, conFiltroDetalle.PorcentajeMorosidadGlobal);
            Assert.AreEqual(15000m, conFiltroDetalle.DeudaGlobalMorososInscriptos);

            // Los indicadores por actividad conservan sus valores completos (incluso Yoga sin coincidencias en detalle)
            OcupacionActividadDto boxeo = conFiltroDetalle.Actividades.Single(a => a.ActividadId == 1);
            Assert.AreEqual(2, boxeo.InscriptosTotales);
            Assert.AreEqual(1, boxeo.Activos);
            Assert.AreEqual(1, boxeo.Morosos);
            Assert.AreEqual(1, boxeo.Inscriptos.Count);

            OcupacionActividadDto yoga = conFiltroDetalle.Actividades.Single(a => a.ActividadId == 2);
            Assert.AreEqual(2, yoga.InscriptosTotales);
            Assert.AreEqual(1, yoga.Morosos);
            Assert.AreEqual(1, yoga.Otros);
            Assert.AreEqual(0, yoga.Inscriptos.Count);

            // El detalle sí está filtrado únicamente a Sofia Silva
            Assert.AreEqual(1, conFiltroDetalle.DetalleInscriptos.Count);
            Assert.AreEqual(2, conFiltroDetalle.DetalleInscriptos[0].ClienteId);
        }

        #endregion
    }
}
