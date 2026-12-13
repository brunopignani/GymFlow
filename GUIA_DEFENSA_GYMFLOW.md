# Guía Maestra de Estudio para Defensa — GymFlow

> Documento de estudio progresivo basado exclusivamente en evidencia verificada del repositorio real de **GymFlow** y contrastado con la documentación del Trabajo de Diploma.

---

## Etapa 1 — Comprensión general y organización conceptual

### 1.1. Identidad del producto y problema que resuelve

**GymFlow** es una aplicación de escritorio (Windows Forms sobre .NET 8) orientada a la **gestión operativa, administrativa y financiera de un gimnasio**.

A partir de los módulos y pantallas verificados en el repositorio, resuelve los siguientes problemas cotidianos del negocio:
- **Administración de socios y oferta deportiva:** registro y mantenimiento de clientes (`GymFlow.InterfazUsuario/FrmClientes.cs`), catálogo de actividades (`GymFlow.InterfazUsuario/FrmActividades.cs`) e inscripción de clientes a actividades (`GymFlow.InterfazUsuario/FrmInscripciones.cs`).
- **Control de acceso en mostrador:** terminal de autoingreso para clientes (`GymFlow.InterfazUsuario/FrmAutoingreso.cs`).
- **Ciclo de facturación interna, cobranza y cuenta corriente:** definición del precio de la cuota mensual (`GymFlow.InterfazUsuario/FrmPrecioCuota.cs`), generación masiva de débitos mensuales (`GymFlow.InterfazUsuario/FrmDebitoMensual.cs`), registro de cobros (`GymFlow.InterfazUsuario/FrmCobro.cs`), seguimiento de cuenta corriente (`GymFlow.InterfazUsuario/FrmCuentaCorriente.cs`), emisión de notas de crédito (`GymFlow.InterfazUsuario/FrmNotaCredito.cs`), ajustes de cuenta (`GymFlow.InterfazUsuario/FrmAjusteCuenta.cs`) y baja masiva de inscripciones por morosidad (`GymFlow.InterfazUsuario/FrmBajaMorosos.cs`).
- **Control interno, reportes y continuidad operativa:** reportes financieros y de ocupación/morosidad (`GymFlow.InterfazUsuario/FrmReporteFinanciero.cs`, `GymFlow.InterfazUsuario/FrmReporteOcupacion.cs`), seguridad por usuarios y grupos (`GymFlow.InterfazUsuario/FrmUsuarios.cs`, `GymFlow.InterfazUsuario/FrmGrupos.cs`), auditoría (`GymFlow.InterfazUsuario/FrmAuditoria.cs`) y respaldo/restauración de base de datos (`GymFlow.InterfazUsuario/FrmRespaldo.cs`).

**Alcance real observado (fuera de alcance):**
En los proyectos inspeccionados no existen entidades, servicios ni formularios para facturación electrónica/fiscal ante organismos tributarios (los comprobantes modelados son internos: `NotaVenta`, `ReciboPago`, `NotaCredito`, `AjusteCuenta`), portales web o aplicaciones móviles para socios, venta de productos/inventario, liquidación de sueldos de empleados ni integración directa con molinetes o hardware físico de acceso.

### 1.2. Usuarios / actores del sistema

1. **Administrador** (`NombresGrupo.Administrador` en `GymFlow.Aplicacion/NombresGrupo.cs`):
   - Empleado con cuenta de usuario (`Empleado` + `Usuario`). Si al iniciar la aplicación no existe un administrador activo, se solicita crear el primero mediante `GymFlow.InterfazUsuario/FrmAdminInicial.cs` (`GymFlow.InterfazUsuario/Program.cs`).
   - Orientado a la administración general, configuración de seguridad (`USUARIOS_GESTIONAR`, `GRUPOS_GESTIONAR`), auditoría (`AUDITORIA_VER`), respaldos (`RESPALDO_GESTIONAR`), precios (`CUOTA_EDITAR_PRECIO`) y reportes (`REPORTES_VER`) definidos en `GymFlow.Dominio/CodigosPermiso.cs`.
2. **Recepcionista** (`NombresGrupo.Recepcionista` en `GymFlow.Aplicacion/NombresGrupo.cs`):
   - Empleado autenticado mediante `GymFlow.InterfazUsuario/FrmLogin.cs`.
   - Sus opciones visibles en `GymFlow.InterfazUsuario/FrmPrincipal.cs` se filtran dinámicamente según los permisos asignados a su grupo/usuario.
3. **Cliente / Socio en terminal de autoingreso**:
   - Interactúa indirectamente con el sistema a través de `GymFlow.InterfazUsuario/FrmAutoingreso.cs` (habilitada desde el menú `Mostrador -> Autoingreso` por un usuario autenticado con el permiso `CodigosPermiso.AutoingresoUsar`). No posee cuenta de `Usuario` propia.

### 1.3. Mapa de módulos funcionales y pantallas

En `GymFlow.InterfazUsuario/FrmPrincipal.cs`, la navegación principal se organiza en 5 menús de primer nivel (`Mostrador`, `Gestión`, `Finanzas` —con el submenú `Procesos masivos`—, `Reportes` y `Seguridad`), además de las pantallas de arranque y sesión:

| Módulo funcional | Qué permite hacer (en lenguaje de negocio) | Formularios principales (`GymFlow.InterfazUsuario`) | Servicios asociados (`GymFlow.Aplicacion`) |
| :--- | :--- | :--- | :--- |
| **Acceso e inicio del sistema** | Dar de alta al primer administrador, iniciar sesión, navegar por el menú según permisos y cambiar contraseña | `FrmAdminInicial.cs`, `FrmLogin.cs`, `FrmPrincipal.cs`, `FrmCambiarClave.cs` | `InicializadorDatosServicio.cs`, `UsuarioServicio.cs` |
| **Mostrador y autoingreso** | Inscribir clientes a actividades desde mostrador y operar la terminal de autoingreso de socios | `FrmInscripciones.cs`, `FrmAutoingreso.cs` | `InscripcionServicio.cs`, `ClienteServicio.cs`, `ActividadServicio.cs` |
| **Gestión comercial y operativa** | Administrar el padrón de clientes, el catálogo de actividades/cupos y el precio vigente de la cuota mensual | `FrmClientes.cs`, `FrmActividades.cs`, `FrmPrecioCuota.cs` | `ClienteServicio.cs`, `ActividadServicio.cs`, `InscripcionServicio.cs`, `CuotaServicio.cs` |
| **Finanzas y cuenta corriente** | Registrar cobros de cuotas, consultar movimientos y saldos de clientes, emitir notas de crédito y registrar ajustes de cuenta | `FrmCobro.cs`, `FrmCuentaCorriente.cs`, `FrmNotaCredito.cs`, `FrmAjusteCuenta.cs` | `CobroFacade.cs`, `CobroServicio.cs`, `CuentaCorrienteServicio.cs`, `NotaCreditoServicio.cs`, `AjusteCuentaServicio.cs`, `ClienteServicio.cs` |
| **Procesos masivos** *(submenú de Finanzas)* | Emitir el débito mensual de cuotas a clientes y dar de baja masivamente inscripciones por morosidad | `FrmDebitoMensual.cs`, `FrmBajaMorosos.cs` | `DebitoMensualServicio.cs`, `InscripcionServicio.cs` |
| **Reportes** | Consultar reportes financieros y reportes de ocupación de actividades y morosidad | `FrmReporteFinanciero.cs`, `FrmReporteOcupacion.cs` | `ReporteServicio.cs` *(y `ExportadorCsv.cs`)* |
| **Seguridad, auditoría y respaldo** | Administrar usuarios, grupos/permisos, consultar registros de auditoría y realizar resguardo/restauración de la base de datos | `FrmUsuarios.cs`, `FrmGrupos.cs`, `FrmAuditoria.cs`, `FrmRespaldo.cs` | `UsuarioServicio.cs`, `GrupoServicio.cs`, `AuditoriaServicio.cs`, `RespaldoServicio.cs` |

### 1.4. Conceptos principales del dominio (`GymFlow.Dominio`)

- **Personas:** `Persona` (datos base de individuo), `Cliente` (socio que contrata actividades y posee cuenta corriente), `Empleado` (personal que opera el sistema).
- **Operación del gimnasio:** `Actividad` (disciplina/clase con cupo), `Inscripcion` (vínculo cliente-actividad), `Cuota` (definición y precio vigente de membresía), `CuotaCliente` (asignación de cuota a un cliente con estado y vencimiento).
- **Finanzas y cuenta corriente:** `CuentaCorriente` (cuenta financiera del cliente), `Movimiento` (asiento individual de débito/crédito), `TipoMovimiento` (`DEBITO` o `CREDITO`), `Comprobante` (documento interno base), `NotaVenta` (comprobante de cargo de cuota por período), `ReciboPago` (comprobante de cobro), `NotaCredito` (comprobante que anula/compensa una nota de venta), `AjusteCuenta` (comprobante de corrección manual justificada).
- **Seguridad y permisos:** `Usuario` (credenciales de acceso de un empleado), `ComponentePermiso` (base jerárquica de permisos), `Grupo` (rol/agrupación de permisos), `Accion` (permiso puntual de operación), `Modulo` (área funcional en seguridad), `Formulario` (pantalla en el modelo de seguridad).
- **Auditoría:** `AuditoriaCliente` (historial de altas, bajas y modificaciones sobre clientes), `AuditoriaSesion` (historial de eventos `Login` y `Logout`).
- **Catálogos/constantes de soporte:** `CodigosPermiso`, `EstadosGrupo`, `EventosAuditoriaSesion`, `OperacionesAuditoria`.

### 1.5. Diagrama conceptual de módulos

```mermaid
flowchart LR
    subgraph M1["Mostrador y Autoingreso"]
        D1["Cliente / Inscripcion / Actividad"]
    end

    subgraph M2["Gestión Comercial y Operativa"]
        D2["Persona / Cliente / Actividad / Cuota / CuotaCliente"]
    end

    subgraph M3["Finanzas y Cuenta Corriente"]
        D3["CuentaCorriente / Movimiento / TipoMovimiento"]
        D4["Comprobante: NotaVenta, ReciboPago, NotaCredito, AjusteCuenta"]
    end

    subgraph M4["Procesos Masivos"]
        D5["CuotaCliente / NotaVenta / Inscripcion"]
    end

    subgraph M5["Reportes"]
        D6["Movimientos financieros / Ocupación y morosidad"]
    end

    subgraph M6["Seguridad, Auditoría y Respaldo"]
        D7["Empleado / Usuario / Grupo / Accion / Modulo / Formulario"]
        D8["AuditoriaCliente / AuditoriaSesion"]
    end

    M1 --- M2
    M2 --- M3
    M4 --- M3
    M5 --- M2
    M5 --- M3
    M6 --- M2
```

### 1.6. Preguntas de comprensión y ejercicios (Etapa 1)

**Preguntas conceptuales:**
1. ¿Qué diferencia conceptual existe en GymFlow entre una `Cuota` y una `CuotaCliente`, y por qué no alcanza con una sola entidad?
2. En el dominio financiero del gimnasio, ¿qué rol cumple cada uno de los cuatro comprobantes internos (`NotaVenta`, `ReciboPago`, `NotaCredito`, `AjusteCuenta`) respecto a la `CuentaCorriente`?
3. ¿Por qué el `Cliente` que usa `FrmAutoingreso` no tiene una entidad `Usuario` asociada, mientras que un `Empleado` sí puede tenerla?
4. ¿Qué problema administrativo resuelven los dos ítems de `Procesos masivos` (`Débito mensual` y `Baja de inscripciones por morosidad`) frente a las operaciones individuales de mostrador?
5. ¿Cuál es la responsabilidad general que separa a `GymFlow.Dominio`, `GymFlow.Abstracciones` y `GymFlow.Aplicacion` dentro de los 7 proyectos de la solución?

**Ejercicios cortos:**
1. **Pitch de 60 segundos:** Explicá con tus propias palabras qué es GymFlow, a quiénes está dirigido y qué ciclo operativo completo cubre dentro de un gimnasio.
2. **Mapeo de escenario de negocio:** Un socio reclama en recepción que se le cobró de más en su cuota del mes pasado y pide corregir su saldo; además, el administrador quiere verificar quién realizó esa corrección y revisar el impacto en los ingresos del mes. Indicá qué módulos funcionales, formularios de `GymFlow.InterfazUsuario` y conceptos de `GymFlow.Dominio` intervienen.

---

## Etapa 2 — Arquitectura y organización

### 2.1. Arquitectura N-Capas en GymFlow

GymFlow adopta una **arquitectura tradicional en N-Capas desacoplada mediante interfaces (DIP)**, organizada en proyectos separados por responsabilidad técnica y funcional dentro de `GymFlow.sln`:

1. **Capa de Presentación / Interfaz de Usuario (`GymFlow.InterfazUsuario`):** formularios WinForms, gestión visual de sesión y *Composition Root* en `Program.cs`.
2. **Capa de Aplicación / Lógica de Negocio (`GymFlow.Aplicacion`):** servicios de casos de uso, validaciones, reglas administrativas, fachada de cobros y DTOs de salida.
3. **Capa de Dominio (`GymFlow.Dominio`):** entidades del negocio, jerarquías y constantes de dominio sin dependencias externas.
4. **Capa de Abstracciones / Contratos (`GymFlow.Abstracciones`):** interfaces de repositorios, transacciones, contexto de usuario y modelos de consulta de reportes.
5. **Capa de Persistencia / Acceso a Datos (`GymFlow.Repositorio` + `GymFlow.ContextoBD`):** `DbContext` de Entity Framework Core, migraciones de SQL Server e implementaciones concretas de los repositorios y transacciones.
6. **Proyecto transversal de Pruebas (`GymFlow.Tests`):** batería MSTest con dobles en memoria.

**Por qué tiene sentido frente a Clean Architecture, Onion o Hexagonal en este proyecto:**
- En una aplicación de escritorio WinForms orientada a un negocio administrativo único (un gimnasio con reglas transaccionales de cuenta corriente, cobros, débitos masivos y seguridad local), el flujo natural es **UI → Aplicación → Abstracciones ← Repositorios/EF Core**.
- Una arquitectura en N-Capas con inversión de dependencias aporta el beneficio clave de desacoplar la lógica de negocio de SQL Server y EF Core (habilitando pruebas unitarias rápidas en memoria) sin introducir la sobrecarga de múltiples proyectos de puertos/adaptadores, *mediators* o mapeos redundantes entre capas que exigiría una arquitectura Hexagonal/Clean estricta para un sistema de este porte.

### 2.2. Responsabilidades de los 7 proyectos

| Proyecto (`.csproj`) | Framework | Responsabilidad principal verificada en el código | Qué NO debe hacer este proyecto (límites) |
| :--- | :--- | :--- | :--- |
| `GymFlow.Dominio/GymFlow.Dominio.csproj` | `net8.0` | Definir las 23 entidades del negocio (`Persona`, `Cliente`, `Comprobante`, `CuentaCorriente`, `Grupo`, etc.) y constantes del dominio (`CodigosPermiso`, `EstadosGrupo`, `OperacionesAuditoria`, `EventosAuditoriaSesion`). | No debe conocer EF Core, SQL Server, WinForms, servicios de aplicación ni interfaces de repositorios. |
| `GymFlow.Abstracciones/GymFlow.Abstracciones.csproj` | `net8.0` | Definir los 18 contratos `I*Repositorio`, `ITransaccionBD`, `IContextoUsuarioActual` y modelos de consulta (`ModelosConsultaReporte.cs`). | No debe contener implementaciones concretas de acceso a datos, lógica de negocio ni referencias a EF Core o UI. |
| `GymFlow.Aplicacion/GymFlow.Aplicacion.csproj` | `net8.0` | Implementar los servicios de negocio (`*Servicio.cs`, `CobroFacade.cs`), validaciones (`ValidacionesDatos.cs`), seguridad (`ClaveSegura.cs`, `Autorizacion.cs`), DTOs de resultado y `ExportadorCsv.cs`. | No debe referenciar a `GymFlow.Repositorio`, `GymFlow.ContextoBD` ni controles de `System.Windows.Forms`. |
| `GymFlow.ContextoBD/GymFlow.ContextoBD.csproj` | `net8.0` | Proveer `GymFlowDbContext` con `Microsoft.EntityFrameworkCore` y `Microsoft.EntityFrameworkCore.SqlServer` (`8.0.10`) y alojar la carpeta `Migrations/`. | No debe contener reglas de negocio de los casos de uso ni lógica de interfaz de usuario. |
| `GymFlow.Repositorio/GymFlow.Repositorio.csproj` | `net8.0` | Implementar las 18 clases `*Repositorio.cs` y `TransaccionBD.cs` sobre `GymFlowDbContext` (o SQL Server en `RespaldoRepositorio`). | No debe orquestar casos de uso ni contener reglas de interfaz de usuario o autorización de menús. |
| `GymFlow.InterfazUsuario/GymFlow.InterfazUsuario.csproj` | `net8.0-windows` (`WinExe`) | Proveer los 21 formularios WinForms (`Frm*.cs`), gestionar el estado visual de sesión (`SesionActual.cs`, `ContextoUsuarioActual.cs`), actuar como *Composition Root* (`Program.cs`) y proveer `GymFlowDbContextFactory.cs` en tiempo de diseño. | No debe contener lógica de negocio compleja ni consultas directas a base de datos (delega en servicios de `Aplicacion`). |
| `GymFlow.Tests/GymFlow.Tests.csproj` | `net8.0` | Ejecutar pruebas automatizadas con MSTest (`*Tests.cs`), utilizando dobles en memoria (`RepositoriosEnMemoria.cs`, `ContextoUsuarioEnMemoria.cs`). | No debe formar parte del despliegue productivo ni contener lógica de aplicación productiva. |

### 2.3. Dependencias reales entre proyectos (`ProjectReference`)

Listado exacto verificado en los 7 archivos `.csproj`:

- **`GymFlow.Dominio.csproj`**: sin `<ProjectReference>` (raíz pura del grafo de dependencias).
- **`GymFlow.Abstracciones.csproj`**: referencia a `GymFlow.Dominio`.
- **`GymFlow.Aplicacion.csproj`**: referencia a `GymFlow.Abstracciones` y `GymFlow.Dominio`.
- **`GymFlow.ContextoBD.csproj`**: referencia a `GymFlow.Dominio`.
- **`GymFlow.Repositorio.csproj`**: referencia a `GymFlow.Abstracciones`, `GymFlow.Dominio` y `GymFlow.ContextoBD`.
- **`GymFlow.InterfazUsuario.csproj`**: referencia a `GymFlow.Abstracciones`, `GymFlow.Dominio`, `GymFlow.ContextoBD`, `GymFlow.Repositorio` y `GymFlow.Aplicacion` (además del paquete `Microsoft.EntityFrameworkCore.Design` `8.0.10`).
- **`GymFlow.Tests.csproj`**: referencia a `GymFlow.Abstracciones`, `GymFlow.Dominio`, `GymFlow.Aplicacion` y `GymFlow.ContextoBD`.

