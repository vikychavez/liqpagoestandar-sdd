# Quickstart: Resumen de Pago Mensual para Personal de Casa de Familia

**Feature**: 001-resumen-pago-mensual | **Date**: 2026-07-20

Guía de validación end-to-end. No incluye código de implementación — solo comandos y
escenarios ejecutables para comprobar que la feature funciona según el spec, una vez
implementada. Referencia `contracts/api-contracts.md` y `data-model.md` en vez de
duplicar sus detalles.

## Prerrequisitos

- SQL Server 2022 disponible y accesible desde el backend.
- `.env` con la cadena de conexión, la clave de firma del token (JWT) y las credenciales
  SMTP — **nunca hardcodeadas** (Principio IV de la constitución).
- .NET 8 SDK y Node.js/Angular CLI instalados.

## Setup

```bash
# Backend
cd backend
dotnet ef database update      # aplica migraciones (Cliente, Categoría, Personal,
                                # ZonaDesfavorable, Novedad, ResumenDePago,
                                # ParametroRegulatorio, Usuario)
dotnet run                     # levanta la API

# Frontend
cd frontend
ng serve
```

## Escenario 1 — Cálculo correcto del resumen (Historia 1, AC-28 a AC-35)

Usa el caso numérico ya validado en `spec.md` (User Story 1, escenarios 4-9):

1. Crear una Categoría con valor hora (con retiro) = 10.000.
2. Crear un Cliente y un Personal con esa Categoría, 36 horas mensuales, fecha de
   ingreso tal que la antigüedad sea 4 años, y provincia registrada como activa en
   Zona Desfavorable.
3. Cargar Novedades del período: 36 horas normales, 8 horas extra, 3 horas en feriados.
4. `POST /api/resumenes/{anio}/{mes}/generar`.
5. **Resultado esperado** (según fórmulas del spec):
   - Sueldo básico normal: 360.000
   - Antigüedad: 14.400
   - Zona desfavorable: 116.064
   - Horas extra: 120.000
   - Feriados: 60.000
   - **Total a pagar: 670.464**
6. Dar de baja el Personal y regenerar el resumen del mismo período → el Personal no
   debe aparecer (FR-004, AC-04).

## Escenario 2 — Envío con fallo parcial (Historia 2, FR-035a)

1. Con el resumen del Escenario 1 ya generado, crear un segundo Cliente sin email y un
   tercer Cliente con email pero simulando una falla del servicio SMTP para ese cliente
   puntual (ej. credenciales SMTP inválidas solo para esa prueba, o mock del cliente de
   correo).
2. `POST /api/resumenes/{anio}/{mes}/enviar`.
3. **Resultado esperado**: el cliente válido recibe su correo con el PDF adjunto; el
   cliente sin email aparece en `excluidosSinEmail`; el cliente con fallo simulado
   aparece en `fallidos` — y el envío al primer cliente **no se ve interrumpido** por el
   fallo del tercero (FR-035a).

## Escenario 3 — Validación de datos maestros (Historias 3, 5, 6)

1. Intentar crear un Cliente sin email → `400` indicando el campo faltante (FR-007).
2. Intentar crear un Cliente con un DNI ya usado por otro Cliente activo → `400`
   (FR-008, AC-43).
3. Intentar cargar Novedades con horas extra = -5 → `400` (FR-021a).
4. Intentar cargar Novedades con horas normales = 900 (> 744) → `400` (FR-021a).
5. Dar de baja un Personal y crear uno nuevo con el mismo DNI → alta exitosa, y ambos
   registros coexisten como historial independiente (FR-017, AC-16).

## Escenario 4 — Seguridad de acceso (Historia 9)

1. Intentar acceder a cualquier endpoint sin token → `401` (AC-01).
2. Intentar login con contraseña incorrecta 5 veces consecutivas, luego un sexto
   intento con la contraseña **correcta** → `423 Locked` (FR-002a).
3. Esperar (o simular) 15 minutos → login con credenciales correctas exitoso.

## Escenario 5 — Auditoría de parámetros regulatorios (Historia 8, FR-030a)

1. `PUT /api/parametros-regulatorios` cambiando el porcentaje de zona desfavorable.
2. `GET /api/parametros-regulatorios` → el historial debe incluir el usuario y la
   fecha/hora del cambio.
3. Generar un resumen para un período posterior al cambio → debe usar el nuevo
   porcentaje (SC-007); un resumen ya generado antes del cambio no se recalcula
   retroactivamente.

## Criterio de éxito de la guía

Los cinco escenarios anteriores, ejecutados en orden, cubren las 9 historias de usuario
del spec y las decisiones de seguridad/casos borde de la sesión de `/speckit-clarify`
del 2026-07-20. Si todos pasan, la feature cumple SC-001 a SC-007.
