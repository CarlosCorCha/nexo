# Iteración 2 · Modelo, datos y primeros catálogos

Planificación 0.4 revisada el 30/11/2026. Periodo: 1–10/12/2026. Plazo del aula: 13/12/2026, 23:59 CET.
Estado: planificada; pendiente de inicio.

Completar el modelo de dominio y los escenarios de demostración, e incorporar los mantenimientos de organización y empleados con persistencia, validaciones y autorización en servidor.

Se incorporan dos de los cinco CRUD programados aprobados. Los veinte CRUD de diseño siguen sin programarse; no se añaden servicios cloud, registro de usuarios ni funcionalidades nuevas.

## Capacidad, estimación y seguimiento

La estimación nominal de la segunda iteración es de 14 horas; no acredita una disponibilidad personal confirmada. Antes de comenzar el desarrollo, I02-GE02-T01 contrastará disponibilidad, trabajo reutilizable y esfuerzo por tarea. La construcción de cada CRUD en 0,75 h y el modelo con diccionario en 3 h son hipótesis exigentes que deben revisarse, no rendimientos demostrados. Si la previsión revisada supera la capacidad disponible, se ajustarán el compromiso de cierre y la estimación con fecha, motivo y efecto registrados. Se conservará la línea base de 14 h y no se reducirán los criterios de aceptación para sostenerla.

Desde el inicio de la segunda iteración se registrarán fecha, tarea, actividad, tiempo personal observado, resultado, impedimento y enlace a evidencia. La espera de herramientas y la duración de calendario se distinguirán del esfuerzo personal. Se revisará el registro al inicio y en C1, C2 y C3. El registro se crea vacío: no se asignan retrospectivamente horas a las tareas ni se anticipa trabajo futuro.

[Registro de trabajo prospectivo, sin horas ejecutadas](registro-trabajo-02.csv).

## Dependencias de ejecución

ET02 debe aportar primero las entidades, relaciones, estados y restricciones persistentes necesarias. Los escenarios de reserva, espera y vencimiento de ET05 serán datos de prueba: permiten revisar inicialización, relaciones y bajas, pero no acreditan operaciones de reserva, confirmación, caducidad o asignación todavía sin implementar. La prueba de baja de empleado necesita una solicitud activa precargada; otra persona sin dependencias sirve de control. Después se implementa organización antes que empleados, con autorización en servidor. Si falta esa infraestructura, el criterio afectado conserva su remanente y se revisa su cierre previsto.

## GE02 · Planificación y revisión de iteraciones

Gestionar iteraciones individuales de siete a veintiún días y adaptar el backlog con las evidencias de cada incremento.

Prioridad: 99. Estimación original del elemento: 3 PH. Gestión de la segunda iteración.

| Tarea | Trabajo previsto | Horas estimadas |
|---|---|---:|
| I02-GE02-T01 | Confirmar objetivo, tareas, capacidad y seguimiento | 0,5 |
| I02-GE02-T02 | Revisar el incremento y preparar informe, vídeo y planificación siguiente | 1,5 |

Validación: Capacidad y estimación contrastadas antes del desarrollo; controles, registro de tiempo, informe, vídeo y plan siguiente coherentes.

## ET02 · Modelo completo y restricciones de datos

Modelar el producto completo y preparar la persistencia del prototipo conservando la integridad de sus relaciones.

Prioridad: 97. Estimación original del elemento: 5 PH. Cierre previsto del modelo completo.

| Tarea | Trabajo previsto | Horas estimadas |
|---|---|---:|
| I02-ET02-T01 | Modelar entidades, relaciones y cobertura de los veinticinco CRUD | 1,5 |
| I02-ET02-T02 | Completar diccionario y justificación de normalización | 1,5 |
| I02-ET02-T03 | Definir restricciones y migración del esquema del prototipo | 1 |

Validación: A08: matriz de 25 mantenimientos, claves candidatas y dependencias funcionales justificadas hasta 3FN; migración reproducible del prototipo.

## ET05 · Datos ficticios y escenarios de demostración

Preparar datos reproducibles de una organización, sede, planta, cuatro zonas y dieciséis puestos para evaluar sin información empresarial real.

Prioridad: 96. Estimación original del elemento: 3 PH. Cierre previsto de los datos de demostración.

| Tarea | Trabajo previsto | Horas estimadas |
|---|---|---:|
| I02-ET05-T01 | Preparar organización, personas, equipos y espacios ficticios | 0,75 |
| I02-ET05-T02 | Crear escenarios relativos de reserva, espera y vencimiento y su restablecimiento | 0,75 |
| I02-ET05-T03 | Probar inicialización idempotente y conservación de operaciones | 0,5 |

Validación: A04 y A07: datos de prueba con sede, planta, cuatro zonas y dieciséis puestos; escenarios relativos, reinicio idempotente y restablecimiento explícito. Su existencia no acredita operaciones de reserva.

## HU01 · Arranque local y persistencia

Como evaluador, quiero arrancar Nexo en mi equipo y conservar sus datos para revisar el circuito sin preparar un entorno de desarrollo.

Prioridad: 95. Estimación original del elemento: 2 PH. Ampliación parcial de la persistencia.

| Tarea | Trabajo previsto | Horas estimadas |
|---|---|---:|
| I02-HU01-T01 | Comprobar conservación de cambios de organización y empleados tras reiniciar | 0,25 |
| I02-HU01-T02 | Revisar el paquete y sus recursos locales tras incorporar los catálogos | 0,25 |

Validación: A06: cambios de catálogos conservados con los mismos identificadores tras reiniciar el ZIP. El plano sin Internet conserva su remanente.

## HU03 · Permisos según el perfil

Como empleado, quiero gestionar mis solicitudes y consultar mi equipo, mientras la administración queda reservada al perfil autorizado.