**Por qué `GymFlow.Aplicacion` NO referencia a `GymFlow.Repositorio` ni a `GymFlow.ContextoBD`:**
Para cumplir con el Principio de Inversión de Dependencias (DIP). Los servicios de `GymFlow.Aplicacion` dependen únicamente de las abstracciones (`I*Repositorio`, `ITransaccionBD`, `IContextoUsuarioActual`) definidas en `GymFlow.Abstracciones` y de las entidades de `GymFlow.Dominio`. Así, la lógica de negocio permanece aislada del motor de base de datos (SQL Server) y del ORM (EF Core), lo que permite sustituir los repositorios reales por dobles en memoria en `GymFlow.Tests`.

**Por qué `GymFlow.InterfazUsuario` SÍ referencia a `GymFlow.Repositorio` y `GymFlow.ContextoBD`:**
Por dos razones concretas verificadas en el código:
1. **Rol de *Composition Root*:** en `GymFlow.InterfazUsuario/Program.cs` se arma el contenedor `ServiceCollection` de `Microsoft.Extensions.DependencyInjection` (`8.0.1`), donde es imprescindible conocer las clases concretas (`GymFlowDbContext`, `*Repositorio`, `TransaccionBD`) para asociarlas a sus interfaces (`I*Repositorio`, `ITransaccionBD`).
2. **Soporte de herramientas de diseño y migraciones de EF Core:** `GymFlow.InterfazUsuario.csproj` incluye `Microsoft.EntityFrameworkCore.Design` (`8.0.10`) y la clase `GymFlow.InterfazUsuario/GymFlowDbContextFactory.cs` (`IDesignTimeDbContextFactory<GymFlowDbContext>`), que actúa como proyecto de inicio para crear y aplicar migraciones sobre `GymFlowDbContext`.

**Diagrama de dependencias reales (`ProjectReference`):**

```mermaid
flowchart TB
    UI["GymFlow.InterfazUsuario (WinForms / Composition Root)"]
    TESTS["GymFlow.Tests (MSTest)"]
    APP["GymFlow.Aplicacion"]
    REPO["GymFlow.Repositorio"]
    CTX["GymFlow.ContextoBD (EF Core 8.0.10)"]
    ABS["GymFlow.Abstracciones"]
    DOM["GymFlow.Dominio"]

    UI --> APP
    UI --> REPO
    UI --> CTX
    UI --> ABS
    UI --> DOM

    TESTS --> APP
    TESTS --> CTX
    TESTS --> ABS
    TESTS --> DOM

    APP --> ABS
    APP --> DOM

    REPO --> ABS
    REPO --> CTX
    REPO --> DOM

    CTX --> DOM
    ABS --> DOM
```

### 2.4. Inversión de dependencias (DIP), Inyección de dependencias (DI), Interfaces y Repositorios

- **Aplicación de DIP mediante `GymFlow.Abstracciones`:**
  Todos los servicios de `GymFlow.Aplicacion` declaran sus dependencias como campos `private readonly` tipados contra interfaces de `GymFlow.Abstracciones` (por ejemplo, `IClienteRepositorio`, `ICuentaCorrienteRepositorio`, `ITransaccionBD`, `IContextoUsuarioActual`). El único caso donde un servicio depende de otro servicio concreto es dentro de la propia capa `Aplicacion` (como `CobroFacade` respecto a `ClienteServicio`, `CobroServicio` y `CuentaCorrienteServicio`, o `CobroServicio` respecto a `DebitoMensualServicio`).

- **Registro en el *Composition Root* (`GymFlow.InterfazUsuario/Program.cs`):**
  El contenedor se construye con `ServiceCollection` y `ServiceProviderOptions` configuradas con `ValidateScopes = true` y `ValidateOnBuild = true` (lo que detecta en tiempo de arranque dependencias faltantes o errores de ciclo de vida como dependencias cautivas). Los ciclos de vida reales verificados son:
  - **`Scoped` — `GymFlowDbContext`:** registrado con `AddDbContext<GymFlowDbContext>(...)`. Al ser `Scoped`, comparte una única instancia de contexto por ámbito (`IServiceScope`) y evita conflictos de concurrencia entre operaciones de una misma unidad de trabajo.
  - **`Scoped` — `IContextoUsuarioActual`, los 18 repositorios (`I*Repositorio`), `ITransaccionBD`, los 15 servicios (`*Servicio`) y `CobroFacade`:** deben compartir el mismo alcance que `GymFlowDbContext` para operar sobre la misma instancia de contexto y transacción dentro de cada sesión/operación, sin quedar atrapados en un `Singleton` (lo que provocaría un `DbContext` cautivo y desincronizado).
  - *Nota particular verificada:* `IRespaldoRepositorio` se registra también como `Scoped` mediante fábrica explícita (`_ => new RespaldoRepositorio(ConfiguracionBD.CadenaConexion)`).
  - **`Transient` — los 21 formularios `Frm*`:** cada apertura de formulario obtiene una instancia nueva y limpia, evitando reutilizar controles WinForms ya cerrados o dispuestos (`Disposed`).
  - **Ámbitos (`CreateScope()`) en `Program.cs`:** se crea un `alcanceInicial` para ejecutar `InicializadorDatosServicio` y, si no existe administrador activo, `FrmAdminInicial`; luego, dentro de un bucle `while (true)`, se crea un `IServiceScope` nuevo por cada sesión (`FrmLogin` + `FrmPrincipal`).

- **Papel de interfaces y repositorios (mecanismo arquitectónico, no patrón GoF):**
  El uso de interfaces (`GymFlow.Abstracciones`), repositorios (`GymFlow.Repositorio`) y el contenedor de DI (`Microsoft.Extensions.DependencyInjection`) son **mecanismos arquitectónicos** de desacoplamiento y acceso a datos, **no patrones GoF** (los patrones GoF del sistema, como Singleton, Composite, Observer y Facade, se analizarán en la Etapa 3). Los repositorios encapsulan las consultas y persistencia sobre entidades de dominio sin exponer `DbContext` a la capa de aplicación.

### 2.5. Relación con mantenimiento, pruebas y escalabilidad

- **Pruebas sin SQL Server:** Gracias a que `GymFlow.Aplicacion` depende solo de `GymFlow.Abstracciones` y `GymFlow.Dominio`, el proyecto `GymFlow.Tests` implementa las 18 interfaces de repositorio y `ITransaccionBD` en `GymFlow.Tests/RepositoriosEnMemoria.cs` (junto con `ContextoUsuarioEnMemoria.cs`). Esto permite probar reglas de negocio, seguridad y validaciones en memoria sin levantar una instancia de SQL Server.
- **Mantenimiento:** La separación en 7 proyectos acota el impacto de los cambios: modificar una consulta SQL/EF Core afecta a `GymFlow.Repositorio` o `GymFlow.ContextoBD` sin tocar formularios ni servicios; agregar una nueva pantalla requiere sumar un `Frm*` y registrarlo en `Program.cs`.
- **Limitaciones / puntos de concentración observados:**
  - Los servicios de `GymFlow.Aplicacion` son clases concretas (no tienen interfaces propias `I*Servicio`), por lo que los formularios dependen directamente de las clases de `Aplicacion`.
  - El alcance (`IServiceScope`) principal vive durante toda la sesión de `FrmPrincipal` (`while (true)` en `Program.cs`), lo que implica que `GymFlowDbContext` y los servicios `Scoped` permanecen vivos mientras dure la sesión del usuario, requiriendo cuidado en el manejo del tracking de EF Core (aspecto a profundizar en la Etapa 4).
  - `GymFlow.Tests.csproj` conserva una referencia a `GymFlow.ContextoBD.csproj` además de `Aplicacion`, `Abstracciones` y `Dominio`.

### 2.6. Clasificación de evidencia y contraste con documentación (págs. 46–49)

- **Hechos comprobados en el código:**
  - Los 7 `.csproj` y sus `<ProjectReference>` exactos descritos en la sección 2.3.
  - `GymFlow.Aplicacion` no tiene referencias a `GymFlow.Repositorio` ni a `GymFlow.ContextoBD`.
  - `GymFlow.InterfazUsuario/Program.cs` implementa el *Composition Root* con `ServiceCollection`, `ValidateScopes = true`, `ValidateOnBuild = true`, `AddDbContext<GymFlowDbContext>`, servicios/repositorios `Scoped` y formularios `Transient`.
  - `GymFlow.InterfazUsuario/GymFlowDbContextFactory.cs` implementa `IDesignTimeDbContextFactory<GymFlowDbContext>` para herramientas de diseño de EF Core.
  - `GymFlow.Tests/RepositoriosEnMemoria.cs` implementa en memoria las interfaces de `GymFlow.Abstracciones`.

- **Afirmaciones de la documentación (págs. 46–49) no verificadas en esta etapa:**
  - El texto narrativo exacto de las páginas 46–49 del documento impreso/PDF del Trabajo de Diploma (no incluido en el repositorio de código).
  - La ejecución real de la suite `GymFlow.Tests` o de las migraciones contra SQL Server Express (se respeta la restricción de solo lectura sin ejecutar migraciones ni alterar la BD).

- **Inferencias:**
  - *(Inferencia)* El motivo arquitectónico de mantener un `IServiceScope` por sesión completa (`FrmLogin` + `FrmPrincipal`) responde a simplificar el ciclo de vida en una aplicación WinForms de escritorio con sesión única activa por ventana principal.

- **Diferencias detectadas entre documentación y código:**
  - En el código real, el proyecto de contratos se llama `GymFlow.Abstracciones` y el de contexto EF Core se llama `GymFlow.ContextoBD` (separado de `GymFlow.Repositorio`), conformando exactamente los 7 proyectos de `GymFlow.sln`.
  - `GymFlow.Tests.csproj` incluye una `<ProjectReference>` a `GymFlow.ContextoBD.csproj`, aunque los dobles de prueba en `RepositoriosEnMemoria.cs` implementan las interfaces de `GymFlow.Abstracciones` sin depender de SQL Server.

### 2.7. Preguntas de comprensión y ejercicios (Etapa 2)

**Preguntas conceptuales y técnicas (incluyendo justificación tipo tribunal):**
1. *(Tipo tribunal)* ¿Por qué eligieron una arquitectura tradicional en N-Capas con inversión de dependencias (`GymFlow.Abstracciones`) en lugar de una arquitectura Hexagonal o Clean Architecture completa para GymFlow?
2. ¿Por qué `GymFlow.Aplicacion` no referencia a `GymFlow.Repositorio` ni a `GymFlow.ContextoBD`, pero `GymFlow.InterfazUsuario` sí los referencia a ambos?
3. En `Program.cs` se configuran `ValidateScopes = true` y `ValidateOnBuild = true`. ¿Qué tipo de errores de configuración de DI previenen estas dos opciones al iniciar la aplicación?
4. ¿Por qué `GymFlowDbContext`, los repositorios y los servicios están registrados como `Scoped` mientras que los 21 formularios `Frm*` están registrados como `Transient`?
5. ¿Por qué es incorrecto afirmar ante el tribunal que "Repository" o "Inyección de Dependencias" son patrones GoF? ¿Cuál es su categoría técnica correcta?

**Ejercicios prácticos:**
1. **Análisis de ruptura arquitectónica:** Supongamos que un desarrollador agrega `<ProjectReference Include="..\GymFlow.Repositorio\GymFlow.Repositorio.csproj" />` dentro de `GymFlow.Aplicacion.csproj` e instancia `new ClienteRepositorio(...)` dentro de `ClienteServicio`. ¿Qué principio se rompe y qué impacto concreto tendría sobre `GymFlow.Tests` y sobre la acoplabilidad con EF Core/SQL Server?
2. **Análisis de ciclo de vida DI:** Si alguien cambiara el registro de `CobroServicio` en `Program.cs` de `AddScoped<CobroServicio>()` a `AddSingleton<CobroServicio>()`, manteniendo `GymFlowDbContext` como `Scoped`, ¿qué ocurriría al construir el `ServiceProvider` con `ValidateScopes = true` y por qué sería peligroso si no estuviera validado?

---

## Etapa 3 — Patrones de diseño GoF aplicados

### 3.1. Singleton (Creacional)

- **Problema concreto que resuelve en GymFlow:**
  Mantener una única fuente de verdad en memoria para el estado de la sesión autenticada del usuario actual (`EmpleadoActual`, `UsuarioId`, `EmpleadoId`, `NombreUsuario` y su conjunto de permisos efectivos `Permisos`) accesible desde múltiples formularios WinForms (`FrmLogin`, `FrmPrincipal`, `FrmCobro`, `FrmAjusteCuenta`, `FrmCambiarClave`, `FrmGrupos`, `FrmUsuarios`) y desde la capa de aplicación a través de `IContextoUsuarioActual`.
- **Qué es el patrón y cómo funciona conceptualmente en este contexto:**
  Singleton garantiza que una clase tenga una única instancia en todo el proceso y provee un punto de acceso global a ella. En `GymFlow.InterfazUsuario/SesionActual.cs`, `SesionActual` es `public sealed`, posee constructor privado y utiliza `Lazy<SesionActual>` expuesto mediante `public static SesionActual Instancia`, protegiendo las lecturas y escrituras de estado con un objeto de bloqueo (`_bloqueo`). Además, `ContextoUsuarioActual` (`GymFlow.InterfazUsuario/ContextoUsuarioActual.cs`) adapta `SesionActual.Instancia` a la interfaz `IContextoUsuarioActual` (`GymFlow.Abstracciones/IContextoUsuarioActual.cs`) para que `GymFlow.Aplicacion` consulte la identidad y permisos sin acoplarse a `InterfazUsuario`.
- **Por qué tiene sentido utilizarlo en GymFlow:**
  GymFlow es una aplicación de escritorio WinForms monousuario por instancia de proceso: en un momento dado hay una única sesión activa en pantalla y múltiples formularios `Transient` necesitan consultar quién está operando (por ejemplo, `EmpleadoId` al cobrar o ajustar cuentas) o cerrar la sesión sin pasar el objeto usuario manualmente por todos los constructores.
- **Alternativas que podrían existir:**
  1. *Servicio de sesión registrado como `Scoped` en DI:* evitaría el acceso estático global (`SesionActual.Instancia`), pero exigiría inyectarlo explícitamente en cada formulario y en `Program.cs` (que hoy consulta `SesionActual.Instancia.EmpleadoActual` fuera del alcance de `FrmPrincipal` para decidir si reabre `FrmLogin`).
  2. *Variables estáticas sueltas:* más frágil, sin encapsulación, sin sincronización (`lock`) y sin posibilidad de exponer eventos de instancia (`PermisosActualizados`).
- **Ventajas y limitaciones reales:**
  - *Ventajas:* inicialización perezosa y segura para hilos (`Lazy<T>` + `lock`), punto único para iniciar/cerrar sesión y adaptar hacia `IContextoUsuarioActual`.
  - *Limitaciones:* alcance limitado al proceso local de Windows Forms (no aplica a entornos web multi-usuario concurrentes); acoplamiento directo a `SesionActual.Instancia` en varios formularios (`FrmLogin`, `FrmPrincipal`, `FrmCobro`, `FrmAjusteCuenta`, `FrmCambiarClave`, `FrmGrupos`, `FrmUsuarios`), lo que dificulta pruebas unitarias de UI sin abstraerlo (en `GymFlow.Tests`, la capa de aplicación se prueba aislando este Singleton mediante `ContextoUsuarioEnMemoria` sobre `IContextoUsuarioActual`); no existen pruebas automatizadas de UI para `SesionActual`.
- **Clases participantes y responsabilidades:**

| Ruta exacta | Clase / Interfaz | Rol GoF | Responsabilidad general |
| :--- | :--- | :--- | :--- |
| `GymFlow.InterfazUsuario/SesionActual.cs` | `SesionActual` | **Singleton** | Mantiene la única instancia de sesión del proceso (`Lazy<SesionActual>`), sus permisos efectivos y sincroniza su acceso. |
| `GymFlow.InterfazUsuario/ContextoUsuarioActual.cs` | `ContextoUsuarioActual` | **Cliente / Adaptador hacia DI** | Expone los datos de `SesionActual.Instancia` implementando `IContextoUsuarioActual` para los servicios de aplicación. |
| `GymFlow.Abstracciones/IContextoUsuarioActual.cs` | `IContextoUsuarioActual` | **Abstracción consumida por Aplicación** | Desacopla `GymFlow.Aplicacion` del Singleton concreto de la capa UI. |
| `GymFlow.InterfazUsuario/FrmLogin.cs`, `FrmPrincipal.cs`, `FrmCobro.cs`, `FrmAjusteCuenta.cs`, `FrmCambiarClave.cs`, `FrmGrupos.cs`, `FrmUsuarios.cs`, `Program.cs` | Formularios / Arranque | **Clientes del Singleton** | Inician, consultan, actualizan o cierran la sesión activa mediante `SesionActual.Instancia`. |

- **Diagrama estructural:**

```mermaid
classDiagram
    class SesionActual {
        -static Lazy~SesionActual~ _instancia
        -SesionActual()
        +static SesionActual Instancia
        +EmpleadoActual
        +Permisos
        +Iniciar()
        +ActualizarPermisos()
        +TienePermiso()
        +CerrarSesion()
    }
    class IContextoUsuarioActual {
        <<interface>>
        +EstaAutenticado
        +UsuarioId
        +EmpleadoId
        +NombreUsuario
        +TienePermiso()
    }
    class ContextoUsuarioActual {
        +EstaAutenticado
        +UsuarioId
        +EmpleadoId
        +NombreUsuario
        +TienePermiso()
    }
    class FormulariosUI {
        <<WinForms>>
    }

    IContextoUsuarioActual <|.. ContextoUsuarioActual
    ContextoUsuarioActual --> SesionActual : consulta Instancia
    FormulariosUI --> SesionActual : usa Instancia
```

---

### 3.2. Composite (Estructural)

- **Problema concreto que resuelve en GymFlow:**
  Modelar y evaluar permisos de acceso de forma uniforme cuando un `Usuario` puede tener asignados tanto permisos individuales (`Accion`) como roles/agrupaciones (`Grupo`), y a su vez un `Grupo` puede contener acciones y otros `Grupo` anidados (`Subgrupos`) en múltiples niveles.
- **Qué es el patrón y cómo funciona conceptualmente en este contexto:**
  Composite permite componer objetos en estructuras jerárquicas (árboles o grafos dirigidos acíclicos) para tratar de manera uniforme a objetos individuales (hojas) y a composiciones de objetos (compuestos). En `GymFlow.Dominio`, `ComponentePermiso` define la operación común `ObtenerCodigosPermiso()` y `TienePermiso(string codigo)`. `Accion` es la hoja (devuelve su propio `Codigo`), mientras que `Grupo` es el compuesto (reúne las acciones directas y las de sus `Subgrupos` activos mediante `ObtenerHijos()`). Finalmente, `Usuario` agrega una colección de `Grupo` y otra de `Accion` directas, tratándolas uniformemente como `ComponentePermiso` en `ObtenerPermisosEfectivos()`.
