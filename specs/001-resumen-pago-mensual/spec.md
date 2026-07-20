# Feature Specification: Resumen de Pago Mensual para Personal de Casa de Familia

**Feature Branch**: `001-resumen-pago-mensual`

**Created**: 2026-07-20

**Status**: Draft

**Input**: User description: "Generá el spec a partir de @PRD.md" — PRD-001: LiqPagoEstandar, generación del resumen de pago mensual estándar para el personal de casa de familia de los clientes de un estudio contable.

## Clarifications

### Session 2026-07-20

- Q: Si falla el envío a un cliente en medio del lote (ej. error transitorio de SMTP), ¿el sistema aborta todo el lote o continúa con el resto? → A: Continúa con los demás clientes y reporta cuáles fallaron, igual que a los clientes sin email registrado.
- Q: ¿El sistema debe bloquear temporalmente una cuenta tras varios intentos fallidos de login consecutivos? → A: Sí, bloqueo temporal (ej. 15 min) tras 5 intentos fallidos consecutivos.
- Q: ¿Qué validación debe aplicar el sistema sobre los valores de horas cargados en Novedades? → A: Rechazar negativos/no numéricos y aplicar un tope máximo razonable por tipo de hora y mes (ej. no más de 744 horas/mes).
- Q: ¿El sistema debe registrar (auditar) quién modificó cada parámetro regulatorio y cuándo? → A: Sí, registrar autor y fecha/hora de cada cambio.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Generar el resumen de pago mensual (Priority: P1)

Un usuario interno del estudio contable, ya autenticado, selecciona el mes y año a
liquidar y ejecuta la generación del resumen de pago. El sistema calcula, para cada
personal activo, el sueldo básico, las horas extra, la antigüedad, el ítem de feriados y
el ítem de zona desfavorable, y obtiene el total a pagar de cada uno.

**Why this priority**: Es el objetivo central del PRD — sin este cálculo no hay producto.
Todo lo demás (mantenimiento de maestros, novedades, distribución) existe para
alimentar o consumir este resultado.

**Independent Test**: Con clientes, categorías, personal y novedades ya cargados para un
período, se puede ejecutar la generación del resumen y verificar que cada ítem y el
total de cada personal activo coinciden con los valores esperados según las fórmulas del
negocio.

**Acceptance Scenarios**:

1. **Given** un usuario autenticado en la pantalla principal, **When** selecciona un mes
   y año, **Then** el sistema carga las novedades del período seleccionado y habilita la
   acción de generar el resumen.
2. **Given** un mes seleccionado con las novedades cargadas, **When** el usuario ejecuta
   la generación del resumen, **Then** el sistema calcula todos los ítems de cada
   personal activo y presenta el resumen mensual completo.
3. **Given** un personal dado de baja (inactivo), **When** el usuario genera el resumen
   de pago del mes, **Then** el sistema no lo incluye en el resumen generado.
4. **Given** un personal con 36 horas mensuales y un valor hora de categoría/retiro de
   10.000, **When** se calcula el sueldo básico normal, **Then** el resultado es 360.000
   (horas × valor hora).
5. **Given** un personal con sueldo básico normal 360.000 y 4 años de antigüedad,
   **When** se calcula el ítem antigüedad, **Then** el resultado es 14.400
   ((360.000/100) × 4).
6. **Given** un personal cuya provincia figura activa en la tabla de zonas
   desfavorables, con sueldo básico normal 360.000 y antigüedad 14.400, **When** se
   calcula el ítem zona desfavorable, **Then** el resultado es 116.064
   ((360.000+14.400) × 0,31).
7. **Given** un personal con valor hora base 10.000 y 8 horas extra, **When** se calcula
   el ítem horas extra, **Then** el resultado es 120.000 (10.000 × 1,50 × 8).
8. **Given** un personal con valor hora base 10.000 y 3 horas trabajadas en feriados,
   **When** se calcula el ítem feriados, **Then** el resultado es 60.000 (10.000 × 2 × 3).
