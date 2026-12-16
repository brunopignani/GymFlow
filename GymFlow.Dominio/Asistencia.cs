using System;

namespace GymFlow.Dominio
{
    public static class ResultadosAsistencia
    {
        public const string Permitido = "PERMITIDO";
        public const string Denegado = "DENEGADO";
    }

    public class Asistencia
    {
        public int Id { get; set; }
        public DateTime FechaHora { get; set; }
        public int DniIngresado { get; set; }
        public int? ClienteId { get; set; }
        public Cliente Cliente { get; set; }
        public string Resultado { get; set; }
        public string Motivo { get; set; }
    }
}
