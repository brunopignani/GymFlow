using GymFlow.Abstracciones;
using GymFlow.ContextoBD;
using GymFlow.Dominio;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GymFlow.Repositorio
{
    public class AsistenciaRepositorio : IAsistenciaRepositorio
    {
        private readonly GymFlowDbContext _contexto;

        public AsistenciaRepositorio(GymFlowDbContext contexto)
        {
            _contexto = contexto;
        }

        public bool Add(Asistencia asistencia)
        {
            _contexto.Asistencias.Add(asistencia);
            return _contexto.SaveChanges() > 0;
        }

        public List<Asistencia> GetByRango(DateTime desde, DateTime hasta)
        {
            DateTime inicio = desde.Date;
            DateTime finExclusivo = hasta.Date.AddDays(1);

            return _contexto.Asistencias
                .AsNoTracking()
                .Include(a => a.Cliente)
                .Where(a => a.FechaHora >= inicio && a.FechaHora < finExclusivo)
                .OrderByDescending(a => a.FechaHora)
                .ToList();
        }
    }
}