9. **Given** un personal con total horas normales 360.000, feriados 60.000, horas extra
   120.000, antigüedad 14.400 y zona desfavorable 116.064, **When** se calcula el total a
   pagar, **Then** el resultado es 670.464 (suma de los cinco ítems).
10. **Given** un resumen ya generado para un período, **When** el usuario no ejecutó
    todavía el envío, **Then** el resumen permanece disponible para enviarlo sin
    necesidad de regenerarlo.

---

### User Story 2 - Distribuir el resumen por correo electrónico (Priority: P1)

El usuario ejecuta una acción de envío que distribuye, a cada cliente con correo
electrónico registrado, un PDF por cada personal a su cargo con el detalle de ítems y el
total a pagar del período liquidado.

**Why this priority**: Es la forma en que el estudio contable entrega el valor generado
en la Historia 1 a sus clientes; sin distribución, el cálculo no llega a destino.

**Independent Test**: Con un resumen ya generado para un período, se ejecuta la acción de
envío y se verifica que cada cliente con correo registrado recibe un email con un PDF
adjunto por cada personal activo a su cargo, y que los clientes sin correo quedan
reportados como excluidos.

**Acceptance Scenarios**:

1. **Given** un personal con todos sus ítems calculados y el total a pagar, **When** el
   sistema genera su PDF, **Then** el archivo contiene cada ítem individual con su valor
   y el total a pagar, coincidiendo con los valores calculados.
2. **Given** un personal con su PDF generado, **When** el sistema nombra el archivo,
   **Then** el nombre incluye el nombre del personal, el mes y el año liquidados.
3. **Given** un personal, **When** se genera el PDF de su resumen, **Then** el
   encabezado del archivo muestra su nombre, DNI, categoría y valor hora asignado.
4. **Given** un cliente con correo electrónico registrado y al menos un personal activo
   con su resumen generado, **When** el usuario ejecuta el envío del período, **Then** el
   sistema envía un correo a ese cliente adjuntando el PDF de cada uno de sus personal a
   cargo.
5. **Given** un cliente sin correo electrónico registrado, **When** el usuario ejecuta
   el envío del período, **Then** el sistema excluye a ese cliente del envío y muestra un
   mensaje indicando qué clientes no recibieron el correo por falta de email.
6. **Given** un lote de envío en curso donde el envío a un cliente falla por un error del
   servicio de correo, **When** ese fallo ocurre, **Then** el sistema continúa enviando
   al resto de los clientes del lote y reporta al finalizar cuáles envíos fallaron y por
   qué, sin abortar el resto del envío.

---

### User Story 3 - Mantener el maestro de Clientes (Priority: P1)

El usuario registra, modifica y da de baja (lógica) a los Clientes del estudio contable,
ingresando primero el DNI para que el sistema calcule automáticamente el CUIT a partir
del DNI y el sexo.

**Why this priority**: Sin clientes registrados no existe a quién asociar personal ni a
quién enviar el resumen; es un prerrequisito de datos para las Historias 1 y 2.

**Independent Test**: Se puede dar de alta, modificar y dar de baja un cliente de forma
aislada, y verificar en cada caso el listado de clientes activos y el CUIT calculado.

**Acceptance Scenarios**:

1. **Given** un usuario que abre el formulario de alta de un cliente, **When** visualiza
   los campos a completar, **Then** el campo DNI aparece como el primer dato a ingresar.
2. **Given** un usuario que completa el alta con DNI, sexo, apellido, nombre, fecha de
   nacimiento y correo electrónico, **When** guarda el registro, **Then** el sistema
   calcula automáticamente el CUIT a partir del DNI y el sexo, crea el cliente y lo
   muestra en el listado de clientes activos.
