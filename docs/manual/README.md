# Manual del primer incremento de Nexo

Referencia vigente al 30/11/2026: I01.1, consolidado el 28/11.
El incremento permite arranque local, persistencia técnica, acceso con ambos perfiles y autorización de Administración.
Los catálogos, el plano y las reservas mantienen sus criterios pendientes.
He preparado la edición final del vídeo para la entrega del 30/11; todavía no he enviado el trabajo al campus.

[Índice de entrega](../entregas/final-20261130.md) · [Informe vigente](../iteraciones/cierre-01.md) · [Histórico fechado](../historico/revisiones-25-30-noviembre.md).

## Creación de la aplicación y de SQLite paso a paso

La [guía de creación](creacion-paso-a-paso.md) completa este manual con los comandos, la configuración y cinco capturas anotadas de una reproducción real del 28/11/2026.
Parte de una carpeta nueva, incorpora las fuentes locales de Nexo, genera una migración independiente y verifica la creación de SQLite, las cuentas precargadas, el reinicio, las pruebas y el ZIP.
Las imágenes de comandos muestran los registros originales abiertos en Bloc de notas; la imagen de la aplicación procede del navegador.
Los resultados de esta reproducción son 17 pruebas de integración correctas y 12 comprobaciones correctas del ZIP reconstruido.
El [manifiesto de evidencias](creacion/evidencias.json) relaciona resultados, fechas, registros y capturas.
Para repetirlo se utiliza scripts/reproducir-creacion.ps1 desde la raíz de las fuentes, con otro destino dentro de artifacts para conservar los resultados previos.
La reproducción conserva el alcance de acceso y persistencia técnica; el modelo de oficina y reservas sigue pendiente.

## Versión consolidada del 28 de noviembre

El [manifiesto I01.1](../entregas/I01.1.json) identifica las fuentes y el ZIP de referencia.
Las [pruebas de esta versión](verificacion-I01.1.json) y la [matriz por criterio y tarea](../iteraciones/trazabilidad-01.md) son las evidencias vigentes.
El manual Word y PDF 1.2 conserva cinco capturas de la reproducción didáctica y añade la estrategia de pruebas y las referencias bibliográficas revisadas el 29/11.

## Resultado disponible

La aplicación arranca desde una carpeta, crea SQLite y permite acceder como Carlos (Empleado) o Ana (Administrador).
Las cuentas y el último acceso se conservan al reiniciar.
La autorización se aplica en servidor y el cierre de sesión exige un POST con token antifalsificación.
Las reservas, el plano y los catálogos todavía no forman parte del incremento ejecutable.

## Evidencias históricas del 25 de noviembre

Las capturas siguientes muestran la versión y el plan de aquella fecha. No sustituyen al manifiesto vigente ni a sus resultados.

## 1. Planificar la iteración

La primera iteración se ajusta al periodo del 25 al 30 de noviembre para respetar el plazo del aula.
El primer plan llegaba al 8 de diciembre; esta captura histórica conserva aquel estado y no sustituye al calendario actualizado.
Se han seleccionado ocho elementos originales y una vista estable filtrada por esa iteración.
El [plan de trabajo](../iteraciones/iteracion-01.md) desglosa veintiuna tareas estimadas en horas bajo sus ocho elementos del backlog.
La estimación revisada es de 16 horas de referencia, sin afirmar dedicación humana real.
Los puntos de historia y las prioridades aprobadas permanecen intactos.
La captura siguiente corresponde al momento de la planificación, antes de terminar el incremento; su estado no pretende sustituir al tablero actual.

![Vista inicial de la primera iteración](capturas/01-planificacion-iteracion.jpg)

## 2. Preparar la solución y los datos

Las fuentes están en `src/Nexo.Web` y las pruebas en `tests/Nexo.Web.Tests`.
La [arquitectura](../arquitectura.md) diferencia lo implementado de los contratos de reservas pendientes.

| Componente | Responsabilidad | Fuente editable |
|---|---|---|
| Arranque | Escuchar en bucle local, configurar servicios y abrir navegador | `src/Nexo.Web/Program.cs` |
| Persistencia | Identity, conexión SQLite y esquema técnico | `src/Nexo.Web/Data/ApplicationDbContext.cs` |
| Inicialización | Crear solo las cuentas y roles ausentes sin borrar datos | `src/Nexo.Web/Data/DemoAccounts.cs` |
| Carpeta de datos | Comprobar escritura y bloquear una segunda instancia | `src/Nexo.Web/Infrastructure/DataDirectory.cs` |
| Acceso | Validar credenciales, guardar último acceso y crear sesión | `src/Nexo.Web/Pages/Acceso/Entrar.cshtml.cs` |
| Autorización | Exigir el perfil administrador en servidor | `src/Nexo.Web/Pages/Administracion/Index.cshtml.cs` |
| Interfaz | Páginas Razor y estilos servidos localmente | `src/Nexo.Web/Pages` y `wwwroot/css/site.css` |

Las migraciones generadas por EF Core se versionan en `Data/Migrations`.
Los archivos SQLite y las claves se generan al ejecutar y quedan fuera de Git.
Para una nueva modificación del esquema se cambia el modelo y se genera una migración con `dotnet ef migrations add`, sin editar una base de datos a mano.

