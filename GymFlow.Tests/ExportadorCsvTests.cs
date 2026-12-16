using GymFlow.Aplicacion;
using GymFlow.Dominio;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;

namespace GymFlow.Tests
{
    [TestClass]
    public class ExportadorCsvTests
    {
        #region Escapado, caracteres especiales, nulos, cultura, BOM y CSV Injection

        [TestMethod]
        public void FormatearCampoTexto_CaracteresEspecialesComillasSeparadoresYSaltosDeLinea_EscapaCorrectamente()
        {
            Assert.AreEqual("Ñandú áéíóú üÜ", ExportadorCsv.FormatearCampoTexto("Ñandú áéíóú üÜ"));
            Assert.AreEqual("\"Efectivo; Transferencia\"", ExportadorCsv.FormatearCampoTexto("Efectivo; Transferencia"));
            Assert.AreEqual("\"Juan \"\"El Profe\"\" Pérez\"", ExportadorCsv.FormatearCampoTexto("Juan \"El Profe\" Pérez"));
            Assert.AreEqual("\"Línea 1\nLínea 2\"", ExportadorCsv.FormatearCampoTexto("Línea 1\nLínea 2"));
            Assert.AreEqual("\"Línea 1\r\nLínea 2\"", ExportadorCsv.FormatearCampoTexto("Línea 1\r\nLínea 2"));
            Assert.AreEqual("\"A; \"\"B\"\"\nC\"", ExportadorCsv.FormatearCampoTexto("A; \"B\"\nC"));
        }

        [TestMethod]
        public void FormatearCampoTexto_ValoresNulosOVacios_DevuelveCadenaVacia()
        {
            Assert.AreEqual(string.Empty, ExportadorCsv.FormatearCampoTexto(null));
            Assert.AreEqual(string.Empty, ExportadorCsv.FormatearCampoTexto(string.Empty));
        }

        [TestMethod]
        public void FormatearCampoTexto_ProteccionCsvInjection_NeutralizaTodosLosPrefijosPeligrosos()
        {
            Assert.AreEqual("'=SUM(A1:A5)", ExportadorCsv.FormatearCampoTexto("=SUM(A1:A5)"));
            Assert.AreEqual("'+1+1", ExportadorCsv.FormatearCampoTexto("+1+1"));
            Assert.AreEqual("'-2+3", ExportadorCsv.FormatearCampoTexto("-2+3"));
            Assert.AreEqual("'@SUM(1,2)", ExportadorCsv.FormatearCampoTexto("@SUM(1,2)"));
            Assert.AreEqual("'\t=cmd|' /C calc'!A0", ExportadorCsv.FormatearCampoTexto("\t=cmd|' /C calc'!A0"));
            Assert.AreEqual("\"'\r=1+1\"", ExportadorCsv.FormatearCampoTexto("\r=1+1"));
            Assert.AreEqual("\"'\n=1+1\"", ExportadorCsv.FormatearCampoTexto("\n=1+1"));
            Assert.AreEqual("'  =1+1", ExportadorCsv.FormatearCampoTexto("  =1+1"));
            Assert.AreEqual("'\u00A0=1+1", ExportadorCsv.FormatearCampoTexto("\u00A0=1+1"));
            Assert.AreEqual("\"'=A1;B1\"", ExportadorCsv.FormatearCampoTexto("=A1;B1"));
            Assert.AreEqual("\"'=CONCAT(\"\"a\"\")\"", ExportadorCsv.FormatearCampoTexto("=CONCAT(\"a\")"));
        }

        [TestMethod]
        public void FormatearCampoTexto_TextosLegitimosConCaracteresInternos_NoSeAlteran()
        {
            Assert.AreEqual("Plan Full - Mañana", ExportadorCsv.FormatearCampoTexto("Plan Full - Mañana"));
            Assert.AreEqual("cliente@gym.com", ExportadorCsv.FormatearCampoTexto("cliente@gym.com"));
            Assert.AreEqual("Cuota A+B = Promo", ExportadorCsv.FormatearCampoTexto("Cuota A+B = Promo"));
        }