3. **Given** un usuario que completa el alta o edición sin alguno de los campos
   obligatorios (DNI, sexo, apellido, nombre, fecha de nacimiento o correo electrónico),
   **When** intenta guardar, **Then** el sistema rechaza la operación e indica qué campo
   falta.
4. **Given** un usuario que completa el alta o edición con un DNI que ya existe en otro
   cliente activo, **When** intenta guardar, **Then** el sistema rechaza la operación e
   indica que el DNI debe ser único entre los clientes activos.
5. **Given** un cliente existente, **When** el usuario modifica sus datos y guarda,
   **Then** el sistema actualiza el registro y refleja los cambios en el listado.
6. **Given** un cliente registrado, **When** el usuario ejecuta la baja, **Then** el
   sistema lo marca inactivo, deja de listarlo en las pantallas de selección de clientes
   activos, y conserva sus datos históricos.

---

### User Story 4 - Mantener el maestro de Categorías (Priority: P1)

El usuario registra, modifica y da de baja (lógica) las categorías de personal, cada una
con su valor hora con retiro y sin retiro.

**Why this priority**: El valor hora de categoría es un insumo directo de todos los
cálculos de la Historia 1; sin categorías no hay valor hora que aplicar.

**Independent Test**: Se puede dar de alta, modificar y dar de baja una categoría de
forma aislada, y verificar que deja de ofrecerse como opción al registrar personal tras
la baja.

**Acceptance Scenarios**:

1. **Given** un usuario que completa el alta de una categoría con nombre, valor hora con
   retiro y valor hora sin retiro, **When** guarda el registro, **Then** el sistema crea
   la categoría y la muestra en el listado.
2. **Given** un usuario que completa el alta o edición sin el valor hora con retiro o sin
   el valor hora sin retiro, **When** intenta guardar, **Then** el sistema rechaza la
   operación e indica que ambos valores son obligatorios.
3. **Given** una categoría existente, **When** el usuario modifica su valor hora y
   guarda, **Then** el sistema actualiza el registro.
4. **Given** una categoría registrada, **When** el usuario ejecuta la baja, **Then** el
   sistema la marca inactiva y deja de ofrecerla como opción al registrar o modificar
   personal.

---

### User Story 5 - Mantener el maestro de Personal (Priority: P1)

El usuario registra, modifica y da de baja (lógica) al personal de casa de familia de
cada cliente, asignándole categoría, tipo de retiro y provincia.

**Why this priority**: El personal es la entidad sobre la que se calcula y distribuye el
resumen de pago; sin personal registrado no hay nada que liquidar.

**Independent Test**: Se puede dar de alta, modificar y dar de baja un personal de forma
aislada para un cliente existente, y verificar que queda o deja de estar disponible para
la generación de resúmenes.

**Acceptance Scenarios**:

1. **Given** un usuario que completa el alta de personal con DNI, cliente, fecha de
   ingreso, apellido, nombre, dirección, teléfono, categoría, tipo de retiro y provincia,
   **When** guarda el registro, **Then** el sistema lo crea y lo muestra en el listado de
   personal del cliente correspondiente.
2. **Given** un usuario que completa el alta o edición sin seleccionar provincia,
   **When** intenta guardar, **Then** el sistema rechaza la operación e indica que la
   provincia es obligatoria.
3. **Given** un usuario que completa el alta o edición sin DNI, o con un DNI que ya
   existe en otro personal activo, **When** intenta guardar, **Then** el sistema rechaza
   la operación e indica que el DNI es obligatorio y único entre los personales activos.
4. **Given** un personal dado de baja con un DNI determinado, **When** el usuario
   registra un nuevo personal con ese mismo DNI, **Then** el sistema permite el alta y
   conserva el registro anterior —incluida su fecha de ingreso original— como historial
   independiente y distinguible del nuevo registro.
5. **Given** un usuario que asigna categoría y tipo de retiro (con/sin) a un personal,
   **When** guarda el registro, **Then** el sistema asocia esa categoría y tipo de
   retiro, y queda disponible el valor hora correspondiente para los cálculos.
