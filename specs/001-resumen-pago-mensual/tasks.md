---

description: "Task list template for feature implementation"
---

# Tasks: Resumen de Pago Mensual para Personal de Casa de Familia

**Input**: Design documents from `/specs/001-resumen-pago-mensual/`

**Prerequisites**: plan.md, spec.md, research.md, data-model.md, contracts/api-contracts.md, quickstart.md

**Tests**: Este proyecto tiene Test-First (TDD, NON-NEGOTIABLE) como Principio I de la
constitución. Las tareas de test de cada historia son OBLIGATORIAS, deben escribirse
primero y deben FALLAR antes de empezar la implementación correspondiente.

**Organization**: Tareas agrupadas por historia de usuario (spec.md) para permitir
implementación y prueba independiente de cada una.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Puede ejecutarse en paralelo (archivos distintos, sin dependencias)
- **[Story]**: Historia de usuario a la que pertenece (US1..US9, según spec.md)
- Cada tarea incluye la ruta de archivo exacta

## Path Conventions (Web app — ver plan.md)

- Backend: `backend/src/LiqPagoEstandar.{Api,Domain,Application,Infrastructure}/`,
  `backend/tests/LiqPagoEstandar.{Domain,Application,Api}.Tests/`
- Frontend: `frontend/src/app/{feature}/`

## Nota sobre el orden de ejecución vs. prioridad del spec

El spec.md prioriza la Historia 1 (Generar el resumen) como el objetivo central (P1).
Sin embargo, el cálculo depende de datos que solo existen si antes se implementaron los
mantenimientos de Clientes (US3), Categorías (US4), Personal (US5) y Novedades (US6) —
Personal requiere un Cliente y una Categoría ya creados (FR-015), y el cálculo requiere
Personal y Novedades ya cargados (FR-004, FR-021 a FR-029). Por eso el orden de
ejecución de las fases no es estrictamente el orden de prioridad P1/P2 del spec, sino el
orden de dependencia de datos real. Esto queda documentado en cada fase.

---

## Phase 1: Setup

**Purpose**: Inicialización de los proyectos backend y frontend

- [X] T001 Crear la solución backend con los proyectos
  `LiqPagoEstandar.Api`, `LiqPagoEstandar.Domain`, `LiqPagoEstandar.Application`,
  `LiqPagoEstandar.Infrastructure` y los proyectos de test
  `LiqPagoEstandar.Domain.Tests`, `LiqPagoEstandar.Application.Tests`,
  `LiqPagoEstandar.Api.Tests` en `backend/` (dotnet new sln + dotnet new classlib/webapi
  + dotnet new xunit), referenciados según plan.md
- [X] T002 [P] Crear la aplicación Angular 17.3.17 en `frontend/` (`ng new`) con los
  módulos/carpetas de feature vacíos `frontend/src/app/{auth,clientes,categorias,
  personal,novedades,zonas-desfavorables,parametros,resumenes}/`
- [X] T003 [P] Configurar linting/formato backend (.editorconfig + `dotnet format`) en
  `backend/`
- [X] T004 [P] Configurar linting/formato frontend (ESLint/Prettier por defecto de
  Angular CLI) en `frontend/`
- [X] T005 Configurar gestión de secretos por variables de entorno (Principio IV de la
  constitución): `backend/.env.example` con placeholders de cadena de conexión SQL
  Server, clave de firma JWT y credenciales SMTP, y lectura de esos valores en
  `backend/src/LiqPagoEstandar.Api/Program.cs` — sin ningún secreto hardcodeado

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Infraestructura común que todas las historias necesitan

**⚠️ CRITICAL**: Ninguna historia de usuario puede empezar hasta completar esta fase

- [X] T006 Crear el `DbContext` de EF Core (sin entidades todavía) y la configuración de
  conexión a SQL Server 2022 en `backend/src/LiqPagoEstandar.Infrastructure/
  LiqPagoDbContext.cs`
- [X] T007 [P] Implementar middleware de manejo de errores estandarizado (400/401/404/
  423 según `contracts/api-contracts.md`) en `backend/src/LiqPagoEstandar.Api/
  Middleware/ErrorHandlingMiddleware.cs`
- [X] T008 [P] Configurar logging estructurado en
  `backend/src/LiqPagoEstandar.Api/Program.cs`
- [X] T009 [P] Configurar interceptor HTTP Angular para adjuntar el Bearer token a cada
  request en `frontend/src/app/core/auth.interceptor.ts`
- [X] T010 [P] Configurar el ruteo base de Angular con placeholder de guard de sesión en
  `frontend/src/app/app.routes.ts`

**Checkpoint**: Infraestructura lista — las historias de usuario pueden empezar

---

## Phase 3: User Story 9 - Autenticarse en el sistema (Priority: P1) 🎯 primera historia a implementar

**Goal**: Un usuario interno se autentica con usuario/contraseña; sin token no hay
acceso a ningún endpoint; bloqueo temporal tras intentos fallidos; sesión expira a las
24 h de inactividad.

