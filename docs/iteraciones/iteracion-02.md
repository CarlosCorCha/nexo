# Segunda iteración de Nexo

## Preparación vigente del 13/12 para el cierre del 14

Organización y empleados permanecen aceptados desde el 11/12. El vídeo se aprueba y publica el 13/12; el informe y la planificación siguiente están preparados. El cierre formal y la remisión no se anticipan.

[Informe, Word, PDF y vídeo](../entregas/preparacion-20261214.md) · [Tablero I02](https://github.com/users/CarlosCorCha/projects/1/views/4) · [Planificación I03 confirmada](iteracion-03.md).

Las 19 tareas mantienen 32 h estimadas: siete hechas y doce en revisión, incluida la preparación del cierre. Carlos comunica 8–10 h personales aproximadas, sin desglose por tarea. Las 12 h anteriores corresponden a I01. Avance general conservador: 11/121 PH (9,09 %); los elementos pendientes de aceptación no suman PH.

Vídeo de 4 min 16 s: [ver demostración de I02](https://github.com/CarlosCorCha/nexo/releases/download/I02-revision-20261211/Nexo-I02-video-20261213.mp4). Descarga comprobada sin iniciar sesión; misma huella SHA-256 que el archivo aprobado. Se conservan el ZIP y la etiqueta del 11/12. Quedan la revisión personal restante del modelo y los escenarios, el cierre y el envío efectivo. [Registro de preparación](../../soporte/planificacion/preparacion-cierre-02-20261213.json).

## Registro histórico de planificación y desarrollo

Las referencias a publicación, vídeo o aceptación pendientes que siguen describen el estado de cada fecha indicada; la situación vigente es la del apartado anterior.

> Publicación del 11/12: Carlos autoriza expresamente los archivos académicos y las cuentas ficticias. Fuentes, capturas y paquetes están disponibles en [I02](https://github.com/CarlosCorCha/nexo/releases/tag/I02-revision-20261211) y [I03](https://github.com/CarlosCorCha/nexo/releases/tag/I03-equipos-20261211). Las menciones anteriores a publicación pendiente describen el estado previo. Las etiquetas de ambas Releases se conservan; el estado de integración se consulta en el [PR #68](https://github.com/CarlosCorCha/nexo/pull/68).

> Actualización del 11/12/2026: Carlos comunica que el profesor acepta la revisión del 11 y el cierre del 14. Carlos ha probado y aceptado organización y empleados. El cierre formal, el vídeo de esta iteración y el informe siguen pendientes. [Registro fechado](../../soporte/planificacion/confirmacion-20261211.json). Las menciones a revisión o autorización pendiente del 2/12 describen el estado histórico de ese día.

Planificación 0.8, revisión del 2/12/2026. El documento enviado el 30/11 conserva la versión 0.7.

## Objetivo y calendario

Completar el modelo de dominio y los escenarios de demostración, e incorporar los mantenimientos de organización y empleados con persistencia, validaciones y autorización en servidor.

| Referencia | Fecha o condición |
|---|---|
| Línea base enviada | 1–10/12; presentada el 30/11 |
| Inicio real del desarrollo | 2/12 |
| Revisión personal prevista | 11/12 |
| Cierre previsto revisado | 14/12 |
| Plazo general del aula para informes intermedios | 14/01/2027, según captura aportada el 1/12 |

La revisión del 2/12 adapta la capacidad y aplica el feedback metodológico. Se mantienen los siete elementos, sus criterios y las diecinueve tareas, con 32 horas estimadas. Las horas no son dedicación real confirmada. La disponibilidad de revisión es reducida del 3 al 10; los controles técnicos no anticipan la aceptación personal.

El profesor ha aclarado que el plazo general del campus no sustituye al calendario de cada iteración. En el registro del 2/12 el ajuste al 14 era interno; Carlos confirmó el 11/12 su aceptación por el profesor. La confirmación posterior conserva ese historial. [Aclaración y alcance](../../soporte/planificacion/aclaracion-calendario-20261202.json).

## Tareas de esta iteración

Cada incidencia se vincula al elemento aprobado y corresponde solo a esta iteración. El backlog conserva 40 elementos y 121 PH. Las subtareas se estiman en horas y no añaden PH.

| Tarea | Trabajo | Elemento | Prioridad | Horas previstas | Estado al 2/12 |
|---|---|---|---:|---:|---|
| [I02-GE02-T01](https://github.com/CarlosCorCha/nexo/issues/42) | Confirmar objetivo, tareas, capacidad y seguimiento | GE02 | 99 | 1 | Hecho |
| [I02-GE02-T02](https://github.com/CarlosCorCha/nexo/issues/43) | Revisar el incremento y preparar informe, vídeo y planificación siguiente | GE02 | 99 | 3 | Por hacer |
| [I02-ET02-T01](https://github.com/CarlosCorCha/nexo/issues/44) | Modelar entidades, relaciones y cobertura de los veinticinco CRUD | ET02 | 97 | 4 | En revisión |
| [I02-ET02-T02](https://github.com/CarlosCorCha/nexo/issues/45) | Completar diccionario y justificación de normalización | ET02 | 97 | 3 | En revisión |
| [I02-ET02-T03](https://github.com/CarlosCorCha/nexo/issues/46) | Definir restricciones y migración del esquema del prototipo | ET02 | 97 | 2 | En revisión |
| [I02-ET05-T01](https://github.com/CarlosCorCha/nexo/issues/47) | Preparar organización, personas, equipos y espacios ficticios | ET05 | 96 | 1.5 | En revisión |
| [I02-ET05-T02](https://github.com/CarlosCorCha/nexo/issues/48) | Crear escenarios relativos de reserva, espera y vencimiento y su restablecimiento | ET05 | 96 | 1.5 | En revisión |
| [I02-ET05-T03](https://github.com/CarlosCorCha/nexo/issues/49) | Probar inicialización idempotente y conservación de operaciones | ET05 | 96 | 1 | En revisión |
| [I02-HU01-T01](https://github.com/CarlosCorCha/nexo/issues/50) | Comprobar conservación de cambios de organización y empleados tras reiniciar | HU01 | 95 | 0.5 | En revisión |
| [I02-HU01-T02](https://github.com/CarlosCorCha/nexo/issues/51) | Revisar el paquete y sus recursos locales tras incorporar los catálogos | HU01 | 95 | 1 | En revisión |
| [I02-HU03-T01](https://github.com/CarlosCorCha/nexo/issues/52) | Contrastar perfiles, tareas y relaciones parametrizables con el modelo completo | HU03 | 93 | 0.5 | En revisión |
| [I02-HU03-T02](https://github.com/CarlosCorCha/nexo/issues/53) | Aplicar permisos en servidor a los nuevos mantenimientos | HU03 | 93 | 1 | En revisión |
| [I02-HU03-T03](https://github.com/CarlosCorCha/nexo/issues/54) | Probar acceso directo y rechazo de operaciones con el perfil empleado | HU03 | 93 | 1 | En revisión |
| [I02-HU04-T01](https://github.com/CarlosCorCha/nexo/issues/55) | Construir alta, lista, detalle, modificación y baja lógica | HU04 | 92 | 2 | En revisión |
| [I02-HU04-T02](https://github.com/CarlosCorCha/nexo/issues/56) | Validar organización activa y bloqueo de bajas con relaciones | HU04 | 92 | 1.5 | En revisión |
| [I02-HU04-T03](https://github.com/CarlosCorCha/nexo/issues/57) | Probar datos inválidos, nombre persistido y reinicio | HU04 | 92 | 1.5 | En revisión |
| [I02-HU05-T01](https://github.com/CarlosCorCha/nexo/issues/58) | Construir alta, lista, detalle, modificación y baja lógica | HU05 | 91 | 2 | En revisión |
| [I02-HU05-T02](https://github.com/CarlosCorCha/nexo/issues/59) | Validar obligatorios, duplicados y relaciones activas | HU05 | 91 | 2 | En revisión |
| [I02-HU05-T03](https://github.com/CarlosCorCha/nexo/issues/60) | Probar historial, persistencia y separación entre empleado y cuenta | HU05 | 91 | 2 | En revisión |

## Controles y aceptación

| Control | Fecha prevista | Evidencia esperada |
|---|---|
| Modelo y datos | 4/12 | Modelo, diccionario, migración y escenarios; revisión técnica |
| Catálogos y permisos | 9/12 | Organización y empleados con sus operaciones y pruebas; revisión técnica |
| Revisión personal | 11/12 | Recorrido con ambos perfiles y contraste de criterios |
| Cierre | 14/12 | Correcciones, paquete, vídeo operativo, informe y siguiente planificación |

Los controles siguen previstos hasta que sus resultados estén registrados. El 2/12 hay un primer avance de modelo, migración y datos, con 45 pruebas unitarias, 40 de integración y seis escenarios Gherkin correctos. La cobertura se informa sobre el código instrumentado; no mide el porcentaje de backlog terminado.

[Modelo y diccionario](../modelo-datos.md) · [Resultados iniciales](../../soporte/evidencias/I02/inicio-20261202.json).

## Límites y trabajo pendiente

Se implementan los dos mantenimientos ya seleccionados; los veinte mantenimientos de diseño no incorporan interfaces programadas. La existencia de datos de reservas no acredita el circuito de negocio. El avance posterior del 2/12 incorpora catálogos, restablecimiento explícito, validaciones y prueba del paquete. La revisión personal, el vídeo operativo y el cierre siguen pendientes. [Guía del incremento](catalogos-02.md).

## Casos de aceptación de la iteración

| Caso | Escenario | Resultado esperado |
|---|---|
| A01 | Ana; existe una organización activa; intenta crear otra. | Rechazo comprensible y conservación de la organización anterior. |
| A02 | Ana modifica organización o empleado omitiendo campos obligatorios. | No se guarda ni se altera el dato anterior; el error identifica el campo. |
| A03 | Ana intenta repetir el identificador único de un empleado; se contrasta también el conflicto de peticiones simultáneas. | Una sola entidad y rechazo consistente; la integridad se mantiene en servidor y persistencia. |
| A04 | Ana pide la baja de una persona con solicitud activa precargada; repite con otra sin dependencias. | Primera baja bloqueada con explicación; segunda baja lógica permitida; historial conservado. |
| A05 | Carlos envía peticiones directas de consulta, alta, cambio y baja de catálogos con su sesión; Ana ejecuta las operaciones permitidas. | Servidor rechaza a Carlos sin revelar datos ni escribir; Ana accede conforme a sus permisos. Las peticiones de escritura llevan formulario y token válidos para aislar la autorización. |
| A06 | Ana cambia datos; se detiene y reinicia el ZIP; se consultan de nuevo. | Mismos identificadores y valores; inicialización sin duplicados ni restablecimiento implícito. |
| A07 | Restablecimiento explícito en copia desechable, con escenarios relativos al día elegido; después, arranque normal. | Fechas y estados coherentes; el arranque normal conserva operaciones y fechas. No se da por implementado el circuito de reservas. |
| A08 | Revisar las tablas y relaciones del modelo completo y su matriz de cobertura. | Veinticinco mantenimientos trazados; claves candidatas y dependencias funcionales justifican 1FN, 2FN y 3FN. Migración reproducible del esquema del prototipo. |
| A09 | En escenarios aislados, Ana pide la baja de una organización con sede o empleados activos y de otra sin dependencias, desde la interfaz y por petición directa. | Con relaciones activas, el servidor bloquea la baja y conserva estado y relaciones. Sin dependencias, permite la baja lógica y conserva el historial. El reinicio confirma ambos resultados. |

<a id="reestimacion-del-esfuerzo"></a>
## Reestimación del esfuerzo

La revisión del 30/11 elevó de 14 a 32 h la previsión. El cambio del 2/12 mantiene esas 32 h y las 19 tareas; modifica el cierre previsto y la forma de seguirlas. [Fuente canónica de la reestimación](../../soporte/planificacion/reestimacion-02.json).

## Registro de tiempo y procedencia

El registro personal conserva campos vacíos mientras no se confirme dedicación. Los tiempos de ejecución de herramientas y la fecha de calendario no se convierten en horas personales. [Registro](../../soporte/planificacion/registro-trabajo-02.csv).

Utilizo Codex para generar y revisar propuestas de implementación, pruebas y documentación y para ejecutar las comprobaciones automatizadas. La revisión de uso personal sigue prevista para el 11/12.

Código de la segunda iteración preparado en local; publicación en GitHub pendiente de autorización expresa para las cuentas ficticias de demostración. La referencia publicada I01.1 permanece separada.

## Avance técnico posterior del 2/12

Organización y empleados incorporan lista, detalle, alta, cambio y baja lógica, con autorización, duplicados y concurrencia. Se prepara el restablecimiento explícito sin eliminar cuentas. Pasan 141 pruebas y las doce comprobaciones del ZIP final. El código continúa preparado en local, pendiente de autorización para publicarlo con las cuentas ficticias.

[Guía de revisión y reproducción](catalogos-02.md) · [Evidencias](../../soporte/evidencias/I02/catalogos/avance.json). La revisión personal del 11 y el cierre del 14 siguen previstos.

## Estado vigente al 11/12

Organización y empleados quedan aceptados por Carlos; sus seis tareas están hechas. Las restantes aportaciones técnicas permanecen en revisión y el cierre formal continúa previsto el 14. La revisión de seguridad y de las cuatro zonas conserva su evidencia separada; no se atribuye al 2/12. [Revisión técnica](../../soporte/evidencias/I02/revision-20261211/revision.json) · [Preparación de I03](iteracion-03.md).
