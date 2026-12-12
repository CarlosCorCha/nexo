# Pulido de catálogos · 12/12/2026

Refinamiento de las interfaces de organización, empleados y equipos ya implementadas, autorizado por Carlos el 12 de diciembre.
Se mantienen los 40 elementos y 121 PH del backlog, el cierre de I02 del 14 y la pausa del 18/12 al 6/1.

## Comportamiento y responsabilidades

- Los formularios muestran el resumen y el error junto al campo, conservan lo introducido y llevan el foco al primer campo incorrecto después de la respuesta del servidor; un conflicto general recibe foco en el resumen.
- La baja necesita abrir una confirmación con el nombre del registro y pulsar «Confirmar baja»; cancelar o Escape la cierran sin enviar y devuelven el foco. La apertura nativa funciona sin JavaScript.
- Al editar un empleado o equipo, la organización se muestra como dato fijo procedente de SQLite. El identificador oculto sigue contrastándose en el servidor; se rechazan manipulaciones.
- Las nueve pantallas de catálogo comparten navegación directa con la sección actual indicada por texto destacado y `aria-current`; los contadores usan singular y plural.

Razor renderiza datos y errores, un Tag Helper asocia los campos con sus mensajes y un script local mejora foco y cancelación.
El servicio conserva autorización, antifalsificación, dependencias, revisiones y transacciones; no cambian esquema, rutas ni contratos de escritura.

## Criterios de aceptación

1. Enviar código inválido conserva los demás valores, identifica el campo y lo enfoca; se incluyen errores de organización/departamento y el resumen general.
2. Abrir o cancelar una baja no escribe; confirmar aplica las reglas existentes y conserva el historial.
3. La edición no ofrece un selector de organización y una petición manipulada no cambia la relación almacenada.
4. Se recorre la navegación y la confirmación con teclado; no hay desbordamiento de página en escritorio ni móvil.
5. Regresión de ambos perfiles y controles de datos, duplicados, concurrencia y reinicio; evidencias fechadas cuando se ejecutan.

Previsión adicional: 2,5 h para implementación, comprobación y documentación, como subtarea de HU22 (prioridad 72).
El borrador de I03 pasa de 21 a 23,5 h estimadas, dentro de 18–24 h; no son horas personales ni PH añadidos.
La aceptación personal de equipos y de este pulido queda pendiente; no se cierra I02 ni HU22.
Las Releases del 11/12 y sus ZIP se conservan; esta revisión requiere su propia copia de ejecución.