6. **Given** un personal existente, **When** el usuario modifica sus datos y guarda,
   **Then** el sistema actualiza el registro.
7. **Given** un personal registrado, **When** el usuario ejecuta la baja, **Then** el
   sistema lo marca inactivo y deja de incluirlo en la generación de futuros resúmenes.

---

### User Story 6 - Registrar las novedades mensuales de cada Personal (Priority: P1)

El usuario registra y modifica, para cada personal activo y cada mes, las horas normales
trabajadas, las horas trabajadas en feriados y las horas extra.

**Why this priority**: Las novedades son el dato de entrada variable mes a mes que la
Historia 1 necesita para calcular horas normales, feriados y horas extra; sin novedades
cargadas esos ítems no tienen valor a calcular.

**Independent Test**: Se puede registrar y modificar las novedades de un personal para un
mes determinado de forma aislada, y verificar que quedan almacenadas asociadas a ese
personal y ese período.

**Acceptance Scenarios**:

1. **Given** un personal activo, **When** el usuario registra sus novedades del mes
   (horas normales, horas en feriados, horas extra), **Then** el sistema las almacena
   asociadas a ese personal y ese mes.
2. **Given** un personal registrado, **When** el usuario ingresa o modifica la cantidad
   de horas normales trabajadas en el mes y guarda, **Then** el sistema almacena el valor
   para ese personal y ese mes.
3. **Given** un personal registrado, **When** el usuario ingresa o modifica la cantidad
   de horas trabajadas en feriados y guarda, **Then** el sistema almacena el valor para
   ese personal y ese mes.
4. **Given** un personal registrado, **When** el usuario ingresa o modifica la cantidad
   de horas extra trabajadas en el mes y guarda, **Then** el sistema almacena el valor
   para ese personal y ese mes.
5. **Given** un usuario que ingresa un valor negativo, no numérico, o mayor al tope
   máximo de horas mensuales (744) en cualquiera de los tres campos de novedades,
   **When** intenta guardar, **Then** el sistema rechaza la operación e indica que el
   valor es inválido.

---

### User Story 7 - Mantener el maestro de Zona Desfavorable (Priority: P2)

El usuario registra, modifica y da de baja (lógica) las provincias consideradas zona
desfavorable a efectos del cálculo del ítem correspondiente.

**Why this priority**: Afecta el cálculo de un único ítem (zona desfavorable) para el
subconjunto de personal ubicado en esas provincias; el sistema es funcional con esta
tabla vacía o sin actualizar, aunque los montos de ese ítem serían incorrectos para las
provincias no reflejadas.

**Independent Test**: Se puede dar de alta, modificar y dar de baja una provincia en la
tabla de zona desfavorable de forma aislada, y verificar que el ítem zona desfavorable
deja de aplicarse a los personales de esa provincia tras la baja.

**Acceptance Scenarios**:

1. **Given** un usuario que ingresa el nombre de una provincia no registrada
   previamente, **When** guarda el registro, **Then** el sistema la agrega a la tabla de
   zona desfavorable.
2. **Given** un usuario que intenta registrar una provincia sin nombre, o una provincia
   ya existente y activa, **When** intenta guardar, **Then** el sistema rechaza la
   operación e indica el motivo.
3. **Given** una provincia registrada, **When** el usuario modifica su nombre y guarda,
   **Then** el sistema actualiza el registro.
4. **Given** una provincia registrada, **When** el usuario ejecuta la baja, **Then** el
   sistema la marca inactiva y deja de aplicar el ítem zona desfavorable a los
   personales de esa provincia en los cálculos posteriores.

---

### User Story 8 - Parametrizar las fórmulas regulatorias (Priority: P2)

El usuario modifica, sin requerir un cambio de código, el porcentaje de zona
desfavorable, el porcentaje de antigüedad, el multiplicador de horas extra y el
multiplicador de feriados utilizados en los cálculos.

