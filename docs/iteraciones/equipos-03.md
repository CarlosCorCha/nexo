# Equipos: preparación del 11 de diciembre

El mantenimiento de equipos está preparado para revisión personal. Corresponde al alcance aprobado de Nexo y no añade un editor de pertenencias.
La preparación técnica comienza el 11/12; el cierre documental de I02 se mantiene el 14. La planificación formal de I03 concretará su calendario en ese cierre, respetando la pausa del 18/12 al 6/1.

## Qué está disponible

Ana puede crear equipos, consultar lista y detalle, cambiar código y nombre y solicitar baja lógica. Los códigos se guardan en mayúsculas y son únicos en la organización, también entre registros de baja.
La consulta del equipo Nexo muestra a Carlos y Ana. Una pertenencia activa bloquea la baja; sin dependencias se conserva el registro como histórico.
Carlos no accede al catálogo por URL ni escribe mediante peticiones directas. Las páginas y el servicio verifican permisos; las escrituras exigen antifalsificación, validan relaciones y rechazan revisiones antiguas.

![Baja del equipo bloqueada con miembros conservados](../recursos/capturas/equipos/01-baja-bloqueada-anotada.png)

## Prueba de la copia local

1. Extraer el [ZIP público de equipos](https://github.com/CarlosCorCha/nexo/releases/tag/I03-equipos-20261211) completo y ejecutar `INICIAR.cmd` en Windows x64, en una carpeta con escritura.
2. Entrar como Ana y abrir Administración y Equipos. Consultar el equipo Nexo y comprobar sus dos miembros; intentar su baja.
3. Crear otro equipo sin pertenencias, modificarlo y darlo de baja; consultar su estado histórico.
4. Repetir un código para comprobar el error. Detener y arrancar la misma copia y verificar nombre, identificador y baja.
5. Entrar como Carlos y abrir directamente el catálogo: el servidor debe denegar el acceso.

El ZIP no contiene los datos utilizados para las capturas: los crea la aplicación en su primer arranque. No sustituir la carpeta de datos de una entrega anterior.

## Verificación realizada

Compilación sin errores ni advertencias; 170 pruebas correctas: 45 unitarias, 112 de integración y 13 escenarios Gherkin, sin fallos ni omisiones.
Cobertura del código instrumentado: 94,06 % de líneas y 83,56 % de ramas. Es informativa; no mide requisitos terminados. No se ha ejecutado mutación sobre las nuevas reglas de equipos.
El ZIP supera doce controles de arranque, permisos y persistencia en este equipo. Además, el recorrido de navegador confirma altas, cambios, bajas, duplicados y acceso de Carlos. Después se detiene y reinicia el ejecutable y se consulta el mismo equipo modificado y de baja.
La comprobación adicional en Windows limpio continúa pendiente.

## Ajustes de I02 conservados aparte

La revisión del 11/12 actualiza las dependencias y el runtime distribuido a 10.0.16 ante la [alerta de ASP.NET Core](https://github.com/advisories/GHSA-47j5-f64q-w7xc), sin desactivar la auditoría NuGet.
La carga de demostración se corrige a cuatro zonas y dieciséis puestos, como exige el backlog; la versión del 2/12 creaba una sola zona.
Se verifica una actualización real de una copia de SQLite del 2/12: el nuevo ejecutable conserva exactamente la información de todas sus tablas. Las cuatro zonas se crean en copias nuevas o mediante restablecimiento explícito; no se alteran automáticamente bases existentes.
El ZIP `Nexo-I02-revision-20261211-win-x64.zip` mantiene organización y empleados sin incorporar equipos; se conserva el ZIP anterior del 2/12.

## Seguimiento y límites

El borrador de I03 desglosa 21 h previstas dentro del rango de 18–24 h. Las dos tareas de equipos tienen 1 h estimada cada una; no son horas personales registradas ni PH adicionales.
Equipos permanece en revisión personal. Puestos, plano, solicitudes, confirmación y diseño de interfaces siguen pendientes de sus incrementos. Se mantienen los 40 elementos y 121 PH del backlog.
Utilizo Codex para implementar y contrastar propuestas y ejecutar comprobaciones; la aceptación de equipos corresponde a mi revisión personal, todavía pendiente.
Código, ZIP, capturas y documentación publicados con autorización expresa el 11/12. Se ha comprobado el acceso a ambas Releases sin iniciar sesión. La [referencia I02](https://github.com/CarlosCorCha/nexo/releases/tag/I02-revision-20261211) conserva los dos catálogos anteriores; la referencia I03 añade equipos. El estado de integración de las fuentes y la documentación se consulta en el [PR #68](https://github.com/CarlosCorCha/nexo/pull/68); las etiquetas y los ZIP publicados se conservan.

[Tareas y previsión](iteracion-03.md) · [Contrato previo](contrato-equipos-03.md) · [Evidencias de pruebas, paquete y reinicio](../../soporte/evidencias/I03/equipos/avance.json) · [Vista de preparación](https://github.com/users/CarlosCorCha/projects/1/views/5).

## Reproducir el paquete publicado

La etiqueta `I03-equipos-20261211` fija las fuentes con las que se compila `Nexo-I03-publicada-20261211-win-x64.zip`. Se verifica la igualdad de huellas de fuentes respecto del paquete local de revisión y se reconstruye desde la copia clonada de GitHub; después se repiten los doce controles. El manifiesto descargable contiene el commit público y el SHA-256 del ZIP. Para ejecutar la aplicación se descarga el archivo que comienza por `Nexo-`; el enlace automático «Source code» contiene fuentes para desarrollo.

Con SDK y Git, la reproducción parte de `git checkout I03-equipos-20261211`, seguido de `./scripts/publicar.ps1 -Version I03-reproduccion-nueva` y `./scripts/probar-paquete.ps1 -Package ./artifacts/Nexo-I03-reproduccion-nueva-win-x64.zip`. Utilizar una versión nueva conserva las evidencias previas. La documentación posterior de la rama no modifica la etiqueta de la Release.
