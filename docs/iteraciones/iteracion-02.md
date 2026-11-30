# Iteración 2 · Modelo, datos y primeros catálogos

Planificación 0.7 revisada el 30/11/2026. Periodo: 1–10/12/2026. Plazo del aula: 13/12/2026, 23:59 CET.
Estado: planificada; pendiente de inicio.

Completar el modelo de dominio y los escenarios de demostración, e incorporar los mantenimientos de organización y empleados con persistencia, validaciones y autorización en servidor.

Se incorporan dos de los cinco CRUD programados aprobados. Los veinte CRUD de diseño siguen sin programarse; no se añaden servicios cloud, registro de usuarios ni funcionalidades nuevas.

## Capacidad, estimación y seguimiento

La segunda iteración se reestima de 14 a 32 horas de esfuerzo previsto mediante el desglose de sus diecinueve tareas. Se mantienen fechas, objetivo y criterios. El modelo y diccionario pasan de 3 a 7 h, más 2 h para restricciones y migración; la construcción de cada CRUD pasa de 0,75 a 2 h y se amplía su validación. Se reutilizan la estructura Razor Pages, el estilo, Identity y la infraestructura de pruebas existentes; el dominio y sus reglas todavía requieren trabajo nuevo. Son estimaciones prospectivas, no horas realizadas ni una disponibilidad personal acreditada. La línea base de 14 h se conserva en el historial. Antes del desarrollo se contrastará la capacidad con las 32 h previstas; cualquier ajuste del compromiso registrará motivo y efecto, sin rebajar los criterios.