**Why this priority**: Protege la vigencia normativa de los cálculos de la Historia 1
ante cambios regulatorios; el sistema es funcional con los valores por defecto
(31%, 1%, ×1,50, ×2) hasta que la norma cambie.

**Independent Test**: Se puede modificar cada uno de los cuatro parámetros de forma
aislada y verificar que un resumen generado después del cambio usa los nuevos valores.

**Acceptance Scenarios**:

1. **Given** un usuario autenticado en la pantalla de parámetros regulatorios, **When**
   modifica el porcentaje de zona desfavorable, el porcentaje de antigüedad, el
   multiplicador de horas extra o el multiplicador de feriados, y guarda, **Then** el
   sistema utiliza los nuevos valores en los cálculos de los resúmenes generados a
   partir de ese momento, sin requerir un despliegue de código.
2. **Given** un usuario que modifica y guarda un parámetro regulatorio, **When** el
   cambio se guarda, **Then** el sistema registra qué usuario hizo el cambio y en qué
   fecha y hora, de forma consultable posteriormente.

---

### User Story 9 - Autenticarse en el sistema (Priority: P1)

Un usuario interno del estudio contable se autentica con usuario y contraseña antes de
acceder a cualquier funcionalidad.

**Why this priority**: Es la puerta de entrada obligatoria a todas las demás historias;
sin autenticación no hay acceso a ninguna funcionalidad del sistema.

**Independent Test**: Se puede intentar acceder a cualquier pantalla sin sesión iniciada
y verificar que el sistema deniega el acceso y presenta el inicio de sesión; luego
autenticarse con credenciales válidas y verificar que el acceso se habilita.

**Acceptance Scenarios**:

1. **Given** un usuario no autenticado, **When** intenta acceder a cualquier pantalla de
   la aplicación, **Then** el sistema deniega el acceso y muestra la pantalla de inicio
   de sesión.
2. **Given** un usuario autenticado inactivo durante 24 horas, **When** intenta realizar
   una nueva acción, **Then** el sistema le exige autenticarse nuevamente.
3. **Given** un usuario que ingresa credenciales incorrectas 5 veces consecutivas,
   **When** intenta un sexto login, **Then** el sistema bloquea temporalmente (15
   minutos) los intentos de login para esa cuenta, incluso con credenciales correctas.

---

### Edge Cases

- ¿Qué ocurre si el usuario intenta generar el resumen de un período sin haber cargado
  novedades para ningún personal? El sistema calcula igualmente los ítems que no
  dependen de novedades (sueldo básico, antigüedad, zona desfavorable) y trata las horas
  no cargadas como cero para horas extra y feriados.
- Un personal dado de baja y reemplazado por un alta posterior con el mismo DNI conserva
  su historial de fecha de ingreso original, distinguible del nuevo registro (ver Historia 5).
- Un cliente sin correo electrónico registrado queda excluido del envío y reportado al
  usuario, sin bloquear el envío al resto de los clientes (ver Historia 2).
- Si falla el servicio de correo saliente para un cliente puntual durante el envío del
  lote, el sistema continúa enviando al resto de los clientes y reporta al finalizar
  cuáles fallaron; el usuario puede reintentar manualmente los fallidos, sin reintento
  automático ni reprogramación (fuera de alcance).
- Una categoría dada de baja permanece vigente para el personal que ya la tenía
  asignada, pero deja de poder asignarse a personal nuevo o en ediciones futuras.
- Un valor de horas negativo, no numérico o mayor a 744 en Novedades se rechaza en el
  momento de la carga, antes de poder alimentar ningún cálculo (ver Historia 6).
- El resumen de pago generado para un período permanece disponible hasta que se
  regenere para el mismo período o se envíe; regenerarlo reemplaza el resumen anterior
  de ese período.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: El sistema MUST autenticar al usuario mediante usuario y contraseña antes
  de permitir el acceso a cualquier funcionalidad.