- **Por qué tiene sentido utilizarlo en GymFlow:**
  Permite construir roles reutilizables y jerárquicos (por ejemplo, subgrupos funcionales dentro de roles más amplios) sin duplicar lógica condicional según el nivel de anidamiento al calcular los permisos efectivos de un usuario.
- **Alternativas que podrían existir:**
  1. *Modelo plano Usuario–Rol–Permiso (un solo nivel de grupos):* más simple de persistir, pero impide heredar o componer subgrupos dentro de otros grupos.
  2. *Lista plana de permisos directos por usuario:* obliga a replicar manualmente cada permiso en cada empleado, aumentando errores administrativos.
- **Ventajas y limitaciones reales:**
  - *Ventajas:* evaluación uniforme recursiva (`ComponentePermiso`); corte automático de ramas cuando un grupo tiene `Estado != EstadosGrupo.Activo`; soporte para grafos dirigidos acíclicos (DAG) donde un mismo subgrupo es compartido por dos ramas sin bloquearse, evitando a la vez bucles infinitos mediante el seguimiento del camino de ancestros (`gruposVisitados` en `Grupo.cs`); cobertura verificada por 12 tests unitarios en `GymFlow.Tests/CompositePermisosTests.cs` (incluyendo 3 niveles, grupos inactivos, DAG y detección de ciclos).
  - *Limitaciones:* la evaluación recursiva exige que la jerarquía completa de grupos y subgrupos esté cargada en memoria al calcular permisos; la persistencia de relaciones recursivas/auto-referenciales en BD requiere configuración específica (a revisar en Etapa 4).
- **Clases participantes y responsabilidades:**

| Ruta exacta | Clase / Interfaz | Rol GoF | Responsabilidad general |
| :--- | :--- | :--- | :--- |
| `GymFlow.Dominio/ComponentePermiso.cs` | `ComponentePermiso` | **Component** | Clase abstracta base que declara la interfaz común para obtener códigos de permiso y verificar un permiso. |
| `GymFlow.Dominio/Accion.cs` | `Accion` | **Leaf (Hoja)** | Representa un permiso atómico asociado a un `Formulario`; devuelve su código individual. |
| `GymFlow.Dominio/Grupo.cs` | `Grupo` | **Composite (Compuesto)** | Agrupa colecciones de `Accion` y `Subgrupos`, delegando recursivamente la recolección de códigos y controlando estado activo y ciclos. |
| `GymFlow.Dominio/Usuario.cs` | `Usuario` | **Cliente del Composite** | Combina `Grupos` y `AccionesDirectas` como `ComponentePermiso` para calcular `ObtenerPermisosEfectivos()`. |
| `GymFlow.Tests/CompositePermisosTests.cs` | `CompositePermisosTests` | **Verificación (Tests)** | Valida hojas, jerarquías multinivel, grupos inactivos, DAGs, ciclos y cálculo efectivo en `Usuario`. |

- **Diagrama estructural:**

```mermaid
classDiagram
    class ComponentePermiso {
        <<abstract>>
        +int Id
        +string Nombre
        +ObtenerCodigosPermiso()
        +TienePermiso(codigo)
    }
    class Accion {
        +string Codigo
        +int FormularioId
        +ObtenerCodigosPermiso(gruposVisitados)
    }
    class Grupo {
        +string Descripcion
        +string Estado
        +ICollection~Accion~ Acciones
        +ICollection~Grupo~ Subgrupos
        +ObtenerHijos()
        +ObtenerCodigosPermiso(gruposVisitados)
    }
    class Usuario {
        +ICollection~Grupo~ Grupos
        +ICollection~Accion~ AccionesDirectas
        +ObtenerComponentes()
        +ObtenerPermisosEfectivos()
        +TienePermiso(codigo)
    }

    ComponentePermiso <|-- Accion
    ComponentePermiso <|-- Grupo
    Grupo o-- Accion : Acciones
    Grupo o-- Grupo : Subgrupos
    Usuario --> ComponentePermiso : usa
```

---

### 3.3. Observer (Comportamental)

- **Problema concreto que resuelve en GymFlow:**
  Cuando un administrador modifica los permisos de un grupo (`FrmGrupos`) o cambia la asignación de grupos/permisos de su propio usuario (`FrmUsuarios`) durante una sesión abierta, el menú principal (`FrmPrincipal`) debe actualizar inmediatamente la visibilidad de sus opciones sin obligar al usuario a cerrar sesión y volver a ingresar.
- **Qué es el patrón y cómo funciona conceptualmente en este contexto:**
  Observer define una dependencia uno-a-muchos entre un sujeto (publicador) y sus observadores (suscriptores), de modo que cuando el sujeto cambia de estado, notifica automáticamente a todos los interesados. En GymFlow está implementado mediante el mecanismo idiomático de eventos de .NET (`event Action`): `SesionActual` expone `public event Action PermisosActualizados` y lo dispara (`PermisosActualizados?.Invoke()`) al invocar `ActualizarPermisos(...)`. `FrmPrincipal` se suscribe en su constructor (`+= OnPermisosActualizados`), se desuscribe al cerrarse (`-= OnPermisosActualizados` en `FrmPrincipal_FormClosed`) y ejecuta `AplicarPermisosMenu()` (con `BeginInvoke` si corresponde al hilo de UI).
- **Por qué tiene sentido utilizarlo en GymFlow:**
  Desacopla los formularios secundarios de administración (`FrmGrupos`, `FrmUsuarios`) respecto de `FrmPrincipal`: los formularios de seguridad no necesitan conocer la existencia de `FrmPrincipal` ni manipular sus controles `MenuStrip`; simplemente actualizan los permisos en `SesionActual.Instancia`.
- **Alternativas que podrían existir:**
  1. *Refrescar menús manualmente al cerrar el diálogo (`ShowDialog`):* obligaría a `FrmPrincipal` a saber qué formularios alteran permisos y no cubriría cambios disparados desde otros flujos.
  2. *Exigir relogin tras modificar permisos:* degrada la experiencia de uso para el administrador.
  3. *Implementar interfaces `ISujeto` / `IObservador` personalizadas:* más verboso en C# cuando `event Action` resuelve el mismo contrato de forma nativa.
- **Ventajas y limitaciones reales:**
  - *Ventajas:* bajo acoplamiento entre `FrmPrincipal` y los formularios de seguridad; desuscripción explícita en `FrmPrincipal_FormClosed` que evita fugas de memoria; verificación de hilo de interfaz (`InvokeRequired` / `BeginInvoke`).
  - *Limitaciones:* el evento se dispara únicamente dentro del mismo proceso (`SesionActual`), por lo que si otro usuario administrador modifica permisos desde otra computadora conectada a la misma base de datos, esta sesión no recibirá notificación automática; además, `FrmPrincipal` no cuenta con pruebas automatizadas de UI en `GymFlow.Tests`.
- **Clases participantes y responsabilidades:**

| Ruta exacta | Clase / Interfaz | Rol GoF | Responsabilidad general |
| :--- | :--- | :--- | :--- |
| `GymFlow.InterfazUsuario/SesionActual.cs` | `SesionActual` | **Subject (Sujeto / Publicador)** | Declara el evento `PermisosActualizados` y notifica a los suscriptores al ejecutar `ActualizarPermisos`. |
| `GymFlow.InterfazUsuario/FrmPrincipal.cs` | `FrmPrincipal` | **ConcreteObserver (Observador)** | Se suscribe a `PermisosActualizados`, reacciona en `OnPermisosActualizados` recalculando la visibilidad de menús y se desuscribe al cerrar. |
| `GymFlow.InterfazUsuario/FrmGrupos.cs`, `GymFlow.InterfazUsuario/FrmUsuarios.cs` | `FrmGrupos`, `FrmUsuarios` | **Disparadores de cambio de estado** | Recalcular los permisos efectivos del usuario actual cuando corresponde y llaman a `SesionActual.Instancia.ActualizarPermisos(...)`. |

- **Diagrama estructural:**

```mermaid
classDiagram
    class SesionActual {
        <<Subject>>
        +event Action PermisosActualizados
        +ActualizarPermisos(nuevosPermisos)
    }
    class FrmPrincipal {
        <<Observer>>
        -OnPermisosActualizados()
        -AplicarPermisosMenu()
        -FrmPrincipal_FormClosed()
    }
    class FrmGrupos {
        <<Trigger>>
    }
    class FrmUsuarios {
        <<Trigger>>
    }

    FrmPrincipal --> SesionActual : suscribe / desuscribe PermisosActualizados
    FrmGrupos --> SesionActual : llama ActualizarPermisos()
    FrmUsuarios --> SesionActual : llama ActualizarPermisos()
```

---

### 3.4. Facade (Estructural)

- **Problema concreto que resuelve en GymFlow:**
  La pantalla de cobros (`FrmCobro.cs`) necesita realizar varias operaciones coordinadas que en la capa de aplicación están repartidas en tres servicios distintos: buscar al cliente por DNI (`ClienteServicio`), consultar el estado/resumen de cobro, medios de pago válidos y registrar el pago (`CobroServicio`), y recuperar el último `ReciboPago` emitido desde los movimientos de cuenta corriente (`CuentaCorrienteServicio`).
- **Qué es el patrón y cómo funciona conceptualmente en este contexto:**
  Facade ofrece una interfaz unificada y simplificada frente a un conjunto de interfaces o subsistemas complejos. `CobroFacade` (`GymFlow.Aplicacion/CobroFacade.cs`) recibe por inyección de dependencias `ClienteServicio`, `CobroServicio` y `CuentaCorrienteServicio`, y expone a `FrmCobro` operaciones de alto nivel orientadas al caso de uso de cobranza (`BuscarClienteParaCobro`, `ObtenerMediosPagoValidos`, `ObtenerResumenCobro`, `RegistrarCobro`, `ObtenerUltimoRecibo`) devolviendo DTOs consolidados (`ResultadoConsultaCobro`, `ResultadoRegistroCobro`).
- **Por qué tiene sentido utilizarlo en GymFlow:**
  Evita que el formulario WinForms `FrmCobro` dependa de tres servicios distintos y contenga lógica de coordinación (como consultar cliente + resumen en un paso, o registrar el cobro y luego buscar el recibo resultante y el resumen actualizado).
- **Alternativas que podrían existir:**
  1. *Inyectar los 3 servicios directamente en `FrmCobro`:* traslada la coordinación de negocio al formulario WinForms, acoplando la UI a la estructura interna de la capa de aplicación y dificultando las pruebas unitarias de esa coordinación.
  2. *Unificar todo en un único `CobroServicio` gigante:* violaría la cohesión de `ClienteServicio` y `CuentaCorrienteServicio`, concentrando responsabilidades ajenas al cobro.
- **Ventajas y limitaciones reales:**
  - *Ventajas:* `FrmCobro` depende únicamente de `CobroFacade`; la coordinación entre los tres servicios queda encapsulada en `GymFlow.Aplicacion` y está cubierta por 10 tests unitarios en `GymFlow.Tests/CobroFacadeTests.cs`.
  - *Limitaciones:* `CobroFacade` depende de clases de servicio concretas (`ClienteServicio`, `CobroServicio`, `CuentaCorrienteServicio`) y no implementa una interfaz `ICobroFacade`; además, en `RegistrarCobro` la obtención posterior del `ReciboPago` se realiza fuera de la operación booleana de `CobroServicio`, capturando excepciones al recuperar el recibo para no ocultar un cobro ya registrado.
- **Clases participantes y responsabilidades:**

| Ruta exacta | Clase / Interfaz | Rol GoF | Responsabilidad general |
| :--- | :--- | :--- | :--- |
| `GymFlow.Aplicacion/CobroFacade.cs` | `CobroFacade` | **Facade** | Unifica y coordina las operaciones de consulta de cliente, resumen, registro de cobro y recuperación de recibo para la UI. |
| `GymFlow.Aplicacion/ClienteServicio.cs` | `ClienteServicio` | **Subsistema** | Provee la búsqueda del cliente por DNI. |
| `GymFlow.Aplicacion/CobroServicio.cs` | `CobroServicio` | **Subsistema** | Provee medios de pago válidos, resumen de cobro y registro efectivo del cobro. |
| `GymFlow.Aplicacion/CuentaCorrienteServicio.cs` | `CuentaCorrienteServicio` | **Subsistema** | Provee los movimientos de cuenta corriente para localizar el último `ReciboPago`. |
| `GymFlow.InterfazUsuario/FrmCobro.cs` | `FrmCobro` | **Client** | Consume únicamente a `CobroFacade` para operar la pantalla de cobros. |
| `GymFlow.Tests/CobroFacadeTests.cs` | `CobroFacadeTests` | **Verificación (Tests)** | Valida los escenarios de consulta, registro, rechazos y obtención del último recibo sobre la fachada. |

- **Diagrama estructural:**

```mermaid
classDiagram
    class FrmCobro {
        <<Client>>
        -CobroFacade _cobroFacade
    }
    class CobroFacade {
        <<Facade>>
        -ClienteServicio _clienteServicio
        -CobroServicio _cobroServicio
        -CuentaCorrienteServicio _cuentaCorrienteServicio
        +ObtenerMediosPagoValidos()
        +BuscarClienteParaCobro(dni)
        +ObtenerResumenCobro(clienteId)
        +RegistrarCobro(clienteId, empleadoId, importe, metodoPago)
        +ObtenerUltimoRecibo(clienteId)
    }
    class ClienteServicio {
        <<Subsystem>>
    }
    class CobroServicio {
        <<Subsystem>>
    }
    class CuentaCorrienteServicio {
        <<Subsystem>>
    }

    FrmCobro --> CobroFacade : usa
    CobroFacade --> ClienteServicio : delega búsqueda
    CobroFacade --> CobroServicio : delega cobro y resumen
    CobroFacade --> CuentaCorrienteServicio : consulta movimientos
```

---

### 3.5. Delimitación: qué NO es un patrón GoF en GymFlow

| Elemento en el código | Clasificación técnica real | Por qué NO es un patrón GoF |
| :--- | :--- | :--- |
| `*Repositorio` / `I*Repositorio` (`GymFlow.Repositorio`, `GymFlow.Abstracciones`) | **Patrón arquitectónico / de acceso a datos** (*Repository*, Martin Fowler – PoEAA) | No pertenece al catálogo de los 23 patrones GoF; abstrae la persistencia de entidades. |
| `ServiceCollection` / DI en `Program.cs` | **Principio y mecanismo arquitectónico** (IoC / Inyección de Dependencias) | Es una técnica de inversión de control e infraestructura de composición, no un patrón GoF. |
| `Resultado*`, `Resumen*`, `Detalle*`, `ReporteDtos.cs` (`GymFlow.Aplicacion`) | **Objetos de transferencia de datos** (DTOs – PoEAA) | Son estructuras de datos sin comportamiento complejo para transportar resultados entre capas. |
| `ITransaccionBD` / `TransaccionBD` (`GymFlow.Abstracciones`, `GymFlow.Repositorio`) | **Mecanismo de infraestructura / Unidad de trabajo explícita** | Encapsula el manejo transaccional de base de datos (`DbContext`), no es un patrón GoF. |
| `GymFlowDbContextFactory` (`GymFlow.InterfazUsuario/GymFlowDbContextFactory.cs`) | **Fábrica de tiempo de diseño de EF Core** (`IDesignTimeDbContextFactory<T>`) | Es un contrato de herramientas CLI/migraciones de Entity Framework Core, no una implementación de *Factory Method* o *Abstract Factory* GoF de dominio. |

---

### 3.6. Clasificación de evidencia y contraste con documentación (págs. 72–74 y 86)

- **Hechos comprobados en el código:**
  - **Singleton:** `GymFlow.InterfazUsuario/SesionActual.cs` (`sealed`, constructor privado, `Lazy<SesionActual>`, `lock`).
  - **Composite:** `GymFlow.Dominio/ComponentePermiso.cs`, `Accion.cs`, `Grupo.cs` (con `Subgrupos` y control de ciclos en DAG) y `Usuario.cs`; 12 tests en `GymFlow.Tests/CompositePermisosTests.cs`.
  - **Observer:** evento `PermisosActualizados` en `SesionActual.cs`, suscripción/desuscripción en `FrmPrincipal.cs` (`OnPermisosActualizados`, `FrmPrincipal_FormClosed`) y disparo en `FrmGrupos.cs` y `FrmUsuarios.cs`.
  - **Facade:** `GymFlow.Aplicacion/CobroFacade.cs` coordinando `ClienteServicio`, `CobroServicio` y `CuentaCorrienteServicio`, registrado como `Scoped` en `Program.cs`, consumido por `FrmCobro.cs` y cubierto por 10 tests en `GymFlow.Tests/CobroFacadeTests.cs`.
- **Afirmaciones de la documentación (págs. 72–74 y 86) no verificadas directamente en archivo:**
  - La redacción exacta y diagramas impresos de las páginas 72–74 y 86 del documento de Trabajo de Diploma (no forman parte de este repositorio de código).
- **Inferencias:**
  - *(Inferencia)* La presencia de `CobroFacade` específicamente en el módulo de cobros (mientras otros formularios como `FrmNotaCredito` o `FrmAjusteCuenta` inyectan 3 servicios directamente) sugiere que el patrón Facade se aplicó puntualmente donde la coordinación de consulta + cobro + recibo justificaba encapsular un flujo compuesto y probarlo de forma aislada.
- **Diferencias detectadas entre documentación y código:**
  - No se detectaron contradicciones en la existencia de los 4 patrones GoF documentados (`Singleton`, `Composite`, `Observer`, `Facade`): todos están implementados explícitamente en el código fuente.
  - Como precisión técnica importante frente a descripciones genéricas: `SesionActual` (Singleton + Subject de Observer) reside en `GymFlow.InterfazUsuario` y no en `Dominio`/`Aplicacion`, comunicándose hacia `Aplicacion` a través de `ContextoUsuarioActual : IContextoUsuarioActual`; y `Grupo` (Composite) no forma únicamente un árbol estricto, sino un **DAG** con detección de ciclos por rama (`gruposVisitados`).

---

### 3.7. Preguntas de comprensión y ejercicios (Etapa 3)