[Desglose de la reestimación: línea base de 14 h y previsión revisada de 32 h](iteracion-02.md#reestimacion-del-esfuerzo).

Desde el inicio de la segunda iteración se registrarán fecha, tarea, actividad, tiempo personal observado, resultado, impedimento y enlace a evidencia. La espera de herramientas y la duración de calendario se distinguirán del esfuerzo personal. Se revisará el registro al inicio y en C1, C2 y C3. El registro se crea vacío: no se asignan retrospectivamente horas a las tareas ni se anticipa trabajo futuro.

[Registro de trabajo prospectivo, sin horas ejecutadas](../../soporte/planificacion/registro-trabajo-02.csv).

## Dependencias de ejecución

ET02 debe aportar primero las entidades, relaciones, estados y restricciones persistentes necesarias. Los escenarios de reserva, espera y vencimiento de ET05 serán datos de prueba: permiten revisar inicialización, relaciones y bajas, pero no acreditan operaciones de reserva, confirmación, caducidad o asignación todavía sin implementar. La prueba de baja de empleado necesita una solicitud activa precargada; otra persona sin dependencias sirve de control. Después se implementa organización antes que empleados, con autorización en servidor. Si falta esa infraestructura, el criterio afectado conserva su remanente y se revisa su cierre previsto.

## GE02 · Planificación y revisión de iteraciones

Gestionar iteraciones individuales de siete a veintiún días y adaptar el backlog con las evidencias de cada incremento.

Prioridad: 99. Estimación original del elemento: 3 PH. Gestión de la segunda iteración.

| Tarea | Trabajo previsto | Horas estimadas revisadas |
|---|---|---:|
| I02-GE02-T01 | Confirmar objetivo, tareas, capacidad y seguimiento | 1 |
| I02-GE02-T02 | Revisar el incremento y preparar informe, vídeo y planificación siguiente | 3 |

Fundamento: 1 h para revisar compromiso, capacidad y seguimiento; 3 h para revisión, informe, vídeo y planificación siguiente.

Validación: Capacidad y estimación contrastadas antes del desarrollo; controles, registro de tiempo, informe, vídeo y plan siguiente coherentes.

## ET02 · Modelo completo y restricciones de datos

Modelar el producto completo y preparar la persistencia del prototipo conservando la integridad de sus relaciones.

Prioridad: 97. Estimación original del elemento: 5 PH. Cierre previsto del modelo completo.

| Tarea | Trabajo previsto | Horas estimadas revisadas |
|---|---|---:|
| I02-ET02-T01 | Modelar entidades, relaciones y cobertura de los veinticinco CRUD | 4 |
| I02-ET02-T02 | Completar diccionario y justificación de normalización | 3 |
| I02-ET02-T03 | Definir restricciones y migración del esquema del prototipo | 2 |

Fundamento: 4 h para entidades y relaciones de 25 mantenimientos; 3 h para diccionario y normalización; 2 h para restricciones y migración.

Validación: A08: matriz de 25 mantenimientos, claves candidatas y dependencias funcionales justificadas hasta 3FN; migración reproducible del prototipo.

## ET05 · Datos ficticios y escenarios de demostración

Preparar datos reproducibles de una organización, sede, planta, cuatro zonas y dieciséis puestos para evaluar sin información empresarial real.

Prioridad: 96. Estimación original del elemento: 3 PH. Cierre previsto de los datos de demostración.

| Tarea | Trabajo previsto | Horas estimadas revisadas |
|---|---|---:|
| I02-ET05-T01 | Preparar organización, personas, equipos y espacios ficticios | 1,5 |
| I02-ET05-T02 | Crear escenarios relativos de reserva, espera y vencimiento y su restablecimiento | 1,5 |
| I02-ET05-T03 | Probar inicialización idempotente y conservación de operaciones | 1 |

Fundamento: 1,5 h para datos de oficina; 1,5 h para escenarios y restablecimiento; 1 h para comprobar idempotencia y conservación.

Validación: A04, A07 y A09: datos relativos, inicialización idempotente y restablecimiento explícito; escenarios aislados de baja con y sin relaciones. No acreditan operaciones del circuito de reservas.

## HU01 · Arranque local y persistencia

Como evaluador, quiero arrancar Nexo en mi equipo y conservar sus datos para revisar el circuito sin preparar un entorno de desarrollo.

Prioridad: 95. Estimación original del elemento: 2 PH. Ampliación parcial de la persistencia.

| Tarea | Trabajo previsto | Horas estimadas revisadas |
|---|---|---:|
| I02-HU01-T01 | Comprobar conservación de cambios de organización y empleados tras reiniciar | 0,5 |
| I02-HU01-T02 | Revisar el paquete y sus recursos locales tras incorporar los catálogos | 1 |

Fundamento: 0,5 h para reinicio con cambios persistidos; 1 h para empaquetado y revisión de recursos. Se reutiliza el lanzador existente.

Validación: A06: cambios de catálogos conservados con los mismos identificadores tras reiniciar el ZIP. El plano sin Internet conserva su remanente.

## HU03 · Permisos según el perfil

Como empleado, quiero gestionar mis solicitudes y consultar mi equipo, mientras la administración queda reservada al perfil autorizado.

Prioridad: 93. Estimación original del elemento: 3 PH. Ampliación parcial de permisos.

| Tarea | Trabajo previsto | Horas estimadas revisadas |
|---|---|---:|
| I02-HU03-T01 | Contrastar perfiles, tareas y relaciones parametrizables con el modelo completo | 0,5 |
| I02-HU03-T02 | Aplicar permisos en servidor a los nuevos mantenimientos | 1 |
| I02-HU03-T03 | Probar acceso directo y rechazo de operaciones con el perfil empleado | 1 |

Fundamento: 0,5 h para matriz de permisos; 1 h para autorización de catálogos; 1 h para peticiones directas y comprobación de ausencia de escrituras.

Validación: A05: servidor deniega a Carlos consulta y escritura directa sin datos ni cambios; Ana ejecuta operaciones autorizadas. Reservas e informes conservan sus remanentes.

## HU04 · Datos generales de la organización

Como administrador, quiero mantener los datos de la organización para identificarlos en la aplicación y sus informes.

Prioridad: 92. Estimación original del elemento: 2 PH. Cierre previsto del mantenimiento de organización.

| Tarea | Trabajo previsto | Horas estimadas revisadas |
|---|---|---:|
| I02-HU04-T01 | Construir alta, lista, detalle, modificación y baja lógica | 2 |
| I02-HU04-T02 | Validar organización activa y bloqueo de bajas con relaciones | 1,5 |
| I02-HU04-T03 | Probar datos inválidos, nombre persistido y reinicio | 1,5 |

Fundamento: 2 h para pantallas; 1,5 h para reglas de organización activa y bajas; 1,5 h para errores, relaciones y persistencia, incluido A09.

Validación: A01, A02, A06 y A09: organización activa única, entrada inválida sin escritura, persistencia y baja de organización bloqueada por relaciones activas; en escenario aislado sin dependencias, baja lógica con historial.

## HU05 · Mantenimiento de empleados

Como administrador, quiero crear, consultar, modificar y dar de baja empleados para mantener el catálogo de personas de la oficina.

Prioridad: 91. Estimación original del elemento: 3 PH. Cierre previsto del mantenimiento de empleados.

| Tarea | Trabajo previsto | Horas estimadas revisadas |
|---|---|---:|
| I02-HU05-T01 | Construir alta, lista, detalle, modificación y baja lógica | 2 |
| I02-HU05-T02 | Validar obligatorios, duplicados y relaciones activas | 2 |
| I02-HU05-T03 | Probar historial, persistencia y separación entre empleado y cuenta | 2 |

Fundamento: 2 h para pantallas; 2 h para obligatorios, duplicados y relaciones; 2 h para historial, concurrencia, persistencia y separación de cuenta.

Validación: A02, A03, A04 y A06: obligatorios, duplicados, baja con solicitud activa precargada, historial y reinicio. El alta de empleado no crea una cuenta.

## Controles de avance previstos

Los controles organizan las diecinueve tareas existentes; no añaden trabajo ni horas. Son revisiones previstas dentro del 1–10/12, no jornadas diarias ni resultados ejecutados. La validación acompaña al desarrollo; el último control confirma el conjunto.

La revisión inicial de capacidad precede al desarrollo y su resultado se recoge de nuevo en C1.

| Control | Fecha prevista | Horas estimadas revisadas | Salida esperada |
|---|---|---:|---|
| C1 · Modelo y datos | 2026-12-04 | 14 | Modelo trazado, diccionario y dependencias funcionales, migración y escenarios de prueba; riesgos y previsión revisados. |
| C2 · Catálogos y permisos | 2026-12-09 | 13,5 | Organización y empleados con validaciones y permisos probados. |
| C3 · Validación y cierre | 2026-12-10 | 4,5 | Persistencia y paquete revisados; informe, vídeo y planificación tercera preparados. |

Total: 19 tareas únicas y 32 horas estimadas revisadas. Los controles distribuyen ese mismo esfuerzo: 14 + 13,5 + 4,5 = 32 h. No se añade de nuevo el esfuerzo de las dependencias.

## Casos de aceptación previstos

Cada ejecución registrará criterio original, datos, rol, entrada, resultado, versión y evidencia. Los nueve casos están pendientes de ejecución.

| Caso / elementos | Precondición y acción | Resultado esperado |
|---|---|---|
| A01 · HU04 | Ana; existe una organización activa; intenta crear otra. | Rechazo comprensible y conservación de la organización anterior. |
| A02 · HU04, HU05 | Ana modifica organización o empleado omitiendo campos obligatorios. | No se guarda ni se altera el dato anterior; el error identifica el campo. |
| A03 · HU05, ET02 | Ana intenta repetir el identificador único de un empleado; se contrasta también el conflicto de peticiones simultáneas. | Una sola entidad y rechazo consistente; la integridad se mantiene en servidor y persistencia. |
| A04 · HU05, ET05 | Ana pide la baja de una persona con solicitud activa precargada; repite con otra sin dependencias. | Primera baja bloqueada con explicación; segunda baja lógica permitida; historial conservado. |
| A05 · HU03 | Carlos envía peticiones directas de consulta, alta, cambio y baja de catálogos con su sesión; Ana ejecuta las operaciones permitidas. | Servidor rechaza a Carlos sin revelar datos ni escribir; Ana accede conforme a sus permisos. Las peticiones de escritura llevan formulario y token válidos para aislar la autorización. |
| A06 · HU01, HU04, HU05 | Ana cambia datos; se detiene y reinicia el ZIP; se consultan de nuevo. | Mismos identificadores y valores; inicialización sin duplicados ni restablecimiento implícito. |
| A07 · ET05 | Restablecimiento explícito en copia desechable, con escenarios relativos al día elegido; después, arranque normal. | Fechas y estados coherentes; el arranque normal conserva operaciones y fechas. No se da por implementado el circuito de reservas. |
| A08 · ET02 | Revisar las tablas y relaciones del modelo completo y su matriz de cobertura. | Veinticinco mantenimientos trazados; claves candidatas y dependencias funcionales justifican 1FN, 2FN y 3FN. Migración reproducible del esquema del prototipo. |
| A09 · HU04, ET05 | En escenarios aislados, Ana pide la baja de una organización con sede o empleados activos y de otra sin dependencias, desde la interfaz y por petición directa. | Con relaciones activas, el servidor bloquea la baja y conserva estado y relaciones. Sin dependencias, permite la baja lógica y conserva el historial. El reinicio confirma ambos resultados. |

## Riesgos y respuesta

| Riesgo | Detección | Respuesta | Responsable |
|---|---|---|---|
| R1 · La estimación supera la capacidad disponible. | Revisión inicial I02-GE02-T01, antes del desarrollo; seguimiento C1, C2 y C3. | Contrastar las 32 h previstas con capacidad disponible y ajustar el compromiso con trazabilidad si no cabe. Mantener fechas de esta planificación y criterios; conservar la línea base anterior de 14 h. | Yo, como responsable del proyecto |
| R2 · Esquema o datos de prueba insuficientes para demostrar relaciones y bajas. | C1, 4/12: migración, estados y escenarios persistentes. | Conservar abierto ET05 o el criterio afectado y registrar su remanente; no confundir datos con circuito implementado. | Yo, como responsable del proyecto |
| R3 · Defecto de autorización, duplicados o integridad. | Pruebas durante el desarrollo y revisión de C2/C3. | Corregir y repetir la prueba antes de cerrar el criterio; registrar versión y evidencia. | Yo, como responsable del proyecto |

## Criterios de cierre

El subconjunto del incremento se considerará cerrado cuando su versión esté identificada, las comprobaciones aplicables sean correctas y cada criterio declarado cubierto tenga evidencia enlazada. Los criterios pendientes mantendrán abierto el elemento original y su remanente. Completar tareas no cierra por sí solo una historia transversal.

Informe, vídeo accesible de hasta cinco minutos y planificación tercera se prepararán para el cierre del 10/12, antes del plazo del aula del 13/12. Se conserva el parón del 18/12 al 6/1.

[Vista de la segunda iteración](https://github.com/users/CarlosCorCha/projects/1/views/4).

[Calendario vigente](../entregas/final-20261130.md#calendario-vigente).


<a id="reestimacion-del-esfuerzo"></a>

## Reestimación del esfuerzo

La previsión anterior infravaloraba el modelo completo, la construcción de formularios y las pruebas de integridad, permisos, bajas y persistencia. Se revisa el esfuerzo antes de iniciar la segunda iteración.

Estimación ascendente de las diecinueve tareas. Se contempla preparación, construcción, validación y documentación; no se convierten PH en horas ni se extrapola productividad del registro personal anterior.

La previsión pasa de **14 a 32 horas estimadas** (+18 h); no modifica las horas realmente trabajadas. Se conservan el periodo **1–10/12**, los siete elementos, las diecinueve tareas, prioridades, PH y criterios originales.

La segunda iteración se reestima de 14 a 32 horas de esfuerzo previsto mediante el desglose de sus diecinueve tareas. Se mantienen fechas, objetivo y criterios. El modelo y diccionario pasan de 3 a 7 h, más 2 h para restricciones y migración; la construcción de cada CRUD pasa de 0,75 a 2 h y se amplía su validación. Se reutilizan la estructura Razor Pages, el estilo, Identity y la infraestructura de pruebas existentes; el dominio y sus reglas todavía requieren trabajo nuevo. Son estimaciones prospectivas, no horas realizadas ni una disponibilidad personal acreditada. La línea base de 14 h se conserva en el historial. Antes del desarrollo se contrastará la capacidad con las 32 h previstas; cualquier ajuste del compromiso registrará motivo y efecto, sin rebajar los criterios.

### Fundamento por bloque

| Elemento | Línea base (h) | Revisada (h) | Fundamento |
|---|---:|---:|---|
| GE02 | 2 | 4 | 1 h para revisar compromiso, capacidad y seguimiento; 3 h para revisión, informe, vídeo y planificación siguiente. |
| ET02 | 4 | 9 | 4 h para entidades y relaciones de 25 mantenimientos; 3 h para diccionario y normalización; 2 h para restricciones y migración. |
| ET05 | 2 | 4 | 1,5 h para datos de oficina; 1,5 h para escenarios y restablecimiento; 1 h para comprobar idempotencia y conservación. |
| HU01 | 0,5 | 1,5 | 0,5 h para reinicio con cambios persistidos; 1 h para empaquetado y revisión de recursos. Se reutiliza el lanzador existente. |
| HU03 | 1,5 | 2,5 | 0,5 h para matriz de permisos; 1 h para autorización de catálogos; 1 h para peticiones directas y comprobación de ausencia de escrituras. |
| HU04 | 2 | 5 | 2 h para pantallas; 1,5 h para reglas de organización activa y bajas; 1,5 h para errores, relaciones y persistencia, incluido A09. |
| HU05 | 2 | 6 | 2 h para pantallas; 2 h para obligatorios, duplicados y relaciones; 2 h para historial, concurrencia, persistencia y separación de cuenta. |

### Comparación por tarea

| Tarea | Trabajo previsto | Línea base (h) | Revisada (h) |
|---|---|---:|---:|
| I02-GE02-T01 | Confirmar objetivo, tareas, capacidad y seguimiento | 0,5 | 1 |
| I02-GE02-T02 | Revisar el incremento y preparar informe, vídeo y planificación siguiente | 1,5 | 3 |
| I02-ET02-T01 | Modelar entidades, relaciones y cobertura de los veinticinco CRUD | 1,5 | 4 |
| I02-ET02-T02 | Completar diccionario y justificación de normalización | 1,5 | 3 |
| I02-ET02-T03 | Definir restricciones y migración del esquema del prototipo | 1 | 2 |
| I02-ET05-T01 | Preparar organización, personas, equipos y espacios ficticios | 0,75 | 1,5 |
| I02-ET05-T02 | Crear escenarios relativos de reserva, espera y vencimiento y su restablecimiento | 0,75 | 1,5 |
| I02-ET05-T03 | Probar inicialización idempotente y conservación de operaciones | 0,5 | 1 |
| I02-HU01-T01 | Comprobar conservación de cambios de organización y empleados tras reiniciar | 0,25 | 0,5 |
| I02-HU01-T02 | Revisar el paquete y sus recursos locales tras incorporar los catálogos | 0,25 | 1 |
| I02-HU03-T01 | Contrastar perfiles, tareas y relaciones parametrizables con el modelo completo | 0,5 | 0,5 |
| I02-HU03-T02 | Aplicar permisos en servidor a los nuevos mantenimientos | 0,5 | 1 |
| I02-HU03-T03 | Probar acceso directo y rechazo de operaciones con el perfil empleado | 0,5 | 1 |
| I02-HU04-T01 | Construir alta, lista, detalle, modificación y baja lógica | 0,75 | 2 |
| I02-HU04-T02 | Validar organización activa y bloqueo de bajas con relaciones | 0,75 | 1,5 |
| I02-HU04-T03 | Probar datos inválidos, nombre persistido y reinicio | 0,5 | 1,5 |
| I02-HU05-T01 | Construir alta, lista, detalle, modificación y baja lógica | 0,75 | 2 |
| I02-HU05-T02 | Validar obligatorios, duplicados y relaciones activas | 0,75 | 2 |
| I02-HU05-T03 | Probar historial, persistencia y separación entre empleado y cuenta | 0,5 | 2 |

Total: **14 → 32 h**. Controles: C1 **14 h**, C2 **13,5 h**, C3 **4,5 h**; fechas 4, 9 y 10/12 conservadas.

No se añade una reserva de horas independiente; las tareas de validación y cierre están explicitadas. El riesgo de capacidad se revisa antes del desarrollo y en los tres controles.

### Cobertura de la baja de organización

A09 concreta el criterio existente de HU04: servidor rechaza la baja con relaciones activas, conserva estado e integridad y permite baja lógica sin dependencias en un escenario aislado. No añade un mantenimiento nuevo ni acredita una prueba ejecutada.

[Comparación de la línea base con la estimación vigente](https://github.com/CarlosCorCha/nexo/blob/main/docs/iteraciones/iteracion-02.md#comparación-por-tarea).