- **FR-002**: El sistema MUST expirar la sesión de un usuario tras 24 horas de
  inactividad.
- **FR-002a**: El sistema MUST bloquear temporalmente (15 minutos) los intentos de
  login de una cuenta tras 5 intentos fallidos consecutivos de autenticación.
- **FR-003**: El sistema MUST permitir al usuario autenticado seleccionar el mes y año a
  liquidar.
- **FR-004**: El sistema MUST generar el resumen de pago para todos los personales
  activos correspondientes al mes y año seleccionados, excluyendo a los inactivos.
- **FR-005**: El sistema MUST permitir registrar un Cliente con DNI, sexo, apellido,
  nombre, fecha de nacimiento, correo electrónico, teléfono y dirección, solicitando el
  DNI como primer dato del formulario.
- **FR-006**: El sistema MUST calcular automáticamente el CUIT de un Cliente a partir de
  su DNI y su sexo, sin que el usuario deba ingresarlo manualmente.
- **FR-007**: El sistema MUST rechazar el alta o edición de un Cliente si falta DNI,
  sexo, apellido, nombre, fecha de nacimiento o correo electrónico, indicando el campo
  faltante.
- **FR-008**: El sistema MUST rechazar el alta o edición de un Cliente si el DNI ya
  existe en otro Cliente activo.
- **FR-009**: El sistema MUST permitir modificar los datos de un Cliente existente.
- **FR-010**: El sistema MUST permitir dar de baja (lógica) a un Cliente, marcándolo
  inactivo, excluyéndolo de las pantallas de selección de clientes activos y conservando
  sus datos históricos.
- **FR-011**: El sistema MUST permitir registrar una Categoría con nombre, valor hora
  con retiro y valor hora sin retiro.
- **FR-012**: El sistema MUST rechazar el alta o edición de una Categoría si falta el
  valor hora con retiro o el valor hora sin retiro.
- **FR-013**: El sistema MUST permitir modificar los datos de una Categoría existente.
- **FR-014**: El sistema MUST permitir dar de baja (lógica) a una Categoría, marcándola
  inactiva y dejando de ofrecerla como opción al registrar o modificar Personal.
- **FR-015**: El sistema MUST permitir registrar el Personal de un Cliente con DNI,
  cliente al que pertenece, fecha de ingreso, apellido, nombre, dirección, teléfono,
  categoría, tipo de retiro (con/sin), provincia y la cantidad de horas mensuales
  pactadas (usada como base fija del cálculo de FR-022 y FR-025, distinta de las
  horas normales efectivamente trabajadas que se cargan por Novedades cada mes).
- **FR-016**: El sistema MUST rechazar el alta o edición de un Personal si falta la
  provincia, o si falta el DNI, o si el DNI ya existe en otro Personal activo.
- **FR-017**: El sistema MUST permitir dar de alta un nuevo Personal con el mismo DNI de
  un Personal dado de baja, conservando el registro anterior —incluida su fecha de
  ingreso original— como historial independiente.
- **FR-018**: El sistema MUST permitir modificar los datos de un Personal existente.
- **FR-019**: El sistema MUST permitir dar de baja (lógica) a un Personal, marcándolo
  inactivo y excluyéndolo de la generación de futuros resúmenes de pago.
- **FR-020**: El sistema MUST permitir registrar, modificar y dar de baja (lógica) una
  provincia en la tabla de Zona Desfavorable, rechazando el registro sin nombre o de una
  provincia ya activa.
- **FR-021**: El sistema MUST permitir registrar y modificar, por Personal y por mes, las
  horas normales trabajadas, las horas trabajadas en feriados y las horas extra
  (Novedades).
- **FR-021a**: El sistema MUST rechazar valores de horas negativos, no numéricos o
  mayores a 744 horas por tipo de hora y mes en el registro de Novedades.
