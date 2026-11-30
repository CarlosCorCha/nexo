# Informe 1 y planificación 2 de Nexo

Versión documental 1.6, 30/11/2026. Primera iteración: 25–30/11. Referencia técnica I01.1 del 28/11.

El incremento arranca en Windows x64, conserva los datos técnicos en SQLite y permite iniciar y cerrar sesión con Empleado y Administrador. Plano, reservas, catálogos y automatismos mantienen sus criterios pendientes.

## Estado y trazabilidad

6 de 121 PH: 4,96 %; 5,0 % redondeado. Se cuentan únicamente elementos completos. Es avance por puntos del backlog, no porcentaje de código, tiempo invertido ni cobertura funcional total.

Se completan 21 de 21 tareas del subconjunto; tres elementos completos y cinco parciales. Los 22 PH seleccionados incluyen elementos con aportaciones parciales y no constituyen un compromiso de cierre íntegro.

| Elemento | Estado al 30/11 |
|---|---|
| GE01 | Hecho |
| GE02 | En curso; conserva remanentes |
| ET01 | Hecho |
| ET02 | En curso; conserva remanentes |
| ET05 | En curso; conserva remanentes |
| HU01 | En curso; conserva remanentes |
| HU02 | Hecho |
| HU03 | En curso; conserva remanentes |

[Matriz de criterios y tareas](trazabilidad-01.md).

## Lo previsto y lo conseguido