**Independent Test**: Acceder a un endpoint protegido sin token → 401. Login con
credenciales válidas → 200 + token. 5 logins fallidos + 1 sexto intento → 423, aunque
las credenciales del sexto intento sean correctas.

**Por qué va primero entre las historias**: Todos los demás endpoints de
`contracts/api-contracts.md` requieren Bearer token; sin esta historia no se puede
probar ninguna otra historia vía API.

### Tests for User Story 9 (MANDATORY — Test-First) ⚠️

> Escribir y verificar que fallan ANTES de implementar

- [X] T011 [P] [US9] Unit test de hashing/verificación de contraseña con BCrypt en
  `backend/tests/LiqPagoEstandar.Domain.Tests/UsuarioPasswordTests.cs`
- [X] T012 [P] [US9] Unit test de bloqueo tras 5 intentos fallidos consecutivos y
  liberación tras 15 minutos en `backend/tests/LiqPagoEstandar.Domain.Tests/
  UsuarioBloqueoTests.cs`
- [X] T013 [P] [US9] Integration test: `POST /api/auth/login` con credenciales válidas
  retorna 200 + token en `backend/tests/LiqPagoEstandar.Api.Tests/
  AuthControllerTests.cs`
- [X] T014 [P] [US9] Integration test: acceso a un endpoint protegido sin token retorna
  401 en `backend/tests/LiqPagoEstandar.Api.Tests/AuthGuardTests.cs`
- [X] T015 [P] [US9] Integration test: sexto intento de login tras 5 fallidos retorna
  423 aunque la contraseña sea correcta en `backend/tests/LiqPagoEstandar.Api.Tests/
  AuthLockoutTests.cs`

### Implementation for User Story 9

- [X] T016 [US9] Crear entidad `Usuario` (PasswordHash, IntentosFallidosConsecutivos,
  BloqueadoHasta, UltimaActividad) y su configuración EF Core + migración en
  `backend/src/LiqPagoEstandar.Domain/Entities/Usuario.cs` (depende de T006)
- [X] T017 [US9] Implementar `AuthService` (verificación de credenciales, hashing
  BCrypt, lógica de bloqueo) en `backend/src/LiqPagoEstandar.Application/Auth/
  AuthService.cs` (depende de T016, T011, T012)
- [X] T018 [US9] Implementar emisión/validación de JWT con expiración deslizante de 24 h
  en `backend/src/LiqPagoEstandar.Infrastructure/Auth/JwtTokenService.cs`
- [X] T019 [US9] Implementar `POST /api/auth/login` en
  `backend/src/LiqPagoEstandar.Api/Controllers/AuthController.cs` (depende de T017,
  T018)
- [X] T020 [US9] Configurar autorización Bearer obligatoria para el resto de
  controladores en `backend/src/LiqPagoEstandar.Api/Program.cs` (depende de T018)
- [X] T020a [P] [US9] Component test: `login.component.spec.ts` y
  `session.guard.spec.ts` cubren envío de credenciales, error 401/423 y expiración de
  sesión en `frontend/src/app/auth/`
- [X] T021 [P] [US9] Implementar pantalla de login en
  `frontend/src/app/auth/login/login.component.ts`
- [X] T022 [P] [US9] Implementar guard de sesión (redirige a login si no hay token o
  expiró) en `frontend/src/app/auth/session.guard.ts`
- [X] T023 [US9] Aplicar el guard de sesión a todas las rutas protegidas en
  `frontend/src/app/app.routes.ts` (depende de T022, T010)

**Checkpoint**: Historia 9 funcional y testeable de forma independiente

---

## Phase 4: User Story 3 - Mantener el maestro de Clientes (Priority: P1)

**Goal**: Alta (con CUIT autocalculado), edición y baja lógica de Clientes.

**Independent Test**: Alta de Cliente válido → CUIT calculado y visible en el listado
de activos. Alta con campo faltante o DNI duplicado → rechazada. Baja → excluido del
listado de activos, datos conservados.

**Por qué va después de US9**: Necesita Bearer token para probarse vía API (T020).

### Tests for User Story 3 (MANDATORY — Test-First) ⚠️

- [ ] T024 [P] [US3] Unit test del cálculo de CUIT a partir de DNI+sexo (casos
  masculino/femenino) en `backend/tests/LiqPagoEstandar.Domain.Tests/
  CuitCalculatorTests.cs`
- [ ] T025 [P] [US3] Integration test: alta de Cliente válido calcula CUIT y responde
  201 en `backend/tests/LiqPagoEstandar.Api.Tests/ClientesControllerTests.cs`
- [ ] T026 [P] [US3] Integration test: alta sin campo obligatorio responde 400 con el
  campo faltante en `backend/tests/LiqPagoEstandar.Api.Tests/ClientesControllerTests.cs`
- [ ] T027 [P] [US3] Integration test: alta con DNI duplicado entre Clientes activos
  responde 400 en `backend/tests/LiqPagoEstandar.Api.Tests/ClientesControllerTests.cs`
- [ ] T028 [P] [US3] Integration test: baja lógica excluye al Cliente del listado de
  activos y conserva sus datos en `backend/tests/LiqPagoEstandar.Api.Tests/
  ClientesControllerTests.cs`
