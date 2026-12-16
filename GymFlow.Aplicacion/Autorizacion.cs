using GymFlow.Abstracciones;
using System.Linq;

namespace GymFlow.Aplicacion
{
    internal static class Autorizacion
    {
        public static bool Tiene(IContextoUsuarioActual contexto, string codigoPermiso)
        {
            return contexto != null
                && contexto.EstaAutenticado
                && contexto.TienePermiso(codigoPermiso);
        }

        public static bool TieneAlguno(IContextoUsuarioActual contexto, params string[] codigos)
        {
            if (contexto == null || !contexto.EstaAutenticado || codigos == null || codigos.Length == 0)
            {
                return false;
            }

            return codigos.Any(c => !string.IsNullOrWhiteSpace(c) && contexto.TienePermiso(c));
        }
    }
}
