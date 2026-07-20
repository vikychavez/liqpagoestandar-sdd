# Research: Resumen de Pago Mensual para Personal de Casa de Familia

**Feature**: 001-resumen-pago-mensual | **Date**: 2026-07-20

Este documento resuelve los puntos técnicos que AGENTS.md/PRD.md fijan de forma parcial
(stack general) pero no especifican en detalle, necesarios para completar el Technical
Context del plan.

## 1. Versión de .NET para el backend

- **Decision**: .NET 8 (LTS).
- **Rationale**: AGENTS.md fija "API en C#" y los comandos `dotnet run` / `dotnet ef` /
  `dotnet test`, pero no una versión. .NET 8 es la LTS vigente compatible con EF Core 8
  y con SQL Server 2022 (ya fijado), y da el mayor tiempo de soporte disponible para un
  sistema de uso interno continuo.
- **Alternatives considered**: .NET 6 (LTS anterior, con EOL más próximo — descartado);
  .NET 9 (STS, ventana de soporte más corta — descartado para un backend de uso
  productivo continuo).

## 2. Acceso a datos

- **Decision**: Entity Framework Core 8 sobre SQL Server 2022, con migraciones code-first
  gestionadas por `dotnet ef database update` (ya fijado en AGENTS.md).
- **Rationale**: El comando de migraciones ya está definido en AGENTS.md, lo cual fija
  EF Core como ORM (es la herramienta que provee `dotnet ef`).
- **Alternatives considered**: Dapper puro — descartado porque no provee el flujo de
  migraciones ya asumido en AGENTS.md; se podría combinar EF Core (escritura/migraciones)
  con Dapper (lecturas de reporte) si el perfil de performance de RNF-01 lo requiriera,
  pero no hay evidencia de que sea necesario a la escala asumida (ver punto 8).

## 3. Autenticación y manejo de sesión

- **Decision**: Autenticación por usuario/contraseña contra la tabla de Usuario, con
  emisión de un token Bearer (JWT) tras login exitoso. La "sesión" de 24 h de
  inactividad (FR-002) se implementa como expiración deslizante del token (se renueva
  con cada request autenticado; si no hay actividad en 24 h, el token deja de ser válido
  y se exige nuevo login).
- **Rationale**: Angular SPA + API REST separados es el patrón estándar para este stack;
  JWT evita mantener estado de sesión en memoria/servidor. La clave de firma del token
  es un secreto y se gestiona vía configuración/entorno (Principio IV de la
  constitución).
- **Alternatives considered**: Cookies de sesión con estado server-side — descartado por
  no ser el patrón por defecto en una arquitectura SPA + API REST desacoplada;
  ASP.NET Core Identity completo — se evalúa reutilizar solo hashing y validación de
  credenciales sin adoptar todo el framework, ya que el modelo de Usuario del dominio
  (RF-001) es simple (usuario interno único, sin roles diferenciados por PRD).

## 4. Hashing de contraseñas

- **Decision**: BCrypt (librería `BCrypt.Net-Next`), tal como habilita RNF-02
  ("bcrypt/argon2").
- **Rationale**: BCrypt tiene soporte maduro y directo en .NET sin dependencias nativas
  adicionales; cumple RNF-02 sin necesitar configuración extra de memoria/paralelismo
  como sí requiere Argon2.
- **Alternatives considered**: Argon2 (también permitido por RNF-02) — queda como
  alternativa válida sin cambio de arquitectura si en el futuro se requiere.

## 5. Bloqueo de cuenta tras intentos fallidos (FR-002a)

- **Decision**: Contador de intentos fallidos consecutivos y timestamp de bloqueo
  persistidos en la entidad Usuario (o tabla asociada); se resetea el contador en un
  login exitoso; se rechaza el login mientras `ahora < bloqueadoHasta`, aunque las
  credenciales sean correctas.
- **Rationale**: Mecanismo simple, sin dependencias externas (no requiere un servicio de
  rate-limiting dedicado), suficiente para el volumen de usuarios internos del estudio
  contable.
- **Alternatives considered**: Rate-limiting a nivel de API Gateway / middleware
  genérico por IP — descartado como solución única porque no protege un usuario
  específico si el atacante rota de IP; se puede sumar como capa adicional sin cambiar
  el mecanismo por-cuenta.

## 6. Generación de PDF

