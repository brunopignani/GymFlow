using GymFlow.Abstracciones;
using GymFlow.ContextoBD;
using GymFlow.Dominio;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GymFlow.Repositorio
{
    public class AccionRepositorio : IAccionRepositorio
    {
        private readonly GymFlowDbContext _contexto;

        public AccionRepositorio(GymFlowDbContext contexto)
        {
            _contexto = contexto;
        }

        public List<Accion> GetAllAccionesConFormularioYModulo()
        {
            return _contexto.Acciones
                .Include(a => a.Formulario).ThenInclude(f => f.Modulo)
                .OrderBy(a => a.Codigo)
                .ToList();
        }

        public Accion GetAccionByCodigo(string codigo)
        {
            return _contexto.Acciones.FirstOrDefault(a => a.Codigo == codigo);
        }

        public bool AddModulo(Modulo modulo)
        {
            _contexto.Modulos.Add(modulo);
            return _contexto.SaveChanges() > 0;
        }

        public bool AddFormulario(Formulario formulario)
        {
            _contexto.Formularios.Add(formulario);
            return _contexto.SaveChanges() > 0;
        }

        public bool UpdateFormulario(Formulario formulario)
        {
            _contexto.Formularios.Update(formulario);
            return _contexto.SaveChanges() > 0;
        }

        public bool AddAccion(Accion accion)
        {
            _contexto.Acciones.Add(accion);
            return _contexto.SaveChanges() > 0;
        }

        public List<Modulo> GetAllModulosConFormulariosYAcciones()
        {
            return _contexto.Modulos
                .Include(m => m.Formularios).ThenInclude(f => f.Acciones)
                .AsSplitQuery()
                .OrderBy(m => m.Nombre)
                .ToList();
        }

        public int EliminarAccionesObsoletas(ISet<string> codigosVigentes)
        {
            HashSet<string> vigentes = new HashSet<string>(
                codigosVigentes ?? Enumerable.Empty<string>(),
                StringComparer.OrdinalIgnoreCase);

            List<Accion> obsoletas = _contexto.Acciones
                .ToList()
                .Where(a => !vigentes.Contains(a.Codigo))
                .ToList();

            if (obsoletas.Count > 0)
            {
                HashSet<int> idsObsoletos = new HashSet<int>(obsoletas.Select(a => a.Id));

                List<Grupo> grupos = _contexto.Grupos
                    .Include(g => g.Acciones)
                    .ToList();

                foreach (Grupo grupo in grupos)
                {
                    List<Accion> aQuitar = grupo.Acciones.Where(a => idsObsoletos.Contains(a.Id)).ToList();
                    foreach (Accion accion in aQuitar)
                    {
                        grupo.Acciones.Remove(accion);
                    }
                }

                List<Usuario> usuarios = _contexto.Usuarios
                    .Include(u => u.AccionesDirectas)
                    .ToList();

                foreach (Usuario usuario in usuarios)
                {
                    List<Accion> aQuitar = usuario.AccionesDirectas.Where(a => idsObsoletos.Contains(a.Id)).ToList();
                    foreach (Accion accion in aQuitar)
                    {
                        usuario.AccionesDirectas.Remove(accion);
                    }
                }

                _contexto.SaveChanges();

                _contexto.Acciones.RemoveRange(obsoletas);
                _contexto.SaveChanges();
            }

            List<Formulario> formulariosVacios = _contexto.Formularios
                .Include(f => f.Acciones)
                .ToList()
                .Where(f => f.Acciones.Count == 0)
                .ToList();

            if (formulariosVacios.Count > 0)
            {
                _contexto.Formularios.RemoveRange(formulariosVacios);
                _contexto.SaveChanges();
            }

            return obsoletas.Count;
        }

        public int EliminarModulosVacios()
        {
            List<Modulo> vacios = _contexto.Modulos
                .Include(m => m.Formularios)
                .ToList()
                .Where(m => m.Formularios.Count == 0)
                .ToList();

            if (vacios.Count > 0)
            {
                _contexto.Modulos.RemoveRange(vacios);
                _contexto.SaveChanges();
            }

            return vacios.Count;
        }
    }
}