Prioridad: 93. Estimación original del elemento: 3 PH. Ampliación parcial de permisos.

| Tarea | Trabajo previsto | Horas estimadas |
|---|---|---:|
| I02-HU03-T01 | Contrastar perfiles, tareas y relaciones parametrizables con el modelo completo | 0,5 |
| I02-HU03-T02 | Aplicar permisos en servidor a los nuevos mantenimientos | 0,5 |
| I02-HU03-T03 | Probar acceso directo y rechazo de operaciones con el perfil empleado | 0,5 |

Validación: A05: servidor deniega a Carlos consulta y escritura directa sin datos ni cambios; Ana ejecuta operaciones autorizadas. Reservas e informes conservan sus remanentes.

## HU04 · Datos generales de la organización

Como administrador, quiero mantener los datos de la organización para identificarlos en la aplicación y sus informes.

Prioridad: 92. Estimación original del elemento: 2 PH. Cierre previsto del mantenimiento de organización.

| Tarea | Trabajo previsto | Horas estimadas |
|---|---|---:|
| I02-HU04-T01 | Construir alta, lista, detalle, modificación y baja lógica | 0,75 |
| I02-HU04-T02 | Validar organización activa y bloqueo de bajas con relaciones | 0,75 |
| I02-HU04-T03 | Probar datos inválidos, nombre persistido y reinicio | 0,5 |

Validación: A01, A02 y A06: organización activa única, entrada inválida sin escrituras y nombre persistido tras reiniciar; baja con relaciones bloqueada.

## HU05 · Mantenimiento de empleados

Como administrador, quiero crear, consultar, modificar y dar de baja empleados para mantener el catálogo de personas de la oficina.

Prioridad: 91. Estimación original del elemento: 3 PH. Cierre previsto del mantenimiento de empleados.

| Tarea | Trabajo previsto | Horas estimadas |
|---|---|---:|
| I02-HU05-T01 | Construir alta, lista, detalle, modificación y baja lógica | 0,75 |
| I02-HU05-T02 | Validar obligatorios, duplicados y relaciones activas | 0,75 |
| I02-HU05-T03 | Probar historial, persistencia y separación entre empleado y cuenta | 0,5 |

Validación: A02, A03, A04 y A06: obligatorios, duplicados, baja con solicitud activa precargada, historial y reinicio. El alta de empleado no crea una cuenta.

## Controles de avance previstos

Los controles organizan las diecinueve tareas existentes; no añaden trabajo ni horas. Son revisiones previstas dentro del 1–10/12, no jornadas diarias ni resultados ejecutados. La validación acompaña al desarrollo; el último control confirma el conjunto.

La revisión de capacidad de I02-GE02-T01 se realiza antes del desarrollo; su resultado se recoge de nuevo en C1.

| Control | Fecha | Tareas | Horas estimadas | Salida esperada |
|---|---|---|---:|---|
| C1 · Modelo y datos | 2026-12-04 | I02-GE02-T01, I02-ET02-T01, I02-ET02-T02, I02-ET02-T03, I02-ET05-T01, I02-ET05-T02, I02-ET05-T03 | 6,5 | Modelo trazado, diccionario y dependencias funcionales, migración y escenarios de prueba; riesgos y previsión revisados. |
| C2 · Catálogos y permisos | 2026-12-09 | I02-HU03-T01, I02-HU03-T02, I02-HU03-T03, I02-HU04-T01, I02-HU04-T02, I02-HU04-T03, I02-HU05-T01, I02-HU05-T02, I02-HU05-T03 | 5,5 | Organización y empleados con validaciones y permisos probados. |
| C3 · Validación y cierre | 2026-12-10 | I02-HU01-T01, I02-HU01-T02, I02-GE02-T02 | 2 | Persistencia y paquete revisados; informe, vídeo y planificación tercera preparados. |

Total: 19 tareas únicas y 14 horas estimadas; los controles distribuyen el mismo esfuerzo, sin sumarlo otra vez.

## Casos de aceptación previstos

Cada ejecución registrará criterio original, datos, rol, entrada, resultado, versión y evidencia. Todos estos casos están pendientes de ejecución.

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

## Riesgos y respuesta

| Riesgo | Detección | Respuesta | Responsable |
|---|---|---|---|
| R1 · La estimación supera la capacidad disponible. | Revisión inicial I02-GE02-T01, antes del desarrollo; seguimiento C1, C2 y C3. | Reestimar y ajustar el compromiso con motivo y efecto. Mantener la línea base y los criterios originales. | Carlos |
| R2 · Esquema o datos de prueba insuficientes para demostrar relaciones y bajas. | C1, 4/12: migración, estados y escenarios persistentes. | Conservar abierto ET05 o el criterio afectado y registrar su remanente; no confundir datos con circuito implementado. | Carlos |
| R3 · Defecto de autorización, duplicados o integridad. | Pruebas durante el desarrollo y revisión de C2/C3. | Corregir y repetir la prueba antes de cerrar el criterio; registrar versión y evidencia. | Carlos |

## Criterios de cierre

El subconjunto del incremento se considerará cerrado cuando su versión esté identificada, las comprobaciones aplicables sean correctas y cada criterio declarado cubierto tenga evidencia enlazada. Los criterios pendientes mantendrán abierto el elemento original y su remanente. Completar tareas no cierra por sí solo una historia transversal.

Se preparan informe, vídeo accesible de hasta cinco minutos y planificación tercera en un único PDF para el cierre del 10/12, antes del plazo del aula del 13/12. Se conserva el parón del 18/12 al 6/1.

[Vista de la segunda iteración](https://github.com/users/CarlosCorCha/projects/1/views/4)

[Calendario vigente](../entregas/cierre-20261130.md#calendario-vigente).
