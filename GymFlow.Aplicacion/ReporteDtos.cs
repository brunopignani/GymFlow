using System;
using System.Collections.Generic;

namespace GymFlow.Aplicacion
{
    public class FiltroReporteFinanciero
    {
        public DateTime Desde { get; set; }
        public DateTime Hasta { get; set; }
        public string MetodoPago { get; set; }
        public int? EmpleadoId { get; set; }
    }

    public class OpcionFiltroEmpleadoDto
    {
        public int EmpleadoId { get; set; }
        public string NombreCompleto { get; set; }
    }

    public class FiltrosFinancierosDto
    {
        public List<string> MetodosPago { get; set; } = new List<string>();
        public List<OpcionFiltroEmpleadoDto> Empleados { get; set; } = new List<OpcionFiltroEmpleadoDto>();
    }

    public class OpcionFiltroActividadDto
    {
        public int ActividadId { get; set; }
        public string Nombre { get; set; }
    }

    public class EvolucionMensualFinancieraDto
    {
        public int Anio { get; set; }
        public int Mes { get; set; }
        public string Periodo => $"{Anio:D4}-{Mes:D2}";
        public decimal FacturadoBruto { get; set; }
        public decimal NotasCredito { get; set; }
        public decimal FacturadoNeto { get; set; }
        public decimal Recaudado { get; set; }
        public decimal AjustesDebito { get; set; }
        public decimal AjustesCredito { get; set; }
    }

    public class RecaudacionPorMetodoPagoDto
    {
        public string MetodoPago { get; set; }
        public int CantidadRecibos { get; set; }
        public decimal ImporteTotal { get; set; }
        public decimal? PorcentajeParticipacion { get; set; }
    }

    public class ReporteFinancieroDto
    {
        public DateTime Desde { get; set; }
        public DateTime Hasta { get; set; }
        public string MetodoPagoFiltro { get; set; }
        public int? EmpleadoIdFiltro { get; set; }
        public decimal FacturadoBruto { get; set; }
        public decimal NotasCredito { get; set; }
        public decimal FacturadoNeto { get; set; }
        public decimal Recaudado { get; set; }
        public decimal AjustesDebito { get; set; }
        public decimal AjustesCredito { get; set; }
        public decimal? RelacionRecaudacionFacturacion { get; set; }
        public decimal SubtotalRecaudadoMetodosPago { get; set; }
        public List<EvolucionMensualFinancieraDto> EvolucionMensual { get; set; } = new List<EvolucionMensualFinancieraDto>();
        public List<RecaudacionPorMetodoPagoDto> RecaudacionPorMetodoPago { get; set; } = new List<RecaudacionPorMetodoPagoDto>();
    }

    public class FiltroReporteOcupacion
    {
        public int? ActividadId { get; set; }
        public string EstadoCuota { get; set; }
        public bool SoloConMorosos { get; set; }
        public bool SoloConCuposDisponibles { get; set; }
        public string BusquedaCliente { get; set; }
    }

    public class DetalleInscriptoActividadDto
    {
        public int ActividadId { get; set; }
        public string ActividadNombre { get; set; }
        public int ClienteId { get; set; }
        public int Dni { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string NombreCompleto { get; set; }
        public string EstadoCuota { get; set; }
        public DateTime? FechaVencimiento { get; set; }
        public decimal SaldoCuentaCorriente { get; set; }
        public decimal Deuda { get; set; }
    }

    public class OcupacionActividadDto
    {
        public int ActividadId { get; set; }
        public string Nombre { get; set; }
        public int CapacidadMaxima { get; set; }
        public int InscriptosTotales { get; set; }
        public int CuposDisponibles { get; set; }
        public decimal? PorcentajeOcupacion { get; set; }
        public int Activos { get; set; }
        public int Morosos { get; set; }
        public int Otros { get; set; }
        public decimal? PorcentajeMorosidad { get; set; }
        public decimal DeudaReferencialMorosos { get; set; }
        public List<DetalleInscriptoActividadDto> Inscriptos { get; set; } = new List<DetalleInscriptoActividadDto>();
    }

    public class ReporteOcupacionMorosidadDto
    {
        public DateTime FechaReferencia { get; set; }
        public int TotalActividades { get; set; }
        public int CapacidadTotal { get; set; }
        public int TotalInscripciones { get; set; }
        public int CuposDisponiblesTotales { get; set; }
        public decimal? PorcentajeOcupacionGlobal { get; set; }
        public int ClientesUnicosInscriptos { get; set; }
        public int ClientesUnicosActivos { get; set; }
        public int ClientesUnicosMorosos { get; set; }
        public int ClientesUnicosOtros { get; set; }
        public decimal? PorcentajeMorosidadGlobal { get; set; }
        public decimal DeudaGlobalMorososInscriptos { get; set; }
        public List<OcupacionActividadDto> Actividades { get; set; } = new List<OcupacionActividadDto>();
        public List<DetalleInscriptoActividadDto> DetalleInscriptos { get; set; } = new List<DetalleInscriptoActividadDto>();
    }

