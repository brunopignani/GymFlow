using GymFlow.Abstracciones;
using GymFlow.Dominio;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GymFlow.Aplicacion
{
    public class ReporteServicio
    {
        private readonly IReporteRepositorio _reporteRepositorio;
        private readonly IContextoUsuarioActual _contextoUsuario;

        public ReporteServicio(
            IReporteRepositorio reporteRepositorio,
            IContextoUsuarioActual contextoUsuario)
        {
            _reporteRepositorio = reporteRepositorio;
            _contextoUsuario = contextoUsuario;
        }

        public ReporteFinancieroDto ObtenerReporteFinanciero(FiltroReporteFinanciero filtro)
        {
            if (!Autorizacion.Tiene(_contextoUsuario, CodigosPermiso.ReporteFinancieroVer))
            {
                return null;
            }

            if (filtro == null)
            {
                throw new ArgumentNullException(nameof(filtro));
            }

            if (filtro.Desde.Date > filtro.Hasta.Date)
            {
                throw new ArgumentException("La fecha 'Desde' no puede ser posterior a la fecha 'Hasta'.", nameof(filtro));
            }

            List<MovimientoFinancieroConsulta> movimientos =
                _reporteRepositorio.ObtenerMovimientosFinancieros(filtro.Desde, filtro.Hasta)
                ?? new List<MovimientoFinancieroConsulta>();

            foreach (MovimientoFinancieroConsulta movimiento in movimientos)
            {
                ValidarComprobanteYMovimiento(movimiento);
            }

            decimal facturadoBruto = 0m;
            decimal notasCredito = 0m;
            decimal recaudado = 0m;
            decimal ajustesDebito = 0m;
            decimal ajustesCredito = 0m;

            List<MovimientoFinancieroConsulta> recibosFiltradosEmpleado = new List<MovimientoFinancieroConsulta>();
            Dictionary<(int Anio, int Mes), EvolucionMensualFinancieraDto> evolucionPorMes =
                new Dictionary<(int Anio, int Mes), EvolucionMensualFinancieraDto>();

            DateTime cursorMes = new DateTime(filtro.Desde.Year, filtro.Desde.Month, 1);
            DateTime ultimoMes = new DateTime(filtro.Hasta.Year, filtro.Hasta.Month, 1);

            while (cursorMes <= ultimoMes)
            {
                evolucionPorMes[(cursorMes.Year, cursorMes.Month)] = new EvolucionMensualFinancieraDto
                {
                    Anio = cursorMes.Year,
                    Mes = cursorMes.Month
                };
                cursorMes = cursorMes.AddMonths(1);
            }

            foreach (MovimientoFinancieroConsulta m in movimientos)
            {
                var claveMes = (m.Fecha.Year, m.Fecha.Month);
                if (!evolucionPorMes.TryGetValue(claveMes, out EvolucionMensualFinancieraDto mesDto))
                {
                    mesDto = new EvolucionMensualFinancieraDto
                    {
                        Anio = m.Fecha.Year,
                        Mes = m.Fecha.Month
                    };
                    evolucionPorMes[claveMes] = mesDto;
                }

                bool esDebito = m.TipoMovimientoNombre == NombresTipoMovimiento.Debito;
                bool esCredito = m.TipoMovimientoNombre == NombresTipoMovimiento.Credito;

                if (m.TipoComprobante == TiposComprobanteReporte.NotaVenta && esDebito)
                {
                    facturadoBruto += m.Importe;
                    mesDto.FacturadoBruto += m.Importe;
                }
                else if (m.TipoComprobante == TiposComprobanteReporte.NotaCredito && esCredito)
                {
                    notasCredito += m.Importe;
                    mesDto.NotasCredito += m.Importe;
                }
                else if (m.TipoComprobante == TiposComprobanteReporte.ReciboPago && esCredito)
                {
                    if (!filtro.EmpleadoId.HasValue || m.EmpleadoId == filtro.EmpleadoId.Value)
                    {
                        recaudado += m.Importe;
                        mesDto.Recaudado += m.Importe;
                        recibosFiltradosEmpleado.Add(m);
                    }
                }
                else if (m.TipoComprobante == TiposComprobanteReporte.AjusteCuenta)
                {
                    if (!filtro.EmpleadoId.HasValue || m.EmpleadoId == filtro.EmpleadoId.Value)
                    {
                        if (esDebito)
                        {
                            ajustesDebito += m.Importe;
                            mesDto.AjustesDebito += m.Importe;
                        }
                        else if (esCredito)
                        {
                            ajustesCredito += m.Importe;
                            mesDto.AjustesCredito += m.Importe;
                        }
                    }
                }
            }

            foreach (EvolucionMensualFinancieraDto mesDto in evolucionPorMes.Values)
            {
                mesDto.FacturadoNeto = mesDto.FacturadoBruto - mesDto.NotasCredito;
            }

            decimal facturadoNeto = facturadoBruto - notasCredito;
            decimal? relacionRecaudacionFacturacion = null;

            if (!filtro.EmpleadoId.HasValue && facturadoBruto > 0m)
            {
                relacionRecaudacionFacturacion = Math.Round(recaudado / facturadoBruto * 100m, 2);
            }

            string filtroMetodoPago = string.IsNullOrWhiteSpace(filtro.MetodoPago)
                ? null
                : filtro.MetodoPago.Trim();

            IEnumerable<MovimientoFinancieroConsulta> recibosParaDesglose = recibosFiltradosEmpleado;
            if (filtroMetodoPago != null)
            {
                recibosParaDesglose = recibosParaDesglose.Where(
                    r => string.Equals((r.MetodoPago ?? string.Empty).Trim(), filtroMetodoPago, StringComparison.OrdinalIgnoreCase));
            }

            List<RecaudacionPorMetodoPagoDto> desgloseMetodos = recibosParaDesglose
                .GroupBy(r => string.IsNullOrWhiteSpace(r.MetodoPago) ? "Sin especificar" : r.MetodoPago.Trim(), StringComparer.OrdinalIgnoreCase)
                .Select(g => new RecaudacionPorMetodoPagoDto
                {
                    MetodoPago = g.First().MetodoPago != null && !string.IsNullOrWhiteSpace(g.First().MetodoPago)
                        ? g.First().MetodoPago.Trim()
                        : "Sin especificar",
                    CantidadRecibos = g.Count(),
                    ImporteTotal = g.Sum(r => r.Importe)
                })
                .OrderByDescending(x => x.ImporteTotal)
                .ThenBy(x => x.MetodoPago)
                .ToList();

            decimal subtotalMetodosPago = desgloseMetodos.Sum(x => x.ImporteTotal);
            if (recaudado > 0m)
            {
                foreach (RecaudacionPorMetodoPagoDto item in desgloseMetodos)
                {
                    item.PorcentajeParticipacion = Math.Round(item.ImporteTotal / recaudado * 100m, 2);
                }
            }

            return new ReporteFinancieroDto
            {
                Desde = filtro.Desde.Date,
                Hasta = filtro.Hasta.Date,
                MetodoPagoFiltro = filtroMetodoPago,
                EmpleadoIdFiltro = filtro.EmpleadoId,
                FacturadoBruto = facturadoBruto,
                NotasCredito = notasCredito,
                FacturadoNeto = facturadoNeto,
                Recaudado = recaudado,
                AjustesDebito = ajustesDebito,
                AjustesCredito = ajustesCredito,
                RelacionRecaudacionFacturacion = relacionRecaudacionFacturacion,
                SubtotalRecaudadoMetodosPago = subtotalMetodosPago,
                EvolucionMensual = evolucionPorMes.Values
                    .OrderBy(e => e.Anio)
                    .ThenBy(e => e.Mes)
                    .ToList(),
                RecaudacionPorMetodoPago = desgloseMetodos
            };
        }

        public ReporteOcupacionMorosidadDto ObtenerReporteOcupacionMorosidad(
            FiltroReporteOcupacion filtro,
            DateTime? fechaReferencia = null)
        {
            if (!Autorizacion.Tiene(_contextoUsuario, CodigosPermiso.ReporteOcupacionVer))
            {
                return null;
            }

            filtro = filtro ?? new FiltroReporteOcupacion();
            DateTime fechaRef = (fechaReferencia ?? DateTime.Today).Date;

            List<ActividadConsulta> actividades = _reporteRepositorio.ObtenerActividades() ?? new List<ActividadConsulta>();
            if (filtro.ActividadId.HasValue)
            {
                actividades = actividades
                    .Where(a => a.ActividadId == filtro.ActividadId.Value)
                    .ToList();
            }

            HashSet<int> actividadesIds = new HashSet<int>(actividades.Select(a => a.ActividadId));
            List<InscripcionClienteConsulta> inscripciones = (_reporteRepositorio.ObtenerInscripcionesConCliente()
                ?? new List<InscripcionClienteConsulta>())
                .Where(i => actividadesIds.Contains(i.ActividadId))
                .ToList();

            List<int> clienteIds = inscripciones
                .Select(i => i.ClienteId)
                .Distinct()
                .ToList();

            Dictionary<int, UltimaCuotaClienteConsulta> ultimasCuotasPorCliente =
                new Dictionary<int, UltimaCuotaClienteConsulta>();
            Dictionary<int, decimal> saldosPorCliente = new Dictionary<int, decimal>();

            if (clienteIds.Count > 0)
            {
                List<UltimaCuotaClienteConsulta> ultimasCuotas =
                    _reporteRepositorio.ObtenerUltimaCuotaPorClientes(clienteIds)
                    ?? new List<UltimaCuotaClienteConsulta>();

                foreach (var grupo in ultimasCuotas.GroupBy(c => c.ClienteId))
                {
                    ultimasCuotasPorCliente[grupo.Key] = grupo
                        .OrderByDescending(c => c.CuotaClienteId)
                        .First();
                }

                List<SaldoPorTipoMovimientoConsulta> totalesMovimientos =
                    _reporteRepositorio.ObtenerTotalesMovimientosPorClientes(clienteIds)
                    ?? new List<SaldoPorTipoMovimientoConsulta>();

                saldosPorCliente = CalcularSaldosPorCliente(totalesMovimientos);
            }

            Dictionary<int, string> estadosPorCliente = new Dictionary<int, string>();
            Dictionary<int, DateTime?> vencimientosPorCliente = new Dictionary<int, DateTime?>();

            foreach (int clienteId in clienteIds)
            {
                CuotaCliente cuotaParaEvaluar = null;
                if (ultimasCuotasPorCliente.TryGetValue(clienteId, out UltimaCuotaClienteConsulta ultima))
                {
                    cuotaParaEvaluar = new CuotaCliente
                    {
                        Id = ultima.CuotaClienteId,
                        ClienteId = ultima.ClienteId,
                        FechaVencimiento = ultima.FechaVencimiento
                    };
                    vencimientosPorCliente[clienteId] = ultima.FechaVencimiento;
                }
                else
                {
                    vencimientosPorCliente[clienteId] = null;
                }

                estadosPorCliente[clienteId] = ClienteServicio.DeterminarEstadoCuota(cuotaParaEvaluar, fechaRef);
            }

            Dictionary<int, List<InscripcionClienteConsulta>> inscripcionesPorActividad = inscripciones
                .GroupBy(i => i.ActividadId)
                .ToDictionary(g => g.Key, g => g.ToList());

            string filtroEstado = string.IsNullOrWhiteSpace(filtro.EstadoCuota)
                ? null
                : filtro.EstadoCuota.Trim();
            string filtroBusqueda = string.IsNullOrWhiteSpace(filtro.BusquedaCliente)
                ? null
                : filtro.BusquedaCliente.Trim();

            List<OcupacionActividadDto> resultadoActividades = new List<OcupacionActividadDto>();
            List<DetalleInscriptoActividadDto> todosInscriptosActividadesSeleccionadas = new List<DetalleInscriptoActividadDto>();
            List<DetalleInscriptoActividadDto> detalleGlobal = new List<DetalleInscriptoActividadDto>();

            foreach (ActividadConsulta actividad in actividades.OrderBy(a => a.Nombre).ThenBy(a => a.ActividadId))
            {
                inscripcionesPorActividad.TryGetValue(actividad.ActividadId, out List<InscripcionClienteConsulta> inscActividad);
                inscActividad = inscActividad ?? new List<InscripcionClienteConsulta>();

                List<DetalleInscriptoActividadDto> todosInscriptos = inscActividad
                    .Select(i =>
                    {
                        string estado = estadosPorCliente[i.ClienteId];
                        decimal saldo = saldosPorCliente.TryGetValue(i.ClienteId, out decimal s) ? s : 0m;
                        decimal deuda = Math.Max(0m, saldo);
                        return new DetalleInscriptoActividadDto
                        {
                            ActividadId = actividad.ActividadId,
                            ActividadNombre = actividad.Nombre,
                            ClienteId = i.ClienteId,
                            Dni = i.Dni,
                            Nombre = i.Nombre,
                            Apellido = i.Apellido,
                            NombreCompleto = FormatearNombreCompleto(i.Apellido, i.Nombre),
                            EstadoCuota = estado,
                            FechaVencimiento = vencimientosPorCliente[i.ClienteId],
                            SaldoCuentaCorriente = saldo,
                            Deuda = deuda
                        };
                    })
                    .OrderBy(d => d.Apellido)
                    .ThenBy(d => d.Nombre)
                    .ThenBy(d => d.Dni)
                    .ToList();

                int inscriptosTotales = todosInscriptos.Count;
                int activos = todosInscriptos.Count(d => d.EstadoCuota == EstadosCliente.Activo);
                int morosos = todosInscriptos.Count(d => d.EstadoCuota == EstadosCliente.Vencido);
                int otros = inscriptosTotales - activos - morosos;
                int cuposDisponibles = Math.Max(0, actividad.CapacidadMaxima - inscriptosTotales);

                decimal? porcentajeOcupacion = actividad.CapacidadMaxima > 0
                    ? Math.Round((decimal)inscriptosTotales / actividad.CapacidadMaxima * 100m, 2)
                    : (decimal?)null;

                decimal? porcentajeMorosidad = inscriptosTotales > 0
                    ? Math.Round((decimal)morosos / inscriptosTotales * 100m, 2)
                    : (decimal?)null;

                decimal deudaReferencialMorosos = todosInscriptos
                    .Where(d => d.EstadoCuota == EstadosCliente.Vencido)
                    .GroupBy(d => d.ClienteId)
                    .Sum(g => g.First().Deuda);

                if (filtro.SoloConMorosos && morosos == 0)
                {
                    continue;
                }

                if (filtro.SoloConCuposDisponibles && cuposDisponibles == 0)
                {
                    continue;
                }

                List<DetalleInscriptoActividadDto> inscriptosFiltrados = todosInscriptos;
                if (filtroEstado != null)
                {
                    inscriptosFiltrados = inscriptosFiltrados
                        .Where(d => string.Equals(d.EstadoCuota, filtroEstado, StringComparison.OrdinalIgnoreCase))
                        .ToList();
                }

                if (filtroBusqueda != null)
                {
                    inscriptosFiltrados = inscriptosFiltrados
                        .Where(d => CoincideBusquedaCliente(d, filtroBusqueda))
                        .ToList();
                }

                resultadoActividades.Add(new OcupacionActividadDto
                {
                    ActividadId = actividad.ActividadId,
                    Nombre = actividad.Nombre,
                    CapacidadMaxima = actividad.CapacidadMaxima,
                    InscriptosTotales = inscriptosTotales,
                    CuposDisponibles = cuposDisponibles,
                    PorcentajeOcupacion = porcentajeOcupacion,
                    Activos = activos,
                    Morosos = morosos,
                    Otros = otros,
                    PorcentajeMorosidad = porcentajeMorosidad,
                    DeudaReferencialMorosos = deudaReferencialMorosos,
                    Inscriptos = inscriptosFiltrados
                });

                todosInscriptosActividadesSeleccionadas.AddRange(todosInscriptos);
                detalleGlobal.AddRange(inscriptosFiltrados);
            }

            int capacidadTotal = resultadoActividades.Sum(a => a.CapacidadMaxima);
            int totalInscripciones = resultadoActividades.Sum(a => a.InscriptosTotales);
            int cuposDisponiblesTotales = resultadoActividades.Sum(a => a.CuposDisponibles);

            decimal? porcentajeOcupacionGlobal = capacidadTotal > 0
                ? Math.Round((decimal)totalInscripciones / capacidadTotal * 100m, 2)
                : (decimal?)null;

            List<DetalleInscriptoActividadDto> clientesUnicos = todosInscriptosActividadesSeleccionadas
                .GroupBy(d => d.ClienteId)
                .Select(g => g.First())
                .ToList();

            int clientesUnicosInscriptos = clientesUnicos.Count;
            int clientesUnicosActivos = clientesUnicos.Count(c => c.EstadoCuota == EstadosCliente.Activo);
            int clientesUnicosMorosos = clientesUnicos.Count(c => c.EstadoCuota == EstadosCliente.Vencido);
            int clientesUnicosOtros = clientesUnicosInscriptos - clientesUnicosActivos - clientesUnicosMorosos;

            decimal? porcentajeMorosidadGlobal = clientesUnicosInscriptos > 0
                ? Math.Round((decimal)clientesUnicosMorosos / clientesUnicosInscriptos * 100m, 2)
                : (decimal?)null;

            decimal deudaGlobalMorososInscriptos = clientesUnicos
                .Where(c => c.EstadoCuota == EstadosCliente.Vencido)
                .Sum(c => c.Deuda);

            return new ReporteOcupacionMorosidadDto
            {
                FechaReferencia = fechaRef,
                TotalActividades = resultadoActividades.Count,
                CapacidadTotal = capacidadTotal,
                TotalInscripciones = totalInscripciones,
                CuposDisponiblesTotales = cuposDisponiblesTotales,
                PorcentajeOcupacionGlobal = porcentajeOcupacionGlobal,
                ClientesUnicosInscriptos = clientesUnicosInscriptos,
                ClientesUnicosActivos = clientesUnicosActivos,
                ClientesUnicosMorosos = clientesUnicosMorosos,
                ClientesUnicosOtros = clientesUnicosOtros,
                PorcentajeMorosidadGlobal = porcentajeMorosidadGlobal,
                DeudaGlobalMorososInscriptos = deudaGlobalMorososInscriptos,
                Actividades = resultadoActividades,
                DetalleInscriptos = detalleGlobal
            };
        }

        public ReporteOcupacionAsistenciasDto ObtenerReporteOcupacionAsistencias(
            FiltroReporteOcupacionAsistencias filtro,
            DateTime? fechaReferencia = null)
        {
            if (!Autorizacion.Tiene(_contextoUsuario, CodigosPermiso.ReporteOcupacionVer))
            {
                return null;
            }

            filtro = filtro ?? new FiltroReporteOcupacionAsistencias();
            if (filtro.Desde.Date > filtro.Hasta.Date)
            {
                throw new ArgumentException("La fecha 'Desde' no puede ser posterior a la fecha 'Hasta'.", nameof(filtro));
            }

            int diasRiesgo = filtro.DiasRiesgoAbandono > 0 ? filtro.DiasRiesgoAbandono : 15;
            DateTime fechaRef = (fechaReferencia ?? DateTime.Today).Date;

            // 1. Ocupación por actividad
            List<ActividadConsulta> actividades = _reporteRepositorio.ObtenerActividades() ?? new List<ActividadConsulta>();
            if (filtro.ActividadId.HasValue)
            {
                actividades = actividades.Where(a => a.ActividadId == filtro.ActividadId.Value).ToList();
            }

            HashSet<int> actividadesIds = new HashSet<int>(actividades.Select(a => a.ActividadId));
            List<InscripcionClienteConsulta> inscripciones = (_reporteRepositorio.ObtenerInscripcionesConCliente()
                ?? new List<InscripcionClienteConsulta>())
                .Where(i => actividadesIds.Contains(i.ActividadId))
                .ToList();

            Dictionary<int, int> inscriptosPorActividad = inscripciones
                .GroupBy(i => i.ActividadId)
                .ToDictionary(g => g.Key, g => g.Count());

            List<OcupacionActividadDto> resultadoActividades = new List<OcupacionActividadDto>();
            foreach (ActividadConsulta act in actividades.OrderBy(a => a.Nombre).ThenBy(a => a.ActividadId))
            {
                int inscriptos = inscriptosPorActividad.TryGetValue(act.ActividadId, out int cant) ? cant : 0;
                int disponibles = Math.Max(0, act.CapacidadMaxima - inscriptos);

                if (filtro.SoloConCuposDisponibles && disponibles == 0)
                {
                    continue;
                }

                decimal? porcentajeOcupacion = act.CapacidadMaxima > 0
                    ? Math.Round((decimal)inscriptos / act.CapacidadMaxima * 100m, 2)
                    : (decimal?)null;

                resultadoActividades.Add(new OcupacionActividadDto
                {
                    ActividadId = act.ActividadId,
                    Nombre = act.Nombre,
                    CapacidadMaxima = act.CapacidadMaxima,
                    InscriptosTotales = inscriptos,
                    CuposDisponibles = disponibles,
                    PorcentajeOcupacion = porcentajeOcupacion
                });
            }

            int capacidadTotal = resultadoActividades.Sum(a => a.CapacidadMaxima);
            int totalInscripciones = resultadoActividades.Sum(a => a.InscriptosTotales);
            int cuposDisponiblesTotales = resultadoActividades.Sum(a => a.CuposDisponibles);
            decimal? porcentajeOcupacionGlobal = capacidadTotal > 0
                ? Math.Round((decimal)totalInscripciones / capacidadTotal * 100m, 2)
                : (decimal?)null;

            // 2. Asistencias, horarios y accesos denegados
            List<AsistenciaConsulta> asistencias = _reporteRepositorio.ObtenerAsistencias(filtro.Desde, filtro.Hasta)
                ?? new List<AsistenciaConsulta>();

            int totalPermitidos = asistencias.Count(a => string.Equals(a.Resultado, ResultadosAsistencia.Permitido, StringComparison.OrdinalIgnoreCase));
            int totalDenegados = asistencias.Count - totalPermitidos;

            List<AsistenciasPorDiaDto> porDia = asistencias
                .GroupBy(a => a.FechaHora.Date)
                .OrderByDescending(g => g.Key)
                .Select(g =>
                {
                    int perm = g.Count(x => string.Equals(x.Resultado, ResultadosAsistencia.Permitido, StringComparison.OrdinalIgnoreCase));
                    return new AsistenciasPorDiaDto
                    {
                        Fecha = g.Key,
                        Total = g.Count(),
                        Permitidos = perm,
                        Denegados = g.Count() - perm
                    };
                })
                .ToList();

            string[] ordenFranjas =
            {
                "Mañana (06–12)",
                "Mediodía (12–15)",
                "Tarde (15–19)",
                "Noche (19–23)",
                "Otros horarios"
            };

            Dictionary<string, List<AsistenciaConsulta>> agrupadoFranjas = asistencias
                .GroupBy(a => ClasificarFranjaHoraria(a.FechaHora.Hour))
                .ToDictionary(g => g.Key, g => g.ToList());

            List<AsistenciasPorFranjaDto> porFranja = new List<AsistenciasPorFranjaDto>();
            foreach (string franja in ordenFranjas)
            {
                agrupadoFranjas.TryGetValue(franja, out List<AsistenciaConsulta> items);
                items = items ?? new List<AsistenciaConsulta>();
                if (franja == "Otros horarios" && items.Count == 0)
                {
                    continue;
                }

                int perm = items.Count(x => string.Equals(x.Resultado, ResultadosAsistencia.Permitido, StringComparison.OrdinalIgnoreCase));
                porFranja.Add(new AsistenciasPorFranjaDto
                {
                    Franja = franja,
                    Total = items.Count,
                    Permitidos = perm,
                    Denegados = items.Count - perm
                });
            }

            List<AccesoDenegadoDto> accesosDenegados = asistencias
                .Where(a => !string.Equals(a.Resultado, ResultadosAsistencia.Permitido, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(a => a.FechaHora)
                .Select(a => new AccesoDenegadoDto
                {
                    FechaHora = a.FechaHora,
                    DniIngresado = a.DniIngresado,
                    NombreSocio = a.ClienteId.HasValue
                        ? FormatearNombreCompleto(a.ApellidoCliente, a.NombreCliente)
                        : "No registrado",
                    Motivo = string.IsNullOrWhiteSpace(a.Motivo) ? "—" : a.Motivo
                })
                .ToList();

            // 3. Socios activos en riesgo de abandono
            List<ClienteReporteConsulta> todosClientes = _reporteRepositorio.ObtenerTodosLosClientes()
                ?? new List<ClienteReporteConsulta>();
            List<int> todosIds = todosClientes.Select(c => c.ClienteId).ToList();

            Dictionary<int, UltimaCuotaClienteConsulta> ultimasCuotas = (_reporteRepositorio.ObtenerUltimaCuotaPorClientes(todosIds)
                ?? new List<UltimaCuotaClienteConsulta>())
                .GroupBy(c => c.ClienteId)
                .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.CuotaClienteId).First());

            List<ClienteReporteConsulta> sociosActivos = new List<ClienteReporteConsulta>();
            Dictionary<int, DateTime?> vencimientoPorActivo = new Dictionary<int, DateTime?>();

            foreach (ClienteReporteConsulta cli in todosClientes)
            {
                CuotaCliente cuotaEval = null;
                if (ultimasCuotas.TryGetValue(cli.ClienteId, out UltimaCuotaClienteConsulta ultima))
                {
                    cuotaEval = new CuotaCliente
                    {
                        Id = ultima.CuotaClienteId,
                        ClienteId = ultima.ClienteId,
                        FechaVencimiento = ultima.FechaVencimiento
                    };
                }

                if (ClienteServicio.DeterminarEstadoCuota(cuotaEval, fechaRef) == EstadosCliente.Activo)
                {
                    sociosActivos.Add(cli);
                    vencimientoPorActivo[cli.ClienteId] = cuotaEval?.FechaVencimiento;
                }
            }

            List<int> activosIds = sociosActivos.Select(c => c.ClienteId).ToList();
            Dictionary<int, DateTime> ultimaAsistenciaPorActivo = (_reporteRepositorio.ObtenerUltimaAsistenciaPorClientes(activosIds)
                ?? new List<UltimaAsistenciaClienteConsulta>())
                .ToDictionary(x => x.ClienteId, x => x.UltimaFechaHora);

            DateTime fechaLimite = fechaRef.AddDays(-diasRiesgo);
            List<SocioRiesgoAbandonoDto> sociosEnRiesgo = new List<SocioRiesgoAbandonoDto>();

            foreach (ClienteReporteConsulta socio in sociosActivos)
            {
                bool tieneVisita = ultimaAsistenciaPorActivo.TryGetValue(socio.ClienteId, out DateTime ultimaVisita);
                if (!tieneVisita || ultimaVisita.Date <= fechaLimite)
                {
                    int? diasSinAsistir = tieneVisita
                        ? Math.Max(0, (int)(fechaRef - ultimaVisita.Date).TotalDays)
                        : (int?)null;

                    sociosEnRiesgo.Add(new SocioRiesgoAbandonoDto
                    {
                        ClienteId = socio.ClienteId,
                        Dni = socio.Dni,
                        NombreCompleto = FormatearNombreCompleto(socio.Apellido, socio.Nombre),
                        Telefono = socio.Telefono ?? string.Empty,
                        UltimaAsistencia = tieneVisita ? ultimaVisita : (DateTime?)null,
                        DiasSinAsistir = diasSinAsistir,
                        FechaVencimientoCuota = vencimientoPorActivo[socio.ClienteId]
                    });
                }
            }

            sociosEnRiesgo = sociosEnRiesgo
                .OrderByDescending(s => s.DiasSinAsistir ?? int.MaxValue)
                .ThenBy(s => s.NombreCompleto)
                .ToList();

            return new ReporteOcupacionAsistenciasDto
            {
                Desde = filtro.Desde.Date,
                Hasta = filtro.Hasta.Date,
                FechaReferencia = fechaRef,
                DiasRiesgoAbandono = diasRiesgo,
                TotalActividades = resultadoActividades.Count,
                CapacidadTotal = capacidadTotal,
                TotalInscripciones = totalInscripciones,
                CuposDisponiblesTotales = cuposDisponiblesTotales,
                PorcentajeOcupacionGlobal = porcentajeOcupacionGlobal,
                TotalAsistencias = asistencias.Count,
                TotalPermitidos = totalPermitidos,
                TotalDenegados = totalDenegados,
                TotalSociosActivos = sociosActivos.Count,
                TotalEnRiesgoAbandono = sociosEnRiesgo.Count,
                Actividades = resultadoActividades,
                AsistenciasPorDia = porDia,
                AsistenciasPorFranja = porFranja,
                AccesosDenegados = accesosDenegados,
                SociosEnRiesgo = sociosEnRiesgo
            };
        }

        private static string ClasificarFranjaHoraria(int hora)
        {
            if (hora >= 6 && hora < 12) return "Mañana (06–12)";
            if (hora >= 12 && hora < 15) return "Mediodía (12–15)";
            if (hora >= 15 && hora < 19) return "Tarde (15–19)";
            if (hora >= 19 && hora < 23) return "Noche (19–23)";
            return "Otros horarios";
        }

        public ReporteMorosidadYVencimientosDto ObtenerReporteMorosidadYVencimientos(DateTime? fechaReferencia = null)
        {
            if (!Autorizacion.Tiene(_contextoUsuario, CodigosPermiso.ReporteFinancieroVer))
            {
                return null;
            }

            DateTime fechaRef = (fechaReferencia ?? DateTime.Today).Date;
            DateTime limiteProximos = fechaRef.AddDays(7);

            List<ClienteReporteConsulta> todosClientes = _reporteRepositorio.ObtenerTodosLosClientes()
                ?? new List<ClienteReporteConsulta>();
            List<int> todosIds = todosClientes.Select(c => c.ClienteId).ToList();

            Dictionary<int, UltimaCuotaClienteConsulta> ultimasCuotas = (_reporteRepositorio.ObtenerUltimaCuotaPorClientes(todosIds)
                ?? new List<UltimaCuotaClienteConsulta>())
                .GroupBy(c => c.ClienteId)
                .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.CuotaClienteId).First());

            List<SaldoPorTipoMovimientoConsulta> totalesMovimientos =
                _reporteRepositorio.ObtenerTotalesMovimientosPorClientes(todosIds)
                ?? new List<SaldoPorTipoMovimientoConsulta>();
            Dictionary<int, decimal> saldosPorCliente = CalcularSaldosPorCliente(totalesMovimientos);

            HashSet<int> clientesConInscripcion = new HashSet<int>(
                (_reporteRepositorio.ObtenerInscripcionesConCliente() ?? new List<InscripcionClienteConsulta>())
                    .Select(i => i.ClienteId));

            List<MorosoDetalleDto> morosos = new List<MorosoDetalleDto>();
            List<ProximoVencimientoDto> proximos = new List<ProximoVencimientoDto>();

            foreach (ClienteReporteConsulta cli in todosClientes)
            {
                CuotaCliente cuotaEval = null;
                if (ultimasCuotas.TryGetValue(cli.ClienteId, out UltimaCuotaClienteConsulta ultima))
                {
                    cuotaEval = new CuotaCliente
                    {
                        Id = ultima.CuotaClienteId,
                        ClienteId = ultima.ClienteId,
                        FechaVencimiento = ultima.FechaVencimiento
                    };
                }

                string estado = ClienteServicio.DeterminarEstadoCuota(cuotaEval, fechaRef);
                decimal saldo = saldosPorCliente.TryGetValue(cli.ClienteId, out decimal s) ? s : 0m;
                decimal deuda = Math.Max(0m, saldo);
                string nombreCompleto = FormatearNombreCompleto(cli.Apellido, cli.Nombre);

                bool esVencido = estado == EstadosCliente.Vencido;
                if (esVencido || deuda > 0m)
                {
                    int diasAtraso = esVencido && cuotaEval?.FechaVencimiento.HasValue == true
                        ? Math.Max(1, (int)(fechaRef - cuotaEval.FechaVencimiento.Value.Date).TotalDays)
                        : 0;

                    string tramo = ClasificarTramoMorosidad(esVencido, diasAtraso);

                    morosos.Add(new MorosoDetalleDto
                    {
                        ClienteId = cli.ClienteId,
                        Dni = cli.Dni,
                        NombreCompleto = nombreCompleto,
                        Telefono = cli.Telefono ?? string.Empty,
                        EstadoCuota = estado,
                        FechaVencimiento = cuotaEval?.FechaVencimiento,
                        DiasAtraso = diasAtraso,
                        Tramo = tramo,
                        SaldoAdeudado = deuda,
                        TieneInscripciones = clientesConInscripcion.Contains(cli.ClienteId)
                    });
                }

                if (estado == EstadosCliente.Activo
                    && cuotaEval?.FechaVencimiento.HasValue == true
                    && cuotaEval.FechaVencimiento.Value.Date >= fechaRef
                    && cuotaEval.FechaVencimiento.Value.Date <= limiteProximos)
                {
                    DateTime venc = cuotaEval.FechaVencimiento.Value.Date;
                    proximos.Add(new ProximoVencimientoDto
                    {
                        ClienteId = cli.ClienteId,
                        Dni = cli.Dni,
                        NombreCompleto = nombreCompleto,
                        Telefono = cli.Telefono ?? string.Empty,
                        FechaVencimiento = venc,
                        DiasRestantes = (int)(venc - fechaRef).TotalDays,
                        SaldoActual = saldo
                    });
                }
            }

            morosos = morosos
                .OrderByDescending(m => m.SaldoAdeudado)
                .ThenByDescending(m => m.DiasAtraso)
                .ThenBy(m => m.NombreCompleto)
                .ToList();

            proximos = proximos
                .OrderBy(p => p.FechaVencimiento)
                .ThenBy(p => p.NombreCompleto)
                .ToList();

            string[] ordenTramos =
            {
                "1 a 30 días",
                "31 a 60 días",
                "+60 días",
                "Pendiente con saldo"
            };

            Dictionary<string, List<MorosoDetalleDto>> agrupado = morosos
                .GroupBy(m => m.Tramo)
                .ToDictionary(g => g.Key, g => g.ToList());

            List<TramoMorosidadDto> resumenTramos = new List<TramoMorosidadDto>();
            foreach (string tramo in ordenTramos)
            {
                agrupado.TryGetValue(tramo, out List<MorosoDetalleDto> lista);
                lista = lista ?? new List<MorosoDetalleDto>();
                resumenTramos.Add(new TramoMorosidadDto
                {
                    Tramo = tramo,
                    CantidadClientes = lista.Count,
                    DeudaTotal = lista.Sum(x => x.SaldoAdeudado)
                });
            }

            return new ReporteMorosidadYVencimientosDto
            {
                FechaReferencia = fechaRef,
                TotalMorosos = morosos.Count,
                DeudaTotal = morosos.Sum(m => m.SaldoAdeudado),
                TotalProximosVencimientos = proximos.Count,
                ResumenPorTramo = resumenTramos,
                Morosos = morosos,
                ProximosVencimientos = proximos
            };
        }

        private static string ClasificarTramoMorosidad(bool esVencido, int diasAtraso)
        {
            if (!esVencido)
            {
                return "Pendiente con saldo";
            }

            if (diasAtraso <= 30)
            {
                return "1 a 30 días";
            }

            if (diasAtraso <= 60)
            {
                return "31 a 60 días";
            }

            return "+60 días";
        }

        public FiltrosFinancierosDto ObtenerFiltrosFinancieros()
        {
            if (!Autorizacion.Tiene(_contextoUsuario, CodigosPermiso.ReporteFinancieroVer))
            {
                return new FiltrosFinancierosDto();
            }

            List<string> metodos = _reporteRepositorio.ObtenerMetodosPagoDisponibles() ?? new List<string>();
            List<EmpleadoFiltroConsulta> empleados = _reporteRepositorio.ObtenerEmpleadosParaFiltro() ?? new List<EmpleadoFiltroConsulta>();

            return new FiltrosFinancierosDto
            {
                MetodosPago = metodos,
                Empleados = empleados
                    .Select(e => new OpcionFiltroEmpleadoDto
                    {
                        EmpleadoId = e.EmpleadoId,
                        NombreCompleto = e.NombreCompleto
                    })
                    .ToList()
            };
        }

        public List<OpcionFiltroActividadDto> ObtenerActividadesParaFiltro()
        {
            if (!Autorizacion.Tiene(_contextoUsuario, CodigosPermiso.ReporteOcupacionVer))
            {
                return new List<OpcionFiltroActividadDto>();
            }

            List<ActividadConsulta> actividades = _reporteRepositorio.ObtenerActividades() ?? new List<ActividadConsulta>();

            return actividades
                .OrderBy(a => a.Nombre)
                .ThenBy(a => a.ActividadId)
                .Select(a => new OpcionFiltroActividadDto
                {
                    ActividadId = a.ActividadId,
                    Nombre = a.Nombre
                })
                .ToList();
        }

        private static Dictionary<int, decimal> CalcularSaldosPorCliente(List<SaldoPorTipoMovimientoConsulta> totales)
        {
            Dictionary<int, decimal> saldos = new Dictionary<int, decimal>();

            foreach (SaldoPorTipoMovimientoConsulta item in totales)
            {
                ValidarTipoMovimiento(item.TipoMovimientoNombre);

                if (!saldos.ContainsKey(item.ClienteId))
                {
                    saldos[item.ClienteId] = 0m;
                }

                if (item.TipoMovimientoNombre == NombresTipoMovimiento.Debito)
                {
                    saldos[item.ClienteId] += item.ImporteTotal;
                }
                else if (item.TipoMovimientoNombre == NombresTipoMovimiento.Credito)
                {
                    saldos[item.ClienteId] -= item.ImporteTotal;
                }
            }

            return saldos;
        }

        private static void ValidarComprobanteYMovimiento(MovimientoFinancieroConsulta movimiento)
        {
            ValidarTipoMovimiento(movimiento.TipoMovimientoNombre);

            bool esDebito = movimiento.TipoMovimientoNombre == NombresTipoMovimiento.Debito;
            bool esCredito = movimiento.TipoMovimientoNombre == NombresTipoMovimiento.Credito;

            switch (movimiento.TipoComprobante)
            {
                case TiposComprobanteReporte.NotaVenta:
                    if (!esDebito)
                    {
                        throw new InvalidOperationException(
                            $"Combinación inválida: el comprobante '{movimiento.TipoComprobante}' solo admite movimientos de tipo '{NombresTipoMovimiento.Debito}'.");
                    }
                    break;

                case TiposComprobanteReporte.ReciboPago:
                case TiposComprobanteReporte.NotaCredito:
                    if (!esCredito)
                    {
                        throw new InvalidOperationException(
                            $"Combinación inválida: el comprobante '{movimiento.TipoComprobante}' solo admite movimientos de tipo '{NombresTipoMovimiento.Credito}'.");
                    }
                    break;

                case TiposComprobanteReporte.AjusteCuenta:
                    break;

                default:
                    throw new InvalidOperationException(
                        $"Tipo de comprobante desconocido: '{movimiento.TipoComprobante ?? "(null)"}'.");
            }
        }

        private static void ValidarTipoMovimiento(string tipoMovimientoNombre)
        {
            if (tipoMovimientoNombre != NombresTipoMovimiento.Debito
                && tipoMovimientoNombre != NombresTipoMovimiento.Credito)
            {
                throw new InvalidOperationException(
                    $"Tipo de movimiento desconocido: '{tipoMovimientoNombre ?? "(null)"}'.");
            }
        }

        private static bool CoincideBusquedaCliente(DetalleInscriptoActividadDto detalle, string busqueda)
        {
            if (detalle.Dni.ToString().IndexOf(busqueda, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return true;
            }

            if (!string.IsNullOrEmpty(detalle.Nombre)
                && detalle.Nombre.IndexOf(busqueda, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return true;
            }

            if (!string.IsNullOrEmpty(detalle.Apellido)
                && detalle.Apellido.IndexOf(busqueda, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return true;
            }

            if (!string.IsNullOrEmpty(detalle.NombreCompleto)
                && detalle.NombreCompleto.IndexOf(busqueda, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return true;
            }

            string nombreYApellido = ((detalle.Nombre ?? string.Empty) + " " + (detalle.Apellido ?? string.Empty)).Trim();
            return nombreYApellido.IndexOf(busqueda, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static string FormatearNombreCompleto(string apellido, string nombre)
        {
            string ape = (apellido ?? string.Empty).Trim();
            string nom = (nombre ?? string.Empty).Trim();

            if (ape.Length > 0 && nom.Length > 0)
            {
                return ape + ", " + nom;
            }

            return ape.Length > 0 ? ape : nom;
        }
    }
}