- [ ] T028a [P] [US3] Integration test: editar un Cliente existente actualiza sus datos
  y se refleja en el listado (AC-07) en `backend/tests/LiqPagoEstandar.Api.Tests/
  ClientesControllerTests.cs`

### Implementation for User Story 3

- [ ] T029 [US3] Crear entidad `Cliente` y su configuración EF Core + migración en
  `backend/src/LiqPagoEstandar.Domain/Entities/Cliente.cs` (depende de T006)
- [ ] T030 [US3] Implementar `CuitCalculator` (algoritmo DNI+sexo → CUIT) en
  `backend/src/LiqPagoEstandar.Domain/Services/CuitCalculator.cs` (depende de T024)
- [ ] T031 [US3] Implementar `ClienteService` (alta/edición/baja, validaciones FR-007,
  FR-008) en `backend/src/LiqPagoEstandar.Application/Clientes/ClienteService.cs`
  (depende de T029, T030)
- [ ] T032 [US3] Implementar `ClientesController` (GET/POST/PUT/DELETE
  `/api/clientes`) en `backend/src/LiqPagoEstandar.Api/Controllers/
  ClientesController.cs` (depende de T031)
- [ ] T032a [P] [US3] Component test: formulario de Cliente valida DNI como primer
  campo y CUIT no editable en `frontend/src/app/clientes/clientes.component.spec.ts`
- [ ] T033 [P] [US3] Implementar listado y formulario de alta/edición de Cliente (DNI
  como primer campo, CUIT autocalculado y no editable) en `frontend/src/app/clientes/`
- [ ] T034 [P] [US3] Implementar acción de baja lógica de Cliente en
  `frontend/src/app/clientes/`

**Checkpoint**: Historia 3 funcional de forma independiente

---

## Phase 5: User Story 4 - Mantener el maestro de Categorías (Priority: P1)

**Goal**: Alta, edición y baja lógica de Categorías con valor hora con/sin retiro.

**Independent Test**: Alta válida → aparece en el listado. Alta sin algún valor hora →
rechazada. Baja → deja de ofrecerse en altas/ediciones de Personal.

### Tests for User Story 4 (MANDATORY — Test-First) ⚠️

- [ ] T035 [P] [US4] Integration test: alta de Categoría válida responde 201 en
  `backend/tests/LiqPagoEstandar.Api.Tests/CategoriasControllerTests.cs`
- [ ] T036 [P] [US4] Integration test: alta sin valor hora con o sin retiro responde 400
  en `backend/tests/LiqPagoEstandar.Api.Tests/CategoriasControllerTests.cs`
- [ ] T037 [P] [US4] Integration test: baja lógica excluye la Categoría del listado de
  activas en `backend/tests/LiqPagoEstandar.Api.Tests/CategoriasControllerTests.cs`
- [ ] T037a [P] [US4] Integration test: editar una Categoría existente actualiza su
  valor hora (AC-11) en `backend/tests/LiqPagoEstandar.Api.Tests/
  CategoriasControllerTests.cs`

### Implementation for User Story 4

- [ ] T038 [US4] Crear entidad `Categoria` y su configuración EF Core + migración en
  `backend/src/LiqPagoEstandar.Domain/Entities/Categoria.cs` (depende de T006)
- [ ] T039 [US4] Implementar `CategoriaService` (alta/edición/baja, validación FR-012)
  en `backend/src/LiqPagoEstandar.Application/Categorias/CategoriaService.cs` (depende
  de T038)
- [ ] T040 [US4] Implementar `CategoriasController` (GET/POST/PUT/DELETE
  `/api/categorias`) en `backend/src/LiqPagoEstandar.Api/Controllers/
  CategoriasController.cs` (depende de T039)
- [ ] T040a [P] [US4] Component test: formulario de Categoría valida ambos valores
  hora obligatorios en `frontend/src/app/categorias/categorias.component.spec.ts`
- [ ] T041 [P] [US4] Implementar listado y formulario de alta/edición de Categoría en
  `frontend/src/app/categorias/`

**Checkpoint**: Historia 4 funcional de forma independiente

---

## Phase 6: User Story 5 - Mantener el maestro de Personal (Priority: P1)

**Goal**: Alta, edición y baja lógica de Personal, asociado a Cliente y Categoría.

**Independent Test**: Alta válida → aparece en el listado del Cliente. Alta sin
provincia, sin DNI o con DNI duplicado entre activos → rechazada. Alta con DNI de un
Personal dado de baja → crea historial independiente. Baja → excluido de futuras
generaciones de resumen.

**Depende de datos de**: US3 (Cliente) y US4 (Categoría), ya que FR-015 exige ambos para
el alta.

### Tests for User Story 5 (MANDATORY — Test-First) ⚠️

- [ ] T042 [P] [US5] Integration test: alta de Personal válido lo asocia a su Cliente y
  Categoría en `backend/tests/LiqPagoEstandar.Api.Tests/PersonalControllerTests.cs`