**Preguntas tipo tribunal:**
1. *(Singleton)* ¿Por qué `SesionActual` está implementada en `GymFlow.InterfazUsuario` y cómo logra `GymFlow.Aplicacion` leer el usuario actual sin violar la separación de capas ni depender de WinForms?
2. *(Composite)* ¿Cómo resuelve `Grupo.ObtenerCodigosPermiso` la diferencia entre un subgrupo compartido por dos ramas válidas (DAG) y una referencia circular (ciclo)?
3. *(Observer)* ¿Por qué en `FrmPrincipal` es fundamental desuscribirse del evento `SesionActual.Instancia.PermisosActualizados` en `FrmPrincipal_FormClosed`, y qué ocurre en escenarios de múltiples hilos o múltiples PCs?
4. *(Facade)* ¿Qué problema le resuelve `CobroFacade` a `FrmCobro` que `CobroServicio` por sí solo no resolvía?
5. *(Alternativas)* ¿Qué desventaja tendría reemplazar `CobroFacade` por inyectar `ClienteServicio`, `CobroServicio` y `CuentaCorrienteServicio` directamente en `FrmCobro` (tal como hacen otros formularios)?
6. *(Límites / falsos patrones)* Si un miembro del tribunal pregunta por qué `ClienteRepositorio` o `ServiceCollection` no figuran en el capítulo de patrones GoF, ¿cómo lo justificás con precisión técnica?

**Ejercicios de comparación:**
1. **Comparación `CobroFacade` vs. `CobroServicio`:** Elaborá un cuadro comparativo breve indicando qué responsabilidad tiene `CobroServicio`, qué responsabilidad agrega `CobroFacade`, qué devuelve cada uno y por qué `CobroFacade` depende de tres servicios.
2. **Comparación DAG vs. Ciclo en `Grupo`:** Dibujá o describí dos escenarios con 3 grupos (`G1`, `G2`, `G3`): uno donde `G3` sea un subgrupo compartido válidamente (DAG) y otro donde exista un ciclo (`G1 -> G2 -> G1`), explicando qué hace el parámetro `gruposVisitados` en cada caso.

---

## Etapa 4 — Modelo de datos, EF Core, migraciones y transacciones

### 4.1. Modelo de dominio: entidades, relaciones y responsabilidades

Las 23 entidades de `GymFlow.Dominio` se agrupan en cinco subdominios:
- **Personas:** `Persona` (base), `Cliente` y `Empleado`.
- **Operación del gimnasio:** `Actividad`, `Inscripcion`, `Cuota` y `CuotaCliente`.
- **Finanzas, cuenta corriente y comprobantes:** `CuentaCorriente`, `Movimiento`, `TipoMovimiento`, `Comprobante` (base abstracta), `NotaVenta`, `ReciboPago`, `NotaCredito` y `AjusteCuenta`.
- **Seguridad y permisos:** `Usuario`, `ComponentePermiso` (base abstracta), `Grupo`, `Accion`, `Modulo` y `Formulario`.
- **Auditoría:** `AuditoriaCliente` y `AuditoriaSesion`.

**Jerarquías de herencia reales en el dominio y por qué existen:**
1. **`Persona` → `Cliente`, `Empleado`:**
   - `Persona` concentra los atributos de identidad comunes (`Id`, `Dni`, `Nombre`, `Apellido`, `Telefono`, y el vínculo opcional `UsuarioId`/`Usuario`). `Cliente` agrega sus colecciones operativas (`Inscripciones`, `CuotasCliente`) y su `Cuenta` (`CuentaCorriente`), mientras que `Empleado` agrega sus `Recibos` emitidos.
   - *Por qué:* evita duplicar datos personales y permite que el DNI sea único a nivel global (`Persona.Dni`), manteniendo la posibilidad de que una persona tenga credenciales `Usuario` sin mezclar roles operativos con administrativos.
2. **`Comprobante` (abstracta) → `NotaVenta`, `ReciboPago`, `NotaCredito`, `AjusteCuenta`:**
   - `Comprobante` encapsula los atributos comunes a todo documento interno (`Id`, `Numero`, `FechaEmision`, `Total`), y cada subclase añade únicamente sus datos específicos (`CuotaClienteId` y `Periodo` en `NotaVenta`; `MetodoPago` y `EmpleadoId` en `ReciboPago`; `Motivo` y `NotaVentaId` en `NotaCredito`; `Motivo` y `EmpleadoId` en `AjusteCuenta`).
   - *Por qué:* permite que `Movimiento` apunte polimórficamente a cualquier `Comprobante` (`ComprobanteId`) sin crear cuatro claves foráneas anulables distintas en `Movimiento`.
3. **`ComponentePermiso` (abstracta) → `Grupo`, `Accion`:**
   - Jerarquía del patrón Composite (analizada en Etapa 3) para evaluar permisos de manera uniforme en memoria.

**Distribución de responsabilidades (Entidades vs. Servicios):**
- La mayoría de las entidades de `GymFlow.Dominio` son modelos de datos con estado y relaciones, con excepción de la jerarquía de seguridad (`ComponentePermiso`, `Accion`, `Grupo`, `Usuario`), que encapsula la lógica recursiva de resolución de permisos (`ObtenerCodigosPermiso`, `ObtenerPermisosEfectivos`, `TienePermiso`).
- Las reglas de negocio que involucran múltiples entidades, validaciones cruzadas, numeración, cálculos de saldo o persistencia transaccional (cobros, débito mensual, notas de crédito, ajustes, inscripciones con cupo) viven en los servicios de `GymFlow.Aplicacion`.

### 4.2. Persistencia con Entity Framework Core y Code First

- **Qué significa Code First en GymFlow y rol de `GymFlowDbContext`:**
  El modelo de clases de `GymFlow.Dominio` define la estructura lógica que `GymFlowDbContext` (`GymFlow.ContextoBD/GymFlowDbContext.cs`) traduce a tablas, columnas, índices y restricciones de SQL Server mediante **Fluent API** en `OnModelCreating` (con 22 `DbSet<T>` declarados).

- **Traducción del modelo de dominio al esquema relacional (verificado en `OnModelCreating`):**
  - **Estrategia de herencia TPT (Table-Per-Type):**
    - `Persona` usa `UseTptMappingStrategy().ToTable("Personas")`, con tablas hijas `"Clientes"` y `"Empleados"` unidas por clave compartida.
    - `Comprobante` usa `UseTptMappingStrategy().ToTable("T_COMPROBANTE")`, con tablas hijas `"T_RECIBO_PAGO"`, `"T_NOTA_CREDITO"`, `"T_NOTA_VENTA"` y `"T_AJUSTE_CUENTA"`.
    - *Excepción en seguridad:* `ComponentePermiso` es ignorada en EF Core (`modelBuilder.Ignore<ComponentePermiso>()`), por lo que `Accion` (`"T_ACCION"`) y `Grupo` (`"T_GRUPO"`) se mapean como tablas independientes sin tabla base.
  - **Tablas intermedias muchos-a-muchos (claves compuestas):**
    - `T_GRUPO_ACCION` (`GrupoId`, `AccionId`), `T_GRUPO_GRUPO` (`GrupoPadreId`, `GrupoHijoId` con restricción `CK_T_GRUPO_GRUPO_NoAutoReferencia`: `[GrupoPadreId] <> [GrupoHijoId]`), `T_USUARIO_GRUPO` (`UsuarioId`, `GrupoId`) y `T_USUARIO_ACCION` (`UsuarioId`, `AccionId`).
  - **Precisión decimal, índices únicos y restricciones:**
    - `HasPrecision(18, 2)` para importes (`Cuota.Precio`, `Movimiento.Importe`, `Comprobante.Total`).
    - Índices únicos en `Persona.Dni`, `Comprobante.Numero` (`HasMaxLength(11)`), `NotaVenta` sobre `{ CuotaClienteId, Periodo }` (evita facturar dos veces el mismo período para una cuota) y catálogos de seguridad (`Modulo.Nombre`, `Formulario { ModuloId, Nombre }`, `Accion.Codigo`, `Grupo.Nombre`).
    - Uso de `DeleteBehavior.Restrict` / `NoAction` en relaciones críticas (`AjusteCuenta.Empleado`, `NotaCredito.NotaVenta`, seguridad y auditoría) para impedir borrados en cascada accidentales.
  - **Secuencias SQL:**
    - Definidas en migraciones (`dbo.Seq_ReciboPago`, `dbo.Seq_NotaVenta`, `dbo.Seq_NotaCredito` en `20261115191151_AgregarPeriodoYNumeracionSegura.cs`, y `dbo.Seq_AjusteCuenta` en `20261125103459_AgregarAjusteCuenta.cs`) para generar numeración correlativa segura de comprobantes.

- **Migraciones en `GymFlow.ContextoBD/Migrations` y particularidad crítica:**
  Existen 9 migraciones fechadas entre el `02/11/2026` y el `26/11/2026` que reflejan la evolución del modelo (incluyendo `20261123154325_EliminarEntidadPago.cs`, `20261125103459_AgregarAjusteCuenta.cs`, `20261126134839_AgregarSeguridadComposite.cs` y `20261126210532_AgregarAuditoria.cs`).
  **Limitación verificada:** la primera migración (`20261102200704_ActualizacionNotasCreditoYFechaVencimiento.cs`) **no es una migración inicial (`InitialCreate`)**: exige explícitamente que `dbo.T_NOTA_CREDITO`, `dbo.T_NOTA_VENTA` y `dbo.CuotasCliente` ya existan en la base de datos. Por lo tanto, las migraciones actuales son **incrementales sobre una base preexistente** y no crean el esquema completo desde cero sobre una base vacía.

### 4.3. Repositorios y manejo transaccional

- **Inventario de repositorios (18 repositorios + transacción):**

| Interfaz (`GymFlow.Abstracciones`) | Implementación (`GymFlow.Repositorio`) | Área / Agregado que encapsula |
| :--- | :--- | :--- |
| `IPersonaRepositorio` | `PersonaRepositorio` | Datos base de `Persona` (unicidad de DNI y consultas base) |
| `IClienteRepositorio` | `ClienteRepositorio` | Padrón de `Cliente` y consultas asociadas |
| `IEmpleadoRepositorio` | `EmpleadoRepositorio` | Padrón de `Empleado` |
| `IUsuarioRepositorio` | `UsuarioRepositorio` | Cuentas `Usuario` y sus relaciones de seguridad |
| `IGrupoRepositorio` | `GrupoRepositorio` | `Grupo`, subgrupos y acciones asociadas |
| `IAccionRepositorio` | `AccionRepositorio` | Catálogo de `Accion`, `Formulario` y `Modulo` |
| `IActividadRepositorio` | `ActividadRepositorio` | Catálogo de `Actividad` |
| `IInscripcionRepositorio` | `InscripcionRepositorio` | `Inscripcion` de clientes en actividades |
| `ICuotaRepositorio` | `CuotaRepositorio` | Definición y precio de `Cuota` |
| `ICuotaClienteRepositorio` | `CuotaClienteRepositorio` | `CuotaCliente` (estado y vencimiento por cliente) |
| `ICuentaCorrienteRepositorio` | `CuentaCorrienteRepositorio` | `CuentaCorriente` por cliente |
| `IMovimientoRepositorio` | `MovimientoRepositorio` | `Movimiento` de cuenta corriente |
| `ITipoMovimientoRepositorio` | `TipoMovimientoRepositorio` | Catálogo `TipoMovimiento` (`DEBITO` / `CREDITO`) |
| `IComprobanteRepositorio` | `ComprobanteRepositorio` | `Comprobante` y subclases (`NotaVenta`, `ReciboPago`, `NotaCredito`) y secuencias |
| `IAjusteCuentaRepositorio` | `AjusteCuentaRepositorio` | `AjusteCuenta` |
| `IAuditoriaRepositorio` | `AuditoriaRepositorio` | `AuditoriaSesion` y `AuditoriaCliente` |
| `IReporteRepositorio` | `ReporteRepositorio` | Consultas agregadas para reportes (`ModelosConsultaReporte`) |
| `IRespaldoRepositorio` | `RespaldoRepositorio` | Operaciones de backup y restore sobre SQL Server |
| `ITransaccionBD` | `TransaccionBD` | Control explícito de transacciones sobre `GymFlowDbContext` |

- **Por qué existen repositorios sobre EF Core:**
  Aunque `DbContext` ya implementa internamente un patrón Repository/Unit of Work, encapsularlo detrás de interfaces en `GymFlow.Abstracciones` evita que `GymFlow.Aplicacion` dependa de `Microsoft.EntityFrameworkCore` o de `GymFlowDbContext`, permitiendo reemplazar la persistencia real por `RepositoriosEnMemoria.cs` en `GymFlow.Tests`.

- **Manejo transaccional (`ITransaccionBD` / `TransaccionBD`):**
  - En `GymFlow.Repositorio/TransaccionBD.cs`, `TransaccionBD` recibe el mismo `GymFlowDbContext` `Scoped` que los repositorios.
  - Cuando un caso de uso modifica múltiples entidades/repositorios en una sola operación atómica (por ejemplo, emitir un comprobante, registrar el movimiento, actualizar la cuota y/o auditar), `IniciarTransaccion()` abre una `IDbContextTransaction` (con soporte opcional de `IsolationLevel`).
  - `ConfirmarTransaccion()` ejecuta `Commit()` y libera la transacción.
  - `RevertirTransaccion()` ejecuta `Rollback()` si hay una transacción activa **y llama a `_contexto.ChangeTracker.Clear()`**. Este paso es esencial porque el `DbContext` tiene ciclo de vida `Scoped` por sesión: si no se limpiara el `ChangeTracker` tras un fallo/rollback, entidades inválidas o a medio modificar quedarían rastreadas en memoria y contaminarían operaciones posteriores de la misma sesión.

### 4.4. Diagrama conceptual Dominio → Persistencia

```mermaid
erDiagram
    Personas ||--o| Clientes : "TPT"
    Personas ||--o| Empleados : "TPT"
    Usuarios |o--o| Personas : "UsuarioId (opcional)"

    Clientes ||--|| T_CUENTA_CORRIENTE : "1 a 1"
    Clientes ||--o{ CuotasCliente : "tiene"
    Cuotas ||--o{ CuotasCliente : "define precio"
    Clientes ||--o{ Inscripciones : "realiza"
    Actividades ||--o{ Inscripciones : "recibe"

    T_CUENTA_CORRIENTE ||--o{ T_MOVIMIENTO : "registra"
    T_TIPO_MOVIMIENTO ||--o{ T_MOVIMIENTO : "clasifica"
    T_COMPROBANTE ||--o{ T_MOVIMIENTO : "respalda"

    T_COMPROBANTE ||--o| T_NOTA_VENTA : "TPT"
    T_COMPROBANTE ||--o| T_RECIBO_PAGO : "TPT"
    T_COMPROBANTE ||--o| T_NOTA_CREDITO : "TPT"
    T_COMPROBANTE ||--o| T_AJUSTE_CUENTA : "TPT"

    CuotasCliente ||--o{ T_NOTA_VENTA : "periodo unico"
    T_NOTA_VENTA ||--o{ T_NOTA_CREDITO : "anula/compensa"
    Empleados ||--o{ T_RECIBO_PAGO : "emite"
    Empleados ||--o{ T_AJUSTE_CUENTA : "autoriza"

    Usuarios ||--o{ T_USUARIO_GRUPO : "tiene"
    T_GRUPO ||--o{ T_USUARIO_GRUPO : "asigna"
    T_GRUPO ||--o{ T_GRUPO_GRUPO : "jerarquia DAG"
    T_GRUPO ||--o{ T_GRUPO_ACCION : "incluye"
    T_ACCION ||--o{ T_GRUPO_ACCION : "pertenece"
    T_MODULO ||--o{ T_FORMULARIO : "agrupa"
    T_FORMULARIO ||--o{ T_ACCION : "expone"
```

### 4.5. Clasificación de evidencia y contraste con documentación

- **Hechos comprobados en el código:**
  - `GymFlow.ContextoBD/GymFlowDbContext.cs`: 22 `DbSet<T>`, estrategia TPT (`UseTptMappingStrategy()`) para `Persona` y `Comprobante`, `Ignore<ComponentePermiso>()`, tablas puente con claves compuestas (`T_GRUPO_ACCION`, `T_GRUPO_GRUPO` con `HasCheckConstraint`, `T_USUARIO_GRUPO`, `T_USUARIO_ACCION`), precisión `(18,2)` en importes e índices únicos (`Dni`, `Numero`, `{ CuotaClienteId, Periodo }`, etc.).
  - `GymFlow.ContextoBD/Migrations/`: 9 migraciones incrementales; la primera (`20261102200704_ActualizacionNotasCreditoYFechaVencimiento.cs`) valida la preexistencia de tablas previas, y las migraciones de `20261115191151` y `20261125103459` crean las secuencias `Seq_ReciboPago`, `Seq_NotaVenta`, `Seq_NotaCredito` y `Seq_AjusteCuenta`.
  - `GymFlow.Repositorio/TransaccionBD.cs`: implementa `ITransaccionBD` con `BeginTransaction`, `Commit`, `Rollback` y `_contexto.ChangeTracker.Clear()`.
- **Afirmaciones de la documentación no verificadas en esta etapa:**
  - El esquema exacto de la base preexistente anterior al `02/11/2026` y los scripts manuales de creación inicial que pudieran existir fuera del historial de `Migrations/`.
- **Inferencias:**
  - *(Inferencia)* La nomenclatura mixta de tablas (`Personas`/`Clientes`/`Empleados`/`CuotasCliente` en PascalCase plural vs. `T_COMPROBANTE`, `T_MOVIMIENTO`, `T_GRUPO`, `T_AUDITORIA_SESION` en prefijo `T_` mayúsculas) refleja la evolución incremental del esquema original hacia las convenciones aplicadas en los módulos posteriores de finanzas, seguridad y auditoría.
- **Diferencias detectadas entre documentación y código:**
  - Si la documentación presenta el proyecto como un esquema Code First ejecutable desde cero con `Update-Database` sobre una base vacía, el código real muestra que las 9 migraciones actuales son **incrementales** y asumen tablas base previas.
  - `ComponentePermiso` es clase base en el dominio, pero en persistencia EF Core la ignora (`Ignore<ComponentePermiso>()`) y no usa TPT para ella (a diferencia de `Persona` y `Comprobante`).

### 4.6. Preguntas de comprensión y ejercicios (Etapa 4)

**Preguntas conceptuales y técnicas:**
1. ¿Por qué `Persona` y `Comprobante` usan estrategia **TPT (`UseTptMappingStrategy`)** en `GymFlowDbContext`, mientras que `ComponentePermiso` se ignora explícitamente en EF Core?
2. ¿Qué problema de negocio resuelve el índice único compuesto `{ CuotaClienteId, Periodo }` en `NotaVenta`?
3. ¿Por qué `T_GRUPO_GRUPO` tiene `DeleteBehavior.NoAction` y un `CHECK` constraint `[GrupoPadreId] <> [GrupoHijoId]` en SQL Server?
4. ¿Por qué GymFlow implementa repositorios e `ITransaccionBD` si `DbContext` ya es en sí mismo un Repository/Unit of Work?
5. ¿Qué riesgo concreto existe en GymFlow si `TransaccionBD.RevertirTransaccion()` hiciera `Rollback()` sin llamar a `_contexto.ChangeTracker.Clear()`?

