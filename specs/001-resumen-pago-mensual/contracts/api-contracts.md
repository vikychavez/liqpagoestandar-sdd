# API Contracts: Resumen de Pago Mensual para Personal de Casa de Familia

**Feature**: 001-resumen-pago-mensual | **Date**: 2026-07-20

Contratos de la API REST que expone `LiqPagoEstandar.Api` al frontend Angular. Formato:
método, ruta, request, response, errores. Los esquemas de datos referencian las
entidades de `data-model.md`. Todas las rutas salvo `/auth/login` requieren un Bearer
token válido (Historia 9); la ausencia o expiración del token responde `401`.

## Autenticación (Historia 9)

### POST /api/auth/login

- **Request**: `{ nombreUsuario, password }`
- **Response 200**: `{ token, expiraEn }`
- **Response 401**: credenciales inválidas — `{ mensaje }`
- **Response 423** (Locked): cuenta bloqueada temporalmente tras 5 intentos fallidos
  (FR-002a) — `{ mensaje, bloqueadoHasta }`

## Clientes (Historia 3)

### GET /api/clientes?activos=true

- **Response 200**: lista de Cliente (ver `data-model.md`)

### POST /api/clientes

- **Request**: campos de Cliente sin CUIT (se calcula en el servidor, FR-006)
- **Response 201**: Cliente creado, incluyendo CUIT calculado
- **Response 400**: campo obligatorio faltante (FR-007) o DNI duplicado entre activos
  (FR-008) — `{ mensaje, campo }`

### PUT /api/clientes/{id}

- **Request**: campos de Cliente a actualizar
- **Response 200**: Cliente actualizado
- **Response 400**: igual que en el alta (FR-007, FR-008)
- **Response 404**: Cliente no encontrado

### DELETE /api/clientes/{id} (baja lógica)

- **Response 204**: Cliente marcado inactivo (FR-010)
- **Response 404**: Cliente no encontrado

## Categorías (Historia 4)

### GET /api/categorias?activas=true

- **Response 200**: lista de Categoría

### POST /api/categorias

- **Request**: `{ nombre, valorHoraConRetiro, valorHoraSinRetiro }`
- **Response 201**: Categoría creada
- **Response 400**: falta valor hora con o sin retiro (FR-012)

### PUT /api/categorias/{id}

- **Response 200**: Categoría actualizada
- **Response 400**: igual que en el alta

### DELETE /api/categorias/{id} (baja lógica)

- **Response 204**: Categoría marcada inactiva (FR-014); deja de listarse en
  `GET /api/categorias?activas=true`

## Personal (Historia 5)

### GET /api/clientes/{clienteId}/personal?activos=true

- **Response 200**: lista de Personal de ese Cliente

### POST /api/personal

- **Request**: campos de Personal (FR-015)
- **Response 201**: Personal creado
- **Response 400**: falta provincia (FR-016), falta DNI o DNI duplicado entre Personal
  activo (FR-016) — `{ mensaje, campo }`

### PUT /api/personal/{id}

- **Response 200**: Personal actualizado
- **Response 400**: igual que en el alta

### DELETE /api/personal/{id} (baja lógica)

- **Response 204**: Personal marcado inactivo (FR-019); excluido de futuras
  generaciones de resumen (FR-004)

## Zona Desfavorable (Historia 7)

### GET /api/zonas-desfavorables?activas=true

- **Response 200**: lista de ZonaDesfavorable

### POST /api/zonas-desfavorables

- **Request**: `{ provincia }`
- **Response 201**: creada
- **Response 400**: sin nombre, o provincia ya activa (FR-020)

### PUT /api/zonas-desfavorables/{id}

- **Response 200**: actualizada

### DELETE /api/zonas-desfavorables/{id} (baja lógica)

- **Response 204**: marcada inactiva (FR-020); deja de aplicar el ítem zona
  desfavorable en cálculos posteriores

## Novedades (Historia 6)

### GET /api/personal/{personalId}/novedades/{anio}/{mes}

- **Response 200**: Novedad del período, o `null`/objeto vacío si no fue cargada

### PUT /api/personal/{personalId}/novedades/{anio}/{mes}

- **Request**: `{ horasNormales, horasFeriados, horasExtra }`
- **Response 200**: Novedad creada o actualizada (upsert, FR-021)
- **Response 400**: valor negativo, no numérico o mayor a 744 horas (FR-021a) —
  `{ mensaje, campo }`

## Parámetros Regulatorios (Historia 8)

### GET /api/parametros-regulatorios

- **Response 200**: valores vigentes + historial de cambios (`modificadoPor`,
  `modificadoEn` por cada versión, FR-030a)

### PUT /api/parametros-regulatorios

- **Request**: `{ porcentajeZonaDesfavorable, porcentajeAntiguedad,
  multiplicadorHorasExtra, multiplicadorFeriados }`
- **Response 200**: nuevos valores vigentes, con `modificadoPor`/`modificadoEn`
  registrados (FR-030a). Aplican a partir de este momento a nuevas generaciones
  (FR-030); no son retroactivos.

## Resumen de Pago (Historia 1)

### POST /api/resumenes/{anio}/{mes}/generar

- **Response 200**: lista de ResumenDePago generados para todo el Personal activo del
  período (FR-004), reemplazando cualquier resumen previo de ese mismo período
  (Edge Cases). Cada ítem con el detalle de `data-model.md#ResumenDePago`.
- **Response 200 (vacío)**: si no hay Personal activo para el período, lista vacía (no
  es un error).

### GET /api/resumenes/{anio}/{mes}

- **Response 200**: resumen ya generado para el período (disponible hasta regenerar o
  enviar, FR-036), o `404` si no fue generado todavía.

### GET /api/resumenes/{anio}/{mes}/{personalId}/pdf

- **Response 200**: archivo PDF (`application/pdf`) con encabezado nombre/DNI/
  categoría/valor hora (FR-032) y detalle de ítems + total (FR-031), nombrado con
  personal + mes + año (FR-033).

## Envío de Resúmenes (Historia 2)

### POST /api/resumenes/{anio}/{mes}/enviar

- **Response 200**: reporte de envío por Cliente:
  `{ enviados: [...], excluidosSinEmail: [...], fallidos: [{ clienteId, motivo }] }`
  (FR-034, FR-035, FR-035a). El envío continúa con el resto del lote ante un fallo
  puntual; no aborta (FR-035a).