- [ ] T043 [P] [US5] Integration test: alta sin provincia responde 400 en
  `backend/tests/LiqPagoEstandar.Api.Tests/PersonalControllerTests.cs`
- [ ] T044 [P] [US5] Integration test: alta sin DNI o con DNI duplicado entre Personal
  activo responde 400 en `backend/tests/LiqPagoEstandar.Api.Tests/
  PersonalControllerTests.cs`
- [ ] T045 [P] [US5] Integration test: alta con el DNI de un Personal dado de baja crea
  un registro independiente conservando la fecha de ingreso original del anterior en
  `backend/tests/LiqPagoEstandar.Api.Tests/PersonalControllerTests.cs`
- [ ] T046 [P] [US5] Integration test: baja lógica excluye al Personal de futuras
  generaciones de resumen en `backend/tests/LiqPagoEstandar.Api.Tests/
  PersonalControllerTests.cs`
- [ ] T046a [P] [US5] Integration test: editar un Personal existente actualiza sus
  datos (AC-18) en `backend/tests/LiqPagoEstandar.Api.Tests/PersonalControllerTests.cs`

### Implementation for User Story 5

- [ ] T047 [US5] Crear entidad `Personal` (relación con Cliente y Categoria) y su
  configuración EF Core + migración en `backend/src/LiqPagoEstandar.Domain/Entities/
  Personal.cs` (depende de T029, T038)
- [ ] T048 [US5] Implementar `PersonalService` (alta/edición/baja, validaciones FR-016,
  FR-017) en `backend/src/LiqPagoEstandar.Application/Personal/PersonalService.cs`
  (depende de T047)
- [ ] T049 [US5] Implementar `PersonalController` (GET/POST/PUT/DELETE `/api/personal`)
  en `backend/src/LiqPagoEstandar.Api/Controllers/PersonalController.cs` (depende de
  T048)
- [ ] T049a [P] [US5] Component test: formulario de Personal valida provincia y DNI
  obligatorios en `frontend/src/app/personal/personal.component.spec.ts`
- [ ] T050 [P] [US5] Implementar listado y formulario de alta/edición de Personal por
  Cliente en `frontend/src/app/personal/`

**Checkpoint**: Historia 5 funcional de forma independiente (con Clientes y Categorías
ya cargados)

---

## Phase 7: User Story 6 - Registrar las novedades mensuales de cada Personal (Priority: P1)

**Goal**: Registrar y modificar, por Personal y por mes, horas normales, horas en
feriados y horas extra.

**Independent Test**: Registrar novedades de un Personal para un mes → quedan
almacenadas. Valor negativo/no numérico/mayor a 744 → rechazado. Modificar novedades ya
cargadas del mismo período → actualiza (upsert).

**Depende de datos de**: US5 (Personal).

### Tests for User Story 6 (MANDATORY — Test-First) ⚠️

- [ ] T051 [P] [US6] Integration test: registrar novedades de un Personal para un mes
  las almacena asociadas a ese Personal y ese mes en `backend/tests/
  LiqPagoEstandar.Api.Tests/NovedadesControllerTests.cs`
- [ ] T052 [P] [US6] Integration test: valor negativo, no numérico o mayor a 744 horas
  en cualquiera de los tres campos responde 400 en `backend/tests/
  LiqPagoEstandar.Api.Tests/NovedadesControllerTests.cs`
- [ ] T053 [P] [US6] Integration test: modificar novedades ya cargadas de un período
  actualiza el registro existente (upsert) en `backend/tests/LiqPagoEstandar.Api.Tests/
  NovedadesControllerTests.cs`

### Implementation for User Story 6

- [ ] T054 [US6] Crear entidad `Novedad` (única por Personal+Periodo) y su
  configuración EF Core + migración en `backend/src/LiqPagoEstandar.Domain/Entities/
  Novedad.cs` (depende de T047)
- [ ] T055 [US6] Implementar `NovedadService` (upsert, validación de rango FR-021a) en
  `backend/src/LiqPagoEstandar.Application/Novedades/NovedadService.cs` (depende de
  T054)
- [ ] T056 [US6] Implementar `GET/PUT /api/personal/{personalId}/novedades/{anio}/{mes}`
  en `backend/src/LiqPagoEstandar.Api/Controllers/NovedadesController.cs` (depende de
  T055)
- [ ] T056a [P] [US6] Component test: formulario de novedades rechaza valores fuera de
  rango en `frontend/src/app/novedades/novedades.component.spec.ts`
- [ ] T057 [P] [US6] Implementar formulario de carga de novedades mensuales por
  Personal en `frontend/src/app/novedades/`

**Checkpoint**: Historia 6 funcional de forma independiente

---

## Phase 8: User Story 7 - Mantener el maestro de Zona Desfavorable (Priority: P2)

**Goal**: Alta, edición y baja lógica de provincias consideradas zona desfavorable.

**Independent Test**: Alta de provincia nueva → se agrega. Alta sin nombre o de
provincia ya activa → rechazada. Baja → deja de aplicar el ítem en cálculos
posteriores.

**Independiente de US3/US4/US5/US6**: solo necesita Auth (US9); el sistema es funcional
con esta tabla vacía (ver spec.md, Historia 7).