- **FR-022**: El sistema MUST calcular el sueldo básico normal de un Personal como la
  cantidad de horas mensuales multiplicada por el valor hora básico según su categoría y
  tipo de retiro.
- **FR-023**: El sistema MUST calcular el total de horas normales trabajadas de un
  Personal como las horas normales trabajadas multiplicadas por el valor hora básico
  según su categoría y tipo de retiro.
- **FR-024**: El sistema MUST calcular la antigüedad de un Personal como la cantidad de
  años completos entre su fecha de ingreso y la fecha actual.
- **FR-025**: El sistema MUST calcular el ítem antigüedad de un Personal como el sueldo
  básico normal dividido 100 y multiplicado por los años de antigüedad.
- **FR-026**: El sistema MUST calcular el ítem zona desfavorable, para el Personal cuya
  provincia figure activa en la tabla de Zona Desfavorable, como la suma del sueldo
  básico normal más la antigüedad, multiplicada por el porcentaje de zona desfavorable
  configurado.
- **FR-027**: El sistema MUST calcular el ítem horas extra de un Personal como el valor
  hora base multiplicado por el multiplicador de horas extra configurado y por la
  cantidad de horas extra.
- **FR-028**: El sistema MUST calcular el ítem feriados de un Personal como el valor hora
  base multiplicado por el multiplicador de feriados configurado y por la cantidad de
  horas trabajadas en feriados.
- **FR-029**: El sistema MUST calcular el total a pagar de un Personal como la suma del
  total de horas normales, el total de horas extra, la antigüedad, los feriados y la
  zona desfavorable.
- **FR-030**: El sistema MUST permitir modificar, sin requerir un cambio de código, el
  porcentaje de zona desfavorable, el porcentaje de antigüedad, el multiplicador de
  horas extra y el multiplicador de feriados, aplicando los nuevos valores a los
  cálculos realizados a partir de ese momento.
- **FR-030a**: El sistema MUST registrar, para cada modificación de un parámetro
  regulatorio, qué usuario la realizó y en qué fecha y hora, de forma consultable
  posteriormente.
- **FR-031**: El sistema MUST generar un archivo PDF por Personal con el detalle de cada
  ítem calculado (horas normales, horas extra, antigüedad, feriados, zona desfavorable)
  y el total a pagar.
- **FR-032**: El sistema MUST incluir en el encabezado del PDF el nombre, DNI, categoría
  y valor hora del Personal.
- **FR-033**: El sistema MUST nombrar cada archivo PDF incluyendo el nombre del
  Personal, el mes y el año liquidados.
- **FR-034**: El sistema MUST permitir ejecutar una acción de envío que distribuya por
  correo electrónico, a cada Cliente con correo electrónico registrado, los PDF de su
  Personal a cargo para el período liquidado.
- **FR-035**: El sistema MUST excluir del envío a los Clientes sin correo electrónico
  registrado y reportar al usuario cuáles fueron excluidos y por qué.
- **FR-035a**: El sistema MUST continuar enviando al resto de los Clientes del lote si el
  envío a un Cliente falla por un error del servicio de correo, y reportar al finalizar
  cuáles envíos fallaron y por qué, sin abortar el resto del lote.
- **FR-036**: El sistema MUST conservar disponible el resumen de pago generado hasta que
  el usuario ejecute su envío o hasta que se genere un nuevo resumen para el mismo
  período.

### Key Entities

- **Cliente**: Persona del estudio contable con uno o más Personal a cargo. Atributos:
  DNI, CUIT (calculado), sexo, apellido, nombre, fecha de nacimiento, correo
  electrónico, teléfono, dirección, estado (activo/inactivo).
- **Categoría**: Clasificación del Personal que determina su valor hora. Atributos:
  nombre, valor hora con retiro, valor hora sin retiro, estado (activo/inactivo).
