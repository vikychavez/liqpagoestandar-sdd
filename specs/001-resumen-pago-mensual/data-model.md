# Data Model: Resumen de Pago Mensual para Personal de Casa de Familia

**Feature**: 001-resumen-pago-mensual | **Date**: 2026-07-20

Derivado de la sección "Key Entities" de `spec.md` y de los requisitos funcionales
FR-001 a FR-036. Los tipos son indicativos (a mapear a tipos .NET/SQL Server concretos
en la implementación); las reglas de validación son las que ya están fijadas en el spec
y no deben re-derivarse.

## Cliente

Persona del estudio contable con uno o más Personal a cargo.

| Campo | Tipo | Reglas |
|---|---|---|
| Id | identificador único | generado por el sistema |
| DNI | string numérico | obligatorio (FR-007); único entre Clientes activos (FR-008); primer campo del formulario de alta (Historia 3, escenario 1) |
| CUIT | string | calculado automáticamente a partir de DNI + Sexo (FR-006); no editable por el usuario |
| Sexo | enum | obligatorio (FR-007); usado como insumo del cálculo de CUIT |
| Apellido | string | obligatorio (FR-007) |
| Nombre | string | obligatorio (FR-007) |
| FechaNacimiento | fecha | obligatorio (FR-007) |
| Email | string | obligatorio (FR-007); usado como condición de envío (FR-034/FR-035) |
| Telefono | string | opcional (no listado como obligatorio en FR-007) |
| Direccion | string | opcional (no listado como obligatorio en FR-007) |
| Activo | booleano | baja lógica (FR-010); default true |

**Relaciones**: 1 Cliente → N Personal.

**Transiciones de estado**: Activo → Inactivo (baja lógica, FR-010). No hay transición
inversa definida en el spec (reactivación fuera de alcance de los requisitos dados).

## Categoría

Clasificación del Personal que determina su valor hora.

| Campo | Tipo | Reglas |
|---|---|---|
| Id | identificador único | generado por el sistema |
| Nombre | string | obligatorio (FR-011) |
| ValorHoraConRetiro | decimal | obligatorio (FR-012) |
| ValorHoraSinRetiro | decimal | obligatorio (FR-012) |
| Activo | booleano | baja lógica (FR-014); default true |

**Relaciones**: 1 Categoría → N Personal.

**Transiciones de estado**: Activo → Inactivo (FR-014). Una Categoría inactiva no debe
ofrecerse en altas/ediciones nuevas de Personal, pero el Personal que ya la tenía
asignada la conserva (ver Edge Cases del spec).

## Personal

Persona empleada de casa de familia a cargo de un Cliente.

| Campo | Tipo | Reglas |
|---|---|---|
| Id | identificador único | generado por el sistema |
| DNI | string numérico | obligatorio; único entre Personal **activo** (FR-016) — no único globalmente, para permitir historial reingresado (FR-017) |
| ClienteId | referencia a Cliente | obligatorio (FR-015) |
| FechaIngreso | fecha | obligatorio (FR-015); insumo del cálculo de antigüedad (FR-024) |
| Apellido | string | obligatorio (FR-015) |
| Nombre | string | obligatorio (FR-015) |
| Direccion | string | obligatorio (FR-015) |
| Telefono | string | obligatorio (FR-015) |
| CategoriaId | referencia a Categoría | obligatorio (FR-015) |
| TipoRetiro | enum (Con/Sin) | obligatorio (FR-015); determina qué valor hora de la Categoría aplica |
| Provincia | string | obligatorio (FR-016); insumo del cálculo de zona desfavorable (FR-026) |
| HorasMensuales | decimal | obligatorio (FR-015); carga horaria pactada, insumo del Sueldo Básico Normal (FR-022) — distinta de las horas normales trabajadas de Novedades (FR-023) |
| Activo | booleano | baja lógica (FR-019); default true |

**Relaciones**: N Personal → 1 Cliente; N Personal → 1 Categoría; 1 Personal → N
Novedad; 1 Personal → N ResumenDePago.

**Transiciones de estado**: Activo → Inactivo (FR-019); un Personal inactivo se excluye
de la generación de resúmenes (FR-004). Un alta nueva con el mismo DNI de un Personal
inactivo crea un registro **independiente**, no reactiva el anterior (FR-017).

## ZonaDesfavorable

Provincia sobre la que aplica el recargo de zona desfavorable.

| Campo | Tipo | Reglas |
|---|---|---|
| Id | identificador único | generado por el sistema |
| Provincia | string | obligatorio; único entre registros activos (FR-020) |
| Activo | booleano | baja lógica (FR-020); default true |

**Relaciones**: usada por referencia de nombre de provincia contra el campo Provincia de
Personal (no es una relación de clave foránea directa en el spec — es una coincidencia
de nombre de provincia activa).