        [TestMethod]
        public void FormateoNumerico_ValoresNegativos_SePreservanSinPrefijoDeInyeccion()
        {
            Assert.AreEqual("-1500,50", ExportadorCsv.FormatearDecimal(-1500.50m));
            Assert.AreEqual("-25", ExportadorCsv.FormatearEntero(-25));
            Assert.AreEqual("-12,34", ExportadorCsv.FormatearPorcentaje(-12.34m));
        }

        [TestMethod]
        public void FormateoNumericoYFechas_IndependienteDeCulturaDelHilo_UsaFormatoEsAr()
        {
            CultureInfo culturaOriginal = Thread.CurrentThread.CurrentCulture;
            CultureInfo culturaUiOriginal = Thread.CurrentThread.CurrentUICulture;

            try
            {
                CultureInfo enUs = CultureInfo.GetCultureInfo("en-US");
                Thread.CurrentThread.CurrentCulture = enUs;
                Thread.CurrentThread.CurrentUICulture = enUs;

                Assert.AreEqual("12345,67", ExportadorCsv.FormatearDecimal(12345.67m));
                Assert.AreEqual("-1500,50", ExportadorCsv.FormatearDecimal(-1500.5m));
                Assert.AreEqual("0,00", ExportadorCsv.FormatearDecimal(0m));
                Assert.AreEqual("75,25", ExportadorCsv.FormatearPorcentaje(75.25m));
                Assert.AreEqual("N/A", ExportadorCsv.FormatearPorcentaje(null));
                Assert.AreEqual("15/03/2026", ExportadorCsv.FormatearFecha(new DateTime(2026, 3, 15)));
                Assert.AreEqual(string.Empty, ExportadorCsv.FormatearFecha(null));
                Assert.AreEqual("1500", ExportadorCsv.FormatearEntero(1500));
            }
            finally
            {
                Thread.CurrentThread.CurrentCulture = culturaOriginal;
                Thread.CurrentThread.CurrentUICulture = culturaUiOriginal;
            }
        }

        [TestMethod]
        public void CodificarUtf8ConBomYGuardarArchivo_IncluyeBomYPreservaAcentos()
        {
            string csv = "Actividad;Descripción\r\nMusculación;Ñandú áéíóú\r\n";

            byte[] bytes = ExportadorCsv.CodificarUtf8ConBom(csv);
            Assert.IsTrue(bytes.Length >= 3);
            Assert.AreEqual((byte)0xEF, bytes[0]);
            Assert.AreEqual((byte)0xBB, bytes[1]);
            Assert.AreEqual((byte)0xBF, bytes[2]);

            string decodificado = Encoding.UTF8.GetString(bytes, 3, bytes.Length - 3);
            Assert.AreEqual(csv, decodificado);

            string rutaTemporal = Path.Combine(Path.GetTempPath(), "gymflow_csv_test_" + Guid.NewGuid().ToString("N") + ".csv");
            try
            {
                ExportadorCsv.GuardarArchivo(rutaTemporal, csv);
                byte[] leido = File.ReadAllBytes(rutaTemporal);

                CollectionAssert.AreEqual(bytes, leido);
            }
            finally
            {
                if (File.Exists(rutaTemporal))
                {
                    File.Delete(rutaTemporal);
                }
            }
        }

        [TestMethod]
        public void CodificarUtf8ConBom_ContenidoNulo_DevuelveSoloBom()
        {
            byte[] bytes = ExportadorCsv.CodificarUtf8ConBom(null);

            CollectionAssert.AreEqual(new byte[] { 0xEF, 0xBB, 0xBF }, bytes);
        }

