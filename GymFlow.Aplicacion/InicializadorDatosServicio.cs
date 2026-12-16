using GymFlow.Abstracciones;
using GymFlow.Dominio;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GymFlow.Aplicacion
{
    public class InicializadorDatosServicio
    {
        public const decimal PrecioInicialCuotaMensual = 15000m;

        private readonly ITipoMovimientoRepositorio _tipoMovimientoRepositorio;
        private readonly ICuotaRepositorio _cuotaRepositorio;
        private readonly IAccionRepositorio _accionRepositorio;
        private readonly IGrupoRepositorio _grupoRepositorio;
        private readonly ITransaccionBD _transaccion;

        private static readonly (string Modulo, (string Formulario, string Codigo, string NombreAccion)[] Acciones)[] CatalogoSeguridad =
        {
            (
                "Gestión",
                new[]
                {
                    ("Autoingreso", CodigosPermiso.AutoingresoUsar, "Validar autoingreso"),
                    ("Inscripción a actividades", CodigosPermiso.InscripcionesVer, "Consultar inscripciones"),
                    ("Inscripción a actividades", CodigosPermiso.InscripcionesAlta, "Inscribir cliente"),
                    ("Inscripción a actividades", CodigosPermiso.InscripcionesBaja, "Desinscribir cliente"),
                    ("Gestionar clientes", CodigosPermiso.ClientesVer, "Consultar clientes"),
                    ("Gestionar clientes", CodigosPermiso.ClientesAlta, "Alta de cliente"),
                    ("Gestionar clientes", CodigosPermiso.ClientesModificar, "Modificar cliente"),
                    ("Gestionar clientes", CodigosPermiso.ClientesBaja, "Baja de cliente"),
                    ("Gestionar actividades", CodigosPermiso.ActividadesVer, "Consultar actividades"),
                    ("Gestionar actividades", CodigosPermiso.ActividadesAlta, "Alta de actividad"),
                    ("Gestionar actividades", CodigosPermiso.ActividadesModificar, "Modificar actividad"),
                    ("Gestionar actividades", CodigosPermiso.ActividadesBaja, "Baja de actividad")
                }
            ),
            (
                "Finanzas",
                new[]
                {
                    ("Registrar cobro", CodigosPermiso.CobroRegistrar, "Registrar cobros"),
                    ("Cuenta corriente", CodigosPermiso.CuentaCorrienteVer, "Consultar cuenta corriente"),
                    ("Nota de crédito", CodigosPermiso.NotaCreditoEmitir, "Emitir notas de crédito"),
                    ("Ajuste de cuenta", CodigosPermiso.AjusteCuentaRegistrar, "Registrar ajustes de cuenta"),
                    ("Débito mensual", CodigosPermiso.DebitoMensualEmitir, "Emitir débitos mensuales"),
                    ("Baja por morosidad", CodigosPermiso.MorososBaja, "Dar de baja inscripciones por morosidad"),
                    ("Precio de cuota mensual", CodigosPermiso.CuotaVer, "Consultar precio de cuota mensual"),
                    ("Precio de cuota mensual", CodigosPermiso.CuotaEditarPrecio, "Editar precio de cuota mensual")
                }
            ),
            (
                "Reportes",
                new[]
                {
                    ("Reporte de ocupación y asistencias", CodigosPermiso.ReporteOcupacionVer, "Consultar reporte de ocupación y asistencias"),
                    ("Reporte de ocupación y asistencias", CodigosPermiso.ReporteOcupacionExportar, "Exportar reporte de ocupación y asistencias"),
                    ("Reporte financiero", CodigosPermiso.ReporteFinancieroVer, "Consultar reporte financiero"),
                    ("Reporte financiero", CodigosPermiso.ReporteFinancieroExportar, "Exportar reporte financiero")
                }
            ),
            (
                "Seguridad",
                new[]
                {
                    ("Gestionar usuarios", CodigosPermiso.UsuariosVer, "Consultar usuarios"),
                    ("Gestionar usuarios", CodigosPermiso.UsuariosAlta, "Alta de usuario"),
                    ("Gestionar usuarios", CodigosPermiso.UsuariosModificar, "Modificar usuario"),
                    ("Gestionar usuarios", CodigosPermiso.UsuariosBaja, "Baja de usuario"),
                    ("Gestionar usuarios", CodigosPermiso.UsuariosReactivar, "Reactivar usuario"),
                    ("Gestionar usuarios", CodigosPermiso.UsuariosResetearClave, "Resetear clave de usuario"),
                    ("Gestionar usuarios", CodigosPermiso.UsuariosAsignarPermisos, "Asignar permisos a usuario"),
                    ("Gestionar grupos", CodigosPermiso.GruposVer, "Consultar grupos"),
                    ("Gestionar grupos", CodigosPermiso.GruposAlta, "Alta de grupo"),
                    ("Gestionar grupos", CodigosPermiso.GruposModificar, "Modificar grupo"),
                    ("Gestionar grupos", CodigosPermiso.GruposCambiarEstado, "Activar / desactivar grupo"),
                    ("Gestionar grupos", CodigosPermiso.GruposEliminar, "Eliminar grupo"),
                    ("Gestionar grupos", CodigosPermiso.GruposAsignarPermisos, "Asignar permisos y subgrupos"),
                    ("Auditoría", CodigosPermiso.AuditoriaSesionesVer, "Consultar auditoría de sesiones"),
                    ("Auditoría", CodigosPermiso.AuditoriaClientesVer, "Consultar auditoría de clientes"),
                    ("Resguardo y restauración", CodigosPermiso.RespaldoGenerar, "Generar resguardo de base de datos"),
                    ("Resguardo y restauración", CodigosPermiso.RespaldoRestaurar, "Restaurar base de datos")
                }
            )
        };

        private static readonly string[] PermisosRecepcionista =
        {
            CodigosPermiso.InscripcionesVer,
            CodigosPermiso.InscripcionesAlta,
            CodigosPermiso.InscripcionesBaja,
            CodigosPermiso.AutoingresoUsar,
            CodigosPermiso.ClientesVer,
            CodigosPermiso.ClientesAlta,
            CodigosPermiso.ClientesModificar,
            CodigosPermiso.ClientesBaja,
            CodigosPermiso.ActividadesVer,
            CodigosPermiso.ActividadesAlta,
            CodigosPermiso.ActividadesModificar,
            CodigosPermiso.ActividadesBaja,
            CodigosPermiso.CuotaVer,
            CodigosPermiso.CobroRegistrar,
            CodigosPermiso.CuentaCorrienteVer,
            CodigosPermiso.DebitoMensualEmitir,
            CodigosPermiso.MorososBaja
        };

        public InicializadorDatosServicio(
            ITipoMovimientoRepositorio tipoMovimientoRepositorio,
            ICuotaRepositorio cuotaRepositorio,
            IAccionRepositorio accionRepositorio,
            IGrupoRepositorio grupoRepositorio,
            ITransaccionBD transaccion)
        {
            _tipoMovimientoRepositorio = tipoMovimientoRepositorio;
            _cuotaRepositorio = cuotaRepositorio;
            _accionRepositorio = accionRepositorio;
            _grupoRepositorio = grupoRepositorio;
            _transaccion = transaccion;
        }

        public void Inicializar()
        {
            _transaccion.IniciarTransaccion();

            try
            {
                AsegurarTiposMovimiento();
                AsegurarCuotaMensual();
                int obsoletasEliminadas = LimpiarCatalogoObsoleto();
                AsegurarCatalogoSeguridad();
                AsegurarGruposBase(obsoletasEliminadas > 0);

                _transaccion.ConfirmarTransaccion();
            }
            catch
            {
                _transaccion.RevertirTransaccion();
                throw;
            }
        }

        private void AsegurarTiposMovimiento()
        {
            List<TipoMovimiento> existentes = _tipoMovimientoRepositorio.GetAllTiposMovimiento();

            foreach (string nombre in new[] { NombresTipoMovimiento.Debito, NombresTipoMovimiento.Credito })
            {
                bool existe = existentes.Any(t => string.Equals(t.Nombre, nombre, StringComparison.OrdinalIgnoreCase));
                if (!existe)
                {
                    TipoMovimiento nuevo = new TipoMovimiento { Nombre = nombre };
                    if (!_tipoMovimientoRepositorio.AddTipoMovimiento(nuevo))
                    {
                        throw new InvalidOperationException($"No se pudo crear el tipo de movimiento '{nombre}'.");
                    }
                    existentes.Add(nuevo);
                }
            }
        }

        private void AsegurarCuotaMensual()
        {
            List<Cuota> cuotas = _cuotaRepositorio.GetAllCuotas();
            bool existe = cuotas.Any(c => string.Equals(c.Nombre, CuotaServicio.NombreCuotaMensual, StringComparison.OrdinalIgnoreCase));

            if (!existe)
            {
                Cuota mensual = new Cuota
                {
                    Nombre = CuotaServicio.NombreCuotaMensual,
                    Precio = PrecioInicialCuotaMensual
                };

                if (!_cuotaRepositorio.AddCuota(mensual))
                {
                    throw new InvalidOperationException("No se pudo crear la cuota base 'Mensual'.");
                }
            }
        }

        private int LimpiarCatalogoObsoleto()
        {
            HashSet<string> codigosVigentes = new HashSet<string>(
                CatalogoSeguridad.SelectMany(m => m.Acciones.Select(a => a.Codigo)),
                StringComparer.OrdinalIgnoreCase);

            return _accionRepositorio.EliminarAccionesObsoletas(codigosVigentes);
        }

        private List<Accion> AsegurarCatalogoSeguridad()
        {
            List<Modulo> modulosExistentes = _accionRepositorio.GetAllModulosConFormulariosYAcciones();
            List<Accion> accionesNuevas = new List<Accion>();

            foreach (var definicionModulo in CatalogoSeguridad)
            {
                Modulo modulo = modulosExistentes.FirstOrDefault(
                    m => string.Equals(m.Nombre, definicionModulo.Modulo, StringComparison.OrdinalIgnoreCase));

                if (modulo == null)
                {
                    modulo = new Modulo { Nombre = definicionModulo.Modulo };
                    if (!_accionRepositorio.AddModulo(modulo))
                    {
                        throw new InvalidOperationException($"No se pudo crear el módulo '{definicionModulo.Modulo}'.");
                    }
                    modulosExistentes.Add(modulo);
                }

                foreach (var definicionAccion in definicionModulo.Acciones)
                {
                    Formulario formulario = modulosExistentes
                        .SelectMany(m => m.Formularios)
                        .FirstOrDefault(f => string.Equals(f.Nombre, definicionAccion.Formulario, StringComparison.OrdinalIgnoreCase));

                    if (formulario == null)
                    {
                        formulario = new Formulario
                        {
                            Nombre = definicionAccion.Formulario,
                            ModuloId = modulo.Id
                        };

                        if (!_accionRepositorio.AddFormulario(formulario))
                        {
                            throw new InvalidOperationException($"No se pudo crear el formulario '{definicionAccion.Formulario}'.");
                        }

                        if (!modulo.Formularios.Any(f => f.Id == formulario.Id))
                        {
                            modulo.Formularios.Add(formulario);
                        }
                    }
                    else if (formulario.ModuloId != modulo.Id)
                    {
                        Modulo moduloAnterior = modulosExistentes.FirstOrDefault(m => m.Id == formulario.ModuloId);
                        if (moduloAnterior != null)
                        {
                            moduloAnterior.Formularios.Remove(formulario);
                        }

                        formulario.ModuloId = modulo.Id;
                        formulario.Modulo = modulo;

                        if (!_accionRepositorio.UpdateFormulario(formulario))
                        {
                            throw new InvalidOperationException($"No se pudo reasignar el formulario '{definicionAccion.Formulario}' al módulo '{modulo.Nombre}'.");
                        }

                        if (!modulo.Formularios.Any(f => f.Id == formulario.Id))
                        {
                            modulo.Formularios.Add(formulario);
                        }
                    }

                    Accion accionExistente = _accionRepositorio.GetAccionByCodigo(definicionAccion.Codigo);
                    if (accionExistente == null)
                    {
                        Accion accion = new Accion
                        {
                            Codigo = definicionAccion.Codigo,
                            Nombre = definicionAccion.NombreAccion,
                            FormularioId = formulario.Id
                        };

                        if (!_accionRepositorio.AddAccion(accion))
                        {
                            throw new InvalidOperationException($"No se pudo crear la acción '{definicionAccion.Codigo}'.");
                        }

                        accionesNuevas.Add(accion);
                    }
                }
            }

            _accionRepositorio.EliminarModulosVacios();

            return accionesNuevas;
        }

        private void AsegurarGruposBase(bool huboLimpiezaObsoletos)
        {
            List<Accion> todasLasAcciones = _accionRepositorio.GetAllAccionesConFormularioYModulo();
            Grupo administradorExistente = _grupoRepositorio.GetGrupoByNombre(NombresGrupo.Administrador);

            if (administradorExistente == null)
            {
                Grupo administrador = new Grupo
                {
                    Nombre = NombresGrupo.Administrador,
                    Descripcion = "Acceso completo al sistema",
                    Estado = EstadosGrupo.Activo
                };

                foreach (var definicionModulo in CatalogoSeguridad)
                {
                    foreach (var definicionAccion in definicionModulo.Acciones)
                    {
                        Accion accion = todasLasAcciones.First(
                            a => string.Equals(a.Codigo, definicionAccion.Codigo, StringComparison.OrdinalIgnoreCase));
                        administrador.Acciones.Add(accion);
                    }
                }

                if (!_grupoRepositorio.AddGrupo(administrador))
                {
                    throw new InvalidOperationException("No se pudo crear el grupo base 'Administrador'.");
                }
            }
            else
            {
                Grupo administrador = _grupoRepositorio.GetGrupoByIdConRelaciones(administradorExistente.Id);

                if (administrador != null)
                {
                    bool modificado = false;

                    foreach (Accion accion in todasLasAcciones)
                    {
                        if (!administrador.Acciones.Any(a => a.Id == accion.Id))
                        {
                            administrador.Acciones.Add(accion);
                            modificado = true;
                        }
                    }

                    if (modificado && !_grupoRepositorio.UpdateGrupo(administrador))
                    {
                        throw new InvalidOperationException("No se pudo sincronizar las acciones del grupo 'Administrador'.");
                    }
                }
            }

            Grupo recepcionistaExistente = _grupoRepositorio.GetGrupoByNombre(NombresGrupo.Recepcionista);

            if (recepcionistaExistente == null)
            {
                Grupo recepcionista = new Grupo
                {
                    Nombre = NombresGrupo.Recepcionista,
                    Descripcion = "Operaciones diarias de mostrador y cobros",
                    Estado = EstadosGrupo.Activo
                };

                foreach (string codigo in PermisosRecepcionista)
                {
                    Accion accion = todasLasAcciones.First(
                        a => string.Equals(a.Codigo, codigo, StringComparison.OrdinalIgnoreCase));
                    recepcionista.Acciones.Add(accion);
                }

                if (!_grupoRepositorio.AddGrupo(recepcionista))
                {
                    throw new InvalidOperationException("No se pudo crear el grupo base 'Recepcionista'.");
                }
            }
            else
            {
                Grupo recepcionista = _grupoRepositorio.GetGrupoByIdConRelaciones(recepcionistaExistente.Id);

                if (recepcionista != null && (recepcionista.Acciones.Count == 0 || huboLimpiezaObsoletos))
                {
                    bool modificado = false;

                    foreach (string codigo in PermisosRecepcionista)
                    {
                        Accion accion = todasLasAcciones.First(
                            a => string.Equals(a.Codigo, codigo, StringComparison.OrdinalIgnoreCase));

                        if (!recepcionista.Acciones.Any(a => a.Id == accion.Id))
                        {
                            recepcionista.Acciones.Add(accion);
                            modificado = true;
                        }
                    }

                    if (modificado && !_grupoRepositorio.UpdateGrupo(recepcionista))
                    {
                        throw new InvalidOperationException("No se pudo actualizar las acciones del grupo 'Recepcionista'.");
                    }
                }
            }
        }
    }
}
