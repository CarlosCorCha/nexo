# Reestimación de la segunda iteración · 30/11/2026



La previsión anterior infravaloraba el modelo completo, la construcción de formularios y las pruebas de integridad, permisos, bajas y persistencia. Se revisa el esfuerzo antes de iniciar la segunda iteración.



Estimación ascendente de las diecinueve tareas. Se contempla preparación, construcción, validación y documentación; no se convierten PH en horas ni se extrapola productividad del registro personal anterior.



La previsión pasa de **14 a 32 horas estimadas** (+18 h); no modifica las horas realmente trabajadas. Se conservan el periodo **1–10/12**, los siete elementos, las diecinueve tareas, prioridades, PH y criterios originales.



La segunda iteración se reestima de 14 a 32 horas de esfuerzo previsto mediante el desglose de sus diecinueve tareas. Se mantienen fechas, objetivo y criterios. El modelo y diccionario pasan de 3 a 7 h, más 2 h para restricciones y migración; la construcción de cada CRUD pasa de 0,75 a 2 h y se amplía su validación. Se reutilizan la estructura Razor Pages, el estilo, Identity y la infraestructura de pruebas existentes; el dominio y sus reglas todavía requieren trabajo nuevo. Son estimaciones prospectivas, no horas realizadas ni una disponibilidad personal acreditada. La línea base de 14 h se conserva en el historial. Antes del desarrollo se contrastará la capacidad con las 32 h previstas; cualquier ajuste del compromiso registrará motivo y efecto, sin rebajar los criterios.



## Fundamento por bloque



| Elemento | Línea base (h) | Revisada (h) | Fundamento |

|---|---:|---:|---|

| GE02 | 2 | 4 | 1 h para revisar compromiso, capacidad y seguimiento; 3 h para revisión, informe, vídeo y planificación siguiente. |

| ET02 | 4 | 9 | 4 h para entidades y relaciones de 25 mantenimientos; 3 h para diccionario y normalización; 2 h para restricciones y migración. |

| ET05 | 2 | 4 | 1,5 h para datos de oficina; 1,5 h para escenarios y restablecimiento; 1 h para comprobar idempotencia y conservación. |

| HU01 | 0,5 | 1,5 | 0,5 h para reinicio con cambios persistidos; 1 h para empaquetado y revisión de recursos. Se reutiliza el lanzador existente. |

| HU03 | 1,5 | 2,5 | 0,5 h para matriz de permisos; 1 h para autorización de catálogos; 1 h para peticiones directas y comprobación de ausencia de escrituras. |

| HU04 | 2 | 5 | 2 h para pantallas; 1,5 h para reglas de organización activa y bajas; 1,5 h para errores, relaciones y persistencia, incluido A09. |

| HU05 | 2 | 6 | 2 h para pantallas; 2 h para obligatorios, duplicados y relaciones; 2 h para historial, concurrencia, persistencia y separación de cuenta. |



## Comparación por tarea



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



## Cobertura de la baja de organización



A09 concreta el criterio existente de HU04: servidor rechaza la baja con relaciones activas, conserva estado e integridad y permite baja lógica sin dependencias en un escenario aislado. No añade un mantenimiento nuevo ni acredita una prueba ejecutada.



[Comparación de la línea base con la estimación vigente](https://github.com/CarlosCorCha/nexo/blob/main/docs/iteraciones/iteracion-02.md#comparación-por-tarea).