**Transiciones de estado**: Activo → Inactivo (FR-020). Al pasar a Inactivo, deja de
aplicarse el ítem zona desfavorable a los Personal de esa provincia en cálculos
**posteriores** (no retroactivo a resúmenes ya generados).

## Novedad

Registro mensual de horas de un Personal.

| Campo | Tipo | Reglas |
|---|---|---|
| Id | identificador único | generado por el sistema |
| PersonalId | referencia a Personal | obligatorio (FR-021) |
| Periodo (Mes/Año) | fecha (mes/año) | obligatorio (FR-021); clave junto con PersonalId |
| HorasNormales | decimal | ≥ 0, ≤ 744, numérico (FR-021a) |
| HorasFeriados | decimal | ≥ 0, ≤ 744, numérico (FR-021a) |
| HorasExtra | decimal | ≥ 0, ≤ 744, numérico (FR-021a) |

**Relaciones**: N Novedad → 1 Personal. Única por (PersonalId, Periodo).

**Transiciones de estado**: sin estado propio; es editable mientras el período no haya
sido liquidado y enviado (ver ResumenDePago).

## ResumenDePago

Resultado calculado para un Personal en un período.

| Campo | Tipo | Reglas / Fórmula |
|---|---|---|
| Id | identificador único | generado por el sistema |
| PersonalId | referencia a Personal | obligatorio |
| Periodo (Mes/Año) | fecha (mes/año) | obligatorio; único por (PersonalId, Periodo) — al regenerar, reemplaza el resumen anterior del mismo período (Edge Cases) |
| SueldoBasicoNormal | decimal | horas mensuales de categoría × valor hora (FR-022) |
| TotalHorasNormales | decimal | horas normales trabajadas × valor hora (FR-023) |
| Antiguedad | decimal | (SueldoBasicoNormal / 100) × años de antigüedad (FR-024, FR-025) |
| ZonaDesfavorable | decimal | (SueldoBasicoNormal + Antiguedad) × % configurado, solo si Provincia del Personal está activa en ZonaDesfavorable (FR-026) |
| HorasExtraItem | decimal | valor hora base × multiplicador configurado × horas extra (FR-027) |
| Feriados | decimal | valor hora base × multiplicador configurado × horas en feriados (FR-028) |
| TotalAPagar | decimal | suma de TotalHorasNormales + HorasExtraItem + Antiguedad + Feriados + ZonaDesfavorable (FR-029) |
| EstadoEnvio | enum (Pendiente/Enviado/Fallido) | Pendiente hasta ejecutar el envío (FR-036); ver FR-035a para fallos parciales |

**Relaciones**: N ResumenDePago → 1 Personal.

**Transiciones de estado de EstadoEnvio**: Pendiente → Enviado (envío exitoso) |
Pendiente → Fallido (fallo de SMTP, reportado, reintentable manualmente por el usuario
según FR-035a).

## ParámetroRegulatorio

Valores configurables usados en los cálculos (FR-030).

| Campo | Tipo | Reglas |
|---|---|---|
| PorcentajeZonaDesfavorable | decimal | default 31% (Assumptions) |
| PorcentajeAntiguedad | decimal | default 1% por año (Assumptions) |
| MultiplicadorHorasExtra | decimal | default ×1,50 (Assumptions) |
| MultiplicadorFeriados | decimal | default ×2 (Assumptions) |
| ModificadoPor | referencia a Usuario | por cada cambio (FR-030a) |
| ModificadoEn | fecha/hora | por cada cambio (FR-030a) |

**Relaciones**: histórico de cambios asociado a Usuario. Los cálculos usan siempre el
valor vigente al momento de generar el resumen (no retroactivo a resúmenes ya
generados).

## Usuario

Personal interno del estudio contable que se autentica en el sistema.

| Campo | Tipo | Reglas |
|---|---|---|
| Id | identificador único | generado por el sistema |
| NombreUsuario | string | obligatorio, único |
| PasswordHash | string | hash bcrypt/argon2 (RNF-02); nunca texto plano |
| IntentosFallidosConsecutivos | entero | incrementa en login fallido, resetea en login exitoso (FR-002a) |
| BloqueadoHasta | fecha/hora nullable | fijado tras 5 intentos fallidos, por 15 minutos (FR-002a) |
| UltimaActividad | fecha/hora | usada para calcular expiración de sesión a las 24 h (FR-002) |

**Relaciones**: mismo nivel de acceso sobre todos los Clientes (Assumptions — sin
asignación de Clientes por Usuario).

**Transiciones de estado**: implícitas en `IntentosFallidosConsecutivos`/
`BloqueadoHasta` (login habilitado ↔ bloqueado temporalmente).