**Ejercicios cortos:**
1. **Justificación de diseño:** Explicá en 4–5 líneas por qué `Comprobante` se modeló como clase abstracta con 4 subclases TPT (`NotaVenta`, `ReciboPago`, `NotaCredito`, `AjusteCuenta`) en lugar de una única tabla plana con muchas columnas anulables, vinculándolo con la relación hacia `Movimiento`.
2. **Diagnóstico de migraciones:** Si un evaluador descarga el repositorio en una PC nueva con una base de datos SQL Server completamente vacía y ejecuta `Update-Database`, ¿qué ocurriría al intentar aplicar `20261102200704_ActualizacionNotasCreditoYFechaVencimiento.cs` y por qué?

---

## Etapa 5 — Seguridad, autorización y auditoría

### 5.1. Autenticación, protección de claves y autorización

- **Protección de contraseñas (`GymFlow.Aplicacion/ClaveSegura.cs`):**
  - Algoritmo: **PBKDF2 con SHA-256** (`Rfc2898DeriveBytes.Pbkdf2`), **100.000 iteraciones**, sal aleatoria criptográfica de **16 bytes** (`RandomNumberGenerator.GetBytes`) y hash de **32 bytes**.
  - Formato persistido: `"PBKDF2$100000$<salBase64>$<hashBase64>"`.
  - Verificación en tiempo constante: utiliza `CryptographicOperations.FixedTimeEquals` para evitar ataques de temporización (*timing attacks*).

- **Autenticación vs. Autorización:**
  - **Autenticación:** verifica la identidad del `Usuario` (y su `Empleado` activo asociado) mediante `FrmLogin` y `UsuarioServicio`, cargando sus permisos efectivos en `SesionActual.Instancia`.
  - **Autorización:** verifica si el usuario autenticado posee un código de permiso específico (`CodigosPermiso`) para ejecutar una operación.
  - **Por qué se valida en `GymFlow.Aplicacion` y no solo en WinForms:** ocultar ítems del menú en `FrmPrincipal.cs` es una medida de experiencia de usuario (UX), no una barrera de seguridad. Los servicios de aplicación validan permisos mediante `Autorizacion.Tiene(IContextoUsuarioActual, codigoPermiso)` (`GymFlow.Aplicacion/Autorizacion.cs`) o verificaciones directas sobre `_contextoUsuario` (como en `RespaldoServicio.cs` y `AuditoriaServicio.cs`), garantizando que la regla se cumpla incluso si un servicio es invocado desde otro flujo o test.

- **Limitaciones reales verificadas:**
  - No hay política de complejidad mínima obligatoria de contraseña (más allá de validaciones básicas de no vacío/longitud en `ValidacionesDatos.cs`).
  - No existe bloqueo automático de cuenta tras múltiples intentos fallidos de inicio de sesión ni caducidad periódica de contraseñas.
  - La actualización en caliente de permisos (`Observer` en `SesionActual`) es local al proceso actual y no sincroniza sesiones abiertas en otras PCs.

### 5.2. Auditoría

- **Ámbitos auditados y datos registrados:**
  1. **Auditoría de sesiones (`GymFlow.Dominio/AuditoriaSesion.cs`):** registra eventos `Login` y `Logout` (`EventosAuditoriaSesion`) con `FechaHora`, `TipoEvento`, `UsuarioId`, `EmpleadoId` y `NombreUsuario`.
  2. **Auditoría de clientes (`GymFlow.Dominio/AuditoriaCliente.cs`):** registra operaciones `Alta`, `Modificacion` y `Baja` (`OperacionesAuditoria`) con `FechaHora`, `Operacion`, `ClienteId`, `DniCliente`, `UsuarioId`, `EmpleadoId`, `NombreUsuario` y snapshots antes/después en `ValoresAnteriores` y `ValoresNuevos`.
  - **Datos sensibles excluidos:** no se registran contraseñas, hashes ni sales en ninguna tabla de auditoría.

- **Garantías de integridad y limitaciones:**
  - En `UsuarioServicio.cs`, si falla el registro de auditoría durante el inicio de sesión, se lanza `AuditoriaLoginException` (`GymFlow.Aplicacion/AuditoriaLoginException.cs`), impidiendo que un usuario ingrese sin dejar rastro de auditoría.
  - En `ClienteServicio.cs`, la operación sobre el cliente y su registro de auditoría comparten el contexto transaccional.
  - **Limitación explícita:** la auditoría dedicada cubre únicamente **sesiones** y **ABM de clientes**. No existen tablas de auditoría dedicadas para cambios de grupos/permisos, edición de precio de cuota, cobros, notas de crédito o ajustes de cuenta (aunque los comprobantes financieros conservan `FechaEmision` y `EmpleadoId`).
  - La consulta desde `FrmAuditoria.cs` / `AuditoriaServicio.cs` está protegida por `CodigosPermiso.AuditoriaVer`.

### 5.3. Respaldo y restauración

- **Funcionamiento conceptual (`RespaldoServicio.cs`, `RespaldoRepositorio.cs`, `FrmRespaldo.cs`):**
  - El servicio exige el permiso `CodigosPermiso.RespaldoGestionar` y extensión `.bak`.
  - **Respaldo (`GenerarRespaldo`):** conecta a la base `master` y ejecuta `BACKUP DATABASE [<base>] TO DISK = @ruta WITH INIT, CHECKSUM, STATS = 10`.
  - **Restauración (`RestaurarRespaldo`):** verifica que el archivo exista, valida su integridad y pertenencia, limpia los pools de conexiones (`SqlConnection.ClearAllPools()`), pasa la base a `SINGLE_USER WITH ROLLBACK IMMEDIATE`, ejecuta `RESTORE DATABASE [<base>] FROM DISK = @ruta WITH FILE = @posicion, REPLACE` y restablece `MULTI_USER` en el bloque `finally`.

- **Protecciones implementadas y riesgos operativos:**
  - *Protecciones:* validación del nombre de base de datos con expresión regular (`^[A-Za-z0-9_]+$`), consulta de ruta por defecto (`SERVERPROPERTY('InstanceDefaultBackupPath')`), inspección previa con `RESTORE HEADERONLY` (exige exactamente 1 conjunto de respaldo, `BackupType = 1` completo y coincidencia con el nombre de la base activa) y verificación de checksum con `RESTORE VERIFYONLY ... WITH CHECKSUM`.
  - *Riesgos y requisitos operativos:* la cuenta del servicio de SQL Server (por ejemplo `NT SERVICE\MSSQL$SQLEXPRESS`) debe tener permisos NTFS de lectura/escritura sobre la carpeta elegida; la restauración sobrescribe (`REPLACE`) la base activa; y ante un fallo crítico al salir de `SINGLE_USER`, la base podría quedar en modo monousuario (situación que `RespaldoRepositorio` detecta e informa explícitamente).

### 5.4. Reportes, métricas y exportación CSV

- **Alcance de los reportes (`ReporteServicio.cs`, `ReporteDtos.cs`):**
  - **Reporte Financiero (`FrmReporteFinanciero.cs`):** consolida facturado bruto, notas de crédito, facturado neto, recaudado, ajustes de débito/crédito, relación recaudación/facturación (%), evolución mensual y recaudación por medio de pago, con filtros por rango de fechas, medio de pago y empleado. *Qué NO representa:* no es un estado de resultados contable completo (no registra egresos, gastos operativos, sueldos ni impuestos).
  - **Reporte de Ocupación y Morosidad (`FrmReporteOcupacion.cs`):** calcula capacidad máxima, inscriptos totales, cupos disponibles, % de ocupación, cantidad de activos vs. morosos, % de morosidad, deuda referencial de morosos y detalle por inscripto, con filtros por actividad, estado de cuota, solo morosos, solo con cupos y búsqueda de cliente.

- **Calidad en la exportación CSV (`GymFlow.Aplicacion/ExportadorCsv.cs`):**
  - Utiliza separador `;` y formato numérico/fecha `es-AR` (`dd/MM/yyyy`).
  - Codifica en **UTF-8 con BOM** (`CodificacionUtf8ConBom`) para asegurar la correcta visualización de tildes y caracteres especiales al abrir el archivo en Microsoft Excel.
  - **Protección contra CSV Injection:** `ProtegerContraCsvInjection` antepone una comilla simple (`'`) a todo campo de texto que comience (con o sin espacios iniciales) con `=`, `+`, `-`, `@`, `\t`, `\r` o `\n`, evitando la ejecución accidental de fórmulas en planillas de cálculo, además de escapar comillas dobles y separadores.

### 5.5. Validaciones, manejo de errores y estrategia de pruebas

- **Validaciones y comunicación de errores hacia la UI:**
  - `GymFlow.Aplicacion/ValidacionesDatos.cs` centraliza reglas de formato reutilizables (DNI de 7–8 dígitos, longitud máxima de nombres `100`, teléfonos con al menos 7 dígitos válidos y máximo `30`, usuario máximo `50`).
  - Para rechazos funcionales esperados en casos de uso compuestos, `Aplicacion` devuelve **DTOs de resultado** tipados (`ResultadoConsultaCobro`, `ResultadoRegistroCobro`, `ResultadoAutoingreso`, `ResultadoDebitoMensual`, `ResultadoBajaCliente`, `ResultadoBajaMorosos`). Para errores de precondición, permisos o fallos internos, lanza excepciones específicas o estándar (`UnauthorizedAccessException`, `ArgumentException`, `InvalidOperationException`, `AuditoriaLoginException`) que los formularios capturan para informar al usuario.

- **Estrategia y alcance de `GymFlow.Tests`:**
  - El proyecto cuenta con **20 archivos de prueba `*Tests.cs`** sobre MSTest, apoyados en dobles manuales en memoria (`RepositoriosEnMemoria.cs` con `DatosEnMemoria`, y `ContextoUsuarioEnMemoria.cs`).
  - **Por qué dobles manuales sin frameworks de mocking:** mantienen cero dependencias externas de mocking (como Moq o NSubstitute), permiten simular estado persistente coherente entre múltiples repositorios en un mismo caso de uso (por ejemplo, `Cliente` + `CuentaCorriente` + `Movimiento` + `Comprobante`) y prueban las reglas reales de negocio de `GymFlow.Aplicacion` y `GymFlow.Dominio` con ejecución rápida.
  - **Limitaciones de cobertura verificadas:** no existen pruebas de integración automatizadas contra una instancia real de SQL Server (por lo que consultas EF Core/SQL específicas o scripts de `RespaldoRepositorio` no se ejercitan en los tests unitarios), no existen pruebas automatizadas de UI WinForms (`Frm*`), y no hay reporte formal de porcentaje de cobertura en el repositorio.

### 5.6. Clasificación de evidencia y contraste con documentación

- **Hechos comprobados en el código:**
  - `GymFlow.Aplicacion/ClaveSegura.cs`: PBKDF2-SHA256, 100.000 iteraciones, sal de 16 bytes, hash de 32 bytes y `CryptographicOperations.FixedTimeEquals`.
  - `GymFlow.Aplicacion/Autorizacion.cs` y servicios: validación de permisos en la capa de aplicación.
  - `GymFlow.Dominio/AuditoriaSesion.cs`, `AuditoriaCliente.cs`, `GymFlow.Aplicacion/AuditoriaLoginException.cs`, `AuditoriaServicio.cs`: auditoría acotada a sesiones y ABM de clientes.
  - `GymFlow.Aplicacion/RespaldoServicio.cs` y `GymFlow.Repositorio/RespaldoRepositorio.cs`: comandos T-SQL `BACKUP DATABASE`, `RESTORE HEADERONLY`, `RESTORE VERIFYONLY`, `SINGLE_USER` / `MULTI_USER` y `RESTORE DATABASE`.
  - `GymFlow.Aplicacion/ExportadorCsv.cs`: UTF-8 con BOM, cultura `es-AR`, separador `;` y `ProtegerContraCsvInjection`.
  - `GymFlow.Tests/`: 20 archivos `*Tests.cs` con `RepositoriosEnMemoria.cs` y `ContextoUsuarioEnMemoria.cs`.
- **Afirmaciones de la documentación no verificadas en esta etapa:**
  - La ejecución real de la suite `GymFlow.Tests` ni de operaciones reales de respaldo/restauración contra SQL Server Express (omitidas por restricción de solo lectura).
- **Inferencias:**
  - *(Inferencia)* La decisión de no auditar operaciones financieras en una tabla `Auditoria*` separada se compensa parcialmente por la inmutabilidad funcional de los comprobantes internos (`Comprobante`, `NotaCredito`, `AjusteCuenta`) que registran fecha y empleado responsable.
- **Diferencias detectadas entre documentación y código:**
  - No se detectaron contradicciones en los mecanismos implementados; las limitaciones reales (sin bloqueo por intentos fallidos, sin complejidad estricta de contraseñas, auditoría limitada a sesiones y clientes, y ausencia de tests de integración SQL/UI) quedan documentadas con transparencia para la defensa.

### 5.7. Preguntas de comprensión y ejercicios (Etapa 5)

**Preguntas tipo tribunal:**
1. *(Seguridad)* ¿Por qué `ClaveSegura` utiliza PBKDF2 con sal aleatoria por usuario y `FixedTimeEquals` en lugar de un hash simple como SHA-256 directo y comparación con `==`?
2. *(Autorización)* Si `FrmPrincipal` ya oculta los menús según `CodigosPermiso`, ¿por qué es necesario volver a validar `Autorizacion.Tiene(...)` dentro de los servicios de `GymFlow.Aplicacion`?
3. *(Auditoría)* ¿Qué ocurre en `UsuarioServicio` si durante el login las credenciales son correctas pero falla el guardado de `AuditoriaSesion`? ¿Por qué se diseñó así?
4. *(Respaldo)* ¿Qué verificaciones realiza `RespaldoRepositorio` antes de ejecutar `RESTORE DATABASE` y por qué pasa la base a `SINGLE_USER`?
5. *(Reportes / CSV)* ¿Qué es un ataque de **CSV Injection** y cómo lo mitiga `ExportadorCsv`?
6. *(Testing)* ¿Qué valida `GymFlow.Tests` y qué riesgos quedan fuera de su cobertura al usar `RepositoriosEnMemoria`?

**Ejercicios prácticos de defensa:**
1. **Respuesta al tribunal sobre testing:** Un jurado pregunta: *"¿Por qué afirman que el sistema está probado si no tienen pruebas de integración contra SQL Server ni tests automáticos de pantallas WinForms?"* Redactá una respuesta técnica honesta de 5–6 líneas explicando qué garantizan los 20 archivos de test con dobles en memoria, por qué se eligió ese enfoque y qué queda cubierto por pruebas manuales / restricciones de BD.
2. **Escenario de seguridad y exportación:** Explicá qué ocurre en el sistema ante dos intentos anómalos: (a) un usuario sin permiso `RESPALDO_GESTIONAR` logra invocar `RespaldoServicio.GenerarRespaldo(...)`, y (b) un cliente tiene un nombre que comienza con `=CMD(...)` y se exporta el reporte de ocupación a CSV.

---

## Etapa 6 — Implementación detallada: métodos y flujos críticos

### 6.1. Flujo 1: Inicio de sesión y carga de permisos efectivos (`Login` + `Singleton` + `Composite`)

- **Cadena de llamadas real:**
  `FrmLogin.btnIngresar_Click` (`L69-105`) → `UsuarioServicio.Login(string, string)` (`L43-72`) → `IUsuarioRepositorio.GetUsuarioByNombre(string)` (`GymFlowDbContext.Usuarios`) → `ClaveSegura.Verificar(string, string)` (`L21-48`) → `IEmpleadoRepositorio.GetEmpleadoByUsuarioId(int)` → `UsuarioServicio.RegistrarAuditoriaLogin(Usuario, Empleado)` (`L93-118`) → `IAuditoriaRepositorio.RegistrarSesion(AuditoriaSesion)` → retorno `Empleado` a `FrmLogin` → `UsuarioServicio.ObtenerPermisosEfectivos(int)` (`L283-293`) → `Usuario.ObtenerPermisosEfectivos()` (`Usuario.cs:L18-26`, recorriendo `Grupo`/`Accion` vía `ComponentePermiso`) → `SesionActual.Instancia.Iniciar(empleado, permisos)` (`SesionActual.cs:L74-81`) → `DialogResult.OK` → `Program.cs` abre `FrmPrincipal`.

- **Tabla de métodos clave:**

| Ruta y línea aprox. | Firma exacta | Responsabilidad, validaciones y excepciones |
| :--- | :--- | :--- |
| `GymFlow.InterfazUsuario/FrmLogin.cs:L69` | `private void btnIngresar_Click(object sender, EventArgs e)` | Deshabilita `btnIngresar`, invoca `Login`, obtiene permisos efectivos, inicializa `SesionActual.Instancia` y captura `AuditoriaLoginException` o `Exception`. |
| `GymFlow.Aplicacion/UsuarioServicio.cs:L43` | `public Empleado Login(string nombreUsuario, string clave)` | Valida no vacío, usuario existente y `Estado == EstadosUsuario.Activo`, verifica clave, busca `Empleado`, registra auditoría de login; retorna `null` si falla credencial/estado. |
| `GymFlow.Aplicacion/ClaveSegura.cs:L21` | `public static bool Verificar(string clave, string claveGuardada)` | Parsea `PBKDF2$iteraciones$sal$hash`, deriva PBKDF2-SHA256 y compara en tiempo constante (`FixedTimeEquals`). Captura `FormatException` retornando `false`. |
| `GymFlow.Aplicacion/UsuarioServicio.cs:L93` | `private void RegistrarAuditoriaLogin(Usuario usuario, Empleado empleado)` | Persiste `AuditoriaSesion` (`Login`). Si falla o retorna `false`, lanza `AuditoriaLoginException` abortando el ingreso. |
| `GymFlow.Aplicacion/UsuarioServicio.cs:L283` | `public IReadOnlySet<string> ObtenerPermisosEfectivos(int usuarioId)` | Carga usuario con grupos/acciones y subgrupos completos; si está activo, delega en `Usuario.ObtenerPermisosEfectivos()`. |
| `GymFlow.Dominio/Usuario.cs:L18` | `public IReadOnlySet<string> ObtenerPermisosEfectivos()` | Une recursivamente los códigos de `Grupos` y `AccionesDirectas` tratándolos como `ComponentePermiso`. |
| `GymFlow.InterfazUsuario/SesionActual.cs:L74` | `public void Iniciar(Empleado empleado, IReadOnlySet<string> permisos)` | Bajo `lock (_bloqueo)`, guarda el empleado actual y una copia defensiva `HashSet<string>` (case-insensitive) de los permisos. |