    public class FiltroReporteOcupacionAsistencias
    {
        public DateTime Desde { get; set; } = DateTime.Today.AddDays(-30);
        public DateTime Hasta { get; set; } = DateTime.Today;
        public int DiasRiesgoAbandono { get; set; } = 15;
        public int? ActividadId { get; set; }
        public bool SoloConCuposDisponibles { get; set; }
    }

    public class AsistenciasPorDiaDto
    {
        public DateTime Fecha { get; set; }
        public int Total { get; set; }
        public int Permitidos { get; set; }
        public int Denegados { get; set; }
    }

    public class AsistenciasPorFranjaDto
    {
        public string Franja { get; set; }
        public int Total { get; set; }
        public int Permitidos { get; set; }
        public int Denegados { get; set; }
    }

    public class AccesoDenegadoDto
    {
        public DateTime FechaHora { get; set; }
        public int DniIngresado { get; set; }
        public string NombreSocio { get; set; }
        public string Motivo { get; set; }
    }

    public class SocioRiesgoAbandonoDto
    {
        public int ClienteId { get; set; }
        public int Dni { get; set; }
        public string NombreCompleto { get; set; }
        public string Telefono { get; set; }
        public DateTime? UltimaAsistencia { get; set; }
        public int? DiasSinAsistir { get; set; }
        public DateTime? FechaVencimientoCuota { get; set; }
    }

    public class ReporteOcupacionAsistenciasDto
    {
        public DateTime Desde { get; set; }
        public DateTime Hasta { get; set; }
        public DateTime FechaReferencia { get; set; }
        public int DiasRiesgoAbandono { get; set; }

        public int TotalActividades { get; set; }
        public int CapacidadTotal { get; set; }
        public int TotalInscripciones { get; set; }
        public int CuposDisponiblesTotales { get; set; }
        public decimal? PorcentajeOcupacionGlobal { get; set; }

        public int TotalAsistencias { get; set; }
        public int TotalPermitidos { get; set; }
        public int TotalDenegados { get; set; }
        public int TotalSociosActivos { get; set; }
        public int TotalEnRiesgoAbandono { get; set; }

        public List<OcupacionActividadDto> Actividades { get; set; } = new List<OcupacionActividadDto>();
        public List<AsistenciasPorDiaDto> AsistenciasPorDia { get; set; } = new List<AsistenciasPorDiaDto>();
        public List<AsistenciasPorFranjaDto> AsistenciasPorFranja { get; set; } = new List<AsistenciasPorFranjaDto>();
        public List<AccesoDenegadoDto> AccesosDenegados { get; set; } = new List<AccesoDenegadoDto>();
        public List<SocioRiesgoAbandonoDto> SociosEnRiesgo { get; set; } = new List<SocioRiesgoAbandonoDto>();
    }

    public class TramoMorosidadDto
    {
        public string Tramo { get; set; }
        public int CantidadClientes { get; set; }
        public decimal DeudaTotal { get; set; }
    }

    public class MorosoDetalleDto
    {
        public int ClienteId { get; set; }
        public int Dni { get; set; }
        public string NombreCompleto { get; set; }
        public string Telefono { get; set; }
        public string EstadoCuota { get; set; }
        public DateTime? FechaVencimiento { get; set; }
        public int DiasAtraso { get; set; }
        public string Tramo { get; set; }
        public decimal SaldoAdeudado { get; set; }
        public bool TieneInscripciones { get; set; }
    }

    public class ProximoVencimientoDto
    {
        public int ClienteId { get; set; }
        public int Dni { get; set; }
        public string NombreCompleto { get; set; }
        public string Telefono { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public int DiasRestantes { get; set; }
        public decimal SaldoActual { get; set; }
    }

    public class ReporteMorosidadYVencimientosDto
    {
        public DateTime FechaReferencia { get; set; }
        public int TotalMorosos { get; set; }
        public decimal DeudaTotal { get; set; }
        public int TotalProximosVencimientos { get; set; }
        public List<TramoMorosidadDto> ResumenPorTramo { get; set; } = new List<TramoMorosidadDto>();
        public List<MorosoDetalleDto> Morosos { get; set; } = new List<MorosoDetalleDto>();
        public List<ProximoVencimientoDto> ProximosVencimientos { get; set; } = new List<ProximoVencimientoDto>();
    }
}
