# Verificación de calidad de Nexo



La ampliación del 29/11/2026 refuerza el incremento de acceso y persistencia técnica ya implementado.

Se conservan las cuarenta entradas y 121 puntos del backlog aprobado.

No se implementan reservas, catálogos ni automatismos futuros para obtener pruebas o porcentajes de cobertura.



## Fundamentación de la estrategia



La combinación de pruebas unitarias, integración y escenarios ejecutables se apoya en la literatura sobre pruebas y BDD. La cobertura se complementa con mutación y revisión de resultados esperados; las recomendaciones de Robert C. Martin se utilizan como referencia profesional.

[Justificación y siete referencias en APA 7](fundamento-pruebas.md).



## Comportamiento y responsabilidades



Las pruebas unitarias comprueban reglas aisladas de configuración local, formato horario y validación del formulario de acceso.

No abren navegador, servidor ni base de datos.

Las pruebas de integración mantienen las comprobaciones de HTTP, Identity, autorización y SQLite.

Los escenarios Gherkin expresan ejemplos de aceptación y los ejecutan mediante Reqnroll contra la aplicación real en un servidor de prueba HTTP con SQLite temporal.

No simulan un navegador gráfico ni sustituyen la revisión visual o la prueba del ZIP publicado.

El script de reproducción del manual histórico exporta la referencia I01.1 del repositorio local, sin mezclarla con las pruebas nuevas ni cambiar sus capturas o resultados del 28/11.

Por eso conserva su solución original y su batería de diecisiete casos; la guía de calidad documenta por separado la estructura actual de tres suites.



La única refactorización de comportamiento productivo extrae del arranque las reglas existentes de puerto y apertura del navegador en `LocalStartupConfiguration`.

Se conservan el puerto predeterminado 5187, la prioridad de las variables existentes, el intervalo de puertos válido, los mensajes y las opciones de apertura.

El enlace de escucha sigue limitado a la dirección de bucle local.

`OfficeTime` conserva su implementación y se prueba con fechas explícitas en invierno, verano, cambio de jornada y horario de verano de Madrid.

Las expectativas proceden de los contratos existentes, no se calculan utilizando el mismo código que se somete a prueba.



## Criterios de aceptación de esta ampliación



- La referencia de diecisiete pruebas de integración debe pasar antes de modificar el proyecto.

- Las pruebas unitarias deben cubrir límites de puerto, prioridad de configuración, opciones de apertura, campos requeridos y sus longitudes, y representación del último acceso.

- Los escenarios Gherkin deben ejecutarse y comprobar ambos perfiles, rechazo del empleado, credenciales incorrectas, salida y persistencia tras reiniciar.

- Cada escenario de integración y aceptación utiliza datos temporales propios; un escenario no depende del resultado de otro.

- La cobertura debe informar del código ejecutable propio, con detalle de líneas y ramas y exclusiones explícitas de archivos generados.

- La mutación debe introducir cambios en reglas actuales seleccionadas y producir un informe local con mutantes detectados, supervivientes y no cubiertos.

- Los umbrales, filtros y exclusiones deben quedar versionados; no se rebajan para ocultar fallos.

- Los informes históricos de la versión I01.1, las entregas aprobadas y los estados del backlog se conservan como registros de su fecha.



## Trazabilidad



| Comportamiento actual | Referencia aprobada | Comprobaciones |

|---|---|---|

| Arranque local y persistencia técnica | Arranque local y persistencia; arquitectura | Puerto, recursos locales, reinicio, almacenamiento y paquete |

| Acceso y salida | Inicio y cierre de sesión | Formulario, perfiles, errores, bloqueo y antifalsificación |

| Protección de Administración y perfil propio | Permisos según el perfil, subconjunto actual | Acceso directo, rechazo y ausencia de datos restringidos |

| Presentación del último acceso | Persistencia técnica del acceso | Madrid, fechas, cultura, cambio de jornada y reinicio |



Los criterios completos de arranque y permisos continúan pendientes de las funciones de reservas, plano e informes que todavía no existen.

La ampliación de pruebas aporta evidencia parcial a la tarea de pruebas integradas; no la declara terminada.



## Referencias de las herramientas