| Elemento y evidencia | Previsto | Obtenido | Remanente |
|---|---|---|---|
| [GE01](https://github.com/users/CarlosCorCha/projects/1/views/3) | Repositorio y tablero | Fuentes versionadas y vista pública | Sin remanente |
| [GE02](https://github.com/CarlosCorCha/nexo/blob/main/docs/entregas/cierre-20261130.md) | Gestionar la iteración | Plan, informe, retrospectiva y vídeo | Envío y gestión de próximas iteraciones |
| [ET01](https://github.com/CarlosCorCha/nexo/blob/main/docs/iteraciones/trazabilidad-01.md#criterios-y-resultados) | Arquitectura y contratos | Diseño revisado del circuito | Sin remanente de diseño |
| [ET02](https://github.com/CarlosCorCha/nexo/blob/main/docs/iteraciones/trazabilidad-01.md#criterios-y-resultados) | Base técnica SQLite | Migración inicial reproducible | Modelo completo y diccionario |
| [ET05](https://github.com/CarlosCorCha/nexo/blob/main/docs/manual/verificacion-cierre-20261130.json) | Dos cuentas de demostración | Carlos y Ana, sin duplicados al reiniciar | Oficina y escenarios de reservas |
| [HU01](https://github.com/CarlosCorCha/nexo/blob/main/docs/manual/verificacion-cierre-20261130.json) | Arranque y persistencia inicial | ZIP propio y datos conservados | Plano, reservas y prueba sin Internet |
| [HU02](https://github.com/CarlosCorCha/nexo/blob/main/docs/iteraciones/trazabilidad-01.md#criterios-y-resultados) | Inicio y cierre de sesión | Ambos perfiles verificados | Sin remanente |
| [HU03](https://github.com/CarlosCorCha/nexo/blob/main/docs/manual/verificacion-cierre-20261130.json) | Permisos del incremento | Administración rechazada a Carlos | Catálogos, solicitudes e informes |

## Esfuerzo y calendario

Se registran 12 horas personales acumuladas, confirmadas el 29/11: 2 de planificación, 1 de pruebas y 9 sin desglose por tarea. Se conserva la previsión de 16 horas. La falta de un registro completo y homogéneo impide evaluar con rigor el error de estimación o atribuir una mejora de productividad a la asistencia. No se reconstruyen horas por tarea.

La primera iteración comprende del 25 al 30/11/2026, seis días naturales. Esta duración es inferior al intervalo de siete a veintiún días recogido en GE02 del backlog aprobado. Se solicita su aceptación excepcional para ajustar el arranque al plazo del aula; a la fecha de corte no consta autorización expresa. Se conservan las fechas reales. La segunda iteración se mantiene del 1 al 10/12.

[Línea base y registro de revisiones](registro-planificacion.md).

## Evidencias de la versión

El 28/11 se registraron 17 pruebas de integración y 12 comprobaciones del ZIP I01.1 correctas; los registros del 29 y 30/11 conservan sus fechas. La repetición independiente del 30/11 vuelve a superar las 17 pruebas públicas y las 12 comprobaciones del mismo ZIP. No se atribuyen al paquete métricas de suites locales posteriores.

[Resultados históricos de I01.1](../manual/verificacion-I01.1.json) · [Cierre del 30/11](../manual/verificacion-cierre-20261130.json) · [Manifiesto](../entregas/I01.1.json) · [Verificación final documental](../entregas/revision-final-20261130.json).

## Problemas, impacto y retrospectiva

| Problema | Impacto | Acción y comprobación |
|---|---|---|
| Calendario inicial hasta el 8/12, incompatible con el plazo del aula del 30/11. | Se acorta el periodo y surge una duración de seis días sin aceptación expresa acreditada. | Contrastar plazos antes de fijar la siguiente línea base; registrar cada ajuste y mantener la solicitud de excepción. |
| La revisión visual inicial no demostraba autorización ni persistencia. | La evidencia inicial era insuficiente para sostener ambas afirmaciones. | Se completaron acceso directo y reinicio sobre el paquete. En la siguiente iteración cada criterio cubierto enlazará su prueba y resultado. |
| Nueve de las doce horas personales no tienen desglose por tarea. | No permite evaluar de forma homogénea el error de estimación; no se cuantifica un retrabajo desconocido. | Registrar esfuerzo e impedimentos prospectivamente y revisar su efecto en cada control. |

Se mantienen el ZIP con runtime propio y el recorrido con dos cuentas ficticias, que facilitan la evaluación.

## Mejoras para la segunda iteración

Registraré cada validación con criterio, escenario, resultado, versión y enlace a evidencia. Cada criterio declarado cubierto tendrá evidencia; los remanentes seguirán abiertos.

Registraré prospectivamente el tiempo personal por tarea y los impedimentos. Revisaré capacidad, estimación y reprogramaciones al inicio y en C1, C2 y C3; no reconstruiré las nueve horas sin desglose.

## Próxima planificación

Segunda iteración del 1 al 10/12, antes del plazo del aula del 13/12. Siete elementos y 19 tareas; 32 horas estimadas revisadas frente a las 14 h de la línea base anterior, con fundamento por tarea, contraste inicial de capacidad, riesgos y nueve casos de aceptación. A09 comprueba la baja de organización con relaciones activas. Se prevén organización y empleados, dos de los cinco CRUD aprobados. La tercera conserva el 11–17/12 y el parón el 18/12–6/1.

[Planificación detallada](iteracion-02.md) · [Reestimación y línea base](reestimacion-02.md).

## Uso de herramientas

He utilizado Codex como apoyo para la implementación, la interfaz, las pruebas y la documentación del incremento. He dirigido la planificación y realizado pruebas de uso con los dos perfiles de demostración. Las decisiones de alcance y la comprobación final de la entrega me corresponden.

El PDF recoge dos solicitudes técnicas reales seleccionadas, sin constituir una transcripción completa.

## Vídeo y acceso a la entrega

[Vídeo aprobado el 29/11: 3 min 43 s](https://github.com/CarlosCorCha/nexo/releases/download/I01.1/Nexo-I01-informe-1.mp4).

[Índice vigente, paquete y referencias](../entregas/final-20261130.md).

Informe y planificación siguiente se presentan en un único PDF; la Planificación 1 se entrega por separado. No se registra envío al campus.

## Histórico conservado

[Estado documental anterior a esta corrección](https://github.com/CarlosCorCha/nexo/blob/fe2f4f53db88a471c980a72f4e43df62fbb6dcf2/docs/iteraciones/cierre-01.md).
Los registros técnicos del 27, 28, 29 y 30/11 mantienen sus fechas; el manifiesto del 28/11 conserva su estado histórico sobre vídeo y declaración de herramientas.


## Control documental y de evidencias

El manual y las incidencias se consolidan; el histórico queda enlazado por commit. Las nuevas evidencias exigen versión y huellas coincidentes. La reestimación tiene una fuente canónica. Se mantiene la declaración de IA y la revisión crítica de sus resultados.
[Protocolo de verificación](../verificacion.md) · [Histórico](../historico/revisiones-25-30-noviembre.md).
