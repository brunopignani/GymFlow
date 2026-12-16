namespace GymFlow.Dominio
{
    public static class CodigosPermiso
    {
        // Mostrador
        public const string InscripcionesVer = "INSCRIPCIONES_VER";
        public const string InscripcionesAlta = "INSCRIPCIONES_ALTA";
        public const string InscripcionesBaja = "INSCRIPCIONES_BAJA";
        public const string AutoingresoUsar = "AUTOINGRESO_USAR";

        // Gestión
        public const string ClientesVer = "CLIENTES_VER";
        public const string ClientesAlta = "CLIENTES_ALTA";
        public const string ClientesModificar = "CLIENTES_MODIFICAR";
        public const string ClientesBaja = "CLIENTES_BAJA";

        public const string ActividadesVer = "ACTIVIDADES_VER";
        public const string ActividadesAlta = "ACTIVIDADES_ALTA";
        public const string ActividadesModificar = "ACTIVIDADES_MODIFICAR";
        public const string ActividadesBaja = "ACTIVIDADES_BAJA";

        public const string CuotaVer = "CUOTA_VER";
        public const string CuotaEditarPrecio = "CUOTA_EDITAR_PRECIO";

        // Finanzas
        public const string CobroRegistrar = "COBRO_REGISTRAR";
        public const string CuentaCorrienteVer = "CUENTA_CORRIENTE_VER";
        public const string NotaCreditoEmitir = "NOTA_CREDITO_EMITIR";
        public const string AjusteCuentaRegistrar = "AJUSTE_CUENTA_REGISTRAR";
        public const string DebitoMensualEmitir = "DEBITO_MENSUAL_EMITIR";
        public const string MorososBaja = "MOROSOS_BAJA";

        // Reportes
        public const string ReporteOcupacionVer = "REPORTE_OCUPACION_VER";
        public const string ReporteOcupacionExportar = "REPORTE_OCUPACION_EXPORTAR";
        public const string ReporteFinancieroVer = "REPORTE_FINANCIERO_VER";
        public const string ReporteFinancieroExportar = "REPORTE_FINANCIERO_EXPORTAR";

        // Seguridad
        public const string UsuariosVer = "USUARIOS_VER";
        public const string UsuariosAlta = "USUARIOS_ALTA";
        public const string UsuariosModificar = "USUARIOS_MODIFICAR";
        public const string UsuariosBaja = "USUARIOS_BAJA";
        public const string UsuariosReactivar = "USUARIOS_REACTIVAR";
        public const string UsuariosResetearClave = "USUARIOS_RESETEAR_CLAVE";
        public const string UsuariosAsignarPermisos = "USUARIOS_ASIGNAR_PERMISOS";

        public const string GruposVer = "GRUPOS_VER";
        public const string GruposAlta = "GRUPOS_ALTA";
        public const string GruposModificar = "GRUPOS_MODIFICAR";
        public const string GruposCambiarEstado = "GRUPOS_CAMBIAR_ESTADO";
        public const string GruposEliminar = "GRUPOS_ELIMINAR";
        public const string GruposAsignarPermisos = "GRUPOS_ASIGNAR_PERMISOS";

        public const string AuditoriaSesionesVer = "AUDITORIA_SESIONES_VER";
        public const string AuditoriaClientesVer = "AUDITORIA_CLIENTES_VER";

        public const string RespaldoGenerar = "RESPALDO_GENERAR";
        public const string RespaldoRestaurar = "RESPALDO_RESTAURAR";
    }
}
