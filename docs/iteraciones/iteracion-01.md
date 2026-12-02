# Planificación 1 de Nexo

> Actualización del 2/12/2026: este documento conserva la entrega del 30/11. La duración de cada iteración se define en el proyecto; la observación docente sobre la primera se refiere a presentar las planificaciones antes del cierre. La [planificación vigente de la segunda iteración](iteracion-02.md) registra el inicio real del 2/12, la revisión prevista del 11 y el cierre previsto del 14. Las aportaciones parciales se individualizan por iteración sin cambiar los PDF enviados.




Versión documental 1.9 preparada para presentación el 30/11/2026. Plan inicial elaborado el 25/11/2026.

Periodo de trabajo: 25–30 de noviembre de 2026.



Esta entrega formaliza la planificación elaborada el 25/11/2026 para la primera iteración de Nexo. Conservo su objetivo, selección de elementos y estimaciones. El periodo comprende del 25 al 30/11; los resultados y la planificación siguiente se presentan en la actividad de cierre correspondiente.





## Objetivo e incremento esperado



Obtener y verificar un primer incremento ejecutable en Windows que arranque desde una carpeta, cree y conserve su base SQLite y permita iniciar y cerrar sesión con los perfiles Empleado y Administrador.



Este periodo cubre la base técnica y el acceso. El modelo completo, el plano, las reservas y los catálogos se abordarán después. El proyecto contempla el diseño de veinticinco mantenimientos y la programación de cinco.



## Fechas y estimación



La primera iteración comprende del 25 al 30/11/2026, seis días naturales. Esta duración es inferior al intervalo de siete a veintiún días recogido en GE02 del backlog aprobado. Solicito su aceptación excepcional para ajustar el arranque al plazo del aula; a la fecha de corte no consta autorización expresa. Se conservan las fechas reales. La segunda iteración se mantiene del 1 al 10/12.



La referencia agregada inicial de 14 horas se concreta en 16 al explicitar dos tareas de gestión ya previstas en el backlog: informe y próxima planificación (1 h estimada), y revisión, retrospectiva y vídeo (1 h estimada).



Las horas conservan la estimación de esfuerzo previsto por tarea; no acreditan tiempo personal realizado. El criterio de medición y su limitación se explican en el registro de planificación. La dedicación real se documenta por separado en el cierre.



## Selección de elementos



| Elemento | Prioridad | PH | Contribución prevista |

|---|---:|---:|---|

