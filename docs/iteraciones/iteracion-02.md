# Iteración 2 · Modelo, datos y primeros catálogos

Planificación 0.3 revisada el 30/11/2026. Periodo previsto: 1–10 de diciembre de 2026. Plazo del aula: 13/12/2026 a las 23:59 CET.
Estado: planificada, pendiente de inicio. No se declaran tareas realizadas en el futuro.
Vista de seguimiento: https://github.com/users/CarlosCorCha/projects/1/views/4

Completar el modelo de dominio y los escenarios de demostración, e incorporar los mantenimientos de organización y empleados con persistencia, validaciones y autorización en servidor.
Se incorporan dos de los cinco CRUD programados aprobados. Los veinte CRUD de diseño siguen sin programarse; no se añaden servicios cloud, registro de usuarios ni funcionalidades nuevas.
Primero se completa el modelo y se preparan datos reproducibles; después se aplican los permisos de los catálogos y se implementa organización antes que empleados. Solo se usa la parte disponible de las dependencias transversales; los criterios de reserva, plano e informes no se dan por terminados.

Referencia de esfuerzo: 14 horas estimadas; no equivalen a horas reales ni se obtienen convirtiendo puntos de historia.

Las etiquetas de iteración conservan el histórico de selección aunque un elemento parcial continúe en la siguiente.
Los estados mostrados en la vista son globales: los elementos en curso proceden de la primera iteración y no acreditan trabajo ya ejecutado en la segunda.

## Planificación y revisión de iteraciones

Gestionar iteraciones individuales de siete a veintiún días y adaptar el backlog con las evidencias de cada incremento.

Prioridad: 99. Estimación original: 3 PH.
| Tarea | Trabajo previsto | Horas estimadas |
|---|---|---:|
| I02-GE02-T01 | Confirmar objetivo, tareas, capacidad y seguimiento | 0.5 |
| I02-GE02-T02 | Revisar el incremento y preparar informe, vídeo y planificación siguiente | 1.5 |

Gestión de la segunda iteración.
El tablero, las fechas, el informe y el vídeo describen los mismos resultados y remanentes.

## Modelo completo y restricciones de datos

Modelar el producto completo y preparar la persistencia del prototipo conservando la integridad de sus relaciones.

Prioridad: 97. Estimación original: 5 PH.
| Tarea | Trabajo previsto | Horas estimadas |
|---|---|---:|
| I02-ET02-T01 | Modelar entidades, relaciones y cobertura de los veinticinco CRUD | 1.5 |
| I02-ET02-T02 | Completar diccionario y justificación de normalización | 1.5 |
| I02-ET02-T03 | Definir restricciones y migración del esquema del prototipo | 1 |

Cierre previsto del modelo completo.
La matriz cubre los veinticinco mantenimientos; el diccionario y las claves justifican tres formas normales. La migración crea el esquema previsto y los invariantes quedan documentados.

## Datos ficticios y escenarios de demostración

Preparar datos reproducibles de una organización, sede, planta, cuatro zonas y dieciséis puestos para evaluar sin información empresarial real.

Prioridad: 96. Estimación original: 3 PH.
| Tarea | Trabajo previsto | Horas estimadas |
|---|---|---:|
| I02-ET05-T01 | Preparar organización, personas, equipos y espacios ficticios | 0.75 |
| I02-ET05-T02 | Crear escenarios relativos de reserva, espera y vencimiento y su restablecimiento | 0.75 |
| I02-ET05-T03 | Probar inicialización idempotente y conservación de operaciones | 0.5 |

Cierre previsto de los datos de demostración.
Los datos incluyen una sede, una planta, cuatro zonas, dieciséis puestos y los casos aprobados. El reinicio normal no duplica ni desplaza datos; solo el restablecimiento explícito recrea escenarios.

## Arranque local y persistencia

Como evaluador, quiero arrancar Nexo en mi equipo y conservar sus datos para revisar el circuito sin preparar un entorno de desarrollo.

Prioridad: 95. Estimación original: 2 PH.
| Tarea | Trabajo previsto | Horas estimadas |
|---|---|---:|
| I02-HU01-T01 | Comprobar conservación de cambios de organización y empleados tras reiniciar | 0.25 |
| I02-HU01-T02 | Revisar el paquete y sus recursos locales tras incorporar los catálogos | 0.25 |

Ampliación parcial de la persistencia.
Los cambios de los nuevos catálogos permanecen al reiniciar el paquete. El criterio completo del plano sin Internet continúa pendiente hasta incorporar el plano.

## Permisos según el perfil

Como empleado, quiero gestionar mis solicitudes y consultar mi equipo, mientras la administración queda reservada al perfil autorizado.

Prioridad: 93. Estimación original: 3 PH.
| Tarea | Trabajo previsto | Horas estimadas |
|---|---|---:|
| I02-HU03-T01 | Contrastar perfiles, tareas y relaciones parametrizables con el modelo completo | 0.5 |
| I02-HU03-T02 | Aplicar permisos en servidor a los nuevos mantenimientos | 0.5 |
| I02-HU03-T03 | Probar acceso directo y rechazo de operaciones con el perfil empleado | 0.5 |

