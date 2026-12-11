# Trazabilidad de la primera iteración



## Lectura del estado vigente · 30/11/2026



6 de 121 PH: 4,96 %; 5,0 % redondeado. Se cuentan únicamente elementos completos. Es avance por puntos del backlog, no porcentaje de código, tiempo invertido ni cobertura funcional total.

Se mantienen GE01, ET01 y HU02 terminados y los otros cinco elementos parciales. Presento las 21 tareas del subconjunto completadas en la entrega del 30/11; las tablas posteriores conservan sus cortes históricos.

Se registran 12 horas personales acumuladas, confirmadas el 29/11: 2 de planificación, 1 de pruebas y 9 sin desglose por tarea. Se conserva la previsión de 16 horas. La falta de un registro completo y homogéneo impide evaluar con rigor el error de estimación o atribuir una mejora de productividad a la asistencia. No se reconstruyen horas por tarea.

[Informe vigente](cierre-01.md) · [Registro de revisiones](iteracion-01.md#registro-de-revisiones).



Versión I01.1. Corte real: 28/11/2026. Periodo previsto: 25–30/11/2026.



Los textos de aceptación se conservan literalmente del backlog aprobado 1.4. El identificador de criterio corresponde a su posición original. Cubierto exige una comprobación concreta; Parcial conserva el remanente indicado.



La revisión de código y documentos constituye evidencia de diseño; las pruebas automatizadas y del ZIP constituyen evidencia de ejecución. Los archivos TRX y las capturas originales se conservan localmente con las huellas del manifiesto de versión.



## Criterios y resultados



| Elemento y criterio | Criterio aprobado | Estado | Comprobación | Resultado y remanente |

|---|---|---|---|---|

| GE01-CA01 | El repositorio contiene las fuentes y las instrucciones; el tablero registra identificador, prioridad, estimación, criterio de aceptación, responsable y estado de cada elemento. | Cubierto | Repositorio y vistas con campos y enlaces | Revisión del README y del tablero público; fuentes e instrucciones versionadas. |

| GE01-CA02 | Se dispone de columnas Por hacer, En curso, En revisión y Hecho; las tareas se vinculan a su historia y los enlaces reales se incorporan cuando estén creados. | Cubierto | Vistas y tareas vinculadas al elemento | Cuatro estados y selección original; desglose de 21 tareas en este registro. |

| GE02-CA01 | Cada planificación fija objetivo, fechas, historias seleccionadas, tareas estimadas en horas y dedicación real; se mantiene un registro breve del trabajo y los impedimentos. | Parcial | Plan de 21 tareas; dedicación confirmada | Periodo inicial de seis días, excepción documentada; 16 h estimadas y 3 h personales de ámbito distinto. |

| GE02-CA02 | Cada cierre incluye informe, vídeo de cinco minutos, revisión, retrospectiva y próxima iteración. Un cambio de alcance registra motivo, efecto y aprobación cuando corresponda. | Pendiente | Informe y planificación preparados | El corte técnico corresponde al 28/11. Presento el vídeo y la declaración de herramientas en la entrega final del 30/11; la gestión de próximas iteraciones continúa abierta. |

| ET01-CA01 | Existe un diagrama con navegador, servidor local, SQLite y procesos periódicos, indicando responsabilidades y llamadas. | Cubierto | docs/arquitectura.md, diagrama y responsabilidades | Separación entre componentes y procesos futuros identificada. |

| ET01-CA02 | Se documentan entradas, resultados y errores de reserva, confirmación, cancelación y asignación, así como sus límites transaccionales. | Cubierto | docs/arquitectura.md, contratos y transacciones | Revisión documental de reserva, confirmación, cancelación y asignación; constituye diseño. |

| ET02-CA01 | El modelo cubre los veinticinco mantenimientos, relaciones, estados, eventos y asignaciones, con claves, cardinalidades y justificación de las tres primeras formas normales. | Pendiente | Modelo técnico Identity disponible | Modelo completo de los veinticinco mantenimientos y justificación de normalización pendientes. |

| ET02-CA02 | El diccionario de datos y las restricciones explican unicidad activa por empleado y puesto, bajas lógicas y puesto opcional en espera; las migraciones crean la base del prototipo. | Parcial | Migración inicial y prueba de arranque del ZIP | Migración técnica comprobada. Diccionario e invariantes del dominio pendientes. |

| ET05-CA01 | Se precargan cuentas y perfiles, equipos y pertenencias, ubicaciones y relaciones auxiliares; Carlos y Ana aparecen en los escenarios del equipo. | Parcial | Restart_preserves_identity_access_time_and_does_not_reset_password_or_duplicate_seed | Dos cuentas, roles y relaciones conservados. Equipos, ubicaciones y datos de oficina pendientes. |

| ET05-CA02 | Un restablecimiento explícito crea escenarios relativos al día de ejecución: reserva futura, zona llena con espera y pendiente ya vencida. El arranque normal no borra operaciones ni desplaza sus fechas. | Pendiente | Escenarios de reservas aún no implementados | Restablecimiento explícito y fechas relativas pendientes. |

| HU01-CA01 | Dada una carpeta con escritura, al iniciar la aplicación se abre la página local y se utiliza SQLite; el servidor solo escucha en la interfaz de bucle local. | Cubierto | ZIP: arranque, SQLite y escucha solo en 127.0.0.1 | Correcto en Windows x64. El lanzador conserva los mismos bytes de la versión histórica. |

| HU01-CA02 | Tras guardar una operación válida y reiniciar, permanecen los mismos datos e identificadores; un segundo arranque no duplica los datos iniciales. | Parcial | Restart_preserves_identity_access_time_and_does_not_reset_password_or_duplicate_seed; ZIP: reinicio | Persistencia de cuentas y último acceso correcta; operaciones del circuito pendientes. |

| HU01-CA03 | Sin conexión a Internet, se cargan la interfaz, los estilos y el plano; un puerto ocupado produce un mensaje comprensible y no cierra otros procesos. | Parcial | Login_resources_are_local_and_security_headers_present; ZIP: puerto ocupado | Recursos locales y puerto ocupado correctos. Plano y prueba del circuito sin Internet pendientes. |

| HU02-CA01 | Las credenciales válidas de empleado y administrador abren su área; una contraseña incorrecta no inicia sesión y muestra un error sin revelar datos de la cuenta. | Cubierto | Valid_account_gets_its_profile; Unknown_and_wrong_password_show_same_error_without_session | Carlos y Ana acceden; error genérico sin sesión. Comprobación visual del paquete I01.1. |

| HU02-CA02 | Al cerrar sesión, una petición posterior a una función protegida exige autenticación, también mediante acceso directo a su dirección. | Cubierto | Login_and_logout_require_antiforgery_and_get_does_not_log_out; Anonymous_requires_login | Tras salir, las funciones protegidas exigen autenticación. |

| HU02-CA03 | Las contraseñas se almacenan mediante el hash de Identity; las acciones de cambio exigen una sesión válida y protección frente a peticiones falsificadas. | Cubierto | Restart_preserves_identity_access_time_and_does_not_reset_password_or_duplicate_seed; Login_and_logout_require_antiforgery_and_get_does_not_log_out | Hash de Identity y protección antifalsificación comprobados en las acciones disponibles. |

| HU03-CA01 | Un empleado puede operar sobre sus solicitudes y consultar las reservas de su equipo; el administrador accede a catálogos, solicitudes e informes globales. | Parcial | Administrator_can_read_preloaded_accounts; Profile_ignores_another_account_identifier | Perfiles y consulta propia correctos; solicitudes, equipos e informes pendientes. |

| HU03-CA02 | Al cambiar en una petición el identificador de una solicitud ajena, el servidor rechaza la modificación; ocultar el botón no es la única protección. | Pendiente | Profile_ignores_another_account_identifier solo comprueba el perfil | La prueba de identificadores de solicitudes ajenas se ejecutará al implementar solicitudes. |

| HU03-CA03 | Un empleado no accede a catálogos ni informes globales mediante una URL directa; la respuesta no expone datos restringidos. | Parcial | Employee_direct_admin_url_is_denied_without_restricted_data; ZIP: acceso restringido | Administración denegada a Carlos. Catálogos e informes globales pendientes. |



[Resultados de I01.1](../../soporte/evidencias/I01.1/verificacion-I01.1.json) · [Arquitectura](../arquitectura.md) · [Versión y huellas](../../soporte/evidencias/I01.1/manifiesto.json)



## Resultado histórico del desglose al 28/11



| Tarea | Trabajo previsto | Horas estimadas | Estado al corte | Evidencia |

|---|---|---:|---|---|

| GE01-T01 | Organizar fuentes, comandos y enlaces del repositorio | 0.25 | Completada | docs/iteraciones/iteracion-01.md y tablero público |

| GE01-T02 | Ajustar la vista de iteración y comprobar acceso y campos del tablero | 0.5 | Completada | docs/iteraciones/iteracion-01.md y tablero público |

| GE02-T01 | Formalizar objetivo, fechas, tareas y validación de la primera iteración | 1 | Completada | docs/iteraciones/iteracion-01.md y tablero público |

| GE02-T02 | Preparar informe de cierre y planificación siguiente en un único PDF | 1 | Preparada | Informe y planificación; vídeo y revisión final pendientes |

| GE02-T03 | Revisar el incremento, registrar retrospectiva y preparar vídeo de hasta cinco minutos | 1 | Parcial | Informe y planificación; vídeo y revisión final pendientes |

| ET01-T01 | Describir componentes, llamadas y separación de responsabilidades | 0.5 | Completada | docs/arquitectura.md |

| ET01-T02 | Definir contratos, errores y transacciones del circuito aprobado | 0.5 | Completada | docs/arquitectura.md |

| ET01-T03 | Contrastar los contratos con las reglas de reserva y los límites de implementación | 0.25 | Completada | docs/arquitectura.md |

| ET02-T01 | Definir el esquema técnico inicial de acceso y su ubicación de datos | 0.25 | Completada | docs/manual/verificacion-I01.1.json |

| ET02-T02 | Generar y verificar la migración inicial reproducible de SQLite | 0.5 | Completada | docs/manual/verificacion-I01.1.json |

| ET05-T01 | Precargar Carlos como empleado y Ana como administradora | 0.25 | Completada | docs/manual/verificacion-I01.1.json |

| ET05-T02 | Comprobar que reiniciar no duplica cuentas ni restablece contraseñas existentes | 0.5 | Completada | docs/manual/verificacion-I01.1.json |

| HU01-T01 | Preparar arranque local, carpeta de datos y errores de inicio | 1 | Completada | docs/manual/verificacion-I01.1.json |

| HU01-T02 | Publicar el ZIP Windows x64 con runtime y recursos propios | 1 | Completada | docs/manual/verificacion-I01.1.json |

| HU01-T03 | Probar el ZIP extraído, el reinicio, el puerto ocupado y las instrucciones | 1.25 | Completada | docs/manual/verificacion-I01.1.json |

| HU02-T01 | Implementar acceso y salida con Identity, hash y sesión | 1.5 | Completada | docs/manual/verificacion-I01.1.json |

| HU02-T02 | Probar credenciales válidas e inválidas, antifalsificación y redirecciones | 1.5 | Completada | docs/manual/verificacion-I01.1.json |

| HU02-T03 | Revisar ambos perfiles en el navegador y documentar el recorrido | 0.75 | Completada | docs/manual/verificacion-I01.1.json |

| HU03-T01 | Aplicar autorización en servidor a las áreas disponibles | 1 | Completada | docs/manual/verificacion-I01.1.json |

| HU03-T02 | Contrastar la matriz de permisos y la parametrización prevista en el modelo completo | 0.5 | Completada | docs/manual/verificacion-I01.1.json |

| HU03-T03 | Probar acceso directo restringido y perfil derivado de la sesión | 1 | Completada | docs/manual/verificacion-I01.1.json |



Veintiuna tareas: diecinueve completadas dentro del subconjunto previsto, una preparada y una parcial. Las horas son las estimaciones originales, no horas realizadas. Los elementos completos continúan siendo repositorio y tablero, arquitectura y contratos, e inicio y cierre de sesión: seis puntos de ciento veintiuno.



## Registro histórico de esfuerzo y calendario al 28/11



La previsión de dieciséis horas corresponde al conjunto de trabajo de la iteración. Registré dos horas de planificación y una de pruebas. No se dispone de un registro completo del tiempo de implementación asistida; estos ámbitos no permiten calcular una desviación de trece horas ni un porcentaje de ahorro. No se añaden horas humanas sin confirmar.



La planificación inicial se ajustó al plazo del aula manteniendo el inicio real del 25 de noviembre. Los seis días de la primera iteración son una excepción documentada respecto de los siete a veintiún días del backlog; la segunda conserva el periodo aprobado del 1 al 13 de diciembre.



## Registro personal de dedicación del 29/11/2026



Los criterios y resultados del corte técnico del 28/11 se conservan arriba como registro histórico de I01.1.

Registré **12 horas personales acumuladas**, que incluyen las tres horas ya comunicadas; las nueve restantes no tienen un desglose por tarea registrado.

Las dieciséis horas siguen siendo estimaciones del conjunto de tareas; no se calcula una desviación frente al registro personal de distinto ámbito.

La segunda iteración queda planificada del **1 al 10/12**, antes del plazo del aula del 13/12, para permitir la tercera del 11 al 17 y respetar el parón del 18/12 al 6/1.

Se mantienen los siete elementos, diecinueve tareas y catorce horas estimadas de la segunda planificación.

El 29/11 se repiten las doce comprobaciones del mismo ZIP I01.1: todas correctas.

El informe incorpora la declaración breve del apoyo de Codex en implementación, interfaz, pruebas y documentación.

El vídeo definitivo está publicado y publicado: [descargar y reproducir el MP4 de 3 min 43 s](https://github.com/CarlosCorCha/nexo/releases/download/I01.1/Nexo-I01-informe-1-actualizado.mp4).

El acceso se ha comprobado sin sesión y la descarga conserva la huella del vídeo aprobado.

En la entrega del 30/11 presento completadas las dos tareas de preparación del informe y de revisión con vídeo: el subconjunto suma veintiuna tareas completadas.

Esta actualización no cambia los criterios ni los resultados históricos del 28/11, no cierra la gestión transversal y no acredita un envío al aula.



## Revisión previa al cierre previsto del 30/11



Se añade una revisión adicional ejecutada el **29/11/2026**, con doce comprobaciones del mismo ZIP y recorrido en navegador correctos.

La cobertura y el texto de los criterios del corte técnico del 28/11 permanecen intactos.

La solicitud de excepción para el periodo previsto de seis días figura en el informe; no consta autorización del profesor.

[Registro de la revisión previa](../../soporte/evidencias/I01.1/historico/revision-previa-cierre-20261130.json).

El cierre previsto del 30/11 y el envío al aula no se presentan como realizados.



## Cierre documental del 30/11/2026



El informe vigente tiene fecha de corte 30/11. Se han repetido doce comprobaciones del mismo ZIP y el recorrido con ambos perfiles, URL directa, reinicio y salida, con resultado correcto.

Las tablas anteriores conservan el corte técnico del 28/11 y las actualizaciones fechadas del 29/11. Las veintiuna tareas del subconjunto están completadas desde el 29/11; el cierre documental se formaliza el 30/11.

El avance continúa en seis PH, tres elementos terminados y cinco parciales. La gestión de iteraciones sigue abierta para el proyecto.

Las dieciséis horas son estimadas; las doce horas personales fueron confirmadas el 29/11.

[Registro de cierre](../../soporte/evidencias/I01.1/verificacion-cierre-20261130.json) · [Cronología y calendario](../entregas/final-20261130.md#calendario-vigente).

