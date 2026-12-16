using GymFlow.Abstracciones;
using GymFlow.Dominio;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace GymFlow.Tests
{
    public class DatosEnMemoria
    {
        public List<Cliente> Clientes = new List<Cliente>();
        public List<CuentaCorriente> Cuentas = new List<CuentaCorriente>();
        public List<CuotaCliente> CuotasCliente = new List<CuotaCliente>();
        public List<Cuota> Cuotas = new List<Cuota>();
        public List<Empleado> Empleados = new List<Empleado>();
        public List<Comprobante> Comprobantes = new List<Comprobante>();
        public List<Movimiento> Movimientos = new List<Movimiento>();
        public List<TipoMovimiento> Tipos = new List<TipoMovimiento>();
        public List<Actividad> Actividades = new List<Actividad>();
        public List<Inscripcion> Inscripciones = new List<Inscripcion>();
        public List<Usuario> Usuarios = new List<Usuario>();
        public List<Grupo> Grupos = new List<Grupo>();
        public List<Accion> Acciones = new List<Accion>();
        public List<Modulo> Modulos = new List<Modulo>();
        public List<Formulario> Formularios = new List<Formulario>();
        public List<AuditoriaSesion> AuditoriasSesion = new List<AuditoriaSesion>();
        public List<AuditoriaCliente> AuditoriasCliente = new List<AuditoriaCliente>();
        public List<Asistencia> Asistencias = new List<Asistencia>();

        public int TransaccionesIniciadas;
        public int Confirmadas;
        public int Revertidas;
        public IsolationLevel? UltimoNivelAislamiento;
        public int NotaVentaBloqueadaId;
        public int SiguienteNumeroRecibo = 1;
        public int SiguienteNumeroNotaVenta = 1;
        public int SiguienteNumeroNotaCredito = 1;
        public int SiguienteNumeroAjusteCuenta = 1;

        public bool FallarAlGuardarMovimiento;
        public bool RechazarGuardarComprobante;
        public bool FallarAlGuardarInscripcion;
        public bool FallarAlEliminarInscripcion;
        public bool FallarAlEliminarCliente;
        public bool FallarAlRegistrarAuditoriaSesion;
        public bool RechazarRegistrarAuditoriaSesion;
        public bool FallarAlRegistrarAuditoriaCliente;
        public bool RechazarRegistrarAuditoriaCliente;
        public int CuentaQueFallaAlGuardarMovimiento;

        public int SiguientePersonaId()
        {
            int maxCliente = Clientes.Count == 0 ? 0 : Clientes.Max(c => c.Id);
            int maxEmpleado = Empleados.Count == 0 ? 0 : Empleados.Max(e => e.Id);
            return Math.Max(maxCliente, maxEmpleado) + 1;
        }

        public static DatosEnMemoria CrearBase()
        {
            DatosEnMemoria datos = new DatosEnMemoria();

            datos.Tipos.Add(new TipoMovimiento { Id = 1, Nombre = "DEBITO" });
            datos.Tipos.Add(new TipoMovimiento { Id = 2, Nombre = "CREDITO" });
            datos.Empleados.Add(new Empleado { Id = 10 });
            datos.Actividades.Add(new Actividad { Id = 1, Nombre = "Yoga", CapacidadMaxima = 30 });
            datos.Cuotas.Add(new Cuota { Id = 1, Nombre = "Mensual", Precio = 1000m });
            datos.Clientes.Add(new Cliente { Id = 1, Dni = 10111222, Nombre = "Ana", Apellido = "Paz" });
            datos.Cuentas.Add(new CuentaCorriente { Id = 100, ClienteId = 1 });
            datos.CuotasCliente.Add(new CuotaCliente { Id = 5, ClienteId = 1, CuotaId = 1, FechaVencimiento = DateTime.Today.AddDays(-3), Estado = "VENCIDO" });

            return datos;
        }

        public void AgregarMovimiento(int cuentaId, string tipo, decimal importe, Comprobante comprobante)
        {
            comprobante.Id = Comprobantes.Count + 1;
            Comprobantes.Add(comprobante);

            Movimiento movimiento = new Movimiento();
            movimiento.Id = Movimientos.Count + 1;
            movimiento.Fecha = comprobante.FechaEmision;
            movimiento.Importe = importe;
            movimiento.TipoMovimientoId = Tipos.First(t => t.Nombre == tipo).Id;
            movimiento.ComprobanteId = comprobante.Id;
            movimiento.CuentaCorrienteId = cuentaId;
            Movimientos.Add(movimiento);
        }
    }

    public class CuentaCorrienteRepositorioEnMemoria : ICuentaCorrienteRepositorio
    {
        private readonly DatosEnMemoria _datos;

        public CuentaCorrienteRepositorioEnMemoria(DatosEnMemoria datos)
        {
            _datos = datos;
        }

        public CuentaCorriente GetCuentaCorrienteByCliente(int cliId)
        {
            return _datos.Cuentas.FirstOrDefault(cc => cc.ClienteId == cliId);
        }

        public bool AddCuentaCorriente(CuentaCorriente cuentaCorriente)
        {
            _datos.Cuentas.Add(cuentaCorriente);
            return true;
        }

        public bool DeleteCuentaCorriente(int id)
        {
            return _datos.Cuentas.RemoveAll(cc => cc.Id == id) > 0;
        }
    }

    public class MovimientoRepositorioEnMemoria : IMovimientoRepositorio
    {
        private readonly DatosEnMemoria _datos;

        public MovimientoRepositorioEnMemoria(DatosEnMemoria datos)
        {
            _datos = datos;
        }

        public bool AddMovimiento(Movimiento movimiento)
        {
            if (_datos.FallarAlGuardarMovimiento || _datos.CuentaQueFallaAlGuardarMovimiento == movimiento.CuentaCorrienteId)
            {
                throw new InvalidOperationException("Falla simulada al guardar el movimiento.");
            }

            movimiento.Id = _datos.Movimientos.Count + 1;
            _datos.Movimientos.Add(movimiento);
            return true;
        }

        public List<Movimiento> GetMovimientosByCuenta(int cuentaId)
        {
            List<Movimiento> movimientos = _datos.Movimientos
                .Where(m => m.CuentaCorrienteId == cuentaId)
                .OrderBy(m => m.Fecha)
                .ThenBy(m => m.Id)
                .ToList();

            foreach (Movimiento movimiento in movimientos)
            {
                movimiento.Comprobante = _datos.Comprobantes.FirstOrDefault(c => c.Id == movimiento.ComprobanteId);
                movimiento.TipoMovimiento = _datos.Tipos.FirstOrDefault(t => t.Id == movimiento.TipoMovimientoId);
            }

            return movimientos;
        }

        public List<Movimiento> GetMovimientosByComprobante(int comprobanteId)
        {
            List<Movimiento> movimientos = _datos.Movimientos
                .Where(m => m.ComprobanteId == comprobanteId)
                .ToList();

            foreach (Movimiento movimiento in movimientos)
            {
                movimiento.TipoMovimiento = _datos.Tipos.FirstOrDefault(t => t.Id == movimiento.TipoMovimientoId);
            }

            return movimientos;
        }
    }

    public class TipoMovimientoRepositorioEnMemoria : ITipoMovimientoRepositorio
    {
        private readonly DatosEnMemoria _datos;

        public TipoMovimientoRepositorioEnMemoria(DatosEnMemoria datos)
        {
            _datos = datos;
        }

        public List<TipoMovimiento> GetAllTiposMovimiento()
        {
            return _datos.Tipos.ToList();
        }

        public bool AddTipoMovimiento(TipoMovimiento tipoMovimiento)
        {
            tipoMovimiento.Id = _datos.Tipos.Count == 0 ? 1 : _datos.Tipos.Max(t => t.Id) + 1;
            _datos.Tipos.Add(tipoMovimiento);
            return true;
        }
    }

    public class ComprobanteRepositorioEnMemoria : IComprobanteRepositorio
    {
        private readonly DatosEnMemoria _datos;

        public ComprobanteRepositorioEnMemoria(DatosEnMemoria datos)
        {
            _datos = datos;
        }

        public bool AddComprobante(Comprobante comprobante)
        {
            if (_datos.RechazarGuardarComprobante)
            {
                return false;
            }

            comprobante.Id = _datos.Comprobantes.Count + 1;
            _datos.Comprobantes.Add(comprobante);
            return true;
        }

        public List<Comprobante> GetAllComprobantes()
        {
            return _datos.Comprobantes.ToList();
        }

        public Comprobante GetComprobanteById(int id)
        {
            return _datos.Comprobantes.FirstOrDefault(c => c.Id == id);
        }

        public NotaVenta ObtenerNotaVentaPorCuotaYPeriodo(int cuotaClienteId, DateTime periodo)
        {
            return _datos.Comprobantes
                .OfType<NotaVenta>()
                .FirstOrDefault(nv => nv.CuotaClienteId == cuotaClienteId && nv.Periodo == periodo);
        }

        public int ObtenerSiguienteNumeroRecibo()
        {
            return _datos.SiguienteNumeroRecibo++;
        }

        public int ObtenerSiguienteNumeroNotaVenta()
        {
            return _datos.SiguienteNumeroNotaVenta++;
        }

        public int ObtenerSiguienteNumeroNotaCredito()
        {
            return _datos.SiguienteNumeroNotaCredito++;
        }

        public void BloquearNotaVentaParaAcreditar(int notaVentaId)
        {
            _datos.NotaVentaBloqueadaId = notaVentaId;
        }

        public decimal GetTotalNotasCreditoByNotaVenta(int notaVentaId)
        {
            return _datos.Comprobantes
                .OfType<NotaCredito>()
                .Where(nc => nc.NotaVentaId == notaVentaId)
                .Sum(nc => nc.Total);
        }

        public bool ExisteComprobanteParaCuotas(List<int> cuotaClienteIds)
        {
            if (cuotaClienteIds == null || cuotaClienteIds.Count == 0)
            {
                return false;
            }

            return _datos.Comprobantes
                .OfType<NotaVenta>()
                .Any(nv => cuotaClienteIds.Contains(nv.CuotaClienteId));
        }
    }

    public class AjusteCuentaRepositorioEnMemoria : IAjusteCuentaRepositorio
    {
        private readonly DatosEnMemoria _datos;

        public AjusteCuentaRepositorioEnMemoria(DatosEnMemoria datos)
        {
            _datos = datos;
        }

        public bool AddAjusteCuenta(AjusteCuenta ajuste)
        {
            if (_datos.RechazarGuardarComprobante)
            {
                return false;
            }

            ajuste.Id = _datos.Comprobantes.Count + 1;
            _datos.Comprobantes.Add(ajuste);
            return true;
        }

        public int ObtenerSiguienteNumero()
        {
            return _datos.SiguienteNumeroAjusteCuenta++;
        }
    }

    public class CuotaClienteRepositorioEnMemoria : ICuotaClienteRepositorio
    {
        private readonly DatosEnMemoria _datos;

        public CuotaClienteRepositorioEnMemoria(DatosEnMemoria datos)
        {
            _datos = datos;
        }

        public bool AddCuotaCliente(CuotaCliente cuotaCliente)
        {
            _datos.CuotasCliente.Add(cuotaCliente);
            return true;
        }

        public bool DeleteCuotaCliente(int id)
        {
            return _datos.CuotasCliente.RemoveAll(cc => cc.Id == id) > 0;
        }

        public List<CuotaCliente> GetCuotasByCliente(int cliId)
        {
            return _datos.CuotasCliente.Where(cc => cc.ClienteId == cliId).ToList();
        }

        public CuotaCliente GetCuotaActivaByCliente(int cliId)
        {
            return _datos.CuotasCliente
                .Where(cc => cc.ClienteId == cliId)
                .OrderByDescending(cc => cc.Id)
                .FirstOrDefault();
        }

        public Dictionary<int, CuotaCliente> GetCuotasActivasPorCliente()
        {
            return _datos.CuotasCliente
                .GroupBy(cc => cc.ClienteId)
                .Select(g => g.OrderByDescending(cc => cc.Id).First())
                .ToDictionary(cc => cc.ClienteId);
        }

        public CuotaCliente GetCuotaClienteById(int id)
        {
            return _datos.CuotasCliente.FirstOrDefault(cc => cc.Id == id);
        }

        public bool UpdateCuotaCliente(CuotaCliente cuotaCliente)
        {
            return true;
        }
    }

    public class EmpleadoRepositorioEnMemoria : IEmpleadoRepositorio
    {
        private readonly DatosEnMemoria _datos;

        public EmpleadoRepositorioEnMemoria(DatosEnMemoria datos)
        {
            _datos = datos;
        }

        private Empleado CargarUsuario(Empleado empleado)
        {
            if (empleado != null && empleado.UsuarioId.HasValue)
            {
                empleado.Usuario = _datos.Usuarios.FirstOrDefault(u => u.Id == empleado.UsuarioId.Value);
            }

            return empleado;
        }

        public Empleado GetEmpleadoById(int id)
        {
            return CargarUsuario(_datos.Empleados.FirstOrDefault(e => e.Id == id));
        }

        public List<Empleado> GetAllEmpleados()
        {
            return _datos.Empleados.Select(e => CargarUsuario(e)).ToList();
        }

        public Empleado GetEmpleadoByDni(int dni)
        {
            return CargarUsuario(_datos.Empleados.FirstOrDefault(e => e.Dni == dni));
        }

        public Empleado GetEmpleadoByUsuarioId(int usuarioId)
        {
            return CargarUsuario(_datos.Empleados.FirstOrDefault(e => e.UsuarioId == usuarioId));
        }

        public bool AddEmpleado(Empleado empleado)
        {
            empleado.Id = _datos.SiguientePersonaId();

            if (empleado.Usuario != null)
            {
                empleado.Usuario.Id = _datos.Usuarios.Count == 0 ? 1 : _datos.Usuarios.Max(u => u.Id) + 1;
                empleado.UsuarioId = empleado.Usuario.Id;
                _datos.Usuarios.Add(empleado.Usuario);
            }

            _datos.Empleados.Add(empleado);
            return true;
        }

        public bool UpdateEmpleado(Empleado empleado)
        {
            return _datos.Empleados.Any(e => e.Id == empleado.Id);
        }
    }

    public class ClienteRepositorioEnMemoria : IClienteRepositorio
    {
        private readonly DatosEnMemoria _datos;

        public ClienteRepositorioEnMemoria(DatosEnMemoria datos)
        {
            _datos = datos;
        }

        public List<Cliente> GetAllClientes()
        {
            return _datos.Clientes.ToList();
        }

        public Cliente GetClienteById(int id)
        {
            return _datos.Clientes.FirstOrDefault(c => c.Id == id);
        }

        public Cliente GetClienteByDNI(int dni)
        {
            return _datos.Clientes.FirstOrDefault(c => c.Dni == dni);
        }

        public bool AddCliente(Cliente cliente)
        {
            cliente.Id = _datos.SiguientePersonaId();

            if (cliente.Cuenta != null)
            {
                cliente.Cuenta.Id = _datos.Cuentas.Count == 0 ? 1 : _datos.Cuentas.Max(cc => cc.Id) + 1;
                cliente.Cuenta.ClienteId = cliente.Id;
                _datos.Cuentas.Add(cliente.Cuenta);
            }

            if (cliente.CuotasCliente != null)
            {
                foreach (CuotaCliente cuotaCliente in cliente.CuotasCliente)
                {
                    cuotaCliente.Id = _datos.CuotasCliente.Count == 0 ? 1 : _datos.CuotasCliente.Max(cc => cc.Id) + 1;
                    cuotaCliente.ClienteId = cliente.Id;
                    _datos.CuotasCliente.Add(cuotaCliente);
                }
            }

            _datos.Clientes.Add(cliente);
            return true;
        }

        public bool UpdateCliente(Cliente cliente)
        {
            Cliente existente = _datos.Clientes.FirstOrDefault(c => c.Id == cliente.Id);

            if (existente == null)
            {
                return false;
            }

            existente.Dni = cliente.Dni;
            existente.Nombre = cliente.Nombre;
            existente.Apellido = cliente.Apellido;
            existente.Telefono = cliente.Telefono;
            return true;
        }

        public bool DeleteCliente(int id)
        {
            Cliente existente = _datos.Clientes.FirstOrDefault(c => c.Id == id);

            if (existente == null)
            {
                return false;
            }

            _datos.Clientes.Remove(existente);
            _datos.Cuentas.RemoveAll(cc => cc.ClienteId == id);

            if (_datos.FallarAlEliminarCliente)
            {
                throw new InvalidOperationException("Falla simulada al eliminar el cliente.");
            }

            return true;
        }
    }

    public class CuotaRepositorioEnMemoria : ICuotaRepositorio
    {
        private readonly DatosEnMemoria _datos;

        public CuotaRepositorioEnMemoria(DatosEnMemoria datos)
        {
            _datos = datos;
        }

        public List<Cuota> GetAllCuotas()
        {
            return _datos.Cuotas.ToList();
        }

        public Cuota GetCuotaById(int id)
        {
            return _datos.Cuotas.FirstOrDefault(c => c.Id == id);
        }

        public bool UpdateCuota(Cuota cuota)
        {
            return _datos.Cuotas.Any(c => c.Id == cuota.Id);
        }

        public bool AddCuota(Cuota cuota)
        {
            cuota.Id = _datos.Cuotas.Count == 0 ? 1 : _datos.Cuotas.Max(c => c.Id) + 1;
            _datos.Cuotas.Add(cuota);
            return true;
        }
    }

    public class TransaccionEnMemoria : ITransaccionBD
    {
        private readonly DatosEnMemoria _datos;
        private List<Comprobante> _comprobantes;
        private List<Movimiento> _movimientos;
        private List<Inscripcion> _inscripciones;
        private List<Cliente> _clientes;
        private List<CuentaCorriente> _cuentas;
        private List<CuotaCliente> _cuotasCliente;
        private List<AuditoriaSesion> _auditoriasSesion;
        private List<AuditoriaCliente> _auditoriasCliente;
        private Dictionary<int, (int Dni, string Nombre, string Apellido, string Telefono)> _datosClientes;
        private Dictionary<int, DateTime?> _vencimientos;
        private Dictionary<int, string> _estados;
        private Dictionary<int, int> _capacidades;

        public TransaccionEnMemoria(DatosEnMemoria datos)
        {
            _datos = datos;
        }

        public void IniciarTransaccion()
        {
            IniciarTransaccion(IsolationLevel.ReadCommitted);
        }

        public void IniciarTransaccion(IsolationLevel isolationLevel)
        {
            _datos.TransaccionesIniciadas++;
            _datos.UltimoNivelAislamiento = isolationLevel;
            _comprobantes = _datos.Comprobantes.ToList();
            _movimientos = _datos.Movimientos.ToList();
            _inscripciones = _datos.Inscripciones.ToList();
            _clientes = _datos.Clientes.ToList();
            _cuentas = _datos.Cuentas.ToList();
            _cuotasCliente = _datos.CuotasCliente.ToList();
            _auditoriasSesion = _datos.AuditoriasSesion.ToList();
            _auditoriasCliente = _datos.AuditoriasCliente.ToList();
            _datosClientes = _datos.Clientes.ToDictionary(c => c.Id, c => (c.Dni, c.Nombre, c.Apellido, c.Telefono));
            _vencimientos = _datos.CuotasCliente.ToDictionary(cc => cc.Id, cc => cc.FechaVencimiento);
            _estados = _datos.CuotasCliente.ToDictionary(cc => cc.Id, cc => cc.Estado);
            _capacidades = _datos.Actividades.ToDictionary(a => a.Id, a => a.CapacidadMaxima);
        }

        public void ConfirmarTransaccion()
        {
            _datos.Confirmadas++;
            Descartar();
        }

        public void RevertirTransaccion()
        {
            _datos.Revertidas++;

            if (_comprobantes == null)
            {
                return;
            }

            _datos.Comprobantes.Clear();
            _datos.Comprobantes.AddRange(_comprobantes);
            _datos.Movimientos.Clear();
            _datos.Movimientos.AddRange(_movimientos);
            _datos.Inscripciones.Clear();
            _datos.Inscripciones.AddRange(_inscripciones);
            _datos.Clientes.Clear();
            _datos.Clientes.AddRange(_clientes);
            _datos.Cuentas.Clear();
            _datos.Cuentas.AddRange(_cuentas);
            _datos.CuotasCliente.Clear();
            _datos.CuotasCliente.AddRange(_cuotasCliente);
            _datos.AuditoriasSesion.Clear();
            _datos.AuditoriasSesion.AddRange(_auditoriasSesion);
            _datos.AuditoriasCliente.Clear();
            _datos.AuditoriasCliente.AddRange(_auditoriasCliente);

            foreach (Cliente cliente in _datos.Clientes)
            {
                if (_datosClientes.ContainsKey(cliente.Id))
                {
                    var previo = _datosClientes[cliente.Id];
                    cliente.Dni = previo.Dni;
                    cliente.Nombre = previo.Nombre;
                    cliente.Apellido = previo.Apellido;
                    cliente.Telefono = previo.Telefono;
                }
            }

            foreach (CuotaCliente cuotaCliente in _datos.CuotasCliente)
            {
                if (_vencimientos.ContainsKey(cuotaCliente.Id))
                {
                    cuotaCliente.FechaVencimiento = _vencimientos[cuotaCliente.Id];
                }

                if (_estados.ContainsKey(cuotaCliente.Id))
                {
                    cuotaCliente.Estado = _estados[cuotaCliente.Id];
                }
            }

            foreach (Actividad actividad in _datos.Actividades)
            {
                if (_capacidades.ContainsKey(actividad.Id))
                {
                    actividad.CapacidadMaxima = _capacidades[actividad.Id];
                }
            }

            Descartar();
        }

        private void Descartar()
        {
            _comprobantes = null;
            _movimientos = null;
            _inscripciones = null;
            _clientes = null;
            _cuentas = null;
            _cuotasCliente = null;
            _auditoriasSesion = null;
            _auditoriasCliente = null;
            _datosClientes = null;
            _vencimientos = null;
            _estados = null;
            _capacidades = null;
        }
    }

    public class ActividadRepositorioEnMemoria : IActividadRepositorio
    {
        private readonly DatosEnMemoria _datos;

        public ActividadRepositorioEnMemoria(DatosEnMemoria datos)
        {
            _datos = datos;
        }

        public List<Actividad> GetAllActividades()
        {
            return _datos.Actividades.ToList();
        }

        public Actividad GetActividadById(int id)
        {
            return _datos.Actividades.FirstOrDefault(a => a.Id == id);
        }

        public bool AddActividad(Actividad actividad)
        {
            actividad.Id = _datos.Actividades.Count == 0 ? 1 : _datos.Actividades.Max(a => a.Id) + 1;
            _datos.Actividades.Add(actividad);
            return true;
        }

        public bool UpdateActividad(Actividad actividad)
        {
            Actividad existente = _datos.Actividades.FirstOrDefault(a => a.Id == actividad.Id);

            if (existente == null)
            {
                return false;
            }

            existente.Nombre = actividad.Nombre;
            existente.CapacidadMaxima = actividad.CapacidadMaxima;
            return true;
        }

        public bool DeleteActividad(int id)
        {
            return _datos.Actividades.RemoveAll(a => a.Id == id) > 0;
        }
    }

    public class InscripcionRepositorioEnMemoria : IInscripcionRepositorio
    {
        private readonly DatosEnMemoria _datos;

        public InscripcionRepositorioEnMemoria(DatosEnMemoria datos)
        {
            _datos = datos;
        }

        public bool SaveInscripcion(Inscripcion inscripcion)
        {
            if (_datos.FallarAlGuardarInscripcion)
            {
                throw new InvalidOperationException("Falla simulada al guardar la inscripciÃ³n.");
            }

            inscripcion.Id = _datos.Inscripciones.Count == 0 ? 1 : _datos.Inscripciones.Max(i => i.Id) + 1;
            _datos.Inscripciones.Add(inscripcion);
            return true;
        }

        public List<Inscripcion> GetInscripcionesByActividad(int actId)
        {
            List<Inscripcion> inscripciones = _datos.Inscripciones.Where(i => i.ActividadId == actId).ToList();

            foreach (Inscripcion inscripcion in inscripciones)
            {
                inscripcion.Cliente = _datos.Clientes.FirstOrDefault(c => c.Id == inscripcion.ClienteId);
            }

            return inscripciones;
        }

        public List<Inscripcion> GetInscripcionesByCliente(int cliId)
        {
            List<Inscripcion> inscripciones = _datos.Inscripciones.Where(i => i.ClienteId == cliId).ToList();

            foreach (Inscripcion inscripcion in inscripciones)
            {
                inscripcion.Actividad = _datos.Actividades.FirstOrDefault(a => a.Id == inscripcion.ActividadId);
            }

            return inscripciones;
        }

        public List<Inscripcion> GetInscripcionesByClientes(List<int> clienteIds)
        {
            if (clienteIds == null || clienteIds.Count == 0)
            {
                return new List<Inscripcion>();
            }

            return _datos.Inscripciones
                .Where(i => clienteIds.Contains(i.ClienteId))
                .ToList();
        }

        public bool DeleteInscripcion(int id)
        {
            if (_datos.FallarAlEliminarInscripcion)
            {
                throw new InvalidOperationException("Falla simulada al eliminar la inscripciÃ³n.");
            }

            return _datos.Inscripciones.RemoveAll(i => i.Id == id) > 0;
        }
    }

    public class UsuarioRepositorioEnMemoria : IUsuarioRepositorio
    {
        private readonly DatosEnMemoria _datos;

        public UsuarioRepositorioEnMemoria(DatosEnMemoria datos)
        {
            _datos = datos;
        }

        public List<Usuario> GetAllUsuarios()
        {
            return _datos.Usuarios.ToList();
        }

        public Usuario GetUsuarioById(int id)
        {
            return _datos.Usuarios.FirstOrDefault(u => u.Id == id);
        }

        public bool AddUsuario(Usuario usuario)
        {
            usuario.Id = _datos.Usuarios.Count == 0 ? 1 : _datos.Usuarios.Max(u => u.Id) + 1;
            _datos.Usuarios.Add(usuario);
            return true;
        }

        public Usuario GetUsuarioByNombre(string nombre)
        {
            return _datos.Usuarios.FirstOrDefault(u => u.Nombre == nombre);
        }

        public bool UpdateUsuario(Usuario usuario)
        {
            return _datos.Usuarios.Any(u => u.Id == usuario.Id);
        }

        public Usuario GetUsuarioConPermisosById(int id)
        {
            return GetUsuarioById(id);
        }

        public Usuario GetUsuarioConPermisosByNombre(string nombre)
        {
            return GetUsuarioByNombre(nombre);
        }
    }

    public class PersonaRepositorioEnMemoria : IPersonaRepositorio
    {
        private readonly DatosEnMemoria _datos;

        public PersonaRepositorioEnMemoria(DatosEnMemoria datos)
        {
            _datos = datos;
        }

        public bool ExisteDni(int dni, int? excluirPersonaId = null)
        {
            return _datos.Clientes.Cast<Persona>()
                .Concat(_datos.Empleados)
                .Any(p => p.Dni == dni && (!excluirPersonaId.HasValue || p.Id != excluirPersonaId.Value));
        }
    }

    public class GrupoRepositorioEnMemoria : IGrupoRepositorio
    {
        private readonly DatosEnMemoria _datos;

        public GrupoRepositorioEnMemoria(DatosEnMemoria datos)
        {
            _datos = datos;
        }

        public List<Grupo> GetAllGruposConRelaciones()
        {
            return _datos.Grupos.ToList();
        }

        public Grupo GetGrupoByIdConRelaciones(int id)
        {
            return _datos.Grupos.FirstOrDefault(g => g.Id == id);
        }

        public Grupo GetGrupoByNombre(string nombre)
        {
            return _datos.Grupos.FirstOrDefault(g => string.Equals(g.Nombre, nombre, StringComparison.OrdinalIgnoreCase));
        }

        public bool AddGrupo(Grupo grupo)
        {
            grupo.Id = _datos.Grupos.Count == 0 ? 1 : _datos.Grupos.Max(g => g.Id) + 1;
            _datos.Grupos.Add(grupo);
            return true;
        }

        public bool UpdateGrupo(Grupo grupo)
        {
            return _datos.Grupos.Any(g => g.Id == grupo.Id);
        }

        public bool DeleteGrupo(int id)
        {
            Grupo grupo = _datos.Grupos.FirstOrDefault(g => g.Id == id);
            if (grupo == null)
            {
                return false;
            }

            grupo.Acciones.Clear();
            return _datos.Grupos.Remove(grupo);
        }

        public bool TieneUsuariosAsignados(int grupoId)
        {
            return _datos.Usuarios.Any(u => u.Grupos.Any(g => g.Id == grupoId));
        }

        public bool EsSubgrupoDeOtro(int grupoId)
        {
            return _datos.Grupos.Any(g => g.Subgrupos.Any(s => s.Id == grupoId));
        }
    }

    public class AccionRepositorioEnMemoria : IAccionRepositorio
    {
        private readonly DatosEnMemoria _datos;

        public AccionRepositorioEnMemoria(DatosEnMemoria datos)
        {
            _datos = datos;
        }

        public List<Accion> GetAllAccionesConFormularioYModulo()
        {
            return _datos.Acciones.ToList();
        }

        public Accion GetAccionByCodigo(string codigo)
        {
            return _datos.Acciones.FirstOrDefault(a => string.Equals(a.Codigo, codigo, StringComparison.OrdinalIgnoreCase));
        }

        public bool AddModulo(Modulo modulo)
        {
            modulo.Id = _datos.Modulos.Count == 0 ? 1 : _datos.Modulos.Max(m => m.Id) + 1;
            _datos.Modulos.Add(modulo);
            return true;
        }

        public bool AddFormulario(Formulario formulario)
        {
            formulario.Id = _datos.Formularios.Count == 0 ? 1 : _datos.Formularios.Max(f => f.Id) + 1;
            Modulo modulo = _datos.Modulos.FirstOrDefault(m => m.Id == formulario.ModuloId);
            if (modulo != null)
            {
                formulario.Modulo = modulo;
                if (!modulo.Formularios.Any(f => f.Id == formulario.Id))
                {
                    modulo.Formularios.Add(formulario);
                }
            }
            _datos.Formularios.Add(formulario);
            return true;
        }

        public bool UpdateFormulario(Formulario formulario)
        {
            Formulario existente = _datos.Formularios.FirstOrDefault(f => f.Id == formulario.Id);
            if (existente == null)
            {
                return false;
            }

            existente.Nombre = formulario.Nombre;
            existente.ModuloId = formulario.ModuloId;
            existente.Modulo = _datos.Modulos.FirstOrDefault(m => m.Id == formulario.ModuloId);
            return true;
        }

        public bool AddAccion(Accion accion)
        {
            accion.Id = _datos.Acciones.Count == 0 ? 1 : _datos.Acciones.Max(a => a.Id) + 1;
            Formulario formulario = _datos.Formularios.FirstOrDefault(f => f.Id == accion.FormularioId);
            if (formulario != null)
            {
                accion.Formulario = formulario;
                if (!formulario.Acciones.Any(a => a.Id == accion.Id))
                {
                    formulario.Acciones.Add(accion);
                }
            }
            _datos.Acciones.Add(accion);
            return true;
        }

        public List<Modulo> GetAllModulosConFormulariosYAcciones()
        {
            return _datos.Modulos.ToList();
        }

        public int EliminarAccionesObsoletas(ISet<string> codigosVigentes)
        {
            HashSet<string> vigentes = new HashSet<string>(
                codigosVigentes ?? Enumerable.Empty<string>(),
                StringComparer.OrdinalIgnoreCase);

            List<Accion> obsoletas = _datos.Acciones
                .Where(a => !vigentes.Contains(a.Codigo))
                .ToList();

            if (obsoletas.Count > 0)
            {
                HashSet<int> idsObsoletos = new HashSet<int>(obsoletas.Select(a => a.Id));

                foreach (Grupo grupo in _datos.Grupos)
                {
                    foreach (Accion accion in grupo.Acciones.Where(a => idsObsoletos.Contains(a.Id)).ToList())
                    {
                        grupo.Acciones.Remove(accion);
                    }
                }

                foreach (Usuario usuario in _datos.Usuarios)
                {
                    foreach (Accion accion in usuario.AccionesDirectas.Where(a => idsObsoletos.Contains(a.Id)).ToList())
                    {
                        usuario.AccionesDirectas.Remove(accion);
                    }
                }

                foreach (Formulario formulario in _datos.Formularios)
                {
                    foreach (Accion accion in formulario.Acciones.Where(a => idsObsoletos.Contains(a.Id)).ToList())
                    {
                        formulario.Acciones.Remove(accion);
                    }
                }

                foreach (Accion accion in obsoletas)
                {
                    _datos.Acciones.Remove(accion);
                }
            }

            List<Formulario> formulariosVacios = _datos.Formularios
                .Where(f => f.Acciones.Count == 0)
                .ToList();

            foreach (Formulario formulario in formulariosVacios)
            {
                foreach (Modulo modulo in _datos.Modulos)
                {
                    modulo.Formularios.Remove(formulario);
                }
                _datos.Formularios.Remove(formulario);
            }

            return obsoletas.Count;
        }

        public int EliminarModulosVacios()
        {
            List<Modulo> vacios = _datos.Modulos
                .Where(m => m.Formularios.Count == 0)
                .ToList();

            foreach (Modulo modulo in vacios)
            {
                _datos.Modulos.Remove(modulo);
            }

            return vacios.Count;
        }
    }

    public class AuditoriaRepositorioEnMemoria : IAuditoriaRepositorio
    {
        private readonly DatosEnMemoria _datos;

        public AuditoriaRepositorioEnMemoria(DatosEnMemoria datos)
        {
            _datos = datos;
        }

        public bool RegistrarSesion(AuditoriaSesion registro)
        {
            if (_datos.FallarAlRegistrarAuditoriaSesion)
            {
                throw new InvalidOperationException("Falla simulada al registrar auditoría de sesión.");
            }

            if (_datos.RechazarRegistrarAuditoriaSesion)
            {
                return false;
            }

            registro.Id = _datos.AuditoriasSesion.Count == 0 ? 1 : _datos.AuditoriasSesion.Max(a => a.Id) + 1;
            _datos.AuditoriasSesion.Add(registro);
            return true;
        }

        public bool RegistrarCliente(AuditoriaCliente registro)
        {
            if (_datos.FallarAlRegistrarAuditoriaCliente)
            {
                throw new InvalidOperationException("Falla simulada al registrar auditoría de cliente.");
            }

            if (_datos.RechazarRegistrarAuditoriaCliente)
            {
                return false;
            }

            registro.Id = _datos.AuditoriasCliente.Count == 0 ? 1 : _datos.AuditoriasCliente.Max(a => a.Id) + 1;
            _datos.AuditoriasCliente.Add(registro);
            return true;
        }

        public List<AuditoriaSesion> ConsultarSesiones(DateTime? desde, DateTime? hasta, string nombreUsuario, string tipoEvento)
        {
            IEnumerable<AuditoriaSesion> consulta = _datos.AuditoriasSesion;

            if (desde.HasValue)
            {
                consulta = consulta.Where(a => a.FechaHora >= desde.Value);
            }

            if (hasta.HasValue)
            {
                consulta = consulta.Where(a => a.FechaHora <= hasta.Value);
            }

            if (!string.IsNullOrWhiteSpace(nombreUsuario))
            {
                string filtro = nombreUsuario.Trim();
                consulta = consulta.Where(a => a.NombreUsuario != null
                    && a.NombreUsuario.IndexOf(filtro, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            if (!string.IsNullOrWhiteSpace(tipoEvento))
            {
                string filtroEvento = tipoEvento.Trim();
                consulta = consulta.Where(a => string.Equals(a.TipoEvento, filtroEvento, StringComparison.OrdinalIgnoreCase));
            }

            return consulta
                .OrderByDescending(a => a.FechaHora)
                .ThenByDescending(a => a.Id)
                .ToList();
        }

        public List<AuditoriaCliente> ConsultarClientes(DateTime? desde, DateTime? hasta, string nombreUsuario, string operacion, int? dniCliente)
        {
            IEnumerable<AuditoriaCliente> consulta = _datos.AuditoriasCliente;

            if (desde.HasValue)
            {
                consulta = consulta.Where(a => a.FechaHora >= desde.Value);
            }

            if (hasta.HasValue)
            {
                consulta = consulta.Where(a => a.FechaHora <= hasta.Value);
            }

            if (!string.IsNullOrWhiteSpace(nombreUsuario))
            {
                string filtro = nombreUsuario.Trim();
                consulta = consulta.Where(a => a.NombreUsuario != null
                    && a.NombreUsuario.IndexOf(filtro, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            if (!string.IsNullOrWhiteSpace(operacion))
            {
                string filtroOperacion = operacion.Trim();
                consulta = consulta.Where(a => string.Equals(a.Operacion, filtroOperacion, StringComparison.OrdinalIgnoreCase));
            }

            if (dniCliente.HasValue)
            {
                consulta = consulta.Where(a => a.DniCliente == dniCliente.Value);
            }

            return consulta
                .OrderByDescending(a => a.FechaHora)
                .ThenByDescending(a => a.Id)
                .ToList();
        }
    }

    public class RespaldoRepositorioEnMemoria : IRespaldoRepositorio
    {
        public string NombreBase { get; set; } = "GymFlowDB_Pruebas";
        public string RutaPorDefecto { get; set; } = @"C:\Backups";
        public string UltimaRutaRespaldo { get; private set; }
        public string UltimaRutaRestauracion { get; private set; }
        public int CantidadRespaldos { get; private set; }
        public int CantidadRestauraciones { get; private set; }
        public Exception ExcepcionEnRespaldo { get; set; }
        public Exception ExcepcionEnRestauracion { get; set; }
        public Exception ExcepcionEnRutaPorDefecto { get; set; }

        public string ObtenerNombreBaseActual()
        {
            return NombreBase;
        }

        public string ObtenerRutaPorDefecto()
        {
            if (ExcepcionEnRutaPorDefecto != null)
            {
                throw ExcepcionEnRutaPorDefecto;
            }

            return RutaPorDefecto;
        }

        public void GenerarRespaldo(string rutaArchivo)
        {
            if (ExcepcionEnRespaldo != null)
            {
                throw ExcepcionEnRespaldo;
            }

            UltimaRutaRespaldo = rutaArchivo;
            CantidadRespaldos++;
        }

        public void RestaurarRespaldo(string rutaArchivo)
        {
            if (ExcepcionEnRestauracion != null)
            {
                throw ExcepcionEnRestauracion;
            }

            UltimaRutaRestauracion = rutaArchivo;
            CantidadRestauraciones++;
        }
    }

    public class ReporteRepositorioEnMemoria : IReporteRepositorio
    {
        private readonly DatosEnMemoria _datos;

        public int LlamadasObtenerUltimaCuota { get; private set; }
        public int LlamadasObtenerTotalesMovimientos { get; private set; }

        public ReporteRepositorioEnMemoria(DatosEnMemoria datos)
        {
            _datos = datos;
        }

        public List<MovimientoFinancieroConsulta> ObtenerMovimientosFinancieros(DateTime desde, DateTime hasta)
        {
            DateTime inicio = desde.Date;
            DateTime finExclusivo = hasta.Date.AddDays(1);

            return _datos.Movimientos
                .Where(m => m.Fecha >= inicio && m.Fecha < finExclusivo)
                .Select(m =>
                {
                    TipoMovimiento tipo = m.TipoMovimiento
                        ?? _datos.Tipos.FirstOrDefault(t => t.Id == m.TipoMovimientoId);
                    Comprobante comprobante = m.Comprobante
                        ?? _datos.Comprobantes.FirstOrDefault(c => c.Id == m.ComprobanteId);

                    string tipoComprobante = comprobante is NotaVenta ? TiposComprobanteReporte.NotaVenta
                        : comprobante is ReciboPago ? TiposComprobanteReporte.ReciboPago
                        : comprobante is NotaCredito ? TiposComprobanteReporte.NotaCredito
                        : comprobante is AjusteCuenta ? TiposComprobanteReporte.AjusteCuenta
                        : string.Empty;

                    string metodoPago = comprobante is ReciboPago recibo ? recibo.MetodoPago : null;
                    int? empleadoId = comprobante is ReciboPago rp
                        ? (int?)rp.EmpleadoId
                        : (comprobante is AjusteCuenta aj ? (int?)aj.EmpleadoId : null);

                    return new MovimientoFinancieroConsulta
                    {
                        Fecha = m.Fecha,
                        Importe = m.Importe,
                        TipoMovimientoNombre = tipo?.Nombre,
                        TipoComprobante = tipoComprobante,
                        MetodoPago = metodoPago,
                        EmpleadoId = empleadoId
                    };
                })
                .ToList();
        }

        public List<ActividadConsulta> ObtenerActividades()
        {
            return _datos.Actividades
                .OrderBy(a => a.Nombre)
                .ThenBy(a => a.Id)
                .Select(a => new ActividadConsulta
                {
                    ActividadId = a.Id,
                    Nombre = a.Nombre,
                    CapacidadMaxima = a.CapacidadMaxima
                })
                .ToList();
        }

        public List<InscripcionClienteConsulta> ObtenerInscripcionesConCliente()
        {
            return _datos.Inscripciones
                .Join(
                    _datos.Clientes,
                    i => i.ClienteId,
                    c => c.Id,
                    (i, c) => new InscripcionClienteConsulta
                    {
                        ActividadId = i.ActividadId,
                        ClienteId = i.ClienteId,
                        Dni = c.Dni,
                        Nombre = c.Nombre,
                        Apellido = c.Apellido
                    })
                .ToList();
        }

        public List<UltimaCuotaClienteConsulta> ObtenerUltimaCuotaPorClientes(IEnumerable<int> clienteIds)
        {
            LlamadasObtenerUltimaCuota++;

            List<int> ids = clienteIds == null
                ? new List<int>()
                : clienteIds.Distinct().ToList();

            if (ids.Count == 0)
            {
                return new List<UltimaCuotaClienteConsulta>();
            }

            return _datos.CuotasCliente
                .Where(cc => ids.Contains(cc.ClienteId))
                .GroupBy(cc => cc.ClienteId)
                .Select(g => g
                    .OrderByDescending(cc => cc.Id)
                    .Select(cc => new UltimaCuotaClienteConsulta
                    {
                        ClienteId = cc.ClienteId,
                        CuotaClienteId = cc.Id,
                        FechaVencimiento = cc.FechaVencimiento
                    })
                    .First())
                .ToList();
        }

        public List<SaldoPorTipoMovimientoConsulta> ObtenerTotalesMovimientosPorClientes(IEnumerable<int> clienteIds)
        {
            LlamadasObtenerTotalesMovimientos++;

            List<int> ids = clienteIds == null
                ? new List<int>()
                : clienteIds.Distinct().ToList();

            if (ids.Count == 0)
            {
                return new List<SaldoPorTipoMovimientoConsulta>();
            }

            return (from m in _datos.Movimientos
                    join cc in _datos.Cuentas on m.CuentaCorrienteId equals cc.Id
                    where ids.Contains(cc.ClienteId)
                    let tipoNombre = (m.TipoMovimiento ?? _datos.Tipos.FirstOrDefault(t => t.Id == m.TipoMovimientoId))?.Nombre
                    group m by new { cc.ClienteId, TipoMovimientoNombre = tipoNombre } into g
                    select new SaldoPorTipoMovimientoConsulta
                    {
                        ClienteId = g.Key.ClienteId,
                        TipoMovimientoNombre = g.Key.TipoMovimientoNombre,
                        ImporteTotal = g.Sum(x => x.Importe)
                    })
                    .ToList();
        }

        public List<string> ObtenerMetodosPagoDisponibles()
        {
            return _datos.Comprobantes
                .OfType<ReciboPago>()
                .Where(r => !string.IsNullOrEmpty(r.MetodoPago))
                .Select(r => r.MetodoPago)
                .Distinct()
                .OrderBy(m => m)
                .ToList();
        }

        public List<EmpleadoFiltroConsulta> ObtenerEmpleadosParaFiltro()
        {
            return _datos.Empleados
                .OrderBy(e => e.Apellido)
                .ThenBy(e => e.Nombre)
                .ThenBy(e => e.Id)
                .Select(e => new EmpleadoFiltroConsulta
                {
                    EmpleadoId = e.Id,
                    NombreCompleto = FormatearNombreCompleto(e.Apellido, e.Nombre)
                })
                .ToList();
        }

        public List<AsistenciaConsulta> ObtenerAsistencias(DateTime desde, DateTime hasta)
        {
            DateTime inicio = desde.Date;
            DateTime finExclusivo = hasta.Date.AddDays(1);

            return _datos.Asistencias
                .Where(a => a.FechaHora >= inicio && a.FechaHora < finExclusivo)
                .OrderByDescending(a => a.FechaHora)
                .Select(a =>
                {
                    Cliente cli = a.ClienteId.HasValue
                        ? _datos.Clientes.FirstOrDefault(c => c.Id == a.ClienteId.Value)
                        : null;
                    return new AsistenciaConsulta
                    {
                        FechaHora = a.FechaHora,
                        DniIngresado = a.DniIngresado,
                        ClienteId = a.ClienteId,
                        NombreCliente = cli?.Nombre,
                        ApellidoCliente = cli?.Apellido,
                        Resultado = a.Resultado,
                        Motivo = a.Motivo
                    };
                })
                .ToList();
        }

        public List<UltimaAsistenciaClienteConsulta> ObtenerUltimaAsistenciaPorClientes(IEnumerable<int> clienteIds)
        {
            List<int> ids = clienteIds == null
                ? new List<int>()
                : clienteIds.Distinct().ToList();

            if (ids.Count == 0)
            {
                return new List<UltimaAsistenciaClienteConsulta>();
            }

            return _datos.Asistencias
                .Where(a => a.ClienteId.HasValue
                    && ids.Contains(a.ClienteId.Value)
                    && string.Equals(a.Resultado, ResultadosAsistencia.Permitido, StringComparison.OrdinalIgnoreCase))
                .GroupBy(a => a.ClienteId.Value)
                .Select(g => new UltimaAsistenciaClienteConsulta
                {
                    ClienteId = g.Key,
                    UltimaFechaHora = g.Max(x => x.FechaHora)
                })
                .ToList();
        }

        public List<ClienteReporteConsulta> ObtenerTodosLosClientes()
        {
            return _datos.Clientes
                .OrderBy(c => c.Apellido)
                .ThenBy(c => c.Nombre)
                .ThenBy(c => c.Dni)
                .Select(c => new ClienteReporteConsulta
                {
                    ClienteId = c.Id,
                    Dni = c.Dni,
                    Nombre = c.Nombre,
                    Apellido = c.Apellido,
                    Telefono = c.Telefono
                })
                .ToList();
        }

        private static string FormatearNombreCompleto(string apellido, string nombre)
        {
            string ape = (apellido ?? string.Empty).Trim();
            string nom = (nombre ?? string.Empty).Trim();

            if (ape.Length > 0 && nom.Length > 0)
            {
                return ape + ", " + nom;
            }

            return ape.Length > 0 ? ape : nom;
        }
    }

    public class AsistenciaRepositorioEnMemoria : IAsistenciaRepositorio
    {
        private readonly DatosEnMemoria _datos;

        public AsistenciaRepositorioEnMemoria(DatosEnMemoria datos)
        {
            _datos = datos;
        }

        public bool Add(Asistencia asistencia)
        {
            asistencia.Id = _datos.Asistencias.Count == 0 ? 1 : _datos.Asistencias.Max(a => a.Id) + 1;
            _datos.Asistencias.Add(asistencia);
            return true;
        }

        public List<Asistencia> GetByRango(DateTime desde, DateTime hasta)
        {
            DateTime inicio = desde.Date;
            DateTime finExclusivo = hasta.Date.AddDays(1);
            return _datos.Asistencias
                .Where(a => a.FechaHora >= inicio && a.FechaHora < finExclusivo)
                .OrderByDescending(a => a.FechaHora)
                .ToList();
        }
    }
}
