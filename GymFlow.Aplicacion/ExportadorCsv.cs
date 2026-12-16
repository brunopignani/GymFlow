using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace GymFlow.Aplicacion
{
    public static class ExportadorCsv
    {
        public const char Separador = ';';
        public const string SaltoDeLinea = "\r\n";

        private static readonly CultureInfo CulturaAr = CultureInfo.GetCultureInfo("es-AR");
        private static readonly UTF8Encoding CodificacionUtf8ConBom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true);

        public static string ExportarResumenFinanciero(
            ReporteFinancieroDto reporte,
            string descripcionEmpleadoFiltro = null)
        {
            if (reporte == null)
            {
                throw new ArgumentNullException(nameof(reporte));
            }

            string filtroMetodo = string.IsNullOrWhiteSpace(reporte.MetodoPagoFiltro)
                ? "Todos"
                : reporte.MetodoPagoFiltro.Trim();

            string filtroEmpleado;
            if (!reporte.EmpleadoIdFiltro.HasValue)
            {
                filtroEmpleado = "Todos";
            }
            else if (!string.IsNullOrWhiteSpace(descripcionEmpleadoFiltro))
            {
                filtroEmpleado = descripcionEmpleadoFiltro.Trim();
            }
            else
            {
                filtroEmpleado = "ID " + reporte.EmpleadoIdFiltro.Value.ToString(CulturaAr);
            }

            StringBuilder sb = new StringBuilder();
            EscribirFila(sb, new[] { FormatearCampoTexto("Indicador"), FormatearCampoTexto("Valor") });

            EscribirFila(sb, new[] { FormatearCampoTexto("Fecha desde"), FormatearFecha(reporte.Desde) });
            EscribirFila(sb, new[] { FormatearCampoTexto("Fecha hasta"), FormatearFecha(reporte.Hasta) });
            EscribirFila(sb, new[] { FormatearCampoTexto("Filtro medio de pago"), FormatearCampoTexto(filtroMetodo) });
            EscribirFila(sb, new[] { FormatearCampoTexto("Filtro empleado"), FormatearCampoTexto(filtroEmpleado) });
            EscribirFila(sb, new[] { FormatearCampoTexto("Facturado bruto"), FormatearDecimal(reporte.FacturadoBruto) });
            EscribirFila(sb, new[] { FormatearCampoTexto("Notas de crédito"), FormatearDecimal(reporte.NotasCredito) });
            EscribirFila(sb, new[] { FormatearCampoTexto("Facturado neto"), FormatearDecimal(reporte.FacturadoNeto) });
            EscribirFila(sb, new[] { FormatearCampoTexto("Recaudado"), FormatearDecimal(reporte.Recaudado) });
            EscribirFila(sb, new[] { FormatearCampoTexto("Ajustes débito"), FormatearDecimal(reporte.AjustesDebito) });
            EscribirFila(sb, new[] { FormatearCampoTexto("Ajustes crédito"), FormatearDecimal(reporte.AjustesCredito) });
            EscribirFila(sb, new[] { FormatearCampoTexto("Relación recaudación / facturación (%)"), FormatearPorcentaje(reporte.RelacionRecaudacionFacturacion) });
            EscribirFila(sb, new[] { FormatearCampoTexto("Subtotal recaudado medios de pago"), FormatearDecimal(reporte.SubtotalRecaudadoMetodosPago) });

            return sb.ToString();
        }

        public static string ExportarEvolucionMensual(ReporteFinancieroDto reporte)
        {
            if (reporte == null)
            {
                throw new ArgumentNullException(nameof(reporte));
            }

            StringBuilder sb = new StringBuilder();
            EscribirFila(sb, new[]
            {
                FormatearCampoTexto("Período"),
                FormatearCampoTexto("Facturado bruto"),
                FormatearCampoTexto("Notas de crédito"),
                FormatearCampoTexto("Facturado neto"),
                FormatearCampoTexto("Recaudado"),
                FormatearCampoTexto("Ajustes débito"),
                FormatearCampoTexto("Ajustes crédito")
            });

            IEnumerable<EvolucionMensualFinancieraDto> filas = reporte.EvolucionMensual ?? new List<EvolucionMensualFinancieraDto>();
            foreach (EvolucionMensualFinancieraDto mes in filas)
            {
                if (mes == null)
                {
                    continue;
                }

                EscribirFila(sb, new[]
                {
                    FormatearCampoTexto(mes.Periodo),
                    FormatearDecimal(mes.FacturadoBruto),
                    FormatearDecimal(mes.NotasCredito),
                    FormatearDecimal(mes.FacturadoNeto),
                    FormatearDecimal(mes.Recaudado),
                    FormatearDecimal(mes.AjustesDebito),
                    FormatearDecimal(mes.AjustesCredito)
                });
            }

            return sb.ToString();
        }

        public static string ExportarDesgloseMetodosPago(ReporteFinancieroDto reporte)
        {
            if (reporte == null)
            {
                throw new ArgumentNullException(nameof(reporte));
            }

            StringBuilder sb = new StringBuilder();
            EscribirFila(sb, new[]
            {
                FormatearCampoTexto("Medio de pago"),
                FormatearCampoTexto("Cantidad de recibos"),
                FormatearCampoTexto("Importe total"),
                FormatearCampoTexto("Participación (%)")
            });

            IEnumerable<RecaudacionPorMetodoPagoDto> filas = reporte.RecaudacionPorMetodoPago ?? new List<RecaudacionPorMetodoPagoDto>();
            foreach (RecaudacionPorMetodoPagoDto item in filas)
            {
                if (item == null)
                {
                    continue;
                }

                EscribirFila(sb, new[]
                {
                    FormatearCampoTexto(item.MetodoPago),
                    FormatearEntero(item.CantidadRecibos),
                    FormatearDecimal(item.ImporteTotal),
                    FormatearPorcentaje(item.PorcentajeParticipacion)
                });
            }

            return sb.ToString();
        }

        public static string ExportarIndicadoresPorActividad(ReporteOcupacionMorosidadDto reporte)
        {
            if (reporte == null)
            {
                throw new ArgumentNullException(nameof(reporte));
            }

            StringBuilder sb = new StringBuilder();
            EscribirFila(sb, new[]
            {
                FormatearCampoTexto("Actividad"),
                FormatearCampoTexto("Capacidad máxima"),
                FormatearCampoTexto("Inscriptos totales"),
                FormatearCampoTexto("Cupos disponibles"),
                FormatearCampoTexto("Ocupación (%)"),
                FormatearCampoTexto("Activos"),
                FormatearCampoTexto("Morosos"),
                FormatearCampoTexto("Otros"),
                FormatearCampoTexto("Morosidad (%)"),
                FormatearCampoTexto("Deuda referencial morosos")
            });

            IEnumerable<OcupacionActividadDto> filas = reporte.Actividades ?? new List<OcupacionActividadDto>();
            foreach (OcupacionActividadDto act in filas)
            {
                if (act == null)
                {
                    continue;
                }

                EscribirFila(sb, new[]
                {
                    FormatearCampoTexto(act.Nombre),
                    FormatearEntero(act.CapacidadMaxima),
                    FormatearEntero(act.InscriptosTotales),
                    FormatearEntero(act.CuposDisponibles),
                    FormatearPorcentaje(act.PorcentajeOcupacion),
                    FormatearEntero(act.Activos),
                    FormatearEntero(act.Morosos),
                    FormatearEntero(act.Otros),
                    FormatearPorcentaje(act.PorcentajeMorosidad),
                    FormatearDecimal(act.DeudaReferencialMorosos)
                });
            }

            return sb.ToString();
        }

        public static string ExportarDetalleInscriptos(ReporteOcupacionMorosidadDto reporte)
        {
            if (reporte == null)
            {
                throw new ArgumentNullException(nameof(reporte));
            }

            StringBuilder sb = new StringBuilder();
            EscribirFila(sb, new[]
            {
                FormatearCampoTexto("Actividad"),
                FormatearCampoTexto("DNI"),
                FormatearCampoTexto("Cliente"),
                FormatearCampoTexto("Estado de cuota"),
                FormatearCampoTexto("Fecha de vencimiento"),
                FormatearCampoTexto("Saldo cuenta corriente"),
                FormatearCampoTexto("Deuda")
            });

            IEnumerable<DetalleInscriptoActividadDto> filas = reporte.DetalleInscriptos ?? new List<DetalleInscriptoActividadDto>();
            foreach (DetalleInscriptoActividadDto det in filas)
            {
                if (det == null)
                {
                    continue;
                }

                EscribirFila(sb, new[]
                {
                    FormatearCampoTexto(det.ActividadNombre),
                    FormatearEntero(det.Dni),
                    FormatearCampoTexto(det.NombreCompleto),
                    FormatearCampoTexto(det.EstadoCuota),
                    FormatearFecha(det.FechaVencimiento),
                    FormatearDecimal(det.SaldoCuentaCorriente),
                    FormatearDecimal(det.Deuda)
                });
            }

            return sb.ToString();
        }

        public static string ExportarOcupacionActividades(ReporteOcupacionAsistenciasDto reporte)
        {
            if (reporte == null)
            {
                throw new ArgumentNullException(nameof(reporte));
            }

            StringBuilder sb = new StringBuilder();
            EscribirFila(sb, new[]
            {
                "Actividad",
                "Capacidad máxima",
                "Inscriptos",
                "Cupos disponibles",
                "% Ocupación"
            });

            foreach (OcupacionActividadDto act in reporte.Actividades ?? new List<OcupacionActividadDto>())
            {
                if (act == null) continue;
                EscribirFila(sb, new[]
                {
                    FormatearCampoTexto(act.Nombre),
                    FormatearEntero(act.CapacidadMaxima),
                    FormatearEntero(act.InscriptosTotales),
                    FormatearEntero(act.CuposDisponibles),
                    FormatearPorcentaje(act.PorcentajeOcupacion)
                });
            }

            return sb.ToString();
        }

        public static string ExportarAsistenciasYDenegados(ReporteOcupacionAsistenciasDto reporte)
        {
            if (reporte == null)
            {
                throw new ArgumentNullException(nameof(reporte));
            }

            StringBuilder sb = new StringBuilder();
            EscribirFila(sb, new[] { "Sección", "Referencia", "Total / DNI", "Permitidos / Socio", "Denegados / Motivo" });

            foreach (AsistenciasPorFranjaDto franja in reporte.AsistenciasPorFranja ?? new List<AsistenciasPorFranjaDto>())
            {
                EscribirFila(sb, new[]
                {
                    "Franja horaria",
                    FormatearCampoTexto(franja.Franja),
                    FormatearEntero(franja.Total),
                    FormatearEntero(franja.Permitidos),
                    FormatearEntero(franja.Denegados)
                });
            }

            foreach (AsistenciasPorDiaDto dia in reporte.AsistenciasPorDia ?? new List<AsistenciasPorDiaDto>())
            {
                EscribirFila(sb, new[]
                {
                    "Por día",
                    FormatearFecha(dia.Fecha),
                    FormatearEntero(dia.Total),
                    FormatearEntero(dia.Permitidos),
                    FormatearEntero(dia.Denegados)
                });
            }

            foreach (AccesoDenegadoDto den in reporte.AccesosDenegados ?? new List<AccesoDenegadoDto>())
            {
                EscribirFila(sb, new[]
                {
                    "Acceso denegado",
                    den.FechaHora.ToString("dd/MM/yyyy HH:mm", CulturaAr),
                    FormatearEntero(den.DniIngresado),
                    FormatearCampoTexto(den.NombreSocio),
                    FormatearCampoTexto(den.Motivo)
                });
            }

            return sb.ToString();
        }

        public static string ExportarSociosRiesgoAbandono(ReporteOcupacionAsistenciasDto reporte)
        {
            if (reporte == null)
            {
                throw new ArgumentNullException(nameof(reporte));
            }

            StringBuilder sb = new StringBuilder();
            EscribirFila(sb, new[]
            {
                "DNI",
                "Socio",
                "Teléfono",
                "Última asistencia",
                "Días sin asistir",
                "Vencimiento cuota"
            });

            foreach (SocioRiesgoAbandonoDto socio in reporte.SociosEnRiesgo ?? new List<SocioRiesgoAbandonoDto>())
            {
                if (socio == null) continue;
                EscribirFila(sb, new[]
                {
                    FormatearEntero(socio.Dni),
                    FormatearCampoTexto(socio.NombreCompleto),
                    FormatearCampoTexto(socio.Telefono),
                    socio.UltimaAsistencia.HasValue ? socio.UltimaAsistencia.Value.ToString("dd/MM/yyyy HH:mm", CulturaAr) : "Sin registros",
                    socio.DiasSinAsistir.HasValue ? FormatearEntero(socio.DiasSinAsistir.Value) : "Sin registros",
                    FormatearFecha(socio.FechaVencimientoCuota)
                });
            }

            return sb.ToString();
        }

        public static string ExportarMorosidadGlobal(ReporteMorosidadYVencimientosDto reporte)
        {
            if (reporte == null)
            {
                throw new ArgumentNullException(nameof(reporte));
            }

            StringBuilder sb = new StringBuilder();
            EscribirFila(sb, new[]
            {
                "DNI",
                "Socio",
                "Teléfono",
                "Estado cuota",
                "Vencimiento",
                "Días atraso",
                "Tramo",
                "Saldo adeudado",
                "Inscripciones activas"
            });

            foreach (MorosoDetalleDto m in reporte.Morosos ?? new List<MorosoDetalleDto>())
            {
                if (m == null) continue;
                EscribirFila(sb, new[]
                {
                    FormatearEntero(m.Dni),
                    FormatearCampoTexto(m.NombreCompleto),
                    FormatearCampoTexto(m.Telefono),
                    FormatearCampoTexto(m.EstadoCuota),
                    FormatearFecha(m.FechaVencimiento),
                    FormatearEntero(m.DiasAtraso),
                    FormatearCampoTexto(m.Tramo),
                    FormatearDecimal(m.SaldoAdeudado),
                    m.TieneInscripciones ? "Sí" : "No"
                });
            }

            return sb.ToString();
        }

        public static string ExportarProximosVencimientos(ReporteMorosidadYVencimientosDto reporte)
        {
            if (reporte == null)
            {
                throw new ArgumentNullException(nameof(reporte));
            }

            StringBuilder sb = new StringBuilder();
            EscribirFila(sb, new[]
            {
                "DNI",
                "Socio",
                "Teléfono",
                "Fecha vencimiento",
                "Días restantes",
                "Saldo actual"
            });

            foreach (ProximoVencimientoDto p in reporte.ProximosVencimientos ?? new List<ProximoVencimientoDto>())
            {
                if (p == null) continue;
                EscribirFila(sb, new[]
                {
                    FormatearEntero(p.Dni),
                    FormatearCampoTexto(p.NombreCompleto),
                    FormatearCampoTexto(p.Telefono),
                    FormatearFecha(p.FechaVencimiento),
                    FormatearEntero(p.DiasRestantes),
                    FormatearDecimal(p.SaldoActual)
                });
            }

            return sb.ToString();
        }

        public static string FormatearCampoTexto(string valor)
        {
            if (string.IsNullOrEmpty(valor))
            {
                return string.Empty;
            }

            string seguro = ProtegerContraCsvInjection(valor);
            return EscaparValorCsv(seguro);
        }

        public static string FormatearDecimal(decimal valor)
        {
            return valor.ToString("F2", CulturaAr);
        }

        public static string FormatearPorcentaje(decimal? valor)
        {
            return valor.HasValue
                ? valor.Value.ToString("F2", CulturaAr)
                : "N/A";
        }

        public static string FormatearEntero(int valor)
        {
            return valor.ToString(CulturaAr);
        }

        public static string FormatearFecha(DateTime? fecha)
        {
            return fecha.HasValue
                ? fecha.Value.ToString("dd/MM/yyyy", CulturaAr)
                : string.Empty;
        }

        public static byte[] CodificarUtf8ConBom(string contenidoCsv)
        {
            string texto = contenidoCsv ?? string.Empty;
            byte[] preamble = CodificacionUtf8ConBom.GetPreamble();
            byte[] cuerpo = CodificacionUtf8ConBom.GetBytes(texto);
            byte[] resultado = new byte[preamble.Length + cuerpo.Length];
            Buffer.BlockCopy(preamble, 0, resultado, 0, preamble.Length);
            Buffer.BlockCopy(cuerpo, 0, resultado, preamble.Length, cuerpo.Length);
            return resultado;
        }

        public static void GuardarArchivo(string rutaArchivo, string contenidoCsv)
        {
            if (string.IsNullOrWhiteSpace(rutaArchivo))
            {
                throw new ArgumentException("La ruta del archivo no puede estar vacía.", nameof(rutaArchivo));
            }

            byte[] bytes = CodificarUtf8ConBom(contenidoCsv);
            File.WriteAllBytes(rutaArchivo, bytes);
        }

        private static string ProtegerContraCsvInjection(string valor)
        {
            if (string.IsNullOrEmpty(valor))
            {
                return string.Empty;
            }

            if (EsCaracterFormula(valor[0]))
            {
                return "'" + valor;
            }

            string sinEspaciosIniciales = valor.TrimStart();
            if (sinEspaciosIniciales.Length > 0 && EsCaracterFormula(sinEspaciosIniciales[0]))
            {
                return "'" + valor;
            }

            return valor;
        }

        private static bool EsCaracterFormula(char c)
        {
            return c == '=' || c == '+' || c == '-' || c == '@' || c == '\t' || c == '\r' || c == '\n';
        }

        private static string EscaparValorCsv(string valor)
        {
            bool requiereComillas = valor.IndexOf(Separador) >= 0
                || valor.IndexOf('"') >= 0
                || valor.IndexOf('\r') >= 0
                || valor.IndexOf('\n') >= 0;

            if (!requiereComillas)
            {
                return valor;
            }

            return "\"" + valor.Replace("\"", "\"\"") + "\"";
        }

        private static void EscribirFila(StringBuilder sb, string[] campos)
        {
            for (int i = 0; i < campos.Length; i++)
            {
                if (i > 0)
                {
                    sb.Append(Separador);
                }

                sb.Append(campos[i] ?? string.Empty);
            }

            sb.Append(SaltoDeLinea);
        }
    }
}