### Tests for User Story 7 (MANDATORY — Test-First) ⚠️

- [ ] T058 [P] [US7] Integration test: alta de provincia nueva la agrega a la tabla en
  `backend/tests/LiqPagoEstandar.Api.Tests/ZonasDesfavorablesControllerTests.cs`
- [ ] T059 [P] [US7] Integration test: alta sin nombre o de provincia ya activa responde
  400 en `backend/tests/LiqPagoEstandar.Api.Tests/ZonasDesfavorablesControllerTests.cs`
- [ ] T060 [P] [US7] Integration test: baja lógica deja de aplicar el ítem zona
  desfavorable en cálculos posteriores en `backend/tests/LiqPagoEstandar.Api.Tests/
  ZonasDesfavorablesControllerTests.cs`
- [ ] T060a [P] [US7] Integration test: editar el nombre de una provincia existente
  actualiza el registro (AC-22) en `backend/tests/LiqPagoEstandar.Api.Tests/
  ZonasDesfavorablesControllerTests.cs`

### Implementation for User Story 7

- [ ] T061 [US7] Crear entidad `ZonaDesfavorable` y su configuración EF Core +
  migración en `backend/src/LiqPagoEstandar.Domain/Entities/ZonaDesfavorable.cs`
  (depende de T006)
- [ ] T062 [US7] Implementar `ZonaDesfavorableService` (alta/edición/baja, validación
  FR-020) en `backend/src/LiqPagoEstandar.Application/ZonasDesfavorables/
  ZonaDesfavorableService.cs` (depende de T061)
- [ ] T063 [US7] Implementar `ZonasDesfavorablesController` (GET/POST/PUT/DELETE
  `/api/zonas-desfavorables`) en `backend/src/LiqPagoEstandar.Api/Controllers/
  ZonasDesfavorablesController.cs` (depende de T062)
- [ ] T063a [P] [US7] Component test: formulario de Zona Desfavorable en
  `frontend/src/app/zonas-desfavorables/zonas-desfavorables.component.spec.ts`
- [ ] T064 [P] [US7] Implementar listado y formulario de alta/edición de Zona
  Desfavorable en `frontend/src/app/zonas-desfavorables/`

**Checkpoint**: Historia 7 funcional de forma independiente

---

## Phase 9: User Story 8 - Parametrizar las fórmulas regulatorias (Priority: P2)

**Goal**: Modificar, sin cambio de código, los 4 parámetros regulatorios, con
auditoría de quién y cuándo los cambió.

**Independent Test**: Modificar un parámetro → queda registrado el usuario y la
fecha/hora. Un resumen generado después del cambio usa los nuevos valores.

**Independiente de US3/US4/US5/US6**: solo necesita Auth (US9); el sistema funciona con
los valores por defecto (31%, 1%, ×1,50, ×2) hasta que se modifiquen.

### Tests for User Story 8 (MANDATORY — Test-First) ⚠️

- [ ] T065 [P] [US8] Integration test: modificar un parámetro regulatorio registra
  usuario y fecha/hora del cambio en `backend/tests/LiqPagoEstandar.Api.Tests/
  ParametrosRegulatoriosControllerTests.cs`
- [ ] T066 [P] [US8] Integration test: `GET /api/parametros-regulatorios` retorna los
  valores vigentes y el historial de cambios en `backend/tests/
  LiqPagoEstandar.Api.Tests/ParametrosRegulatoriosControllerTests.cs`

### Implementation for User Story 8

- [ ] T067 [US8] Crear entidad `ParametroRegulatorio` (con historial ModificadoPor/
  ModificadoEn, FR-030a) y su configuración EF Core + migración con seed de los valores
  default (31%, 1%, ×1,50, ×2 — ver Assumptions del spec) en
  `backend/src/LiqPagoEstandar.Domain/Entities/ParametroRegulatorio.cs` (depende de
  T006, T016)
- [ ] T068 [US8] Implementar `ParametroRegulatorioService` (lectura del vigente,
  actualización con registro de auditoría) en `backend/src/LiqPagoEstandar.Application/
  Parametros/ParametroRegulatorioService.cs` (depende de T067)
- [ ] T069 [US8] Implementar `ParametrosRegulatoriosController` (GET/PUT
  `/api/parametros-regulatorios`) en `backend/src/LiqPagoEstandar.Api/Controllers/
  ParametrosRegulatoriosController.cs` (depende de T068)
- [ ] T069a [P] [US8] Component test: pantalla de parámetros regulatorios muestra el
  historial de auditoría en `frontend/src/app/parametros/parametros.component.spec.ts`
- [ ] T070 [P] [US8] Implementar pantalla de parámetros regulatorios con historial de
  cambios en `frontend/src/app/parametros/`

**Checkpoint**: Historia 8 funcional de forma independiente. A partir de aquí existen
los valores default de parámetros regulatorios que la Historia 1 necesita.

---

## Phase 10: User Story 1 - Generar el resumen de pago mensual (Priority: P1) 🎯 objetivo central del PRD