        [TestMethod]
        public void GuardarArchivo_RutaVaciaONula_LanzaArgumentException()
        {
            Assert.ThrowsException<ArgumentException>(() => ExportadorCsv.GuardarArchivo(null, "a;b\r\n"));
            Assert.ThrowsException<ArgumentException>(() => ExportadorCsv.GuardarArchivo("   ", "a;b\r\n"));
        }

        [TestMethod]
        public void MetodosExportacion_ReporteNulo_LanzanArgumentNullException()
        {
            Assert.ThrowsException<ArgumentNullException>(() => ExportadorCsv.ExportarResumenFinanciero(null));
            Assert.ThrowsException<ArgumentNullException>(() => ExportadorCsv.ExportarEvolucionMensual(null));
            Assert.ThrowsException<ArgumentNullException>(() => ExportadorCsv.ExportarDesgloseMetodosPago(null));
            Assert.ThrowsException<ArgumentNullException>(() => ExportadorCsv.ExportarIndicadoresPorActividad(null));
            Assert.ThrowsException<ArgumentNullException>(() => ExportadorCsv.ExportarDetalleInscriptos(null));
        }

        #endregion

        #region Exportación de Reporte Financiero

        [TestMethod]
        public void ExportarResumenFinanciero_GeneraEncabezadosYValoresConFormatoConsistenteYProteccion()
        {
            ReporteFinancieroDto reporte = new ReporteFinancieroDto
            {
                Desde = new DateTime(2026, 1, 1),
                Hasta = new DateTime(2026, 3, 31),
                MetodoPagoFiltro = "=Tarjeta;Débito",
                EmpleadoIdFiltro = 10,
                FacturadoBruto = 100000.50m,
                NotasCredito = 15000.25m,
                FacturadoNeto = 85000.25m,
                Recaudado = 90000m,
                AjustesDebito = 2500m,
                AjustesCredito = 1200.75m,
                RelacionRecaudacionFacturacion = null,
                SubtotalRecaudadoMetodosPago = 45000m
            };

            string csv = ExportadorCsv.ExportarResumenFinanciero(reporte, "Gómez, Laura");
            string[] lineas = DividirLineas(csv);

            Assert.AreEqual("Indicador;Valor", lineas[0]);
            Assert.AreEqual("Fecha desde;01/01/2026", lineas[1]);
            Assert.AreEqual("Fecha hasta;31/03/2026", lineas[2]);
            Assert.AreEqual("Filtro medio de pago;\"'=Tarjeta;Débito\"", lineas[3]);
            Assert.AreEqual("Filtro empleado;Gómez, Laura", lineas[4]);
            Assert.AreEqual("Facturado bruto;100000,50", lineas[5]);
            Assert.AreEqual("Notas de crédito;15000,25", lineas[6]);
            Assert.AreEqual("Facturado neto;85000,25", lineas[7]);
            Assert.AreEqual("Recaudado;90000,00", lineas[8]);
            Assert.AreEqual("Ajustes débito;2500,00", lineas[9]);
            Assert.AreEqual("Ajustes crédito;1200,75", lineas[10]);
            Assert.AreEqual("Relación recaudación / facturación (%);N/A", lineas[11]);
            Assert.AreEqual("Subtotal recaudado medios de pago;45000,00", lineas[12]);
            Assert.AreEqual(13, lineas.Length);
        }

        [TestMethod]
        public void ExportarResumenFinanciero_SinFiltrosConRelacionNumericaYNetoNegativo_UsaTodosYFormateaCorrectamente()
        {
            ReporteFinancieroDto reporte = new ReporteFinancieroDto
            {
                Desde = new DateTime(2026, 2, 1),
                Hasta = new DateTime(2026, 2, 28),
                MetodoPagoFiltro = null,
                EmpleadoIdFiltro = null,
                FacturadoBruto = 10000m,
                NotasCredito = 12000m,
                FacturadoNeto = -2000m,
                Recaudado = 8550m,
                AjustesDebito = 0m,
                AjustesCredito = 0m,
                RelacionRecaudacionFacturacion = 85.5m,
                SubtotalRecaudadoMetodosPago = 8550m
            };

            string csv = ExportadorCsv.ExportarResumenFinanciero(reporte);
            string[] lineas = DividirLineas(csv);

            Assert.AreEqual("Filtro medio de pago;Todos", lineas[3]);
            Assert.AreEqual("Filtro empleado;Todos", lineas[4]);
            Assert.AreEqual("Facturado neto;-2000,00", lineas[7]);
            Assert.AreEqual("Relación recaudación / facturación (%);85,50", lineas[11]);
        }

