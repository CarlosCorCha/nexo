# Catálogos de la segunda iteración

> Publicación del 11/12: Carlos autoriza expresamente los archivos académicos y las cuentas ficticias. Fuentes, capturas y paquetes están disponibles en [I02](https://github.com/CarlosCorCha/nexo/releases/tag/I02-revision-20261211) y [I03](https://github.com/CarlosCorCha/nexo/releases/tag/I03-equipos-20261211). Las menciones anteriores a publicación pendiente describen el estado previo. Las etiquetas de ambas Releases se conservan; el estado de integración se consulta en el [PR #68](https://github.com/CarlosCorCha/nexo/pull/68).

> Actualización del 11/12/2026: Carlos comunica que el profesor acepta la revisión del 11 y el cierre del 14. Carlos ha probado y aceptado organización y empleados. El cierre formal, el vídeo de esta iteración y el informe siguen pendientes. [Registro fechado](../../soporte/planificacion/confirmacion-20261211.json). Las menciones a revisión o autorización pendiente del 2/12 describen el estado histórico de ese día.

Avance técnico del 2/12/2026, posterior al anexo de planificación de esa fecha.
Mantengo 19 tareas y 32 h previstas; la revisión personal del 11 y el cierre del 14 siguen pendientes.
Se mantienen los 40 elementos y 121 PH del alcance aprobado.

## Probar la copia local

1. Extraer el ZIP de revisión completo y ejecutar `INICIAR.cmd` en Windows x64, en una carpeta con escritura.
2. Entrar como Ana y abrir Administración. Consultar Organizaciones y cambiar su nombre.
3. En Empleados, crear una persona y modificarla. El alta no crea credenciales.
4. Repetir un código existente: el servidor debe mostrar el error sin duplicar registros.
5. Intentar la baja de Carlos: se bloquea por relaciones activas. La persona de demostración 19 sirve de control sin dependencias; su baja es lógica.
6. Detener y arrancar la misma copia: se conservan nombres, identificadores y bajas. Entrar como Carlos y abrir directamente el catálogo: se deniega.
7. Solo en copia desechable, abrir Preparar datos de demostración, elegir escenario y fecha y escribir RESTABLECER. Se sustituyen datos ficticios y se conservan las cuentas. El arranque ordinario no repite la operación.

## Reproducir la implementación

El [contrato previo](contrato-catalogos-02.md) define operaciones, permisos, dependencias y concurrencia.
`CatalogInputs` valida el contrato de entrada, `CatalogService` aplica las reglas dentro de una transacción SQLite y las páginas Razor solo enlazan campos permitidos.
`DemoResetService` separa la sustitución explícita de escenarios del arranque idempotente.
Se conserva la migración OfficeDomain anterior; este incremento no necesita otra modificación de esquema.

Desde la raíz de la copia de desarrollo, con el SDK indicado en `global.json`:

```powershell
dotnet restore Nexo.sln --locked-mode
./scripts/validar.ps1
./scripts/publicar.ps1 -Version I02-revision-<version-nueva>
./scripts/probar-paquete.ps1 -Package ./artifacts/Nexo-I02-revision-<version-nueva>-win-x64.zip
```

Los productores de evidencias requieren fuentes versionadas y limpias. Utilizar una versión nueva evita sobrescribir ZIP y resultados anteriores.

## Comprobaciones ejecutadas

Pasan 45 pruebas unitarias, 86 de integración y diez escenarios Gherkin: 141 en total, sin fallos ni omisiones.
La cobertura del código instrumentado es 93,16 % de líneas y 82,17 % de ramas; no equivale a cobertura del backlog.
Se comprueban permisos GET y POST con token válido, antifalsificación, duplicados simultáneos, formularios antiguos, referencias activas, historial, restablecimiento y reinicio.
Las doce comprobaciones del ZIP final pasan en este equipo. La comprobación adicional en Windows limpio continúa pendiente.
El cambio posterior a la ejecución de pruebas afecta solo a seis reglas CSS y se revisa visualmente en el ZIP final.

## Evidencias visibles

Las imágenes proceden de una copia aislada del ZIP con datos ficticios. Los originales completos se conservan junto a los recortes y sus marcas; las anotaciones no sustituyen píxeles de la aplicación.

![Código duplicado rechazado](../recursos/capturas/catalogos/03-duplicado-rechazado-anotada.png)

![Baja bloqueada con historial conservado](../recursos/capturas/catalogos/04-baja-bloqueada-anotada.png)

## Pendiente antes del cierre

Mi revisión personal, el vídeo de operaciones comentado y el informe de resultados con la planificación siguiente.
Los elementos permanecen en revisión hasta contrastar sus criterios. El circuito de reservas, el plano interactivo y los demás mantenimientos conservan su planificación.
El código sigue preparado localmente: su publicación requiere la autorización expresa ya solicitada para las cuentas ficticias de demostración.
He utilizado Codex para implementar y revisar propuestas de código, pruebas y documentación y ejecutar verificaciones; distingo esas evidencias de mi revisión personal pendiente.

[Resultados y trazabilidad](../../soporte/evidencias/I02/catalogos/avance.json).
