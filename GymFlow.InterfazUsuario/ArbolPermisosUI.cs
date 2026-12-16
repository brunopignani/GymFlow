using GymFlow.Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace GymFlow.InterfazUsuario
{
    internal static class ArbolPermisosUI
    {
        public static void CargarDesdeModulos(TreeView arbol, IEnumerable<Modulo> modulos)
        {
            arbol.BeginUpdate();
            try
            {
                arbol.Nodes.Clear();

                if (modulos == null)
                {
                    return;
                }

                foreach (Modulo modulo in modulos.OrderBy(m => m.Nombre))
                {
                    TreeNode nodoModulo = new TreeNode(modulo.Nombre);

                    foreach (Formulario formulario in modulo.Formularios.OrderBy(f => f.Nombre))
                    {
                        TreeNode nodoFormulario = new TreeNode(formulario.Nombre);

                        foreach (Accion accion in formulario.Acciones.OrderBy(a => a.Nombre))
                        {
                            TreeNode nodoAccion = new TreeNode(accion.Nombre)
                            {
                                Tag = accion.Id
                            };
                            nodoFormulario.Nodes.Add(nodoAccion);
                        }

                        if (nodoFormulario.Nodes.Count > 0)
                        {
                            nodoModulo.Nodes.Add(nodoFormulario);
                        }
                    }

                    if (nodoModulo.Nodes.Count > 0)
                    {
                        arbol.Nodes.Add(nodoModulo);
                    }
                }

                arbol.ExpandAll();
            }
            finally
            {
                arbol.EndUpdate();
            }
        }

        public static void CargarDesdeAcciones(TreeView arbol, IEnumerable<Accion> acciones)
        {
            arbol.BeginUpdate();
            try
            {
                arbol.Nodes.Clear();

                if (acciones == null)
                {
                    return;
                }

                var porModulo = acciones
                    .GroupBy(a => a.Formulario?.Modulo?.Nombre ?? "General", StringComparer.OrdinalIgnoreCase)
                    .OrderBy(g => g.Key);

                foreach (var grupoModulo in porModulo)
                {
                    TreeNode nodoModulo = new TreeNode(grupoModulo.Key);

                    var porFormulario = grupoModulo
                        .GroupBy(a => a.Formulario?.Nombre ?? "General", StringComparer.OrdinalIgnoreCase)
                        .OrderBy(g => g.Key);

                    foreach (var grupoFormulario in porFormulario)
                    {
                        TreeNode nodoFormulario = new TreeNode(grupoFormulario.Key);

                        foreach (Accion accion in grupoFormulario.OrderBy(a => a.Nombre))
                        {
                            TreeNode nodoAccion = new TreeNode(accion.Nombre)
                            {
                                Tag = accion.Id
                            };
                            nodoFormulario.Nodes.Add(nodoAccion);
                        }

                        if (nodoFormulario.Nodes.Count > 0)
                        {
                            nodoModulo.Nodes.Add(nodoFormulario);
                        }
                    }

                    if (nodoModulo.Nodes.Count > 0)
                    {
                        arbol.Nodes.Add(nodoModulo);
                    }
                }

                arbol.ExpandAll();
            }
            finally
            {
                arbol.EndUpdate();
            }
        }

        public static void MarcarAcciones(TreeView arbol, ISet<int> accionIds, ref bool actualizando)
        {
            actualizando = true;
            try
            {
                foreach (TreeNode nodoModulo in arbol.Nodes)
                {
                    bool todosFormulariosMarcados = nodoModulo.Nodes.Count > 0;

                    foreach (TreeNode nodoFormulario in nodoModulo.Nodes)
                    {
                        bool todasAccionesMarcadas = nodoFormulario.Nodes.Count > 0;

                        foreach (TreeNode nodoAccion in nodoFormulario.Nodes)
                        {
                            bool marcada = nodoAccion.Tag is int id && accionIds != null && accionIds.Contains(id);
                            nodoAccion.Checked = marcada;
                            if (!marcada)
                            {
                                todasAccionesMarcadas = false;
                            }
                        }

                        nodoFormulario.Checked = todasAccionesMarcadas;
                        if (!todasAccionesMarcadas)
                        {
                            todosFormulariosMarcados = false;
                        }
                    }

                    nodoModulo.Checked = todosFormulariosMarcados;
                }
            }
            finally
            {
                actualizando = false;
            }
        }

        public static void LimpiarChecks(TreeView arbol, ref bool actualizando)
        {
            MarcarAcciones(arbol, null, ref actualizando);
        }

        public static List<int> ObtenerAccionesMarcadas(TreeView arbol)
        {
            List<int> ids = new List<int>();

            foreach (TreeNode nodoModulo in arbol.Nodes)
            {
                foreach (TreeNode nodoFormulario in nodoModulo.Nodes)
                {
                    foreach (TreeNode nodoAccion in nodoFormulario.Nodes)
                    {
                        if (nodoAccion.Checked && nodoAccion.Tag is int id)
                        {
                            ids.Add(id);
                        }
                    }
                }
            }

            return ids;
        }

        public static void ManejarAfterCheck(TreeNode nodo, ref bool actualizando)
        {
            if (actualizando || nodo == null)
            {
                return;
            }

            actualizando = true;
            try
            {
                PropagarHaciaAbajo(nodo, nodo.Checked);
                ActualizarPadres(nodo.Parent);
            }
            finally
            {
                actualizando = false;
            }
        }

        private static void PropagarHaciaAbajo(TreeNode nodo, bool estado)
        {
            foreach (TreeNode hijo in nodo.Nodes)
            {
                hijo.Checked = estado;
                PropagarHaciaAbajo(hijo, estado);
            }
        }

        private static void ActualizarPadres(TreeNode padre)
        {
            while (padre != null)
            {
                bool todosMarcados = padre.Nodes.Count > 0;
                foreach (TreeNode hijo in padre.Nodes)
                {
                    if (!hijo.Checked)
                    {
                        todosMarcados = false;
                        break;
                    }
                }

                padre.Checked = todosMarcados;
                padre = padre.Parent;
            }
        }
    }
}
