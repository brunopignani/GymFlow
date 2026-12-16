using GymFlow.Abstracciones;
using GymFlow.Dominio;
using System;
using System.IO;

namespace GymFlow.Aplicacion
{
    public class RespaldoServicio
    {
        private readonly IRespaldoRepositorio _respaldoRepositorio;
        private readonly IContextoUsuarioActual _contextoUsuario;

        public RespaldoServicio(
            IRespaldoRepositorio respaldoRepositorio,
            IContextoUsuarioActual contextoUsuario)
        {
            _respaldoRepositorio = respaldoRepositorio ?? throw new ArgumentNullException(nameof(respaldoRepositorio));
            _contextoUsuario = contextoUsuario;
        }

        public string ObtenerNombreBaseActual()
        {
            ValidarAlgunPermiso(CodigosPermiso.RespaldoGenerar, CodigosPermiso.RespaldoRestaurar);
            return _respaldoRepositorio.ObtenerNombreBaseActual();
        }

        public string ObtenerRutaPorDefecto()
        {
            ValidarAlgunPermiso(CodigosPermiso.RespaldoGenerar, CodigosPermiso.RespaldoRestaurar);
            return _respaldoRepositorio.ObtenerRutaPorDefecto();
        }

        public void GenerarRespaldo(string rutaArchivo)
        {
            ValidarPermiso(CodigosPermiso.RespaldoGenerar, "No posee permisos para generar resguardos de la base de datos.");
            ValidarRutaBak(rutaArchivo);

            _respaldoRepositorio.GenerarRespaldo(rutaArchivo);
        }

        public void RestaurarRespaldo(string rutaArchivo)
        {
            ValidarPermiso(CodigosPermiso.RespaldoRestaurar, "No posee permisos para restaurar la base de datos.");
            ValidarRutaBak(rutaArchivo);

            if (!File.Exists(rutaArchivo))
            {
                throw new FileNotFoundException("El archivo de resguardo especificado no existe.", rutaArchivo);
            }

            _respaldoRepositorio.RestaurarRespaldo(rutaArchivo);
        }

        private void ValidarPermiso(string codigoPermiso, string mensaje)
        {
            if (!Autorizacion.Tiene(_contextoUsuario, codigoPermiso))
            {
                throw new UnauthorizedAccessException(mensaje);
            }
        }

        private void ValidarAlgunPermiso(params string[] codigos)
        {
            if (!Autorizacion.TieneAlguno(_contextoUsuario, codigos))
            {
                throw new UnauthorizedAccessException("No posee permisos para gestionar resguardos y restauraciones de la base de datos.");
            }
        }

        private static void ValidarRutaBak(string rutaArchivo)
        {
            if (string.IsNullOrWhiteSpace(rutaArchivo))
            {
                throw new ArgumentException("Debe especificar una ruta de archivo válida.", nameof(rutaArchivo));
            }

            string extension = Path.GetExtension(rutaArchivo);
            if (!string.Equals(extension, ".bak", StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException("El archivo de resguardo debe tener extensión .bak.", nameof(rutaArchivo));
            }
        }
    }
}
