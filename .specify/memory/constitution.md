<!--
Sync Impact Report
- Version change: (template, unratified) → 1.0.0
- Modified principles: N/A (initial ratification)
- Added principles:
  - I. Test-First (TDD, NON-NEGOTIABLE)
  - II. Aislamiento de la Lógica de IA
  - III. Fidelidad a la Fuente de Verdad (Sin Datos Inventados)
  - IV. Sin Secretos Hardcodeados
- Added sections: Restricciones Técnicas; Flujo de Desarrollo y Alcance; Governance
- Removed sections: none
- Templates requiring updates:
  - .specify/templates/plan-template.md ✅ no change needed (Constitution Check gate is generic/derived at plan time)
  - .specify/templates/spec-template.md ✅ no change needed (no principle-specific placeholders)
  - .specify/templates/tasks-template.md ⚠ updated — removed "tests are optional" framing so it matches Principle I (Test-First, NON-NEGOTIABLE)
  - AGENTS.md ✅ already aligned (no hardcoded secrets, no features outside PRD)
- Follow-up TODOs: none
-->

# LiqPagoEstandar Constitution

## Core Principles

### I. Test-First (TDD, NON-NEGOTIABLE)
Todo código de producción se desarrolla siguiendo un ciclo estricto rojo-verde-refactor:
primero se escribe un test que falla (rojo), luego se implementa el mínimo código
necesario para que pase (verde), y finalmente se refactoriza manteniendo los tests en
verde. Ningún cambio de lógica de negocio, cálculo o validación se integra sin un test
escrito antes que la implementación que lo cubra. Rationale: el PRD depende de fórmulas
de liquidación exactas (RF-20 a RF-27) con reglas monetarias verificables; un test
escrito después de la implementación tiende a validar el código tal como quedó, no la
especificación.

### II. Aislamiento de la Lógica de IA
Toda invocación a modelos de inteligencia artificial (incluyendo la API de Anthropic)
vive en un módulo dedicado y aislado, con una interfaz explícita de entrada/salida. La
lógica de negocio (cálculo de liquidaciones, validaciones de datos maestros, generación
de PDF, envío de correo) nunca invoca directamente un SDK o API de IA ni contiene
prompts embebidos. Rationale: mantiene el núcleo de negocio (cálculos regulados,
RF-20 a RF-28) testeable y determinista, sin acoplarlo a un proveedor de IA externo, y
permite mockear o reemplazar el módulo de IA sin tocar el dominio.

### III. Fidelidad a la Fuente de Verdad (Sin Datos Inventados)
El sistema nunca genera, infiere o completa datos que no existan en su fuente de verdad
(la base de datos SQL Server y los datos ingresados explícitamente por el usuario). Ante
cualquier ambigüedad, dato faltante o resultado incierto —incluyendo salidas de un
modelo de IA— el sistema debe derivar a revisión humana en lugar de asumir o inventar un
valor. Rationale: los resúmenes de pago generados (RF-29) se envían directamente a los
clientes (RF-30); un dato inventado se traduce en un error de liquidación real hacia una
persona.

### IV. Sin Secretos Hardcodeados
Ninguna clave, credencial, cadena de conexión o secreto se escribe en el código fuente
ni se sube al control de versiones. Todo secreto (incluyendo `ANTHROPIC_API_KEY`) se
gestiona mediante variables de entorno (`.env`, excluido de git) u otro mecanismo de
gestión de secretos. Rationale: previene la exposición de credenciales en el historial
de git o en despliegues; ya era regla operativa del proyecto (AGENTS.md) y aquí queda
elevada a principio no negociable.

## Restricciones Técnicas

- Stack fijo: Angular 17.3.17 (frontend) + SQL Server 2022 (persistencia) + API en C#
  (backend). Un cambio de stack requiere una enmienda explícita a esta constitución.
- Las contraseñas se almacenan con hash seguro (bcrypt o argon2), nunca en texto plano;
  la sesión expira tras 24 h de inactividad (RNF-02).
- El resumen de pago (RF-03) debe calcularse y presentarse en menos de 120 s p95 bajo
  carga nominal (RNF-01).

## Flujo de Desarrollo y Alcance

- No se agregan funcionalidades fuera del PRD (`PRD.md`). Toda nueva funcionalidad
  requiere primero una actualización del PRD con su(s) criterio(s) de aceptación
  correspondiente(s).
- Comandos estándar: frontend `ng serve`; backend `dotnet run`; migraciones
  `dotnet ef database update`; tests backend `dotnet test`; tests frontend `ng test`.
- Todo cambio de comportamiento observable debe estar respaldado por al menos un
  criterio de aceptación (AC-XX) del PRD y por un test escrito antes de la
  implementación (Principio I).

## Governance

Esta constitución prevalece sobre cualquier otra guía o convención informal del
proyecto, incluyendo AGENTS.md, que queda subordinado a ella como guía operativa de
desarrollo en tiempo de ejecución (comandos, variables de entorno).

Toda enmienda requiere: documentar el cambio propuesto, actualizar el número de versión
según versionado semántico (MAJOR: eliminación o redefinición incompatible de un
principio; MINOR: nuevo principio o sección, o ampliación material de una guía
existente; PATCH: aclaraciones o correcciones no semánticas), y propagar el impacto a
las plantillas dependientes (`plan-template.md`, `spec-template.md`,
`tasks-template.md`) y a `AGENTS.md` cuando corresponda.

Todo Pull Request debe verificar cumplimiento de los cuatro principios antes de
mergear. Las violaciones deben justificarse explícitamente en la sección de Complexity
Tracking del plan correspondiente, o resolverse antes de continuar.

**Version**: 1.0.0 | **Ratified**: 2026-07-20 | **Last Amended**: 2026-07-20