**Goal**: Calcular, para todo el Personal activo del período, sueldo básico, horas
extra, antigüedad, feriados y zona desfavorable, y el total a pagar.

**Independent Test**: Con Clientes, Categorías, Personal y Novedades ya cargados (y
Zona Desfavorable/Parámetros en su valor por defecto o cargados), generar el resumen y
verificar que cada ítem coincide con el caso numérico validado en spec.md/quickstart.md
(total a pagar = 670.464).

**Depende de datos de**: US4 (Categorías), US5 (Personal), US6 (Novedades), US7 (Zona
Desfavorable, puede estar vacía), US8 (Parámetros, con sus valores default ya
sembrados en T067).

### Tests for User Story 1 (MANDATORY — Test-First) ⚠️

> Usar el caso numérico ya validado en spec.md / quickstart.md

- [ ] T071 [P] [US1] Unit test: sueldo básico normal = 36 h × 10.000 = 360.000 en
  `backend/tests/LiqPagoEstandar.Domain.Tests/CalculoSueldoBasicoTests.cs`
- [ ] T071a [P] [US1] Unit test: total horas normales trabajadas = horas normales
  trabajadas × valor hora (36×10.000=360.000, AC-29) en `backend/tests/
  LiqPagoEstandar.Domain.Tests/CalculoTotalHorasNormalesTests.cs`
- [ ] T072 [P] [US1] Unit test: antigüedad en años completos entre fecha de ingreso y
  fecha actual en `backend/tests/LiqPagoEstandar.Domain.Tests/
  CalculoAntiguedadTests.cs`
- [ ] T073 [P] [US1] Unit test: ítem antigüedad = (360.000/100) × 4 = 14.400 en
  `backend/tests/LiqPagoEstandar.Domain.Tests/CalculoAntiguedadItemTests.cs`
- [ ] T074 [P] [US1] Unit test: ítem zona desfavorable = (360.000+14.400) × 0,31 =
  116.064 en `backend/tests/LiqPagoEstandar.Domain.Tests/
  CalculoZonaDesfavorableTests.cs`
- [ ] T075 [P] [US1] Unit test: ítem horas extra = 10.000 × 1,50 × 8 = 120.000 en
  `backend/tests/LiqPagoEstandar.Domain.Tests/CalculoHorasExtraTests.cs`
- [ ] T076 [P] [US1] Unit test: ítem feriados = 10.000 × 2 × 3 = 60.000 en
  `backend/tests/LiqPagoEstandar.Domain.Tests/CalculoFeriadosTests.cs`
- [ ] T077 [P] [US1] Unit test: total a pagar = suma de los 5 ítems = 670.464 en
  `backend/tests/LiqPagoEstandar.Domain.Tests/CalculoTotalAPagarTests.cs`
- [ ] T078 [P] [US1] Integration test: generar el resumen excluye al Personal inactivo
  en `backend/tests/LiqPagoEstandar.Api.Tests/ResumenesControllerTests.cs`
- [ ] T079 [P] [US1] Integration test: regenerar el resumen de un período reemplaza el
  anterior de ese mismo período en `backend/tests/LiqPagoEstandar.Api.Tests/
  ResumenesControllerTests.cs`
- [ ] T079a [P] [US1] Integration test: un resumen generado después de modificar un
  parámetro regulatorio usa el nuevo valor; uno generado antes de la modificación no
  se recalcula retroactivamente (SC-007) en `backend/tests/LiqPagoEstandar.Api.Tests/
  ResumenesControllerTests.cs`
- [ ] T080 [P] [US1] Integration test: el PDF de un Personal incluye nombre/DNI/
  categoría/valor hora en el encabezado, el detalle de cada ítem + total, y el archivo
  se nombra incluyendo personal, mes y año (FR-033) en `backend/tests/
  LiqPagoEstandar.Api.Tests/ResumenesControllerTests.cs`
- [ ] T080a [P] [US1] Integration test: GET del resumen ya generado y aún no enviado lo
  devuelve sin necesidad de regenerarlo (FR-036/AC-41) en `backend/tests/
  LiqPagoEstandar.Api.Tests/ResumenesControllerTests.cs`

### Implementation for User Story 1

- [ ] T081 [US1] Crear entidad `ResumenDePago` y su configuración EF Core + migración
  en `backend/src/LiqPagoEstandar.Domain/Entities/ResumenDePago.cs` (depende de T006)
- [ ] T082 [US1] Implementar `CalculadoraLiquidacion` (fórmulas RF-022 a RF-029) en
  `backend/src/LiqPagoEstandar.Domain/Services/CalculadoraLiquidacion.cs` (depende de
  T071, T071a, T072-T077)
- [ ] T083 [US1] Implementar `ResumenService` (orquesta la generación para todo el
  Personal activo del período, usando el ParametroRegulatorio vigente) en
  `backend/src/LiqPagoEstandar.Application/Resumenes/ResumenService.cs` (depende de
  T082, T054, T067)
- [ ] T084 [US1] Implementar generador de PDF (encabezado + detalle de ítems + total,
  nombre de archivo con personal+mes+año — FR-031 a FR-033) en
  `backend/src/LiqPagoEstandar.Infrastructure/Pdf/ResumenPdfGenerator.cs` (depende de
  T081)
