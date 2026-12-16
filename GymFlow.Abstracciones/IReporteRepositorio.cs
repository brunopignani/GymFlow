using System;
using System.Collections.Generic;

namespace GymFlow.Abstracciones
{
    public interface IReporteRepositorio
    {
        List<MovimientoFinancieroConsulta> ObtenerMovimientosFinancieros(DateTime desde, DateTime hasta);
        List<ActividadConsulta> ObtenerActividades();
        List<InscripcionClienteConsulta> ObtenerInscripcionesConCliente();
        List<UltimaCuotaClienteConsulta> ObtenerUltimaCuotaPorClientes(IEnumerable<int> clienteIds);
        List<SaldoPorTipoMovimientoConsulta> ObtenerTotalesMovimientosPorClientes(IEnumerable<int> clienteIds);
        List<string> ObtenerMetodosPagoDisponibles();
        List<EmpleadoFiltroConsulta> ObtenerEmpleadosParaFiltro();
        List<AsistenciaConsulta> ObtenerAsistencias(DateTime desde, DateTime hasta);
        List<UltimaAsistenciaClienteConsulta> ObtenerUltimaAsistenciaPorClientes(IEnumerable<int> clienteIds);
        List<ClienteReporteConsulta> ObtenerTodosLosClientes();
    }
}