        [TestMethod]
        public void ExportarResumenFinanciero_ConEmpleadoIdSinDescripcion_MuestraIdDeEmpleado()
        {
            ReporteFinancieroDto reporte = new ReporteFinancieroDto
            {
                Desde = new DateTime(2026, 2, 1),
                Hasta = new DateTime(2026, 2, 28),
                EmpleadoIdFiltro = 42
            };

            string csv = ExportadorCsv.ExportarResumenFinanciero(reporte, descripcionEmpleadoFiltro: null);
            string[] lineas = DividirLineas(csv);

            Assert.AreEqual("Filtro empleado;ID 42", lineas[4]);
        }

        [TestMethod]
        public void ExportarEvolucionMensual_ExportaTodosLosMesesYPermiteValoresNegativosSinAlterarlos()
        {
            ReporteFinancieroDto reporte = new ReporteFinancieroDto
            {
                EvolucionMensual = new List<EvolucionMensualFinancieraDto>
                {
                    new EvolucionMensualFinancieraDto
                    {
                        Anio = 2026,
                        Mes = 1,
                        FacturadoBruto = 10000m,
                        NotasCredito = 15000m,
                        FacturadoNeto = -5000m,
                        Recaudado = 8000.50m,
                        AjustesDebito = 500m,
                        AjustesCredito = 200m
                    },
                    new EvolucionMensualFinancieraDto
                    {
                        Anio = 2026,
                        Mes = 2,
                        FacturadoBruto = 20000m,
                        NotasCredito = 0m,
                        FacturadoNeto = 20000m,
                        Recaudado = 19500m,
                        AjustesDebito = 0m,
                        AjustesCredito = 0m
                    }
                }
            };

            string csv = ExportadorCsv.ExportarEvolucionMensual(reporte);
            string[] lineas = DividirLineas(csv);

            Assert.AreEqual("Período;Facturado bruto;Notas de crédito;Facturado neto;Recaudado;Ajustes débito;Ajustes crédito", lineas[0]);
            Assert.AreEqual("2026-01;10000,00;15000,00;-5000,00;8000,50;500,00;200,00", lineas[1]);
            Assert.AreEqual("2026-02;20000,00;0,00;20000,00;19500,00;0,00;0,00", lineas[2]);
            Assert.AreEqual(3, lineas.Length);
        }

        [TestMethod]
        public void ExportarDesgloseMetodosPago_ProtegeTextoYFormateaPorcentajeNulo()
        {
            ReporteFinancieroDto reporte = new ReporteFinancieroDto
            {
                RecaudacionPorMetodoPago = new List<RecaudacionPorMetodoPagoDto>
                {
                    new RecaudacionPorMetodoPagoDto
                    {
                        MetodoPago = "Transferencia",
                        CantidadRecibos = 4,
                        ImporteTotal = 60000m,
                        PorcentajeParticipacion = 75m
                    },
                    new RecaudacionPorMetodoPagoDto
                    {
                        MetodoPago = "+Débito; \"Banco\"",
                        CantidadRecibos = 1,
                        ImporteTotal = 20000m,
                        PorcentajeParticipacion = null
                    }
                }
            };

            string csv = ExportadorCsv.ExportarDesgloseMetodosPago(reporte);
            string[] lineas = DividirLineas(csv);

            Assert.AreEqual("Medio de pago;Cantidad de recibos;Importe total;Participación (%)", lineas[0]);
            Assert.AreEqual("Transferencia;4;60000,00;75,00", lineas[1]);
            Assert.AreEqual("\"'+Débito; \"\"Banco\"\"\";1;20000,00;N/A", lineas[2]);
            Assert.AreEqual(3, lineas.Length);
        }