- [ ] T085 [US1] Implementar `ResumenesController` (`POST .../generar`, `GET
  .../{anio}/{mes}`, `GET .../{personalId}/pdf`) en `backend/src/LiqPagoEstandar.Api/
  Controllers/ResumenesController.cs` (depende de T083, T084)
- [ ] T085a [P] [US1] Component test: pantalla de selección de período y visualización
  del resumen en `frontend/src/app/resumenes/resumenes.component.spec.ts`
- [ ] T086 [P] [US1] Implementar pantalla de selección de período; al seleccionar
  mes/año, componer una llamada `GET .../novedades/{anio}/{mes}` por cada Personal
  activo para poblar la grilla de novedades (sin nuevo endpoint de listado bulk), y
  visualización del resumen generado en `frontend/src/app/resumenes/`

**Checkpoint**: Historia 1 funcional de forma independiente (con los datos maestros
previos ya cargados)

---

## Phase 11: User Story 2 - Distribuir el resumen por correo electrónico (Priority: P1)

**Goal**: Enviar por correo, a cada Cliente con email registrado, el PDF de cada
Personal a su cargo del período liquidado.

**Independent Test**: Con un resumen ya generado, ejecutar el envío y verificar que
cada Cliente con email recibe su PDF, los Clientes sin email quedan excluidos y
reportados, y un fallo puntual de envío no aborta el resto del lote (FR-035a).

**Depende de**: US1 (resumen ya generado) y US3 (email del Cliente).

### Tests for User Story 2 (MANDATORY — Test-First) ⚠️

- [ ] T087 [P] [US2] Integration test: envío exitoso a Cliente con email adjunta el PDF
  de cada Personal a cargo en `backend/tests/LiqPagoEstandar.Api.Tests/
  EnvioResumenesControllerTests.cs`
- [ ] T088 [P] [US2] Integration test: Cliente sin email queda excluido y reportado,
  sin bloquear el envío al resto en `backend/tests/LiqPagoEstandar.Api.Tests/
  EnvioResumenesControllerTests.cs`
- [ ] T089 [P] [US2] Integration test: un fallo de envío a un Cliente puntual no aborta
  el resto del lote y queda reportado como fallido (FR-035a) en `backend/tests/
  LiqPagoEstandar.Api.Tests/EnvioResumenesControllerTests.cs`

### Implementation for User Story 2

- [ ] T090 [US2] Implementar cliente SMTP configurado vía variables de entorno (sin
  secretos hardcodeados — Principio IV) en `backend/src/LiqPagoEstandar.Infrastructure/
  Email/SmtpEmailSender.cs`
- [ ] T091 [US2] Implementar `EnvioResumenService` (itera los Clientes del período,
  captura el fallo de cada Cliente sin abortar el lote, actualiza EstadoEnvio) en
  `backend/src/LiqPagoEstandar.Application/Resumenes/EnvioResumenService.cs` (depende
  de T090, T083)
- [ ] T092 [US2] Implementar `POST /api/resumenes/{anio}/{mes}/enviar` con el reporte
  de enviados/excluidos/fallidos en `backend/src/LiqPagoEstandar.Api/Controllers/
  ResumenesController.cs` (depende de T091)
- [ ] T092a [P] [US2] Component test: acción de envío y reporte de resultados en
  `frontend/src/app/resumenes/resumenes.component.spec.ts`
- [ ] T093 [P] [US2] Implementar la acción de envío y la visualización del reporte de
  resultados en `frontend/src/app/resumenes/`

**Checkpoint**: Historia 2 funcional de forma independiente

---

## Phase 12: Polish & Cross-Cutting Concerns

**Purpose**: Validación integral y endurecimiento previo a considerar la feature
completa

- [ ] T094 [P] Ejecutar los 5 escenarios de `quickstart.md` end-to-end sobre el sistema
  completo
- [ ] T095 [P] Revisión de seguridad contra el Principio IV (ningún secreto
  hardcodeado) en `backend/`
- [ ] T096 [P] Validar RNF-01 (generación del resumen <120 s p95) con datos a la escala
  asumida en `research.md` §8
- [ ] T097 [P] Actualizar documentación de la feature en
  `specs/001-resumen-pago-mensual/` según el resultado de la implementación

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Fase 1)**: sin dependencias — puede empezar de inmediato
- **Foundational (Fase 2)**: depende de Setup — BLOQUEA todas las historias
- **US9 Autenticación (Fase 3)**: depende de Foundational; BLOQUEA la prueba vía API de
  todas las demás historias (todos los endpoints requieren Bearer token)
- **US3 Clientes (Fase 4)** y **US4 Categorías (Fase 5)**: dependen de US9; entre sí son
  independientes y pueden hacerse en paralelo
- **US5 Personal (Fase 6)**: depende de US3 y US4 (FR-015 exige Cliente y Categoría)
- **US6 Novedades (Fase 7)**: depende de US5 (FR-021 exige un Personal existente)
- **US7 Zona Desfavorable (Fase 8)** y **US8 Parámetros Regulatorios (Fase 9)**:
  dependen solo de US9; independientes entre sí y del resto — pueden hacerse en
  paralelo con las Fases 4-7
