# Preparación del mantenimiento de equipos

Contrato del 11/12/2026, antes de implementar este incremento de la tercera iteración.
La segunda conserva su cierre documental previsto el 14/12.
La preparación técnica de equipos comienza realmente el 11/12, tras la aceptación de organización y empleados; no se atribuye al periodo anterior ni se presenta como una iteración cerrada.

## Comportamiento y responsabilidades

- Ana puede crear equipos, consultar lista y detalle, modificar nombre y código y solicitar baja lógica.
- Código obligatorio de 1 a 24 caracteres ASCII, canonizado a mayúsculas; es único por organización, también entre equipos de baja.
- Nombre obligatorio de hasta 120 caracteres; la organización debe estar activa y no puede cambiarse en un equipo existente.
- La baja se bloquea mientras existan pertenencias activas. La consulta muestra los miembros precargados y su estado, sin crear un editor de pertenencias.
- Un equipo de baja es consultable, no se puede editar ni reactivar mediante un formulario manipulado.
- Carlos y una sesión anónima no acceden a los catálogos ni escriben mediante peticiones directas.
- El servicio comprueba el rol y ejecuta comprobaciones y escritura en una transacción SQLite; las páginas enlazan solo el contrato permitido, validan y exigen antifalsificación.
- Las ediciones y bajas envían la revisión leída. Un formulario antiguo se rechaza sin sobrescribir datos; el índice único protege también frente a altas simultáneas.
- El arranque ordinario conserva datos, bajas e identificadores. No se crean cuentas ni reservas desde el catálogo.

## Criterios de aceptación

| Caso | Recorrido esperado |
|---|---|
| E01 | Ana crea un equipo, consulta lista y detalle, modifica y da de baja; conserva cambios tras reinicio. |
| E02 | Campos inválidos o códigos duplicados no alteran registros; dos altas simultáneas del mismo código producen un único equipo. |
| E03 | Equipo Nexo muestra a Carlos y Ana; baja bloqueada mientras haya pertenencias activas. |
| E04 | Equipo sin pertenencias admite baja lógica, conserva el historial y no admite edición o reactivación implícita. |
| E05 | Carlos y anónimos son rechazados en cada ruta; POST de Carlos con token válido tampoco modifica datos. |
| E06 | Edición y baja con una revisión antigua devuelven un conflicto comprensible. |

## Trabajo restante

Este incremento desarrolla únicamente el mantenimiento de equipos del backlog aprobado.
Puestos, plano, solicitudes, confirmación y diseño de interfaces siguen pendientes de sus respectivos incrementos.
La fecha de cierre de la tercera iteración se concretará en la planificación del 14, respetando la pausa del 18/12 al 6/1.
Las estimaciones iniciales de I03 siguen siendo 18–24 h; no son horas personales ni se convierten desde PH.
El paquete de catálogos de I02 se conserva separado.

## Referencias de implementación

Se mantienen el [control de concurrencia administrado por la aplicación](https://learn.microsoft.com/en-us/ef/core/saving/concurrency) y las [transacciones de EF Core](https://learn.microsoft.com/en-us/ef/core/saving/transactions) ya utilizados en los dos catálogos anteriores.