- **Patrones en ejecución:**
  - **Composite:** `Usuario.ObtenerPermisosEfectivos()` llama a `ObtenerCodigosPermiso()` sobre cada `Grupo` y `Accion`; `Grupo.ObtenerCodigosPermiso(HashSet<int> gruposVisitados)` (`Grupo.cs:L17-43`) corta ramas si `Estado != EstadosGrupo.Activo` y mantiene un `HashSet<int> camino` por rama para soportar DAGs sin entrar en ciclos infinitos.
  - **Singleton:** `SesionActual.Instancia.Iniciar(empleado, permisos)` almacena el estado de sesión único en el proceso, que luego `ContextoUsuarioActual` expone a `GymFlow.Aplicacion` mediante `IContextoUsuarioActual`.

- **Diagrama de secuencia:**

```mermaid
sequenceDiagram
    participant UI as FrmLogin
    participant US as UsuarioServicio
    participant CS as ClaveSegura
    participant Repo as IUsuario/IEmpleado/IAuditoriaRepo
    participant Dom as Usuario / Grupo / Accion
    participant SA as SesionActual (Singleton)

    UI->>US: Login(nombreUsuario, clave)
    US->>Repo: GetUsuarioByNombre(nombreUsuario)
    US->>CS: Verificar(clave, usuario.Clave)
    US->>Repo: GetEmpleadoByUsuarioId(usuario.Id)
    US->>Repo: RegistrarSesion(AuditoriaSesion: Login)
    alt Fallo al auditar
        US-->>UI: throw AuditoriaLoginException
    else Éxito
        US-->>UI: Empleado
        UI->>US: ObtenerPermisosEfectivos(usuarioId)
        US->>Dom: usuario.ObtenerPermisosEfectivos()
        Dom-->>US: IReadOnlySet~string~
        UI->>SA: Iniciar(empleado, permisos)
    end
```

---

### 6.2. Flujo 2: Gestión de grupos/usuarios y actualización reactiva de permisos (`Observer`)

- **Cadena de llamadas real:**
  - *Desde grupos (`FrmGrupos.cs`):* `FrmGrupos` ejecuta alta/modificación/activación/asignación de acciones o subgrupos vía `GrupoServicio` → `IGrupoRepositorio` / `IAccionRepositorio` (`GymFlowDbContext`) → llama a `RefrescarPermisosSesion()` (`FrmGrupos.cs:L419-426`), que invoca `UsuarioServicio.ObtenerPermisosEfectivos(SesionActual.Instancia.UsuarioId)` y `SesionActual.Instancia.ActualizarPermisos(permisos)`.
  - *Desde usuarios (`FrmUsuarios.cs:L818-828`):* `UsuarioServicio.AsignarPermisosUsuario(empleadoId, grupoIds, accionDirectaIds)` → si el usuario modificado coincide con `SesionActual.Instancia.UsuarioId`, recalcula permisos con `ObtenerPermisosEfectivos` y llama a `SesionActual.Instancia.ActualizarPermisos(permisos)`.
  - *Notificación reactiva:* `SesionActual.ActualizarPermisos` (`SesionActual.cs:L83-91`) actualiza `_permisos` bajo `lock` y dispara `PermisosActualizados?.Invoke()` → `FrmPrincipal.OnPermisosActualizados()` (`FrmPrincipal.cs:L119-133`) verifica `IsDisposed` e `InvokeRequired` (`BeginInvoke` si viene de otro hilo) y ejecuta `AplicarPermisosMenu()` (`FrmPrincipal.cs:L160-175`).

- **Tabla de métodos clave:**

| Ruta y línea aprox. | Firma exacta | Responsabilidad, validaciones y control de ciclos |
| :--- | :--- | :--- |
| `GymFlow.Aplicacion/GrupoServicio.cs:L141` | `public bool AsignarAcciones(int grupoId, List<int> accionIds)` | Verifica `Autorizacion.Tiene(..., GruposGestionar)`, valida IDs sin duplicados y existentes, reemplaza `grupo.Acciones` y persiste con `UpdateGrupo`. |
| `GymFlow.Aplicacion/GrupoServicio.cs:L181` | `public bool AsignarSubgrupos(int grupoId, List<int> subgrupoIds)` | Verifica permiso, rechaza duplicados y auto-referencia (`subgrupoIds.Contains(grupoId)`), valida existencia y ejecuta `AlcanzaGrupo` para impedir ciclos en el DAG. |
| `GymFlow.Aplicacion/GrupoServicio.cs:L230` | `private static bool AlcanzaGrupo(int origenId, int destinoId, List<Grupo> todos)` | Búsqueda en profundidad (DFS con `Stack<int>` y `HashSet<int> visitados`) para comprobar si algún subgrupo candidato alcanza al `grupoId` padre (evita ciclos). |
| `GymFlow.Aplicacion/UsuarioServicio.cs:L419` | `public bool AsignarPermisosUsuario(int empleadoId, List<int> grupoIds, List<int> accionDirectaIds)` | Verifica `UsuariosGestionar`, valida existencia y actualiza `Grupos` y `AccionesDirectas` del usuario. |
| `GymFlow.InterfazUsuario/SesionActual.cs:L83` | `public void ActualizarPermisos(IReadOnlySet<string> nuevosPermisos)` | Actualiza el conjunto de permisos bajo `lock` y dispara el evento `PermisosActualizados` fuera del bloqueo. |
| `GymFlow.InterfazUsuario/FrmPrincipal.cs:L119` | `private void OnPermisosActualizados()` | Observador: ignora si `IsDisposed`, despacha vía `BeginInvoke` si `InvokeRequired`, y actualiza la visibilidad de los ítems de menú en `AplicarPermisosMenu()`. |

- **Patrón en ejecución (`Observer`):**
  `FrmPrincipal` se suscribe en su constructor (`L36`) y se desuscribe en `FrmPrincipal_FormClosed` (`L138`). El disparo es sincrónico dentro del proceso local (`SesionActual`), por lo que cambios hechos desde otra terminal de red no notifican a esta instancia.

- **Diagrama de secuencia:**

```mermaid
sequenceDiagram
    participant FG as FrmGrupos / FrmUsuarios
    participant GS as GrupoServicio / UsuarioServicio
    participant Repo as IGrupoRepo / IUsuarioRepo
    participant SA as SesionActual (Subject)
    participant FP as FrmPrincipal (Observer)

    FG->>GS: AsignarSubgrupos / AsignarPermisosUsuario(...)
    GS->>GS: Autorizacion.Tiene() + AlcanzaGrupo() (sin ciclos)
    GS->>Repo: UpdateGrupo / UpdateUsuario
    Repo-->>GS: true
    FG->>GS: ObtenerPermisosEfectivos(UsuarioId)
    GS-->>FG: nuevosPermisos
    FG->>SA: ActualizarPermisos(nuevosPermisos)
    SA->>FP: PermisosActualizados?.Invoke() -> OnPermisosActualizados()
    FP->>FP: AplicarPermisosMenu()
```

---

### 6.3. Flujo 3: Inscripción a actividades (`CU04`)

- **Cadena de llamadas real:**
  `FrmInscripciones.cs` (`L384`) → `InscripcionServicio.InscribirCliente(int clienteId, int actividadId)` (`InscripcionServicio.cs:L37-97`) → `Autorizacion.Tiene(..., InscripcionesGestionar)` → `ICuotaClienteRepositorio.GetCuotaActivaByCliente(clienteId)` (valida vigencia `FechaVencimiento >= DateTime.Today`) → `ITransaccionBD.IniciarTransaccion(IsolationLevel.Serializable)` → `IActividadRepositorio.GetActividadById(actividadId)` → `IInscripcionRepositorio.GetInscripcionesByCliente(clienteId)` (evita duplicado) → `IInscripcionRepositorio.GetInscripcionesByActividad(actividadId).Count` (controla `CapacidadMaxima - inscriptos > 0`) → `IInscripcionRepositorio.SaveInscripcion(Inscripcion)` → `ITransaccionBD.ConfirmarTransaccion()` → retorna `bool` a `FrmInscripciones`.

- **Tabla de métodos clave:**

| Ruta y línea aprox. | Firma exacta | Responsabilidad, validaciones y manejo transaccional |
| :--- | :--- | :--- |
| `GymFlow.Aplicacion/InscripcionServicio.cs:L37` | `public bool InscribirCliente(int clienteId, int actividadId)` | Valida permiso `INSCRIPCIONES_GESTIONAR` y cuota vigente (`FechaVencimiento >= DateTime.Today`). Abre transacción `Serializable`; verifica existencia de actividad, no duplicidad y cupo disponible; guarda `Inscripcion` y confirma. Ante fallo revierte (`RevertirTransaccion`) y ante excepción relanza (`throw`) tras revertir. |
| `GymFlow.Aplicacion/InscripcionServicio.cs:L99` | `public bool DesinscribirCliente(int clienteId, int actividadId)` | Valida permiso, abre transacción `Serializable`, busca inscripción y actividad, elimina por ID y confirma (o revierte ante error/excepción). |
| `GymFlow.Aplicacion/InscripcionServicio.cs:L155` | `public ResultadoBajaMorosos DarDeBajaInscripcionesDeMorosos()` | Proceso masivo (`MOROSOS_BAJA`): identifica clientes con cuota vencida (`FechaVencimiento < DateTime.Today`) y da de baja sus inscripciones. |

- **Diagrama de secuencia:**

```mermaid
sequenceDiagram
    participant UI as FrmInscripciones
    participant IS as InscripcionServicio
    participant TX as ITransaccionBD
    participant Repo as ICuotaCliente / IActividad / IInscripcionRepo

    UI->>IS: InscribirCliente(clienteId, actividadId)
    IS->>Repo: GetCuotaActivaByCliente(clienteId)
    alt Cuota inexistente o vencida
        IS-->>UI: false
    else Cuota vigente
        IS->>TX: IniciarTransaccion(IsolationLevel.Serializable)
        IS->>Repo: GetActividadById + GetInscripcionesByCliente + GetInscripcionesByActividad
        alt Sin actividad, duplicado o sin cupo
            IS->>TX: RevertirTransaccion()
            IS-->>UI: false
        else Cupo disponible
            IS->>Repo: SaveInscripcion(inscripcion)
            IS->>TX: ConfirmarTransaccion()
            IS-->>UI: true
        end
    end
```

---

### 6.4. Flujo 4: Registro de cobros y patrón `Facade` en ejecución (`CU03`)

- **Cadena de llamadas real:**
  `FrmCobro.cs` (`L170`, `L313`) → `CobroFacade` (`CobroFacade.cs`) →
  1. *Consulta:* `CobroFacade.BuscarClienteParaCobro(int dni)` (`L29-49`) → `ClienteServicio.GetClienteByDNI(dni)` + `CobroServicio.ObtenerResumenCobro(cliente.Id)` → retorna `ResultadoConsultaCobro`.
  2. *Registro:* `CobroFacade.RegistrarCobro(int clienteId, int empleadoId, decimal importe, string metodoPago)` (`L56-88`) → `CobroServicio.RegistrarCobro(...)` (`CobroServicio.cs:L67-190`) → abre `ITransaccionBD.IniciarTransaccion(IsolationLevel.Serializable)` → valida `importe == resumen.MinimoExigible` (no permite pagos parciales ni anticipados) → `DebitoMensualServicio.AsegurarNotaVentaDelPeriodo(...)` (y regulariza débito si la NV estaba huérfana) → inserta `ReciboPago` (`IComprobanteRepositorio.AddComprobante`) y `Movimiento` de `CREDITO` (`IMovimientoRepositorio.AddMovimiento`) → recalcula `resumenFinal` verificando `Saldo <= 0` y sin inconsistencia → renueva `cuotaCliente.FechaVencimiento = hoy.AddDays(30)` y `Estado = EstadosCliente.Activo` (`ICuotaClienteRepositorio.UpdateCuotaCliente`) → `ConfirmarTransaccion()` → de vuelta en `CobroFacade`, recupera el último `ReciboPago` vía `CuentaCorrienteServicio.ConsultarCuentaCorriente` y obtiene `ResumenCobro` actualizado → retorna `ResultadoRegistroCobro` a `FrmCobro`.

- **Tabla de métodos clave:**

| Ruta y línea aprox. | Firma exacta | Qué coordina / valida / persiste |
| :--- | :--- | :--- |
| `GymFlow.Aplicacion/CobroFacade.cs:L29` | `public ResultadoConsultaCobro BuscarClienteParaCobro(int dni)` | Coordina `ClienteServicio` y `CobroServicio` en una sola respuesta para `FrmCobro`. |
| `GymFlow.Aplicacion/CobroFacade.cs:L56` | `public ResultadoRegistroCobro RegistrarCobro(int clienteId, int empleadoId, decimal importe, string metodoPago)` | Delega el cobro transaccional a `CobroServicio`; si tiene éxito, recupera el último `ReciboPago` (capturando excepciones de lectura para no ocultar el cobro ya confirmado) y adjunta el `ResumenCobro` actualizado. |
| `GymFlow.Aplicacion/CobroServicio.cs:L67` | `public bool RegistrarCobro(int clienteId, int empleadoId, decimal importe, string metodoPago)` | Valida `COBRO_REGISTRAR`, `importe > 0`, medio de pago válido e igualdad exacta con `MinimoExigible`. Dentro de transacción `Serializable`, asegura `NotaVenta` del período, emite `ReciboPago` + `Movimiento` `CREDITO`, verifica `Saldo <= 0`, renueva `FechaVencimiento = hoy.AddDays(30)` y `Estado = Activo`. |
| `GymFlow.Aplicacion/CobroFacade.cs:L90` | `public ReciboPago ObtenerUltimoRecibo(int clienteId)` | Consulta `CuentaCorrienteServicio.ConsultarCuentaCorriente` y busca el `ReciboPago` de mayor `Id`. |

- **Diagrama de secuencia:**

```mermaid
sequenceDiagram
    participant UI as FrmCobro
    participant Fac as CobroFacade
    participant CS as CobroServicio
    participant DMS as DebitoMensualServicio
    participant TX as ITransaccionBD
    participant Repo as Comprobante / Movimiento / CuotaClienteRepo
    participant CCS as CuentaCorrienteServicio

    UI->>Fac: RegistrarCobro(clienteId, empleadoId, importe, metodoPago)
    Fac->>CS: RegistrarCobro(clienteId, empleadoId, importe, metodoPago)
    CS->>TX: IniciarTransaccion(IsolationLevel.Serializable)
    CS->>CS: Validar importe == MinimoExigible
    CS->>DMS: AsegurarNotaVentaDelPeriodo(...)
    CS->>Repo: AddComprobante(ReciboPago) + AddMovimiento(CREDITO)
    CS->>CS: Verificar resumenFinal.Saldo <= 0
    CS->>Repo: UpdateCuotaCliente(FechaVencimiento = hoy + 30d, Activo)
    CS->>TX: ConfirmarTransaccion()
    CS-->>Fac: true
    Fac->>CCS: ConsultarCuentaCorriente(clienteId)
    Fac->>CS: ObtenerResumenCobro(clienteId)
    Fac-->>UI: ResultadoRegistroCobro(Registrado=true, Recibo, ResumenActualizado)
```

---

### 6.5. Flujo 5: Generación de Notas de Venta — Débito mensual (`CU14`)

- **Cadena de llamadas real:**
  `FrmDebitoMensual.cs` (`L225`) → `DebitoMensualServicio.EmitirDebitosMensuales()` (`DebitoMensualServicio.cs:L45-135`) → valida permiso `DEBITO_MENSUAL_EMITIR` → obtiene todos los clientes (`_clienteRepositorio.GetAllClientes()`) y el tipo `DEBITO` → por cada cliente verifica cuenta corriente, cuota asignada, `FechaVencimiento.HasValue` (ya activada por primera vez) y precio `> 0` → verifica idempotencia con `ObtenerNotaVentaDelPeriodo(cuotaCliente.Id, hoy)` (período `new DateTime(fecha.Year, fecha.Month, 1)`) → si no existe, llama a `EmitirDebito(...)` (`L161-182`) que abre una **transacción individual por cliente** (`_transaccion.IniciarTransaccion()`), llama a `AsegurarNotaVentaDelPeriodo(...)` (`L184-216`: crea `NotaVenta` con `Seq_NotaVenta` + `Movimiento` `DEBITO`) y confirma (`ConfirmarTransaccion()`).

- **Tabla de métodos clave:**

| Ruta y línea aprox. | Firma exacta | Reglas de período, idempotencia y aislamiento por cliente |
| :--- | :--- | :--- |
| `GymFlow.Aplicacion/DebitoMensualServicio.cs:L45` | `public ResultadoDebitoMensual EmitirDebitosMensuales()` | Valida `DEBITO_MENSUAL_EMITIR`. Itera todos los clientes: si ya tiene `NotaVenta` en el mes actual incrementa `YaEmitidos` (idempotencia); si falla un cliente registra en `NoProcesados` sin abortar el lote. |
| `GymFlow.Aplicacion/DebitoMensualServicio.cs:L161` | `private bool EmitirDebito(CuentaCorriente cuenta, CuotaCliente cuotaCliente, Cuota cuota, TipoMovimiento tipoDebito, DateTime fecha)` | Abre una transacción individual por cliente; ante excepción hace `Debug.WriteLine`, `RevertirTransaccion()` y retorna `false` para continuar con los demás clientes. |
| `GymFlow.Aplicacion/DebitoMensualServicio.cs:L184` | `public bool AsegurarNotaVentaDelPeriodo(CuentaCorriente cuenta, CuotaCliente cuotaCliente, decimal precio, TipoMovimiento tipoDebito, DateTime fecha)` | Verifica `TieneDebitoDelPeriodo`; si falta, genera número (`NV-` + secuencia), inserta `NotaVenta` (`Periodo = primer día del mes`) y luego `Movimiento` `DEBITO`. |

---

### 6.6. Flujo 6: Generación de reportes y exportación CSV

- **Cadena de llamadas real:**
  - *Reporte Financiero:* `FrmReporteFinanciero.cs` (`L483`) → `ReporteServicio.ObtenerReporteFinanciero(FiltroReporteFinanciero)` (`ReporteServicio.cs:L22-191`) → `IReporteRepositorio.ObtenerMovimientosFinancieros(desde, hasta)` (`ReporteRepositorio.cs:L20`, usando `.AsNoTracking()`) → `ReporteFinancieroDto` → UI → `ExportadorCsv.ExportarResumenFinanciero` / `ExportarEvolucionMensual` / `ExportarDesgloseMetodosPago` + `ExportadorCsv.GuardarArchivo(ruta, contenido)`.
  - *Reporte de Ocupación y Morosidad:* `FrmReporteOcupacion.cs` (`L465`) → `ReporteServicio.ObtenerReporteOcupacionMorosidad(FiltroReporteOcupacion, DateTime?)` (`ReporteServicio.cs:L193-425`) → `IReporteRepositorio` (`ObtenerActividades`, `ObtenerInscripcionesConCliente`, `ObtenerUltimaCuotaPorClientes`, `ObtenerTotalesMovimientosPorClientes`, todas con `.AsNoTracking()`) → `ReporteOcupacionMorosidadDto` → UI → `ExportadorCsv.ExportarIndicadoresPorActividad` / `ExportarDetalleInscriptos` + `ExportadorCsv.GuardarArchivo`.

