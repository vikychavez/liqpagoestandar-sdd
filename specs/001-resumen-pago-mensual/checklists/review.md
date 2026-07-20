# Review Checklist: Resumen de Pago Mensual para Personal de Casa de Familia

**Purpose**: Checklist liviano de revisión general para que un revisor humano
(contador/PO) valide la calidad de los requisitos del spec antes de aprobarlo, sin
entrar en detalle de implementación.
**Created**: 2026-07-20
**Feature**: [spec.md](../spec.md)
**Depth**: Liviano | **Audience**: Revisor humano (contador/PO)

## Completitud de Requisitos

- [ ] CHK001 - ¿Está especificado qué pasa si el usuario intenta generar el resumen de
  un período que no tiene ningún personal activo? [Gap]
- [ ] CHK002 - ¿Está definido qué datos exactos debe traer el reporte de clientes
  excluidos del envío (Historia 2, FR-035)? [Completeness, Spec §User Story 2]
- [ ] CHK003 - ¿Está especificado si un Personal puede tener novedades cargadas para
  más de un mes a la vez, o solo para el mes seleccionado? [Gap]

## Claridad de Requisitos

- [ ] CHK004 - ¿Está cuantificado el tope de horas mensuales (744) con su justificación,
  o podría interpretarse como arbitrario? [Clarity, Spec §FR-021a]
- [ ] CHK005 - ¿Es inequívoco a qué se refiere "horas mensuales" del sueldo básico
  normal frente a "horas normales trabajadas" de las novedades? [Clarity, Spec
  §Assumptions]
- [ ] CHK006 - ¿Está definido con precisión qué significa "consultable posteriormente"
  para el registro de auditoría de parámetros regulatorios (quién puede verlo, por
  cuánto tiempo)? [Clarity, Spec §FR-030a]

## Consistencia

- [ ] CHK007 - ¿Es consistente el criterio de unicidad de DNI entre Clientes (FR-008) y
  entre Personal (FR-016), o hay reglas distintas sin justificar? [Consistency]
- [ ] CHK008 - ¿Es consistente el tratamiento de bajas lógicas (Cliente, Categoría,
  Personal, Zona Desfavorable) en cuanto a qué queda visible y qué se oculta? [Consistency]
- [ ] CHK009 - ¿Es consistente el criterio de "continuar y reportar fallos" entre el
  envío de correos (FR-035a) y otras operaciones por lote del spec, o es un caso
  aislado sin precedente comparable? [Consistency]

## Criterios de Aceptación y Medición

- [ ] CHK010 - ¿Puede verificarse objetivamente el criterio de éxito SC-006 ("completar
  el alta... en menos de 2 minutos") sin ambigüedad sobre qué se mide? [Measurability,
  Spec §SC-006]
- [ ] CHK011 - ¿Está definida una forma de verificar el bloqueo temporal de login (5
  intentos, 15 minutos) de manera objetiva? [Measurability, Spec §FR-002a]
- [ ] CHK012 - ¿Los criterios de aceptación de cada historia de usuario permiten
  determinar sin ambigüedad cuándo esa historia está "terminada"? [Acceptance Criteria
  Quality]

## Cobertura de Escenarios y Casos Borde

- [ ] CHK013 - ¿Están definidos los requisitos para generación concurrente del mismo
  período por dos usuarios distintos? [Gap, Coverage] *(marcado como pendiente desde
  `/speckit-clarify`)*
- [ ] CHK014 - ¿Está definido el comportamiento cuando se modifica un parámetro
  regulatorio mientras existe un resumen ya generado pero aún no enviado del período
  actual? [Gap, Exception Flow]
- [ ] CHK015 - ¿Están cubiertos los requisitos de recuperación si el usuario cierra la
  sesión (por expiración de 24h) en medio de la carga de novedades? [Coverage, Gap]

## Dependencias y Supuestos

- [ ] CHK016 - ¿Está documentada y validada la suposición de que el algoritmo estándar
  de CUIT (prefijo + dígito verificador) es suficiente sin excepciones regionales?
  [Assumption, Spec §Assumptions]
- [ ] CHK017 - ¿Está identificada la dependencia del servicio de correo saliente como
  externa y su impacto ya está cubierto por los requisitos de fallo parcial? [Dependency,
  Spec §Edge Cases]

## Ambigüedades y Conflictos

- [ ] CHK018 - ¿Existe algún requisito que dé a entender que el control de acceso podría
  diferenciarse por cliente, en conflicto con el acceso uniforme declarado en
  Assumptions? [Conflict check, Spec §Assumptions]

## Notes

- Checklist generado con foco general (sin dominio único seleccionado) y profundidad
  liviana, para revisión por un actor no técnico (contador/PO) antes de aprobar el spec.
- CHK013 conecta con el punto "Outstanding" dejado abierto en la sesión de
  `/speckit-clarify` del 2026-07-20 (concurrencia en generación del resumen).