        #endregion

        #region Exportación de Reporte de Ocupación

        [TestMethod]
        public void ExportarIndicadoresPorActividad_GeneraTodasLasColumnasYProtegeNombres()
        {
            ReporteOcupacionMorosidadDto reporte = new ReporteOcupacionMorosidadDto
            {
                Actividades = new List<OcupacionActividadDto>
                {
                    new OcupacionActividadDto
                    {
                        ActividadId = 1,
                        Nombre = "=CrossFit; \"Noche\"",
                        CapacidadMaxima = 20,
                        InscriptosTotales = 15,
                        CuposDisponibles = 5,
                        PorcentajeOcupacion = 75m,
                        Activos = 10,
                        Morosos = 4,
                        Otros = 1,
                        PorcentajeMorosidad = 26.67m,
                        DeudaReferencialMorosos = 45000.50m
                    },
                    new OcupacionActividadDto
                    {
                        ActividadId = 2,
                        Nombre = "Yoga",
                        CapacidadMaxima = 0,
                        InscriptosTotales = 0,
                        CuposDisponibles = 0,
                        PorcentajeOcupacion = null,
                        Activos = 0,
                        Morosos = 0,
                        Otros = 0,
                        PorcentajeMorosidad = null,
                        DeudaReferencialMorosos = 0m
                    }
                }
            };

            string csv = ExportadorCsv.ExportarIndicadoresPorActividad(reporte);
            string[] lineas = DividirLineas(csv);

            Assert.AreEqual(
                "Actividad;Capacidad máxima;Inscriptos totales;Cupos disponibles;Ocupación (%);Activos;Morosos;Otros;Morosidad (%);Deuda referencial morosos",
                lineas[0]);
            Assert.AreEqual(
                "\"'=CrossFit; \"\"Noche\"\"\";20;15;5;75,00;10;4;1;26,67;45000,50",
                lineas[1]);
            Assert.AreEqual(
                "Yoga;0;0;0;N/A;0;0;0;N/A;0,00",
                lineas[2]);
            Assert.AreEqual(3, lineas.Length);
        }

        [TestMethod]
        public void ExportarDetalleInscriptos_PreservaSaldoNegativoProtegeTextoYManejaVencimientoNulo()
        {
            ReporteOcupacionMorosidadDto reporte = new ReporteOcupacionMorosidadDto
            {
                DetalleInscriptos = new List<DetalleInscriptoActividadDto>
                {
                    new DetalleInscriptoActividadDto
                    {
                        ActividadNombre = "Pilates",
                        Dni = 30111222,
                        NombreCompleto = "=Pérez, Juan",
                        EstadoCuota = EstadosCliente.Activo,
                        FechaVencimiento = new DateTime(2026, 4, 30),
                        SaldoCuentaCorriente = -2500.75m,
                        Deuda = 0m
                    },
                    new DetalleInscriptoActividadDto
                    {
                        ActividadNombre = "Spinning",
                        Dni = 30333444,
                        NombreCompleto = null,
                        EstadoCuota = EstadosCliente.SinCuota,
                        FechaVencimiento = null,
                        SaldoCuentaCorriente = 12000m,
                        Deuda = 12000m
                    }
                }
            };

            string csv = ExportadorCsv.ExportarDetalleInscriptos(reporte);
            string[] lineas = DividirLineas(csv);

            Assert.AreEqual("Actividad;DNI;Cliente;Estado de cuota;Fecha de vencimiento;Saldo cuenta corriente;Deuda", lineas[0]);
            Assert.AreEqual($"Pilates;30111222;'=Pérez, Juan;{EstadosCliente.Activo};30/04/2026;-2500,75;0,00", lineas[1]);
            Assert.AreEqual($"Spinning;30333444;;{EstadosCliente.SinCuota};;12000,00;12000,00", lineas[2]);
            Assert.AreEqual(3, lineas.Length);
        }