- [Buenas prácticas de pruebas unitarias de .NET](https://learn.microsoft.com/dotnet/core/testing/unit-testing-best-practices).

- [Configuración de proyectos Reqnroll](https://docs.reqnroll.net/latest/installation/setup-project.html).

- [Cobertura con Coverlet](https://learn.microsoft.com/dotnet/core/testing/unit-testing-code-coverage).

- [Configuración de Stryker.NET](https://stryker-mutator.io/docs/stryker-net/configuration/).



## Ejecutar las comprobaciones



Desde la raíz del repositorio, con el SDK indicado en `global.json` y PowerShell 7:



```powershell

./scripts/validar.ps1

./scripts/validar.ps1 -Mutacion

```



La primera orden restaura con los archivos de bloqueo, compila Release y ejecuta por separado las tres suites con Coverlet.

La segunda añade la restauración de herramientas locales y la ejecución de Stryker.

La restauración inicial necesita acceso a NuGet; estas herramientas de desarrollo no son dependencias del ZIP del evaluador.

Las versiones quedan fijadas: xUnit 2.9.3, Coverlet 6.0.4, Reqnroll.xUnit 3.3.4 y Stryker 5.1.0.



Cada ejecución crea una carpeta nueva bajo `artifacts/calidad`, con TRX, cobertura JSON/Cobertura y `resumen.json` / `resumen.html`.

No se mezclan resultados de distintas ejecuciones ni se promedian porcentajes entre suites.

Las líneas se unen por archivo y número; las ramas, por archivo, método y posición.

Las copias idénticas que VSTest crea de un mismo adjunto se comprueban por huella y se leen una sola vez.

Un informe ausente o una copia contradictoria provoca un error.



Para ejecutar solo una capa:



```powershell

dotnet test tests/Nexo.UnitTests -c Release

dotnet test tests/Nexo.Web.Tests -c Release

dotnet test tests/Nexo.AcceptanceTests -c Release

```



Los `.feature` de `tests/Nexo.AcceptanceTests/Features` son editables.

Reqnroll genera su código en `obj`; los archivos generados no se editan ni se incluyen en Git.

La factoría compartida está en `tests/Support/NexoFactory.cs` y se enlaza en los dos proyectos que necesitan HTTP y SQLite.



## Interpretar cobertura y mutación



`testing/coverage.runsettings` limita la medición al ensamblado propio de Nexo y explicita las exclusiones de código generado.

No excluye el código asíncrono ni los modelos de página escritos a mano.

`testing/quality-policy.json` exige todas las pruebas superadas, sin omisiones, y cobertura completa de líneas y ramas de las dos pequeñas reglas aisladas de configuración y presentación horaria.

Ese umbral es local a esas reglas; la cobertura del conjunto se informa con su denominador completo, sin exigir un porcentaje universal ni presentarla como cobertura del backlog.

Los atributos de validación, autorización y configuración de Identity también requieren pruebas de integración: la cobertura de líneas no demuestra por sí sola que estén correctamente declarados.



Se ejecutan dos perfiles de mutación independientes: `stryker-config.json` comprueba configuración del arranque y formato horario mediante las pruebas unitarias; `testing/stryker-acceso.json` comprueba el manejador de acceso mediante las pruebas de integración.

Ambos conservan el mismo umbral mínimo por separado; los escenarios Gherkin se ejecutan en la verificación normal y aportan cobertura, sin duplicar sus recorridos en cada mutante.

La política del navegador solo se muta en el proyecto unitario, que no inicia la aplicación ni puede abrir ventanas.

Stryker prueba ensamblados instrumentados temporales; no se distribuyen al evaluador.

El umbral mínimo de detección se fija en el 80 % antes de la primera ejecución y no se reduce para forzar un aprobado.

Cada superviviente o mutante no cubierto debe revisarse: puede señalar una expectativa ausente o una mutación equivalente.

Las reservas, procesos automáticos, migraciones y demás archivos no seleccionados no tienen una puntuación de mutación por esta ejecución.

Los informes son locales; no se suben al servicio de Stryker ni se publican en GitHub.



## Procedimiento de revisión



Antes de aceptar una iteración, revisar reglas y resultados esperados, ejecutar las pruebas y examinar los rechazos, además del recorrido correcto.

Conservar versión de fuentes, comandos, datos, resultados y problemas observados.

Repetir las pruebas del ZIP si se modifica el arranque o el empaquetado, y la revisión visual si se modifica la interfaz.

Un cambio de los criterios, umbrales, exclusiones o pruebas debe explicar su motivo; eliminar una comprobación no equivale a corregir el producto.

Contrasto el comportamiento con los criterios de aceptación y documento los resultados.



## Revisión de las primeras mutaciones



La primera ejecución conjunta de tres proyectos se interrumpió sin una puntuación final y no se utiliza como evidencia de aceptación.

Se separaron los perfiles unitario y de acceso para aislar sus dependencias, evitar que una mutación de la política de apertura se ejecute dentro del servidor y reducir recorridos redundantes.

Se conserva el umbral del 80 % en cada perfil.



El perfil de acceso identificó carencias concretas de comprobación: un nombre de usuario que contiene arroba, la ausencia de caducidad persistente en la cookie y la omisión completa de campos en la petición.

Se añadieron pruebas observables de esos contratos, sin cambiar el acceso ni añadir registro de usuarios.

La cuenta de alias se crea únicamente en SQLite temporal para la prueba; no incorpora mantenimiento ni cuentas nuevas al producto.

También se refuerzan formularios inválidos, nombres con espacios, correo inexistente y acceso a la pantalla de entrada cuando la sesión ya existe.

Una segunda revisión detectó que buscar un texto en todo el HTML podía encontrarlo en `data-val-required`, aunque el error no se mostrase.

Las comprobaciones de errores se reforzaron para leer los elementos del resumen de validación renderizado; se aplica el mismo criterio a integración y Gherkin.



Dos cambios tienen el mismo resultado observable en el contexto actual y se mantienen como supervivientes revisados, sin exclusiones nuevas:



- Sustituir `es-ES` por la cultura invariante mantiene el formato numérico `dd/MM/yyyy · HH:mm` con los mismos separadores y calendario.

- Sustituir la clave vacía del error de credenciales por otra clave conserva el mismo mensaje en el resumen de validación configurado con `All`; el código no consulta posteriormente esa clave.



Estas equivalencias se revisarán si cambia el formato, la vista de errores o el tratamiento del estado de validación.

No se escriben pruebas acopladas al detalle interno únicamente para aumentar una puntuación.



[Resultados comprobados del 29/11/2026](resultados-20261129.md).



El agregador también tiene una comprobación independiente de controles negativos:



```powershell

./testing/comprobar-controles.ps1 -Resultados ./artifacts/calidad/CARPETA_DE_LA_EJECUCION

```



Genera copias identificadas como datos de control y exige rechazos concretos para una suite ausente, prueba fallida, cobertura crítica insuficiente, regla ausente, ramas sin instrumentar y adjuntos contradictorios.

Conserva intactos los informes originales y no confunde esas copias alteradas con pruebas ejecutadas de la aplicación.