- **Personal**: Persona empleada de casa de familia a cargo de un Cliente. Atributos:
  DNI, Cliente al que pertenece, fecha de ingreso, apellido, nombre, dirección,
  teléfono, Categoría, tipo de retiro (con/sin), provincia, estado (activo/inactivo).
  Relación con Cliente y Categoría.
- **ZonaDesfavorable**: Provincia sobre la que aplica el recargo de zona desfavorable.
  Atributos: nombre de provincia, estado (activo/inactivo).
- **Novedad**: Registro mensual de horas de un Personal. Atributos: Personal asociado,
  mes/año, horas normales, horas en feriados, horas extra.
- **ResumenDePago**: Resultado calculado para un Personal en un período. Atributos:
  Personal, mes/año, sueldo básico normal, total horas normales, antigüedad, zona
  desfavorable, horas extra, feriados, total a pagar, estado de envío.
- **ParámetroRegulatorio**: Valores configurables usados en los cálculos. Atributos:
  porcentaje de zona desfavorable, porcentaje de antigüedad, multiplicador de horas
  extra, multiplicador de feriados, y por cada modificación: usuario que la realizó y
  fecha/hora del cambio.
- **Usuario**: Personal interno del estudio contable que se autentica en el sistema, con
  el mismo nivel de acceso sobre todos los Clientes.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: El sistema calcula y presenta el resumen de pago de todo el personal
  activo de un mes en menos de 120 segundos (p95) bajo carga nominal.
- **SC-002**: El 100% de los ítems calculados (sueldo básico, horas normales,
  antigüedad, zona desfavorable, horas extra, feriados, total) coincide con el resultado
  esperado en casos de prueba con valores conocidos.
- **SC-003**: Ningún Personal inactivo aparece en un resumen de pago generado después de
  su baja.
- **SC-004**: El 100% de los Clientes con correo electrónico registrado y Personal
  activo con resumen generado reciben el correo con los PDF correspondientes al ejecutar
  el envío del período.
- **SC-005**: El 100% de los Clientes sin correo electrónico registrado quedan
  identificados en el reporte de envío, sin interrumpir el envío al resto.
- **SC-006**: Un usuario puede completar el alta de un Cliente, Categoría o Personal
  válido en menos de 2 minutos.
- **SC-007**: Un cambio en los parámetros regulatorios (porcentajes y multiplicadores)
  se refleja en los cálculos de resúmenes generados después del cambio, sin requerir
  intervención técnica ni despliegue.

## Assumptions

- La moneda de todos los montos calculados es la moneda local del estudio contable
  (pesos argentinos), sin conversión de moneda.
- El cálculo del CUIT a partir de DNI y sexo usa el algoritmo estándar vigente en
  Argentina (prefijo según sexo + dígito verificador), de forma determinística y sin
  intervención manual del usuario.
- "Horas mensuales" para el sueldo básico normal (FR-022) es la carga horaria pactada
  del Personal, distinta de las horas normales efectivamente trabajadas registradas
  en Novedades (FR-023). Se guarda como un campo propio de Personal (`HorasMensuales`,
  FR-015), cargado al alta/edición, y no se deriva de Novedades ni de la Categoría.
- Los cuatro parámetros regulatorios (FR-030) tienen como valores iniciales 31% (zona
  desfavorable), 1% por año (antigüedad), ×1,50 (horas extra) y ×2 (feriados), vigentes
  hasta que el usuario los modifique.
- El envío de correo (FR-034) es una acción manual explícita del usuario; no existe
  envío automático ni programado.
- El control de acceso es uniforme: todo usuario autenticado del estudio contable puede
  ver y operar sobre todos los Clientes, sin restricción por asignación.
- El cálculo de vacaciones y de licencias especiales está fuera del alcance de esta
  especificación.
- La edición o el reenvío de un resumen de un período ya generado y enviado
  anteriormente están fuera de alcance; para corregirlo se debe regenerar el resumen del
  período (lo cual reemplaza el anterior) antes de un nuevo envío.