| [GE01 · Repositorio y tablero de seguimiento](https://github.com/CarlosCorCha/nexo/issues/1) | 100 | 1 | Cierre previsto tras revisión |

| [GE02 · Planificación y revisión de iteraciones](https://github.com/CarlosCorCha/nexo/issues/2) | 99 | 3 | Trabajo de gestión de esta iteración |

| [ET01 · Arquitectura y contratos internos](https://github.com/CarlosCorCha/nexo/issues/3) | 98 | 2 | Cierre previsto tras revisión del diseño |

| [ET02 · Modelo completo y restricciones de datos](https://github.com/CarlosCorCha/nexo/issues/4) | 97 | 5 | Aportación parcial al modelo completo |

| [ET05 · Datos ficticios y escenarios de demostración](https://github.com/CarlosCorCha/nexo/issues/5) | 96 | 3 | Aportación parcial a los datos de demostración |

| [HU01 · Arranque local y persistencia](https://github.com/CarlosCorCha/nexo/issues/6) | 95 | 2 | Aportación parcial al arranque y persistencia |

| [HU02 · Inicio y cierre de sesión](https://github.com/CarlosCorCha/nexo/issues/7) | 94 | 3 | Cierre previsto tras aceptación |

| [HU03 · Permisos según el perfil](https://github.com/CarlosCorCha/nexo/issues/8) | 93 | 3 | Aportación parcial a los permisos del circuito |



Los ocho elementos seleccionados suman 22 PH en el backlog. Las 16 horas estimadas corresponden al subconjunto de tareas seleccionadas. Puntos y horas expresan magnitudes distintas; las aportaciones parciales conservan los criterios pendientes de sus elementos.



Leyenda: HU = historia de usuario; ET = tarea técnica; GE = gestión; PH = puntos de historia; T = tarea de la iteración. La prioridad cien es la máxima.



## Tareas y validación previstas



### Repositorio y tablero de seguimiento



Preparar Git, el repositorio y un tablero de GitHub Projects para versionar el trabajo y mantener su seguimiento.



| Tarea | Trabajo previsto | Horas estimadas |

|---|---|---:|

| GE01-T01 | Organizar fuentes, comandos y enlaces del repositorio | 0,25 |

| GE01-T02 | Ajustar la vista de iteración y comprobar acceso y campos del tablero | 0,5 |



Cierre previsto tras revisión.

Abrir la vista sin sesión: deben verse los ocho elementos y sus prioridades, puntos y estados. Abrir sus enlaces al código y al plan.



### Planificación y revisión de iteraciones



Gestionar iteraciones individuales de siete a veintiún días y adaptar el backlog con las evidencias de cada incremento.



| Tarea | Trabajo previsto | Horas estimadas |

|---|---|---:|

| GE02-T01 | Formalizar objetivo, fechas, tareas y validación de la primera iteración | 1 |

| GE02-T02 | Preparar informe de cierre y planificación siguiente en un único PDF | 1 |

| GE02-T03 | Revisar el incremento, registrar retrospectiva y preparar vídeo de hasta cinco minutos | 1 |



Trabajo de gestión de esta iteración.

Comparar el plan con el tablero y el avance real. Al cerrar deben existir informe, vídeo accesible, revisión, retrospectiva y plan siguiente con fechas coherentes.



### Arquitectura y contratos internos



Definir la separación entre presentación, servicios de negocio y acceso a datos para sostener el circuito local.



| Tarea | Trabajo previsto | Horas estimadas |

|---|---|---:|

| ET01-T01 | Describir componentes, llamadas y separación de responsabilidades | 0,5 |

| ET01-T02 | Definir contratos, errores y transacciones del circuito aprobado | 0,5 |

| ET01-T03 | Contrastar los contratos con las reglas de reserva y los límites de implementación | 0,25 |



Cierre previsto tras revisión del diseño.

Revisar el diagrama y los contratos de reserva, confirmación, cancelación y asignación: entradas, resultados, errores y límites transaccionales deben estar definidos.



### Modelo completo y restricciones de datos



Modelar el producto completo y preparar la persistencia del prototipo conservando la integridad de sus relaciones.



| Tarea | Trabajo previsto | Horas estimadas |

|---|---|---:|

| ET02-T01 | Definir el esquema técnico inicial de acceso y su ubicación de datos | 0,25 |

| ET02-T02 | Generar y verificar la migración inicial reproducible de SQLite | 0,5 |



Aportación parcial al modelo completo.

Arrancar sobre una carpeta vacía: se crea SQLite con la migración de acceso. Al reiniciar se conservan los registros. El modelo de dominio completo continúa pendiente.



### Datos ficticios y escenarios de demostración



Preparar datos reproducibles de una organización, sede, planta, cuatro zonas y dieciséis puestos para evaluar sin información empresarial real.



| Tarea | Trabajo previsto | Horas estimadas |

|---|---|---:|

| ET05-T01 | Precargar Carlos como empleado y Ana como administradora | 0,25 |

| ET05-T02 | Comprobar que reiniciar no duplica cuentas ni restablece contraseñas existentes | 0,5 |



Aportación parcial a los datos de demostración.

Arrancar dos veces: deben seguir existiendo las mismas cuentas y perfiles, sin duplicados ni pérdida de datos. Los escenarios de oficina se completarán en iteraciones posteriores.



### Arranque local y persistencia



Como evaluador, quiero arrancar Nexo en mi equipo y conservar sus datos para revisar el circuito sin preparar un entorno de desarrollo.



| Tarea | Trabajo previsto | Horas estimadas |

|---|---|---:|

| HU01-T01 | Preparar arranque local, carpeta de datos y errores de inicio | 1 |

| HU01-T02 | Publicar el ZIP Windows x64 con runtime y recursos propios | 1 |

| HU01-T03 | Probar el ZIP extraído, el reinicio, el puerto ocupado y las instrucciones | 1,25 |



Aportación parcial al arranque y persistencia.

Extraer en una carpeta con escritura y ejecutar INICIAR.cmd: debe abrir el navegador local y conservar el último acceso tras reiniciar. Un puerto ocupado debe producir un error comprensible. El plano y la persistencia de reservas siguen pendientes.



### Inicio y cierre de sesión



Como usuario de demostración, quiero identificarme y cerrar la sesión para acceder con mi perfil y proteger mis operaciones.



| Tarea | Trabajo previsto | Horas estimadas |

|---|---|---:|

| HU02-T01 | Implementar acceso y salida con Identity, hash y sesión | 1,5 |

| HU02-T02 | Probar credenciales válidas e inválidas, antifalsificación y redirecciones | 1,5 |

| HU02-T03 | Revisar ambos perfiles en el navegador y documentar el recorrido | 0,75 |



Cierre previsto tras aceptación.

Carlos y Ana deben acceder con su perfil; una contraseña errónea no crea sesión ni revela la cuenta. Tras salir, /Perfil exige autenticación. Verificar hash y rechazo de peticiones sin token.



### Permisos según el perfil



Como empleado, quiero gestionar mis solicitudes y consultar mi equipo, mientras la administración queda reservada al perfil autorizado.



| Tarea | Trabajo previsto | Horas estimadas |

|---|---|---:|

| HU03-T01 | Aplicar autorización en servidor a las áreas disponibles | 1 |

| HU03-T02 | Contrastar la matriz de permisos y la parametrización prevista en el modelo completo | 0,5 |

| HU03-T03 | Probar acceso directo restringido y perfil derivado de la sesión | 1 |



Aportación parcial a los permisos del circuito.

Con Carlos, /Administracion debe rechazarse sin datos restringidos; con Ana debe permitirse. Alterar un identificador no cambia la identidad del perfil propio. Los permisos sobre solicitudes, catálogos e informes siguen pendientes.



## Condiciones de aceptación del incremento



El servidor aplicará autenticación y autorización; las comprobaciones de URL directa complementarán la navegación con ambos perfiles.

El arranque creará SQLite y las cuentas ausentes, conservará los datos al reiniciar y mostrará errores comprensibles sin cerrar procesos ajenos.

Cada comprobación se relacionará con el criterio original, los datos utilizados y el resultado obtenido. Un criterio sin cubrir mantendrá abierto su elemento.

El modelo completo de oficina, la persistencia de reservas, el plano y los permisos sobre el circuito de negocio conservan sus validaciones futuras.



El subconjunto del incremento se considerará cerrado cuando su versión esté identificada, las comprobaciones aplicables sean correctas y cada criterio declarado cubierto tenga evidencia enlazada. Los criterios pendientes mantendrán abierto el elemento original y su remanente. Completar tareas no cierra por sí solo una historia transversal.



## Línea base y medición



La línea base conserva 16 horas estimadas para las tareas seleccionadas. No quedó fijado un criterio homogéneo para comparar esa previsión con el trabajo personal asistido. Se conserva esta limitación y no se calcula un ahorro. En la segunda iteración se estimará y registrará el tiempo personal de preparación, supervisión, implementación, validación y documentación por tarea; la espera de herramientas se anotará por separado cuando afecte al calendario.



[Registro de revisiones acreditadas](iteracion-01.md#registro-de-revisiones).



## Entrega del cierre



El informe de la primera iteración y la planificación de la segunda se presentan en un único PDF antes del plazo del 30/11, dentro de su propia actividad. Ese cierre incluye los resultados, incidencias, dedicación registrada, revisión y retrospectiva, además del enlace accesible a un vídeo de hasta cinco minutos.



Esta planificación contiene el trabajo previsto. El estado de ejecución se conserva en el tablero y en los registros fechados; no se presenta como parte del informe de cierre.



[Vista de la primera iteración](https://github.com/users/CarlosCorCha/projects/1/views/3)

[Código del incremento de referencia](https://github.com/CarlosCorCha/nexo/tree/main/src/Nexo.Web)



Referencia académica: Sobre la planificación y cierre de las iteraciones, disponible en Materiales de la práctica.



## Uso de herramientas



He utilizado Codex como apoyo para estructurar y revisar esta planificación y su documentación. He dirigido la selección y las prioridades; las horas indicadas siguen siendo estimaciones del trabajo previsto.




## Registro de revisiones

| Fecha | Referencia | Cambio | Motivo y efecto |

|---|---|---|---|

| 2026-11-25 | `d2d3296d455ffe3768c202b28140fbdcdc7d93a4` | El registro versionado del 25/11 ya fija el periodo 25–30/11 y el desglose de 21 tareas / 16 h. Identifica la previsión agregada anterior de 14 h y el cierre anterior del 8/12. | Ajuste al plazo del aula y explicitación de dos tareas de gestión; inicio real conservado. |

| 2026-11-28 | `e711defc29a67031e3c60be5b7d47d157805de5b` | Se precisa la distinción entre 22 PH de los elementos seleccionados y 16 h del subconjunto de tareas. | Evitar conversiones de puntos a horas y cierres indebidos de elementos parciales. |

| 2026-11-30 | `fe2f4f53db88a471c980a72f4e43df62fbb6dcf2` | Presentación 1.5 / 1.3 y segunda planificación 0.3; comparación, retrospectiva y controles. | Mejora de trazabilidad y navegación; mismas fechas, horas y criterios. |

| 2026-11-30 | `e65077594574f342d3448b84449efa07111b1837` | Se explicitan medición, capacidad nominal, dependencias, riesgos y casos de aceptación. | Mejorar la fiabilidad del seguimiento sin añadir horas reales ni modificar el alcance aprobado. |

| 2026-11-30 | Reestimación 1.7 / 1.5 / 0.5 | La segunda iteración pasa de 14 a 32 h estimadas, con las mismas 19 tareas. Se incorpora A09 para la baja de organización con relaciones. | Se revisan esfuerzo de modelado, construcción, pruebas y documentación. Se mantienen fechas, horas realmente trabajadas y criterios originales. |



La línea base conserva 16 horas estimadas para las tareas seleccionadas. No quedó fijado un criterio homogéneo para comparar esa previsión con el trabajo personal asistido. Se conserva esta limitación y no se calcula un ahorro. En la segunda iteración se estimará y registrará el tiempo personal de preparación, supervisión, implementación, validación y documentación por tarea; la espera de herramientas se anotará por separado cuando afecte al calendario.



La primera iteración comprende del 25 al 30/11/2026, seis días naturales. Esta duración es inferior al intervalo de siete a veintiún días recogido en GE02 del backlog aprobado. Se solicita su aceptación excepcional para ajustar el arranque al plazo del aula; a la fecha de corte no consta autorización expresa. Se conservan las fechas reales. La segunda iteración se mantiene del 1 al 10/12.



[Detalle de la reestimación de la segunda iteración](iteracion-02.md#reestimacion-del-esfuerzo).



