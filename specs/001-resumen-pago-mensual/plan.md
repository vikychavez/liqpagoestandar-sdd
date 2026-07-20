# Implementation Plan: Resumen de Pago Mensual para Personal de Casa de Familia

**Branch**: `master` (sin rama dedicada creada aún) | **Date**: 2026-07-20 | **Spec**: [spec.md](./spec.md)

**Input**: Feature specification from `/specs/001-resumen-pago-mensual/spec.md`

**Note**: This template is filled in by the `/speckit-plan` command. See `.specify/templates/plan-template.md` for the execution workflow.

## Summary

Generar, para todo el personal de casa de familia activo de los clientes de un estudio
contable, el cálculo mensual del sueldo básico, horas extra, antigüedad, feriados y zona
desfavorable, presentar el resumen en pantalla, producir un PDF por personal con el
detalle y el total a pagar, y distribuirlo por correo electrónico a cada cliente con
email registrado. Incluye el mantenimiento de los maestros que alimentan el cálculo
(Clientes, Categorías, Personal, Zona Desfavorable, Novedades mensuales, Parámetros
regulatorios) y la autenticación de los usuarios internos del estudio. Enfoque técnico:
SPA Angular consumiendo una API REST en C# (.NET) que concentra todo el cálculo, la
generación de PDF y el envío de correo sobre una base SQL Server.

## Technical Context

**Language/Version**: Frontend: TypeScript sobre Angular 17.3.12 (AGENTS.md fija
17.3.17, versión que no existe en el registro de npm — ver "Resultado de la
implementación" en `research.md`). Backend: C# sobre .NET 8 LTS (ver `research.md` —
no estaba fijado en AGENTS.md, se resuelve como decisión de Fase 0).

**Primary Dependencies**: Angular 17.3.12 (frontend); ASP.NET Core Web API + Entity
Framework Core 8 (backend, acceso a datos vía `dotnet ef`); QuestPDF (generación de PDF
en servidor, licencia Community — ver `research.md` §6); librería de hashing de
contraseñas BCrypt (RNF-02); cliente SMTP (`System.Net.Mail`) para envío de correo
(RF-034).

**Storage**: SQL Server 2022 (fijado en AGENTS.md), migraciones con
`dotnet ef database update`.

**Testing**: Backend: `dotnet test` (xUnit, ver `research.md`) — obligatorio
Test-First según Principio I de la constitución; PdfPig como dependencia de test para
verificar el contenido real del PDF generado (no solo el status code). Frontend:
`ng test` (Karma/Jasmine, default de Angular 17.3.12).

**Target Platform**: Aplicación web (navegador) servida por un backend .NET, con SQL
Server como base de datos; hosting no especificado en el PRD/AGENTS.md (se asume
despliegue estándar on-prem o cloud del estudio contable, sin requisitos de
plataforma adicionales).

