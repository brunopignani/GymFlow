using GymFlow.Dominio;
using System;
using System.Collections.Generic;

namespace GymFlow.Abstracciones
{
    public interface IAsistenciaRepositorio
    {
        bool Add(Asistencia asistencia);
        List<Asistencia> GetByRango(DateTime desde, DateTime hasta);
    }
}
