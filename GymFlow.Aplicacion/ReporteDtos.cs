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
}