**Project Type**: Web application (frontend Angular + backend API en C#).

**Performance Goals**: Resumen de pago de todo el personal activo del mes calculado y
presentado en menos de 120 s p95 bajo carga nominal (RNF-01 / SC-001).

**Constraints**: Contraseñas con hash seguro bcrypt/argon2, nunca texto plano; sesión
expira a las 24 h de inactividad; bloqueo temporal de cuenta (15 min) tras 5 intentos de
login fallidos consecutivos (RNF-02, FR-002, FR-002a). Ningún secreto (cadena de
conexión, credenciales SMTP, claves de firma de token) hardcodeado en el código —
gestionado vía variables de entorno / configuración (Principio IV de la constitución).
Envío de correo por lote debe continuar ante fallos puntuales y reportarlos, sin
abortar el resto (FR-035a).

**Scale/Scope**: No especificada numéricamente en el PRD. Se asume escala de estudio
contable mediano (decenas de Clientes, cientos de Personal en total) — ver
`research.md`. 9 historias de usuario, 36 requisitos funcionales, 7 entidades de
dominio.

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

| Principio | Evaluación inicial | Estado |
|---|---|---|
| I. Test-First (TDD, NON-NEGOTIABLE) | El plan de tareas (`/speckit-tasks`) deberá anteponer tests (unitarios de fórmulas de cálculo, de validación de maestros, de integración de flujos) a toda tarea de implementación. Aplica en especial a las fórmulas de RF-022 a RF-029 (Historia 1), que tienen ejemplos numéricos verificables en el spec. | PASS (condicionado a que `/speckit-tasks` genere tests antes de implementación — ver Fase 2) |
| II. Aislamiento de la Lógica de IA | Esta feature no invoca modelos de IA en ningún flujo (cálculo, PDF, email, maestros son deterministas). No se crea ningún módulo de IA. | PASS — N/A para esta feature |
| III. Fidelidad a la Fuente de Verdad | Todos los ítems del resumen y del PDF se derivan exclusivamente de datos persistidos (Cliente, Personal, Categoría, Novedad, ParámetroRegulatorio); ninguna heurística completa datos faltantes — los formularios rechazan altas/ediciones incompletas (FR-007, FR-012, FR-016, FR-021a) en vez de inferir valores. | PASS |
| IV. Sin Secretos Hardcodeados | Cadena de conexión SQL Server, credenciales SMTP y clave de firma de sesión/token se gestionan vía configuración/variables de entorno, nunca en el código fuente ni el repositorio. | PASS (a verificar en cada PR de implementación) |

No se detectan violaciones que requieran justificación en Complexity Tracking.

### Re-check post Fase 1 (diseño)

Tras generar `data-model.md`, `contracts/api-contracts.md` y `quickstart.md`, se revisó
nuevamente cada principio contra el diseño concreto:

| Principio | Evaluación post-diseño | Estado |
|---|---|---|
| I. Test-First | `quickstart.md` documenta escenarios de validación end-to-end derivados de los ejemplos numéricos del spec (AC-28 a AC-35), pensados para convertirse en tests de aceptación antes de implementar. Sin violaciones. | PASS |
| II. Aislamiento de la Lógica de IA | Ningún endpoint de `contracts/api-contracts.md` ni entidad de `data-model.md` involucra un modelo de IA. | PASS |
| III. Fidelidad a la Fuente de Verdad | `data-model.md` define reglas de validación explícitas (unicidad de DNI, campos obligatorios, rangos de horas) que rechazan datos incompletos o inválidos en vez de inferirlos. | PASS |
| IV. Sin Secretos Hardcodeados | `contracts/api-contracts.md` referencia autenticación vía Bearer token y no expone ni requiere secretos en el contrato; `research.md` documenta que cadena de conexión, credenciales SMTP y clave de firma van en configuración/entorno. | PASS |

## Project Structure

### Documentation (this feature)

```text
specs/001-resumen-pago-mensual/
├── plan.md              # This file (/speckit-plan command output)
├── research.md          # Phase 0 output (/speckit-plan command)
├── data-model.md        # Phase 1 output (/speckit-plan command)
├── quickstart.md        # Phase 1 output (/speckit-plan command)
├── contracts/           # Phase 1 output (/speckit-plan command)
│   └── api-contracts.md
├── checklists/
│   ├── requirements.md  # Spec quality checklist (/speckit-specify)
│   └── review.md        # General review checklist (/speckit-checklist)
└── tasks.md              # Phase 2 output (/speckit-tasks command - NOT created by /speckit-plan)
```

### Source Code (repository root)

```text
backend/
├── src/
│   ├── LiqPagoEstandar.Api/            # Controladores REST, autenticación, configuración
│   ├── LiqPagoEstandar.Domain/         # Entidades (Cliente, Personal, Categoría, Novedad,
│   │                                    #   ResumenDePago, ParametroRegulatorio) y reglas
│   │                                    #   de cálculo (RF-020 a RF-029)
│   ├── LiqPagoEstandar.Infrastructure/ # EF Core, migraciones, acceso a SQL Server,
│   │                                    #   generación de PDF, cliente SMTP
│   └── LiqPagoEstandar.Application/    # Casos de uso (generar resumen, enviar resúmenes,
│                                        #   alta/baja/edición de maestros)
└── tests/
    ├── LiqPagoEstandar.Domain.Tests/       # Tests unitarios de fórmulas (Principio I)
    ├── LiqPagoEstandar.Application.Tests/  # Tests de casos de uso
    └── LiqPagoEstandar.Api.Tests/          # Tests de integración de endpoints

frontend/
├── src/
│   ├── app/
│   │   ├── auth/                 # Login, guard de sesión (Historia 9)
│   │   ├── clientes/             # Mantenimiento de Clientes (Historia 3)
│   │   ├── categorias/           # Mantenimiento de Categorías (Historia 4)
│   │   ├── personal/             # Mantenimiento de Personal (Historia 5)
│   │   ├── novedades/            # Registro de novedades mensuales (Historia 6)
│   │   ├── zonas-desfavorables/  # Mantenimiento de Zona Desfavorable (Historia 7)
│   │   ├── parametros/           # Parámetros regulatorios (Historia 8)
│   │   └── resumenes/            # Selección de período, generación y envío (Historias 1-2)
│   └── ...
└── tests/  # specs *.spec.ts junto a cada componente/servicio (convención Angular)
```

**Structure Decision**: Aplicación web con dos proyectos independientes en la raíz del
repositorio — `backend/` (solución .NET con separación Domain/Application/
Infrastructure/Api, alineada a que la lógica de cálculo regulado del Principio I y III
sea testeable en aislamiento) y `frontend/` (Angular 17.3.12, un módulo/feature por
historia de usuario). Coincide con los comandos ya fijados en AGENTS.md (`ng serve`,
`dotnet run`, `dotnet ef database update`, `dotnet test`, `ng test`).

## Complexity Tracking

*No hay violaciones de la Constitution Check que requieran justificación.*

| Violation | Why Needed | Simpler Alternative Rejected Because |
|-----------|------------|-------------------------------------|
| — | — | — |