- **US1 Generar Resumen (Fase 10)**: depende de US4, US5, US6, US7, US8 (necesita
  Categorías, Personal, Novedades, y el estado — vacío o cargado — de Zona
  Desfavorable/Parámetros)
- **US2 Enviar por correo (Fase 11)**: depende de US1 (resumen generado) y US3 (email
  del Cliente)
- **Polish (Fase 12)**: depende de todas las historias completas

### Within Each User Story

- Tests DEBEN escribirse y FALLAR antes de la implementación (Principio I, no
  negociable)
- Entidad → Service → Controller → UI, en ese orden dentro de cada historia
- Historia completa (checkpoint) antes de continuar a la siguiente en la cadena de
  dependencia

### Parallel Opportunities

- Todas las tareas [P] de Setup pueden correr en paralelo
- Todas las tareas [P] de Foundational pueden correr en paralelo
- Una vez completada Foundational + US9: **US3 y US4 en paralelo**; y por separado,
  **US7 y US8 en paralelo** con lo anterior (no comparten archivos ni datos)
- Todos los tests [P] de una misma historia pueden correr en paralelo
- Los tests unitarios de fórmulas de US1 (T071-T077) pueden correr en paralelo entre sí

---

## Parallel Example: User Story 1 (tests de fórmulas)

```bash
# Lanzar juntos los tests unitarios de fórmulas de la Historia 1:
Task: "Unit test sueldo básico normal en backend/tests/LiqPagoEstandar.Domain.Tests/CalculoSueldoBasicoTests.cs"
Task: "Unit test antigüedad en años en backend/tests/LiqPagoEstandar.Domain.Tests/CalculoAntiguedadTests.cs"
Task: "Unit test ítem antigüedad en backend/tests/LiqPagoEstandar.Domain.Tests/CalculoAntiguedadItemTests.cs"
Task: "Unit test ítem zona desfavorable en backend/tests/LiqPagoEstandar.Domain.Tests/CalculoZonaDesfavorableTests.cs"
Task: "Unit test ítem horas extra en backend/tests/LiqPagoEstandar.Domain.Tests/CalculoHorasExtraTests.cs"
Task: "Unit test ítem feriados en backend/tests/LiqPagoEstandar.Domain.Tests/CalculoFeriadosTests.cs"
Task: "Unit test total a pagar en backend/tests/LiqPagoEstandar.Domain.Tests/CalculoTotalAPagarTests.cs"
```

---

## Implementation Strategy

### MVP (no es "solo Historia 1" — ver nota de dependencias arriba)

Por la cadena real de dependencia de datos, el slice mínimo que entrega valor de
negocio demostrable (un resumen realmente calculado para un Personal real) es:

1. Fase 1: Setup
2. Fase 2: Foundational
3. Fase 3: US9 (Autenticación)
4. Fase 4: US3 (Clientes)
5. Fase 5: US4 (Categorías)
6. Fase 6: US5 (Personal)
7. Fase 7: US6 (Novedades)
8. Fase 10: US1 (Generar el resumen) — usando Zona Desfavorable vacía y Parámetros
   default sembrados en T067, sin necesidad de las UI de US7/US8 todavía
9. **STOP and VALIDATE**: correr el Escenario 1 de `quickstart.md` (caso numérico
   670.464)

### Incremental Delivery (después del MVP)

1. MVP (arriba) → demo: se puede generar y ver un resumen de pago real
2. Agregar US7 (Zona Desfavorable) y US8 (Parámetros) → UI de mantenimiento de esos
   valores, sin cambiar el cálculo ya validado
3. Agregar US2 (Envío por correo) → el resumen llega al Cliente por email
4. Fase 12: Polish → validación integral con `quickstart.md` completo

### Parallel Team Strategy

1. El equipo completa Setup + Foundational + US9 (Autenticación) junto
2. Luego, en paralelo:
   - Developer A: US3 (Clientes) → luego US5 (Personal, cuando US4 también esté listo)
   - Developer B: US4 (Categorías)
   - Developer C: US7 (Zona Desfavorable) y US8 (Parámetros), independientes del resto
3. Cuando US5 está lista: Developer A o quien esté libre continúa con US6 (Novedades)
4. Cuando US4, US5, US6, US7, US8 están listas: cualquiera implementa US1 (Generar)
5. Al final: US2 (Envío), que depende de US1 y US3

---

## Notes

- [P] = archivos distintos, sin dependencias entre sí
- [Story] mapea cada tarea a su historia de usuario para trazabilidad
- Verificar que los tests fallan antes de implementar (Principio I, no negociable)
- Commit después de cada tarea o grupo lógico
- Detenerse en cada checkpoint para validar la historia de forma independiente
- El orden de fases prioriza la dependencia real de datos por sobre el orden P1/P2 del
  spec — ver "Nota sobre el orden de ejecución vs. prioridad del spec" al inicio