        #endregion

        #region Integración con ReporteServicio: filtros aplicados y conjunto completo (sin límite de filas visibles)

        [TestMethod]
        public void ExportacionFinanciera_RespetaFiltrosAplicadosYExportaTodosLosMesesDelPeriodo()
        {
            DatosEnMemoria datos = new DatosEnMemoria();
            datos.Tipos.Add(new TipoMovimiento { Id = 1, Nombre = NombresTipoMovimiento.Debito });
            datos.Tipos.Add(new TipoMovimiento { Id = 2, Nombre = NombresTipoMovimiento.Credito });
            datos.Empleados.Add(new Empleado { Id = 10, Dni = 20111222, Nombre = "Laura", Apellido = "Gómez" });
            datos.Empleados.Add(new Empleado { Id = 11, Dni = 20333444, Nombre = "Carlos", Apellido = "Benítez" });

            // 18 meses de datos para comprobar que se exporta todo el período y no un subconjunto visible
            DateTime inicio = new DateTime(2025, 1, 1);
            DateTime fin = new DateTime(2026, 6, 30);

            datos.AgregarMovimiento(1, NombresTipoMovimiento.Credito, 10000m, new ReciboPago
            {
                FechaEmision = new DateTime(2025, 2, 10),
                Total = 10000m,
                MetodoPago = "Efectivo",
                EmpleadoId = 10
            });
            datos.AgregarMovimiento(2, NombresTipoMovimiento.Credito, 20000m, new ReciboPago
            {
                FechaEmision = new DateTime(2026, 5, 10),
                Total = 20000m,
                MetodoPago = "Transferencia",
                EmpleadoId = 10
            });
            datos.AgregarMovimiento(3, NombresTipoMovimiento.Credito, 50000m, new ReciboPago
            {
                FechaEmision = new DateTime(2026, 5, 12),
                Total = 50000m,
                MetodoPago = "Efectivo",
                EmpleadoId = 11
            });

            ReporteServicio servicio = new ReporteServicio(
                new ReporteRepositorioEnMemoria(datos),
                ContextoUsuarioEnMemoria.ConPermisos(CodigosPermiso.ReporteFinancieroVer));

            ReporteFinancieroDto reporte = servicio.ObtenerReporteFinanciero(new FiltroReporteFinanciero
            {
                Desde = inicio,
                Hasta = fin,
                EmpleadoId = 10,
                MetodoPago = "Efectivo"
            });

            string csvEvolucion = ExportadorCsv.ExportarEvolucionMensual(reporte);
            string[] lineasEvolucion = DividirLineas(csvEvolucion);
            // 1 encabezado + 18 meses completos
            Assert.AreEqual(19, lineasEvolucion.Length);

            string csvMetodos = ExportadorCsv.ExportarDesgloseMetodosPago(reporte);
            string[] lineasMetodos = DividirLineas(csvMetodos);
            // Solo Efectivo del empleado 10 (10000,00), excluyendo Transferencia y empleado 11
            Assert.AreEqual(2, lineasMetodos.Length);
            Assert.AreEqual("Efectivo;1;10000,00;33,33", lineasMetodos[1]);

            string csvResumen = ExportadorCsv.ExportarResumenFinanciero(reporte, "Gómez, Laura");
            Assert.IsTrue(csvResumen.Contains("Recaudado;30000,00"));
            Assert.IsTrue(csvResumen.Contains("Subtotal recaudado medios de pago;10000,00"));
        }

