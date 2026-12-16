using GymFlow.Abstracciones;
using GymFlow.ContextoBD;
using GymFlow.Dominio;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GymFlow.Repositorio
{
    public class ReporteRepositorio : IReporteRepositorio
    {
        private readonly GymFlowDbContext _contexto;

        public ReporteRepositorio(GymFlowDbContext contexto)
        {
            _contexto = contexto;
        }

        public List<MovimientoFinancieroConsulta> ObtenerMovimientosFinancieros(DateTime desde, DateTime hasta)
        {
            DateTime inicio = desde.Date;
            DateTime finExclusivo = hasta.Date.AddDays(1);

            return _contexto.Movimientos
                .AsNoTracking()
                .Where(m => m.Fecha >= inicio && m.Fecha < finExclusivo)
                .Select(m => new MovimientoFinancieroConsulta
                {
                    Fecha = m.Fecha,
                    Importe = m.Importe,
                    TipoMovimientoNombre = m.TipoMovimiento.Nombre,
                    TipoComprobante = m.Comprobante is NotaVenta ? TiposComprobanteReporte.NotaVenta
                        : m.Comprobante is ReciboPago ? TiposComprobanteReporte.ReciboPago
                        : m.Comprobante is NotaCredito ? TiposComprobanteReporte.NotaCredito
                        : m.Comprobante is AjusteCuenta ? TiposComprobanteReporte.AjusteCuenta
                        : string.Empty,
                    MetodoPago = m.Comprobante is ReciboPago ? ((ReciboPago)m.Comprobante).MetodoPago : null,
                    EmpleadoId = m.Comprobante is ReciboPago
                        ? (int?)((ReciboPago)m.Comprobante).EmpleadoId
                        : (m.Comprobante is AjusteCuenta ? (int?)((AjusteCuenta)m.Comprobante).EmpleadoId : null)
                })
                .ToList();
        }

        public List<ActividadConsulta> ObtenerActividades()
        {
            return _contexto.Actividades
                .AsNoTracking()
                .OrderBy(a => a.Nombre)
                .ThenBy(a => a.Id)
                .Select(a => new ActividadConsulta
                {
                    ActividadId = a.Id,
                    Nombre = a.Nombre,
                    CapacidadMaxima = a.CapacidadMaxima
                })
                .ToList();
        }

        public List<InscripcionClienteConsulta> ObtenerInscripcionesConCliente()
        {
            return _contexto.Inscripciones
                .AsNoTracking()
                .Select(i => new InscripcionClienteConsulta
                {
                    ActividadId = i.ActividadId,
                    ClienteId = i.ClienteId,
                    Dni = i.Cliente.Dni,
                    Nombre = i.Cliente.Nombre,
                    Apellido = i.Cliente.Apellido
                })
                .ToList();
        }

        public List<UltimaCuotaClienteConsulta> ObtenerUltimaCuotaPorClientes(IEnumerable<int> clienteIds)
        {
            List<int> ids = clienteIds == null
                ? new List<int>()
                : clienteIds.Distinct().ToList();

            if (ids.Count == 0)
            {
                return new List<UltimaCuotaClienteConsulta>();
            }

            return _contexto.CuotasCliente
                .AsNoTracking()
                .Where(cc => ids.Contains(cc.ClienteId))
                .GroupBy(cc => cc.ClienteId)
                .Select(g => g
                    .OrderByDescending(cc => cc.Id)
                    .Select(cc => new UltimaCuotaClienteConsulta
                    {
                        ClienteId = cc.ClienteId,
                        CuotaClienteId = cc.Id,
                        FechaVencimiento = cc.FechaVencimiento
                    })
                    .First())
                .ToList();
        }

        public List<SaldoPorTipoMovimientoConsulta> ObtenerTotalesMovimientosPorClientes(IEnumerable<int> clienteIds)
        {
            List<int> ids = clienteIds == null
                ? new List<int>()
                : clienteIds.Distinct().ToList();

            if (ids.Count == 0)
            {
                return new List<SaldoPorTipoMovimientoConsulta>();
            }

            return (from m in _contexto.Movimientos.AsNoTracking()
                    join cc in _contexto.CuentasCorriente.AsNoTracking()
                        on m.CuentaCorrienteId equals cc.Id
                    where ids.Contains(cc.ClienteId)
                    group m by new { cc.ClienteId, TipoMovimientoNombre = m.TipoMovimiento.Nombre } into g
                    select new SaldoPorTipoMovimientoConsulta
                    {
                        ClienteId = g.Key.ClienteId,
                        TipoMovimientoNombre = g.Key.TipoMovimientoNombre,
                        ImporteTotal = g.Sum(x => x.Importe)
                    })
                    .ToList();
        }

        public List<string> ObtenerMetodosPagoDisponibles()
        {
            return _contexto.RecibosPago
                .AsNoTracking()
                .Where(r => r.MetodoPago != null && r.MetodoPago != string.Empty)
                .Select(r => r.MetodoPago)
                .Distinct()
                .OrderBy(m => m)
                .ToList();
        }

        public List<EmpleadoFiltroConsulta> ObtenerEmpleadosParaFiltro()
        {
            return _contexto.Empleados
                .AsNoTracking()
                .OrderBy(e => e.Apellido)
                .ThenBy(e => e.Nombre)
                .ThenBy(e => e.Id)
                .Select(e => new { e.Id, e.Nombre, e.Apellido })
                .ToList()
                .Select(e => new EmpleadoFiltroConsulta
                {
                    EmpleadoId = e.Id,
                    NombreCompleto = FormatearNombreCompleto(e.Apellido, e.Nombre)
                })
                .ToList();
        }

        public List<AsistenciaConsulta> ObtenerAsistencias(DateTime desde, DateTime hasta)
        {
            DateTime inicio = desde.Date;
            DateTime finExclusivo = hasta.Date.AddDays(1);

            return _contexto.Asistencias
                .AsNoTracking()
                .Where(a => a.FechaHora >= inicio && a.FechaHora < finExclusivo)
                .OrderByDescending(a => a.FechaHora)
                .Select(a => new AsistenciaConsulta
                {
                    FechaHora = a.FechaHora,
                    DniIngresado = a.DniIngresado,
                    ClienteId = a.ClienteId,
                    NombreCliente = a.Cliente != null ? a.Cliente.Nombre : null,
                    ApellidoCliente = a.Cliente != null ? a.Cliente.Apellido : null,
                    Resultado = a.Resultado,
                    Motivo = a.Motivo
                })
                .ToList();
        }

        public List<UltimaAsistenciaClienteConsulta> ObtenerUltimaAsistenciaPorClientes(IEnumerable<int> clienteIds)
        {
            List<int> ids = clienteIds == null
                ? new List<int>()
                : clienteIds.Distinct().ToList();

            if (ids.Count == 0)
            {
                return new List<UltimaAsistenciaClienteConsulta>();
            }

            return _contexto.Asistencias
                .AsNoTracking()
                .Where(a => a.ClienteId.HasValue
                    && ids.Contains(a.ClienteId.Value)
                    && a.Resultado == ResultadosAsistencia.Permitido)
                .GroupBy(a => a.ClienteId.Value)
                .Select(g => new UltimaAsistenciaClienteConsulta
                {
                    ClienteId = g.Key,
                    UltimaFechaHora = g.Max(x => x.FechaHora)
                })
                .ToList();
        }

        public List<ClienteReporteConsulta> ObtenerTodosLosClientes()
        {
            return _contexto.Clientes
                .AsNoTracking()
                .OrderBy(c => c.Apellido)
                .ThenBy(c => c.Nombre)
                .ThenBy(c => c.Dni)
                .Select(c => new ClienteReporteConsulta
                {
                    ClienteId = c.Id,
                    Dni = c.Dni,
                    Nombre = c.Nombre,
                    Apellido = c.Apellido,
                    Telefono = c.Telefono
                })
                .ToList();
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