## 3. Arrancar el paquete

Extraer el ZIP completo y ejecutar `INICIAR.cmd` desde una carpeta con escritura.
El paquete incluye el runtime para Windows x64; el evaluador no necesita instalar el SDK ni una base de datos.
El servidor usa `127.0.0.1:5187` y abre la página de acceso.
La consola debe mantenerse abierta y se detiene con Ctrl+C.

![Acceso local con cuentas ficticias](capturas/02-acceso-local.jpg)

| Persona | Usuario | Contraseña ficticia | Perfil |
|---|---|---|---|
| Carlos | `carlos` | `Nexo.Carlos2026!` | Empleado |
| Ana | `ana` | `Nexo.Ana2026!` | Administrador |

Si el puerto está ocupado se presenta un error sin terminar otros programas.
Puede elegirse otro puerto en `appsettings.json` o mediante `NEXO_PORT`.
Si la carpeta no admite escritura se debe extraer en otra ubicación.
La prueba automatizada cubre una ruta de datos inválida; no se han modificado los permisos del sistema para simular una carpeta protegida.

## 4. Comprobar el perfil empleado y la persistencia

Entrar con Carlos y abrir «Mi perfil».
El área muestra su identidad y el instante del último acceso guardado en SQLite.
Detener y arrancar de nuevo conserva el mismo usuario y el dato persistido.
Las pruebas también comprueban que no se duplican usuarios ni roles y que el arranque no restablece contraseñas existentes.

![Inicio del empleado](capturas/03-inicio-empleado.jpg)

![Perfil propio y último acceso guardado](capturas/04-perfil-persistido.jpg)

## 5. Probar el permiso en servidor

Con la sesión de Carlos, escribir directamente `/Administracion` en el navegador.
El servidor deriva a una página de acceso denegado con respuesta 403 y no devuelve la consulta restringida.
La ausencia del enlace de administración se complementa con esta comprobación del permiso.
El perfil propio ignora un parámetro que intente seleccionar otra cuenta.
Los permisos sobre solicitudes ajenas se probarán cuando existan las reservas.

![Rechazo del acceso directo con el perfil empleado](capturas/05-acceso-rechazado.jpg)

## 6. Comprobar el perfil administrador y la salida

Cerrar sesión y comprobar que `/Perfil` vuelve a exigir autenticación.
Entrar con Ana y abrir «Administración».
La consulta muestra las dos cuentas precargadas y sus últimos accesos; no incorpora operaciones de mantenimiento de usuarios.
Las contraseñas y sus hashes no aparecen en esta consulta.

![Consulta permitida al perfil administrador](capturas/06-administracion.jpg)

## 7. Revisar adaptación y teclado

Se han revisado las páginas actuales a 1280 píxeles y el acceso y el inicio a 390 píxeles.
Los campos tienen etiquetas, el foco es visible y el formulario permite avanzar con Tab y enviar con Enter.
La revisión móvil no sustituye a los futuros criterios de accesibilidad del plano y las reservas.

![Pantalla de acceso en móvil](capturas/07-acceso-movil.jpg)

## 8. Reproducir las verificaciones

Las comprobaciones históricas de I01.1 se conservan con sus fechas originales.
Para nuevas ejecuciones, el [protocolo de evidencias](../verificacion.md) exige rutas explícitas, identidad de fuentes, commit y huellas SHA-256.
Las pruebas de integración y del paquete deben proceder de la misma versión; una entrada ausente, alterada o incompatible impide generar el informe.
El script no sobrescribe resultados anteriores ni acredita una aceptación humana.

| Verificación ejecutada | Resultado |
|---|---|
| Compilación Release | Sin errores ni advertencias |
| Integración: cuentas, acceso, errores, bloqueo, sesión, hash, antifalsificación, permisos y reinicio | 17 casos correctos; ninguno omitido |
| Ejecutable del ZIP: runtime, carpeta, SQLite, bucle local, acceso, permisos, estilos, bloqueo de instancia, puerto y reinicio | 12 comprobaciones correctas |
| Recorrido de navegador con ambos perfiles | Correcto; capturas guardadas |

El [informe generado](verificacion.json) contiene los nombres, resultados y fechas de las pruebas y el SHA256 del ZIP.
El [manifiesto de capturas](capturas.json) conserva sus fechas reales y hashes.
Los resultados TRX originales y los logs están en `artifacts`, fuera del repositorio.
Las primeras pruebas detectaron un problema en la limpieza de las conexiones SQLite de la batería y una comparación incorrecta de entidades HTML; ambos se corrigieron antes del resultado registrado.

No se ha desconectado la red del equipo: se ha verificado que las referencias y los recursos de las páginas actuales son locales.
La prueba sin Internet del circuito completo, incluido el plano, queda pendiente.

## Seguimiento y uso de herramientas

GE01, ET01 y HU02 están terminados; los otros cinco elementos seleccionados conservan remanentes.
Las 21 tareas del subconjunto están completadas; no equivalen a completar el producto.
La declaración de uso de IA y dos solicitudes técnicas reales seleccionadas permanecen en el [informe](../iteraciones/cierre-01.md#uso-de-herramientas).
Las limitaciones de las revisiones anteriores se conservan en sus versiones fechadas, sin presentarlas como instrucciones de uso actuales.