- **Decision**: Generación de PDF en el backend (C#), en el módulo de Infrastructure,
  ejecutada tras el cálculo del resumen y antes del envío o de la descarga.
- **Rationale**: El PDF debe reflejar exactamente los valores calculados en el servidor
  (Principio III de la constitución: fidelidad a la fuente de verdad); generarlo en el
  cliente Angular duplicaría el formateo de montos/fórmulas y abriría una superficie de
  inconsistencia entre lo que ve el usuario en pantalla y lo que recibe el cliente por
  email.
- **Alternatives considered**: Generación en el cliente (librería JS de PDF) —
  descartada por la razón anterior.

## 7. Envío de correo y manejo de fallos parciales (FR-035a)

- **Decision**: Envío por SMTP configurado vía variables de entorno/configuración
  (host, puerto, credenciales — nunca hardcodeado, Principio IV), iterando los Clientes
  del período uno por uno; cada fallo de envío se captura individualmente sin detener la
  iteración, y se acumula en un reporte final de resultados (enviado / excluido por
  falta de email / fallido por error de envío).
- **Rationale**: Es el mecanismo más simple que cumple FR-035a (continuar y reportar) sin
  introducir infraestructura adicional (colas, jobs en background) para un volumen de
  clientes que, a la escala asumida (punto 8), se envía en segundos.
- **Alternatives considered**: Cola de mensajes asíncrona con reintentos — descartada
  para esta versión: el PRD marca el reintento automático como fuera de alcance, y la
  escala asumida no lo justifica; queda documentada como evolución futura posible si el
  volumen de clientes crece significativamente.

## 8. Escala asumida

- **Decision**: Se asume un estudio contable de tamaño mediano: decenas de Clientes,
  con un total de personal de casa de familia en el orden de cientos de registros
  activos por mes.
- **Rationale**: El PRD no fija un número; esta magnitud es razonable para el dominio
  (estudios contables que gestionan liquidaciones de personal doméstico para sus
  clientes) y es coherente con el objetivo de RNF-01 (<120 s p95) usando procesamiento
  secuencial simple en el servidor, sin paralelización ni colas.
- **Alternatives considered**: N/A — es un supuesto documentado, no una decisión técnica
  con alternativas descartadas. Si la escala real excede este supuesto en un orden de
  magnitud, revisar el enfoque de generación (paralelización del cálculo por Personal) y
  de envío (cola con throttling).

## 9. Testing

- **Decision**: Backend con xUnit (tests unitarios de las fórmulas de cálculo en
  `LiqPagoEstandar.Domain.Tests`, escritos antes de la implementación — Principio I) y
  tests de integración de endpoints en `LiqPagoEstandar.Api.Tests`. Frontend con
  Karma/Jasmine vía `ng test` (default de Angular 17.3.17, ya fijado en AGENTS.md).
- **Rationale**: xUnit es el framework de testing .NET más usado junto con `dotnet test`
  (ya fijado en AGENTS.md); no hay razón del dominio para apartarse del default.
- **Alternatives considered**: NUnit, MSTest — equivalentes funcionalmente; sin señal en
  AGENTS.md/PRD.md que justifique apartarse de xUnit como default razonable.

## 10. Aislamiento de la lógica de IA (Principio II de la constitución)

- **Decision**: Esta feature no requiere ninguna llamada a un modelo de IA — todo el
  cálculo, la generación de PDF y el envío de correo son deterministas a partir de datos
  persistidos. No se crea ningún módulo de IA en el alcance de este plan.
- **Rationale**: El PRD no menciona ninguna funcionalidad de IA; el principio
  constitucional de aislamiento de IA queda como guardrail para features futuras, no
  como requisito activo de esta.

## Resultado de la implementación (post-hoc, 2026-07-20)

Ajustes concretos respecto a lo planeado en este documento, confirmados durante
`/speckit-implement`:

- **Angular 17.3.17 no existe en npm**: la última patch de la serie 17.3 disponible es
  **17.3.12**, que es la versión efectivamente instalada y fijada sin `^` en
  `frontend/package.json` (AGENTS.md queda desactualizado en este punto).
- **Punto 6 (PDF)** — librería elegida: **QuestPDF** (licencia Community, gratuita para
  individuos/organizaciones con ingresos anuales menores a USD 1M; revisar antes de
  producción si el estudio contable supera ese umbral). Para verificar el contenido real
  del PDF en los tests de integración (no solo el status code) se usó **PdfPig**
  (Apache 2.0) como dependencia de test para extraer el texto del PDF generado.
- **Punto 9 (Testing)** — hallazgo real durante la implementación: el proveedor
  `UseInMemoryDatabase` de EF Core **no aplica el seed de `HasData`** (usado para
  sembrar el `ParametroRegulatorio` default del punto de la Historia 8) salvo que se
  llame `Database.EnsureCreated()` explícitamente contra el `DbContext` — a diferencia
  de una migración real aplicada contra SQL Server, que sí lo hace sola. Se agregó esa
  llamada al fixture base de tests de integración
  (`CustomWebApplicationFactory`).
- **Modelo de datos — campo agregado a Personal**: ni el PRD ni la primera versión de
  `data-model.md` definían el origen de las "horas mensuales" usadas en el Sueldo
  Básico Normal (RF-022/FR-020). Se resolvió con el usuario (Principio III — no
  inventar datos ante ambigüedad) agregando `HorasMensuales` como campo propio de
  Personal, cargado al alta/edición; ver Assumptions de `spec.md` y la tabla de
  `Personal` en `data-model.md`.
- **T094 (validación end-to-end)**: este entorno de desarrollo no tiene SQL Server ni
  un navegador interactivo disponibles. Los 5 escenarios de `quickstart.md` se
  validaron mediante los tests de integración equivalentes (mismos endpoints, mismos
  códigos de camino, base InMemory en vez de SQL Server real) — ver el mapeo completo
  en el reporte de cierre de la Fase 12. No se verificó persistencia real contra SQL
  Server ni entrega real de correo SMTP.