- **Tabla de métodos clave:**

| Ruta y línea aprox. | Firma exacta | Validaciones y excepciones |
| :--- | :--- | :--- |
| `GymFlow.Aplicacion/ReporteServicio.cs:L22` | `public ReporteFinancieroDto ObtenerReporteFinanciero(FiltroReporteFinanciero filtro)` | Valida `REPORTES_VER` (retorna `null` si no autorizado), `filtro == null` (`ArgumentNullException`) y `Desde > Hasta` (`ArgumentException`). |
| `GymFlow.Aplicacion/ReporteServicio.cs:L193` | `public ReporteOcupacionMorosidadDto ObtenerReporteOcupacionMorosidad(FiltroReporteOcupacion filtro, DateTime? fechaReferencia = null)` | Valida `REPORTES_VER` (retorna `null` si no autorizado), calcula indicadores por actividad y globales deduplicados. |
| `GymFlow.Aplicacion/ExportadorCsv.cs:L277` | `public static void GuardarArchivo(string rutaArchivo, string contenidoCsv)` | Valida ruta no vacía (`ArgumentException`), codifica UTF-8 con BOM y escribe archivo (`UnauthorizedAccessException` / `IOException` capturadas en `FrmReporteFinanciero.cs:L956-965` y `FrmReporteOcupacion.cs:L847-856`). |

- **Puntos críticos de lógica verificados en código:**
  - **Deduplicación de clientes y deuda en Ocupación/Morosidad (`ReporteServicio.cs:L332-335, L390-406`):** como un mismo socio puede estar inscripto en varias actividades, los indicadores globales (`ClientesUnicosInscriptos`, `ClientesUnicosActivos`, `ClientesUnicosMorosos`, `DeudaGlobalMorososInscriptos`) y la `DeudaReferencialMorosos` por actividad agrupan por `ClienteId` (`GroupBy(d => d.ClienteId).Select(g => g.First())`) para no contar dos veces al mismo cliente ni su deuda.
  - **Por qué los filtros de detalle no alteran los KPIs globales (`ReporteServicio.cs:L337-380`):** los filtros `ActividadId`, `SoloConMorosos` y `SoloConCuposDisponibles` sí acotan las actividades consideradas, pero los filtros de detalle `EstadoCuota` y `BusquedaCliente` se aplican *después* de calcular `todosInscriptos` y sus KPIs por actividad (`inscriptosFiltrados`), alimentando solo la grilla de detalle (`DetalleInscriptos`), mientras que los KPIs globales se calculan sobre `todosInscriptosActividadesSeleccionadas`.
  - **Por qué la relación recaudación/facturación puede superar el 100 % y se omite al filtrar por empleado (`ReporteServicio.cs:L130-135`):** `Recaudado` incluye cobros de deuda de períodos anteriores o cobros dentro del rango de fechas cuya `NotaVenta` pudo emitirse antes del rango; además, `NotaVenta` no tiene `EmpleadoId`, por lo que al filtrar por empleado (`filtro.EmpleadoId.HasValue`) solo se filtran `ReciboPago` y `AjusteCuenta`, dejando `FacturadoBruto` global y anulando el ratio (`relacionRecaudacionFacturacion = null`) para evitar un porcentaje inconsistente.
  - **Mecánica exacta de `ProtegerContraCsvInjection` y `EscaparValorCsv` (`ExportadorCsv.cs:L288-327`):** `ProtegerContraCsvInjection` verifica el primer carácter del valor y de `valor.TrimStart()`; si es `=`, `+`, `-`, `@`, `\t`, `\r` o `\n`, antepone `'`. Luego `EscaparValorCsv` envuelve entre comillas dobles (`"..."`, duplicando comillas internas `""`) si contiene `;`, `"`, `\r` o `\n`.

- **Diagrama de secuencia:**

```mermaid
sequenceDiagram
    participant UI as FrmReporteFinanciero / FrmReporteOcupacion
    participant RS as ReporteServicio
    participant RR as ReporteRepositorio (AsNoTracking)
    participant CSV as ExportadorCsv

    UI->>RS: ObtenerReporteFinanciero / ObtenerReporteOcupacionMorosidad(filtro)
    RS->>RS: Autorizacion.Tiene(REPORTES_VER)
    RS->>RR: Consultas de solo lectura (.AsNoTracking())
    RR-->>RS: ModelosConsultaReporte
    RS->>RS: Agregación, deduplicación y reglas de filtro
    RS-->>UI: ReporteFinancieroDto / ReporteOcupacionMorosidadDto
    UI->>CSV: Exportar*(reporte)
    CSV->>CSV: ProtegerContraCsvInjection + EscaparValorCsv
    UI->>CSV: GuardarArchivo(ruta, contenido)
    CSV->>CSV: CodificarUtf8ConBom + File.WriteAllBytes
```

---

### 6.7. Clasificación estricta de evidencia y contraste con documentación

- **Hechos comprobados en el código:**
  - Todas las firmas, líneas, validaciones, niveles de aislamiento (`IsolationLevel.Serializable` en `InscripcionServicio` y `CobroServicio`), excepciones (`AuditoriaLoginException`, `ArgumentNullException`, `ArgumentException`, `UnauthorizedAccessException`, `IOException`), consultas `.AsNoTracking()` en `ReporteRepositorio` y lógica de `ExportadorCsv` citadas en las secciones 6.1 a 6.6.
- **Afirmaciones de la documentación no verificadas a nivel de ejecución real:**
  - Los diagramas exactos de los Anexos 0, 7 IS, 8 IS, 3 TD, 4 TD y 5 TD del documento impreso (no incluidos en el repositorio) y la ejecución viva contra SQL Server Express.
- **Inferencias:**
  - *(Inferencia)* El uso de transacción individual por cliente en `DebitoMensualServicio.EmitirDebitosMensuales` prioriza la resiliencia del proceso masivo (un cliente con datos inválidos o error puntual no revierte los débitos ya emitidos a los demás socios).
- **Diferencias detectadas entre documentación y código:**
  - **En Flujo 4 (`CobroServicio`):** la documentación general suele resumir el cobro como "registrar recibo y actualizar saldo", pero en el código real `CobroServicio.RegistrarCobro` exige **pago exacto igual a `MinimoExigible`**, asegura la `NotaVenta` del período (y repara notas huérfanas sin débito), valida que `resumenFinal.Saldo <= 0` y recién entonces renueva `FechaVencimiento = hoy.AddDays(30)`.
  - **En Flujo 6 (`ReporteServicio`):** los filtros de detalle (`EstadoCuota`, `BusquedaCliente`) no alteran los KPIs globales, y la relación recaudación/facturación se suprime (`null`) cuando se filtra por empleado.

---

### 6.8. Preguntas de lectura/trazabilidad de código y ejercicios (Etapa 6)

**Preguntas de lectura y trazabilidad (8):**
1. *(Flujo 1)* En `UsuarioServicio.Login`, ¿qué sucede si el usuario existe y su clave coincide, pero no tiene un `Empleado` asociado o falla `RegistrarAuditoriaLogin`?
2. *(Flujo 1)* ¿Por qué `FrmLogin` llama primero a `Login(...)` y recién después a `ObtenerPermisosEfectivos(...)` antes de `SesionActual.Instancia.Iniciar(...)`?
3. *(Flujo 2)* En `GrupoServicio.AsignarSubgrupos`, ¿cómo funciona `AlcanzaGrupo(subgrupo.Id, grupoId, todos)` para detectar ciclos antes de guardar en la base de datos?
4. *(Flujo 2)* ¿Qué hace `FrmPrincipal.OnPermisosActualizados()` si el evento `PermisosActualizados` llegara desde un hilo distinto al hilo de la interfaz gráfica?
5. *(Flujo 3)* ¿Por qué `InscripcionServicio.InscribirCliente` abre la transacción con `IsolationLevel.Serializable` y qué valida antes de abrirla?
6. *(Flujo 4)* En `CobroServicio.RegistrarCobro`, ¿qué condición exacta debe cumplir el parámetro `importe` frente a `MinimoExigible` y qué ocurre con `FechaVencimiento` tras confirmar el cobro?
7. *(Flujo 5)* ¿Cómo garantiza `DebitoMensualServicio.EmitirDebitosMensuales` la idempotencia dentro del mismo mes y qué ocurre si falla la transacción para el cliente #5 de un lote de 50?
8. *(Flujo 6)* ¿Por qué `ReporteRepositorio` utiliza `.AsNoTracking()` en todas sus consultas y por qué `ReporteServicio` pone `RelacionRecaudacionFacturacion = null` cuando se filtra por `EmpleadoId`?

**Ejercicios de seguimiento paso a paso (3):**
1. **Trazabilidad de fallo en Login:** Trazá paso a paso qué ocurre desde `FrmLogin.btnIngresar_Click` cuando el usuario ingresa credenciales correctas pero la tabla `T_AUDITORIA_SESION` falla al insertar. Indicá qué método lanza la excepción, qué tipo de excepción es y qué ve el usuario en pantalla.
2. **Trazabilidad de rollback en Cobro:** En `CobroServicio.RegistrarCobro`, suponé que `AddComprobante(recibo)` devuelve `true`, pero inmediatamente después `AddMovimiento(movimiento)` devuelve `false`. Trazá qué ocurre con la transacción, el `ChangeTracker`, el retorno de `CobroFacade.RegistrarCobro` y la UI de `FrmCobro`.
3. **Trazabilidad de CSV Injection e Idempotencia:** Describí qué resultado produce: (a) exportar en `ExportadorCsv` un cliente cuyo apellido es `"  =SUM(A1:A2)"`, y (b) ejecutar `DebitoMensualServicio.EmitirDebitosMensuales()` dos veces seguidas en el mismo mes calendario para el mismo cliente con cuota activa.

---

## Etapa 7 — Preparación integral para la defensa oral y navegación en el IDE

### 7.1. Guion estructurado para presentación oral (5 a 10 minutos)

1. **Problema y producto (~1 min):**
   - *Ideas clave:* Qué es **GymFlow** (aplicación de escritorio .NET 8 / Windows Forms orientada a la gestión operativa, administrativa y financiera de un gimnasio). Qué problema resuelve (evitar planillas sueltas y descontrol de socios, cupos, cobranzas y morosidad).
   - *Actores y alcance:* Administradores y recepcionistas (`FrmLogin`, `FrmPrincipal` con menús por permiso) y terminal de autoingreso para clientes (`FrmAutoingreso`). Alcance real acotado: comprobantes internos sin validez fiscal (`NotaVenta`, `ReciboPago`, `NotaCredito`, `AjusteCuenta`), sin portal web ni hardware físico de molinetes.
   - *Transición:* *"Para sostener estas reglas de negocio con bajo acoplamiento y facilidad de prueba, estructuramos la solución en una arquitectura en N-Capas."*

2. **Arquitectura N-Capas y 7 proyectos (~2 min):**
   - *Ideas clave:* Los 7 proyectos de `GymFlow.sln`: `Dominio`, `Abstracciones`, `Aplicacion`, `ContextoBD`, `Repositorio`, `InterfazUsuario` (*Composition Root* en `Program.cs`) y `Tests`.
   - *DIP y DI:* `Aplicacion` referencia solo a `Abstracciones` y `Dominio` (nunca a `Repositorio` ni `ContextoBD`). En `Program.cs` se usa `Microsoft.Extensions.DependencyInjection` con `ValidateScopes = true` y `ValidateOnBuild = true`: `DbContext`, repositorios y servicios son `Scoped`; los 21 formularios son `Transient`.
   - *Transición:* *"Esta separación nos permite modelar el dominio de forma limpia y persistirlo con EF Core Code First."*

3. **Modelo de dominio y persistencia (~1,5 min):**
   - *Ideas clave:* 23 entidades agrupadas en Personas, Operación, Finanzas/Comprobantes, Seguridad y Auditoría. Herencia TPT en EF Core (`UseTptMappingStrategy()`) para `Persona` (`Clientes`, `Empleados`) y `Comprobante` (`NotaVenta`, `ReciboPago`, `NotaCredito`, `AjusteCuenta`), permitiendo que `Movimiento` apunte polimórficamente a cualquier comprobante.
   - *Integridad y transacciones:* Índices únicos (`Persona.Dni`, `Comprobante.Numero`, `NotaVenta { CuotaClienteId, Periodo }`), secuencias SQL para numeración segura, y `ITransaccionBD` / `TransaccionBD` (con `IsolationLevel.Serializable` en inscripciones y cobros, y `ChangeTracker.Clear()` al hacer rollback).
   - *Transición:* *"Sobre esta base arquitectónica aplicamos cuatro patrones GoF para resolver problemas concretos de diseño."*

4. **Los 4 patrones GoF en acción (~2 min):**
   - *Singleton (`SesionActual`):* estado único de sesión por proceso con `Lazy<T>` y `lock`, adaptado hacia `Aplicacion` mediante `IContextoUsuarioActual`.
   - *Composite (`ComponentePermiso` → `Grupo`, `Accion`):* permisos jerárquicos en DAG con corte de ramas inactivas y prevención de ciclos (`gruposVisitados` en `Grupo` + DFS `AlcanzaGrupo` en `GrupoServicio`).
   - *Observer (`PermisosActualizados` en `SesionActual` → `FrmPrincipal`):* refresco reactivo de menús al editar permisos sin reiniciar sesión.
   - *Facade (`CobroFacade`):* unifica `ClienteServicio`, `CobroServicio` y `CuentaCorrienteServicio` para `FrmCobro`.
   - *Delimitación clave:* aclarar brevemente que Repository, DI, DTOs, `ITransaccionBD` y `GymFlowDbContextFactory` son mecanismos arquitectónicos/de infraestructura, no patrones GoF.
   - *Transición:* *"Por último, reforzamos la seguridad, la observabilidad y la calidad con pruebas automatizadas."*

5. **Seguridad, reportes, pruebas y limitaciones honestas (~1,5–2 min):**
   - *Ideas clave:* Contraseñas con **PBKDF2-SHA256** (100.000 iteraciones, sal de 16 bytes, `FixedTimeEquals`). Autorización validada en `Aplicacion` (`Autorizacion.Tiene`), no solo ocultando menús. Auditoría obligatoria de sesiones (`AuditoriaLoginException` si falla) y ABM de clientes. Respaldos `.bak` con `CHECKSUM`, `RESTORE HEADERONLY` y `RESTORE VERIFYONLY`. Reportes financiero y de ocupación/morosidad (`.AsNoTracking()`) con exportación CSV protegida contra **CSV Injection** y UTF-8 BOM.
   - *Pruebas y honestidad técnica:* **328 métodos de prueba (`[TestMethod]`)** en 20 archivos de `GymFlow.Tests` ejecutados sobre dobles en memoria (`RepositoriosEnMemoria`, `ContextoUsuarioEnMemoria`). Limitaciones asumidas con transparencia: sin pruebas automatizadas de integración contra SQL Server ni de UI WinForms, sin bloqueo por intentos fallidos de login, auditoría acotada a sesiones y clientes, y migraciones incrementales sobre un esquema base preexistente.

---

### 7.2. Mapa de navegación rápida en el IDE (para defensa en vivo)

| Tema que pregunta el tribunal | Archivo exacto (ruta relativa) | Clase / método y rango de líneas real | Qué señalar en 20 segundos frente a la pantalla |
| :--- | :--- | :--- | :--- |
| **DI, *Composition Root* y ciclos de vida** | `GymFlow.InterfazUsuario/Program.cs` | `Program.Main()` (`L21-L147`) | Mostrar `AddDbContext` + repositorios/servicios `Scoped` (`L23-L63`), formularios `Transient` (`L65-L85`), `ValidateScopes`/`ValidateOnBuild` (`L88-L89`) y `CreateScope()` por sesión (`L126-L145`). |
| **Singleton de sesión** | `GymFlow.InterfazUsuario/SesionActual.cs` | `SesionActual` (`L8-L124`) | Señalar `sealed`, constructor privado (`L17`), `Lazy<SesionActual>` (`L10-L21`), `lock (_bloqueo)` y `ContextoUsuarioActual.cs` (`L5-L16`) como puente a `IContextoUsuarioActual`. |
| **Composite y soporte DAG** | `GymFlow.Dominio/Grupo.cs` | `Grupo.ObtenerCodigosPermiso` (`L17-L43`) | Mostrar herencia de `ComponentePermiso`, corte si `Estado != Activo` (`L21`) y `HashSet<int> camino` (`L28-L36`) que permite DAG sin caer en ciclos. |
| **Prevención de ciclos en grupos** | `GymFlow.Aplicacion/GrupoServicio.cs` | `AsignarSubgrupos` / `AlcanzaGrupo` (`L181-L258`) | Señalar el rechazo de auto-referencia (`L190`) y el DFS `AlcanzaGrupo` (`L230-L258`) antes de persistir el nuevo subgrupo. |
| **Observer en UI** | `GymFlow.InterfazUsuario/FrmPrincipal.cs` | `OnPermisosActualizados` / `AplicarPermisosMenu` (`L36`, `L119-L139`, `L160-L175`) | Mostrar suscripción en constructor (`L36`), desuscripción en `FormClosed` (`L138`), chequeo `InvokeRequired`/`BeginInvoke` (`L126-L130`) y disparo en `SesionActual.ActualizarPermisos` (`L90`). |
| **Patrón Facade** | `GymFlow.Aplicacion/CobroFacade.cs` | `CobroFacade` (`L8-L113`) | Mostrar cómo `FrmCobro` depende solo de `CobroFacade`, que coordina `ClienteServicio`, `CobroServicio` y `CuentaCorrienteServicio` en `BuscarClienteParaCobro` y `RegistrarCobro`. |
| **Transacción `Serializable` (Inscripción)** | `GymFlow.Aplicacion/InscripcionServicio.cs` | `InscribirCliente` (`L37-L97`) | Mostrar validación previa de cuota vigente (`L44-L49`), `IniciarTransaccion(IsolationLevel.Serializable)` (`L53`), control de duplicado y cupo (`L63-L76`) y `ConfirmarTransaccion` / `RevertirTransaccion`. |
| **Cobro transaccional y renovación +30 días** | `GymFlow.Aplicacion/CobroServicio.cs` | `RegistrarCobro` (`L67-L190`) | Señalar exigencia de importe exacto `== MinimoExigible` (`L102`), aseguramiento de `NotaVenta`, emisión de `ReciboPago` + `Movimiento`, validación `Saldo <= 0` (`L168`) y `hoy.AddDays(30)` (`L174`). |
| **Débito mensual idempotente por cliente** | `GymFlow.Aplicacion/DebitoMensualServicio.cs` | `EmitirDebitosMensuales` / `EmitirDebito` (`L45-L182`) | Señalar chequeo de idempotencia por período (`L102-L114`) y transacción individual por cliente en `EmitirDebito` (`L161-L182`) para aislar fallos sin abortar el lote. |
| **Rollback y limpieza de `ChangeTracker`** | `GymFlow.Repositorio/TransaccionBD.cs` | `TransaccionBD` (`L9-L47`) | Mostrar `BeginTransaction`, `Commit` y especialmente `_contexto.ChangeTracker.Clear()` dentro de `RevertirTransaccion()` (`L45`). |
| **EF Core TPT, índices y restricciones** | `GymFlow.ContextoBD/GymFlowDbContext.cs` | `OnModelCreating` (`L36-L273`) | Mostrar `UseTptMappingStrategy()` en `Persona` (`L38`) y `Comprobante` (`L45`), `Ignore<ComponentePermiso>()` (`L154`), índice único `{ CuotaClienteId, Periodo }` (`L135-L137`) y `CK_T_GRUPO_GRUPO_NoAutoReferencia` (`L215`). |
| **Hashing PBKDF2** | `GymFlow.Aplicacion/ClaveSegura.cs` | `Hashear` / `Verificar` (`L13-L48`) | Señalar `PBKDF2`, `100000` iteraciones, `SHA256`, sal de `16` bytes, hash de `32` bytes y `CryptographicOperations.FixedTimeEquals` (`L42`). |
| **Autorización en servicios** | `GymFlow.Aplicacion/Autorizacion.cs` | `Autorizacion.Tiene` (`L5-L13`) | Mostrar el helper de verificación usado en servicios (ej. `CobroServicio.cs:L69`, `GrupoServicio.cs:L30`, `ReporteServicio.cs:L24`) independientemente de la UI. |
| **Protección CSV Injection** | `GymFlow.Aplicacion/ExportadorCsv.cs` | `ProtegerContraCsvInjection` / `EscaparValorCsv` (`L288-L327`) | Señalar prefijo `'` ante `=`, `+`, `-`, `@`, `\t`, `\r`, `\n` (incluso tras espacios iniciales) y codificación UTF-8 con BOM (`L266-L275`). |
| **Dobles de prueba en memoria** | `GymFlow.Tests/RepositoriosEnMemoria.cs` | `DatosEnMemoria` y 19 clases `*EnMemoria` | Mostrar cómo se implementan los 18 `I*Repositorio` + `ITransaccionBD` en memoria para ejecutar los 328 `[TestMethod]` sin SQL Server. |