        [TestMethod]
        public void ExportacionOcupacion_RespetaFiltrosYExportaTodosLosRegistrosSinLimitarAFilasVisibles()
        {
            DatosEnMemoria datos = new DatosEnMemoria();
            datos.Tipos.Add(new TipoMovimiento { Id = 1, Nombre = NombresTipoMovimiento.Debito });
            datos.Tipos.Add(new TipoMovimiento { Id = 2, Nombre = NombresTipoMovimiento.Credito });
            datos.Actividades.Add(new Actividad { Id = 1, Nombre = "Musculación", CapacidadMaxima = 200 });
            datos.Actividades.Add(new Actividad { Id = 2, Nombre = "Yoga", CapacidadMaxima = 50 });

            DateTime fechaRef = new DateTime(2026, 6, 15);

            // 60 clientes vencidos en Musculación + 10 activos en Musculación + 5 vencidos en Yoga
            for (int i = 1; i <= 60; i++)
            {
                datos.Clientes.Add(new Cliente { Id = i, Dni = 30000000 + i, Nombre = "Cliente" + i, Apellido = "Moroso" });
                datos.Inscripciones.Add(new Inscripcion { ClienteId = i, ActividadId = 1 });
                datos.CuotasCliente.Add(new CuotaCliente { Id = i, ClienteId = i, CuotaId = 1, FechaVencimiento = fechaRef.AddDays(-5) });
            }

            for (int i = 61; i <= 70; i++)
            {
                datos.Clientes.Add(new Cliente { Id = i, Dni = 30000000 + i, Nombre = "Cliente" + i, Apellido = "AlDia" });
                datos.Inscripciones.Add(new Inscripcion { ClienteId = i, ActividadId = 1 });
                datos.CuotasCliente.Add(new CuotaCliente { Id = i, ClienteId = i, CuotaId = 1, FechaVencimiento = fechaRef.AddDays(15) });
            }

            for (int i = 71; i <= 75; i++)
            {
                datos.Clientes.Add(new Cliente { Id = i, Dni = 30000000 + i, Nombre = "Cliente" + i, Apellido = "YogaMoroso" });
                datos.Inscripciones.Add(new Inscripcion { ClienteId = i, ActividadId = 2 });
                datos.CuotasCliente.Add(new CuotaCliente { Id = i, ClienteId = i, CuotaId = 1, FechaVencimiento = fechaRef.AddDays(-2) });
            }

            ReporteServicio servicio = new ReporteServicio(
                new ReporteRepositorioEnMemoria(datos),
                ContextoUsuarioEnMemoria.ConPermisos(CodigosPermiso.ReporteOcupacionVer));

            ReporteOcupacionMorosidadDto reporte = servicio.ObtenerReporteOcupacionMorosidad(
                new FiltroReporteOcupacion
                {
                    ActividadId = 1,
                    EstadoCuota = EstadosCliente.Vencido
                },
                fechaRef);

            string csvActividades = ExportadorCsv.ExportarIndicadoresPorActividad(reporte);
            string[] lineasActividades = DividirLineas(csvActividades);
            // 1 encabezado + 1 actividad filtrada (Musculación)
            Assert.AreEqual(2, lineasActividades.Length);
            Assert.IsTrue(lineasActividades[1].StartsWith("Musculación;200;70;130;35,00;10;60;0;"));

            string csvDetalle = ExportadorCsv.ExportarDetalleInscriptos(reporte);
            string[] lineasDetalle = DividirLineas(csvDetalle);
            // 1 encabezado + los 60 inscriptos vencidos de Musculación (todos, sin truncar)
            Assert.AreEqual(61, lineasDetalle.Length);
            Assert.IsFalse(csvDetalle.Contains("Yoga"));
            Assert.IsFalse(csvDetalle.Contains("AlDia"));
        }

        #endregion

        private static string[] DividirLineas(string csv)
        {
            return csv.Split(new[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries);
        }
    }
}
