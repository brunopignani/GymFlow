using System;

namespace GymFlow.Abstracciones
{
    public static class TiposComprobanteReporte
    {
        public const string NotaVenta = "NotaVenta";
        public const string ReciboPago = "ReciboPago";
        public const string NotaCredito = "NotaCredito";
        public const string AjusteCuenta = "AjusteCuenta";
    }

    public class MovimientoFinancieroConsulta
    {
        public DateTime Fecha { get; set; }
        public decimal Importe { get; set; }
        public string TipoMovimientoNombre { get; set; }
        public string TipoComprobante { get; set; }
        public string MetodoPago { get; set; }
        public int? EmpleadoId { get; set; }
    }

    public class ActividadConsulta
    {
        public int ActividadId { get; set; }
        public string Nombre { get; set; }
        public int CapacidadMaxima { get; set; }
    }

    public class InscripcionClienteConsulta
    {
        public int ActividadId { get; set; }
        public int ClienteId { get; set; }
        public int Dni { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
    }

    public class UltimaCuotaClienteConsulta
    {
        public int ClienteId { get; set; }
        public int CuotaClienteId { get; set; }
        public DateTime? FechaVencimiento { get; set; }
    }

    public class SaldoPorTipoMovimientoConsulta
    {
        public int ClienteId { get; set; }
        public string TipoMovimientoNombre { get; set; }
        public decimal ImporteTotal { get; set; }
    }

    public class EmpleadoFiltroConsulta
    {
        public int EmpleadoId { get; set; }
        public string NombreCompleto { get; set; }
    }
}