Ampliación parcial de permisos.
Carlos no consulta ni modifica los catálogos mediante URL o petición directa; Ana realiza las operaciones autorizadas. No se añaden pantallas de administración de cuentas. Los permisos sobre reservas e informes siguen pendientes.

## Datos generales de la organización

Como administrador, quiero mantener los datos de la organización para identificarlos en la aplicación y sus informes.

Prioridad: 92. Estimación original: 2 PH.
| Tarea | Trabajo previsto | Horas estimadas |
|---|---|---:|
| I02-HU04-T01 | Construir alta, lista, detalle, modificación y baja lógica | 0.75 |
| I02-HU04-T02 | Validar organización activa y bloqueo de bajas con relaciones | 0.75 |
| I02-HU04-T03 | Probar datos inválidos, nombre persistido y reinicio | 0.5 |

Cierre previsto del mantenimiento de organización.
Las cuatro operaciones cumplen los criterios aprobados; solo existe una organización activa, una baja incompatible se bloquea y el nombre mostrado procede de los datos guardados.

## Mantenimiento de empleados

Como administrador, quiero crear, consultar, modificar y dar de baja empleados para mantener el catálogo de personas de la oficina.

Prioridad: 91. Estimación original: 3 PH.
| Tarea | Trabajo previsto | Horas estimadas |
|---|---|---:|
| I02-HU05-T01 | Construir alta, lista, detalle, modificación y baja lógica | 0.75 |
| I02-HU05-T02 | Validar obligatorios, duplicados y relaciones activas | 0.75 |
| I02-HU05-T03 | Probar historial, persistencia y separación entre empleado y cuenta | 0.5 |

Cierre previsto del mantenimiento de empleados.
Las operaciones persisten, se rechazan duplicados y bajas con solicitudes activas, y se conserva el historial. Dar de alta un empleado no crea una cuenta de acceso.

## Controles de avance previstos

Los controles organizan las diecinueve tareas existentes; no añaden trabajo ni horas. Son revisiones previstas dentro del 1–10/12, no jornadas diarias ni resultados ejecutados. La validación acompaña al desarrollo; el último control confirma el conjunto.

| Control | Fecha prevista | Bloque | Horas estimadas | Resultado a revisar |
|---|---|---|---:|---|
| C1 | 04/12/2026 | Modelo y datos | 6,5 | Modelo, diccionario, restricciones y datos de demostración revisados. |
| C2 | 09/12/2026 | Catálogos y permisos | 5,5 | Organización y empleados con validaciones y permisos probados. |
| C3 | 10/12/2026 | Validación y cierre | 2 | Persistencia y paquete revisados; informe, vídeo y planificación tercera preparados. |

C = control de avance. Las fechas son previsiones de revisión; cada control está pendiente de ejecución.

| Tarea existente | Control | Horas estimadas |
|---|---|---:|
| I02-GE02-T01 | C1 | 0,5 |
| I02-ET02-T01 | C1 | 1,5 |
| I02-ET02-T02 | C1 | 1,5 |
| I02-ET02-T03 | C1 | 1 |
| I02-ET05-T01 | C1 | 0,75 |
| I02-ET05-T02 | C1 | 0,75 |
| I02-ET05-T03 | C1 | 0,5 |
| I02-HU03-T01 | C2 | 0,5 |
| I02-HU03-T02 | C2 | 0,5 |
| I02-HU03-T03 | C2 | 0,5 |
| I02-HU04-T01 | C2 | 0,75 |
| I02-HU04-T02 | C2 | 0,75 |
| I02-HU04-T03 | C2 | 0,5 |
| I02-HU05-T01 | C2 | 0,75 |
| I02-HU05-T02 | C2 | 0,75 |
| I02-HU05-T03 | C2 | 0,5 |
| I02-HU01-T01 | C3 | 0,25 |
| I02-HU01-T02 | C3 | 0,25 |
| I02-GE02-T02 | C3 | 1,5 |

Total: diecinueve tareas únicas y catorce horas estimadas. Cada tarea figura en un único control.

Al revisar cada control registraré su fecha y resultado, los impedimentos y cualquier reprogramación motivada.

Al cierre comprobaré que cada criterio declarado cubierto tenga un escenario, resultado, versión y enlace a evidencia, y que los remanentes sigan abiertos.

## Criterios de cierre

Comparar resultados con los criterios originales; revisar permisos, errores, duplicados, relaciones activas y persistencia.
Conservar los remanentes de las historias transversales sin marcarlas como completas.
Preparar el informe de avance y la planificación tercera en un mismo PDF y un vídeo de hasta cinco minutos para el cierre interno del 10/12, antes del plazo del aula del 13/12.

## Ajuste prospectivo del calendario

Se adelanta el cierre previsto del 13 al 10 de diciembre para disponer de una tercera iteración de siete días, del 11 al 17, y respetar el parón del 18/12 al 6/1. No cambia la selección, las tareas ni las catorce horas estimadas.
[Calendario vigente y cierre de la primera iteración](../entregas/cierre-20261130.md#calendario-vigente).