---

### 7.3. Banco de preguntas del tribunal (con guía de respuesta técnica)

#### Preguntas conceptuales (5)
1. **¿Qué problema operativo concreto resuelve GymFlow y qué queda explícitamente fuera de su alcance?**
   - *Puntos clave:* Centraliza padrón de socios, actividades/cupos, inscripciones, autoingreso, cuenta corriente, cobros, débitos masivos, bajas por morosidad, reportes y respaldos. Fuera de alcance: facturación fiscal electrónica (AFIP), portal web/móvil, inventario/ventas de productos y hardware de molinetes.
2. **¿Cuál es la diferencia en el negocio entre `Cuota`, `CuotaCliente`, `NotaVenta` y `ReciboPago`?**
   - *Puntos clave:* `Cuota` define el plan/precio vigente; `CuotaCliente` vincula la cuota a un socio con su estado y `FechaVencimiento`; `NotaVenta` devenga la obligación mensual (débito); `ReciboPago` acredita el cobro efectivo recibido (crédito).
3. **¿Por qué `Cliente` no tiene un `Usuario` del sistema aunque exista `FrmAutoingreso`?**
   - *Puntos clave:* El autoingreso es una terminal de mostrador operada bajo una sesión autenticada con permiso `AUTOINGRESO_USAR`, donde el socio ingresa su DNI para validar su estado sin requerir credenciales ni roles internos.
4. **¿Por qué existen `NotaCredito` y `AjusteCuenta` si ya existe `ReciboPago`?**
   - *Puntos clave:* Los comprobantes emitidos no se borran ni editan retroactivamente: `NotaCredito` anula o compensa una `NotaVenta` específica, mientras que `AjusteCuenta` corrige errores o diferencias justificadas con motivo y empleado responsable.
5. **¿Qué diferencia hay entre autenticación, autorización y auditoría en GymFlow?**
   - *Puntos clave:* Autenticación valida identidad (`Login` + PBKDF2); autorización valida permisos por código (`CodigosPermiso`); auditoría deja registro histórico inmutable de sesiones y ABM de clientes.

#### Preguntas técnicas de implementación (6)
6. **¿Cómo funciona `ClaveSegura` y por qué usa `FixedTimeEquals`?**
   - *Puntos clave:* PBKDF2-SHA256 con 100.000 iteraciones, sal aleatoria de 16 bytes por usuario y hash de 32 bytes; `FixedTimeEquals` compara en tiempo constante para evitar *timing attacks*.
7. **¿Por qué `CobroServicio` e `InscripcionServicio` usan `IsolationLevel.Serializable`?**
   - *Puntos clave:* Para prevenir condiciones de carrera en lecturas-luego-escrituras críticas (sobrecupo simultáneo en una actividad o doble cobro/modificación concurrente sobre la misma cuenta corriente y cuota).
8. **¿Qué ocurre exactamente con la cuota del cliente al confirmar un cobro exitoso en `CobroServicio.RegistrarCobro`?**
   - *Puntos clave:* Exige pago exacto igual a `MinimoExigible`, asegura `NotaVenta` del período, emite `ReciboPago` + `Movimiento` `CREDITO`, valida que `Saldo <= 0` y actualiza `FechaVencimiento = DateTime.Today.AddDays(30)` y `Estado = Activo`.
9. **¿Cómo evita `Grupo` bucles infinitos al evaluar permisos y cómo los evita `GrupoServicio` al guardarlos?**
   - *Puntos clave:* En memoria (`Grupo.ObtenerCodigosPermiso`), `HashSet<int> camino` detecta ciclos en la rama actual sin bloquear DAGs compartidos; en persistencia (`GrupoServicio.AsignarSubgrupos`), `AlcanzaGrupo` (DFS) impide crear el ciclo antes de guardar y SQL Server refuerza no auto-referencia con `CK_T_GRUPO_GRUPO_NoAutoReferencia`.
10. **¿Qué hace `TransaccionBD.RevertirTransaccion()` además de `Rollback()` y por qué es indispensable?**
    - *Puntos clave:* Llama a `_contexto.ChangeTracker.Clear()`. Como `GymFlowDbContext` es `Scoped` por sesión, si no se limpiara, entidades fallidas quedarían rastreadas y contaminarían operaciones posteriores.
11. **¿Cómo mitiga `ExportadorCsv` la apertura en Excel y los ataques de CSV Injection?**
    - *Puntos clave:* Usa separador `;`, cultura `es-AR`, codificación UTF-8 con BOM y `ProtegerContraCsvInjection` (antepone `'` si empieza con `=`, `+`, `-`, `@`, `\t`, `\r`, `\n`, incluso tras espacios iniciales) antes de `EscaparValorCsv`.

#### Preguntas de justificación de decisiones y comparación con alternativas (5)
12. **¿Por qué eligieron una arquitectura N-Capas con `GymFlow.Abstracciones` en lugar de Clean Architecture o Hexagonal?**
    - *Puntos clave:* Para una app WinForms administrativa única, N-Capas + DIP logra aislar `Aplicacion` de EF Core/SQL Server y habilitar 328 tests en memoria sin la sobrecarga de múltiples proyectos de adaptadores y mapeos intermedios.
13. **¿Por qué usaron dobles manuales en memoria (`RepositoriosEnMemoria`) en lugar de un framework de mocking como Moq?**
    - *Puntos clave:* Cero dependencias externas de mocking, pruebas más legibles y capacidad de simular estado persistente compartido entre repositorios (`DatosEnMemoria`) en flujos transaccionales complejos como `CobroServicio` o `DebitoMensualServicio`.
14. **¿Por qué eligieron estrategia TPT (`UseTptMappingStrategy`) en lugar de TPH para `Persona` y `Comprobante`?**
    - *Puntos clave:* TPT evita tablas con decenas de columnas anulables por cada subtipo (`NotaVenta`, `ReciboPago`, `NotaCredito`, `AjusteCuenta`), manteniendo integridad de columnas obligatorias por tabla hija y una clave compartida limpia con `T_COMPROBANTE`. Trade-off aceptado: requiere `JOIN` al consultar polimórficamente.
15. **¿Por qué `SesionActual` es un Singleton de proceso en `InterfazUsuario` en lugar de una sesión distribuida o un servicio `Scoped` puro?**
    - *Puntos clave:* GymFlow es una aplicación de escritorio monousuario por instancia de proceso; múltiples formularios `Transient` y `Program.cs` consultan la sesión activa, y se mantiene el desacoplamiento hacia `Aplicacion` mediante `ContextoUsuarioActual : IContextoUsuarioActual`. Trade-off: no sincroniza cambios entre distintas PCs en red.
16. **¿Por qué las migraciones de `GymFlow.ContextoBD/Migrations` son incrementales y no generan la base desde cero?**
    - *Puntos clave:* La primera migración (`20261102200704`) se incorporó sobre una base de datos SQL Server ya existente (valida que `T_NOTA_CREDITO`, `T_NOTA_VENTA` y `CuotasCliente` existan), evolucionando luego el esquema con 9 migraciones (secuencias SQL, `AjusteCuenta`, seguridad Composite y auditoría).

#### Preguntas difíciles / de limitaciones reales (4)
17. **Si no tienen pruebas de integración contra SQL Server ni pruebas automáticas de UI, ¿qué valor real tienen sus 328 pruebas unitarias?**
    - *Puntos clave:* Validan de forma determinista y rápida todas las reglas de negocio, validaciones, cálculos financieros/reportes, seguridad Composite, hashing PBKDF2, autorización y protección CSV. Se reconoce explícitamente como limitación que las consultas EF Core reales, scripts T-SQL de `RespaldoRepositorio` y eventos WinForms requieren validación manual/integración sobre SQL Server.
18. **¿Qué pasa si un administrador modifica los permisos de otro empleado que está conectado en otra computadora?**
    - *Puntos clave:* El patrón `Observer` (`PermisosActualizados` en `SesionActual`) es local al proceso; la otra PC no recibirá el evento y mantendrá sus permisos en memoria hasta que cierre e inicie sesión nuevamente (aunque al volver a consultar la BD en un nuevo login tomará los permisos actualizados).
19. **¿Qué limitaciones tiene la auditoría actual si se detecta un problema contable en un cobro o en un cambio de grupo?**
    - *Puntos clave:* Las tablas dedicadas de auditoría cubren únicamente sesiones (`AuditoriaSesion`) y ABM de clientes (`AuditoriaCliente`). No hay tabla de auditoría histórica para edición de grupos/permisos ni para operaciones financieras, aunque `ReciboPago` y `AjusteCuenta` registran `EmpleadoId` y `FechaEmision` y `NotaCredito` exige `Motivo`.
20. **¿Qué riesgos operativos implica la restauración de un respaldo `.bak` desde la aplicación?**
    - *Puntos clave:* Requiere que la cuenta del servicio SQL Server (`NT SERVICE\MSSQL$SQLEXPRESS`) tenga permisos NTFS sobre la ruta, sobrescribe (`REPLACE`) la base activa, expulsa conexiones pasando a `SINGLE_USER WITH ROLLBACK IMMEDIATE` y, ante un fallo grave en el retorno, podría dejar la base en `SINGLE_USER` (riesgo detectado y reportado explícitamente en `RespaldoRepositorio`).

---

### 7.4. Ejercicios de lectura de código y recorrido en vivo

1. **Ejercicio 1 — Login y auditoría obligatoria:**
   - Abrí `GymFlow.Aplicacion/UsuarioServicio.cs` en `Login` (`L43-L72`) y `RegistrarAuditoriaLogin` (`L93-L118`). Explicá en voz alta: qué validaciones hace antes de verificar la clave, qué algoritmo ejecuta `ClaveSegura.Verificar`, qué pasa si falla `RegistrarSesion` y cómo reacciona `FrmLogin.cs` (`L91-L95`).
2. **Ejercicio 2 — Coordinación Facade vs. Transacción de Cobro:**
   - Abrí `GymFlow.Aplicacion/CobroFacade.cs` (`L56-L88`) y `GymFlow.Aplicacion/CobroServicio.cs` (`L67-L190`). Explicá qué coordina la fachada, por qué `CobroServicio` abre `IsolationLevel.Serializable`, qué pasa si `importe != MinimoExigible`, qué pasa si falla `AddMovimiento` después de `AddComprobante`, y cuándo se renueva la cuota `+30` días.
3. **Ejercicio 3 — Composite y detección de ciclos:**
   - Abrí `GymFlow.Dominio/Grupo.cs` (`L17-L43`) y `GymFlow.Aplicacion/GrupoServicio.cs` (`L181-L258`). Explicá en voz alta la diferencia entre el `HashSet<int> camino` en tiempo de evaluación (que permite DAGs) y el DFS `AlcanzaGrupo` en tiempo de asignación (que bloquea ciclos antes de persistir).
4. **Ejercicio 4 — Reportes `.AsNoTracking()` y CSV Injection:**
   - Abrí `GymFlow.Aplicacion/ReporteServicio.cs` (`L130-L135` y `L332-L407`) y `GymFlow.Aplicacion/ExportadorCsv.cs` (`L288-L327`). Explicá por qué se deduplican clientes/deudas en Ocupación y Morosidad, por qué `RelacionRecaudacionFacturacion` pasa a `null` al filtrar por empleado y qué transforma exactamente `ProtegerContraCsvInjection` + `EscaparValorCsv`.

---

### 7.5. Protocolo de simulacros de defensa con ChatGPT

Podés copiar y pegar cada consigna en un chat nuevo para entrenar por niveles:

- **Simulacro Nivel 1 — Defensa general y arquitectura:**
  > *"Actuá como tribunal evaluador de Trabajo de Diploma. Voy a defender GymFlow (sistema de gestión de gimnasios en .NET 8, WinForms, EF Core 8.0.10, SQL Server, 7 proyectos en N-Capas con DIP y DI). Haceme 6 preguntas progresivas sobre el problema que resuelve, los actores, la separación de los 7 proyectos, por qué `Aplicacion` no referencia a `Repositorio` y los ciclos de vida `Scoped`/`Transient` en `Program.cs`. Evaluá cada respuesta mía marcando aciertos, omisiones y cómo mejorarla en 30 segundos."*

- **Simulacro Nivel 2 — Patrones GoF, dominio y persistencia:**
  > *"Actuá como tribunal técnico exigente evaluando GymFlow. Preguntame en detalle sobre los 4 patrones GoF reales del proyecto (`Singleton` en `SesionActual`, `Composite` con soporte DAG en `Grupo`, `Observer` en `FrmPrincipal`, `Facade` en `CobroFacade`), la diferencia frente a mecanismos arquitectónicos (Repository, DI, DTO, `ITransaccionBD`), herencia TPT en `Persona`/`Comprobante`, transacciones `Serializable` y limpieza del `ChangeTracker` tras rollback. No aceptes respuestas genéricas: pedime ejemplos concretos de clases de GymFlow."*

- **Simulacro Nivel 3 — Tribunal exigente: trazabilidad en código y limitaciones reales:**
  > *"Actuá como presidente de tribunal en modo repregunta crítica sobre GymFlow. Desafiame con escenarios de falla y limitaciones reales: qué pasa si falla la auditoría en el Login (`AuditoriaLoginException`), qué pasa si se ejecuta `CU14` dos veces en el mismo mes, por qué los filtros de detalle no cambian los KPIs globales en Ocupación, cómo mitigan CSV Injection, por qué las migraciones son incrementales y qué no cubren sus 328 tests en memoria. Exigí precisión técnica y honestidad sobre limitaciones."*

---

### 7.6. Control final de consistencia del documento maestro

**Lista de verificación de completitud:**
- [x] **Etapa 1:** Comprensión general, actores, módulos, pantallas, dominio y panorama de los 7 proyectos.
- [x] **Etapa 2:** Arquitectura N-Capas, dependencias `ProjectReference`, DIP/DI, ciclos de vida y testabilidad.
- [x] **Etapa 3:** Los 4 patrones GoF (`Singleton`, `Composite`, `Observer`, `Facade`) y delimitación frente a mecanismos arquitectónicos.
- [x] **Etapa 4:** Modelo de dominio, herencias TPT, mapeos EF Core, migraciones incrementales, secuencias SQL, repositorios y `ITransaccionBD`.
- [x] **Etapa 5:** Seguridad (PBKDF2, `Autorizacion`), auditoría, respaldo/restauración `.bak`, reportes/CSV Injection, validaciones y estrategia de `GymFlow.Tests` (328 `[TestMethod]`).
- [x] **Etapa 6:** Recorrido detallado de los 6 flujos críticos con firmas reales, líneas aproximadas, excepciones y diagramas de secuencia.
- [x] **Etapa 7:** Guion oral, mapa de navegación en el IDE con rangos de líneas verificados, banco de 20 preguntas, 4 ejercicios en vivo y 3 simulacros.

**Resumen consolidado de diferencias / precisiones entre documentación y código real:**
1. **Migraciones incrementales:** Las 9 migraciones en `GymFlow.ContextoBD/Migrations` parten de una base preexistente (`20261102200704` valida tablas previas) y no crean la BD desde cero sobre un servidor vacío.
2. **Ubicación de `Procesos masivos`:** En `FrmPrincipal.cs`, `Débito mensual` y `Baja de inscripciones por morosidad` forman un submenú dentro de `Finanzas`, no un menú de primer nivel.
3. **Evolución histórica de `Pago`:** La migración `20261123154325_EliminarEntidadPago.cs` confirma que el modelo reemplazó una antigua entidad `Pago` por la jerarquía `Comprobante` (`ReciboPago`, `NotaVenta`, `NotaCredito`, `AjusteCuenta`).
4. **Persistencia del Composite:** `ComponentePermiso` existe en `Dominio`, pero EF Core la ignora (`Ignore<ComponentePermiso>()`); además, `Grupo` modela un **DAG** con control de ciclos por rama y DFS en `GrupoServicio`, no solo un árbol estricto.
5. **Reglas estrictas de cobro y reportes:** `CobroServicio` exige pago exacto `== MinimoExigible` (sin pagos parciales/anticipados) y renueva `+30` días desde `DateTime.Today`; en `ReporteServicio`, los filtros de detalle no alteran los KPIs globales y `RelacionRecaudacionFacturacion` se anula al filtrar por empleado.
6. **Alcance real de auditoría y pruebas:** La auditoría dedicada cubre sesiones y ABM de clientes (no operaciones financieras ni cambios de permisos), y los 328 tests corren íntegramente sobre dobles en memoria sin pruebas de integración SQL Server ni UI WinForms.
