# Nexo · Oficinas híbridas

## Evaluación de la primera entrega · 30/11/2026

Referencia técnica **I01.1 del 28/11**, cierre documental **30/11**.
Se implementan arranque local, persistencia técnica y acceso con Empleado y Administrador.
Plano, reservas, catálogos y automatismos mantienen sus criterios pendientes.

- [Índice de entrega, paquete y resultados vigentes](docs/entregas/final-20261130.md).
- [Planificación 1 · versión 1.8](docs/iteraciones/iteracion-01.md).
- [Informe 1 y Planificación 2 · versión 1.6](docs/iteraciones/cierre-01.md).
- [Matriz de criterios y remanentes](docs/iteraciones/trazabilidad-01.md).
- [Primera iteración](https://github.com/users/CarlosCorCha/projects/1/views/3) · [Segunda iteración](https://github.com/users/CarlosCorCha/projects/1/views/4).
- [Vídeo aprobado del 29/11 · 3 min 43 s](https://github.com/CarlosCorCha/nexo/releases/download/I01.1/Nexo-I01-informe-1.mp4).

Se mantienen 16 h estimadas en la primera planificación, 32 h estimadas revisadas en la segunda (línea base anterior de 14 h) y 12 h personales confirmadas el 29/11, de las que 9 carecen de desglose por tarea.
El avance es **6/121 PH (4,96 %)**; no equivale a cobertura funcional total.
La primera iteración dura seis días y su solicitud de excepción no tiene aceptación expresa registrada.
La segunda conserva el periodo 1–10/12, con [reestimación por tarea](docs/iteraciones/reestimacion-02.md), el caso A09 de baja de organización y [escenarios, riesgos y registro prospectivo](docs/iteraciones/iteracion-02.md).

Aplicación académica para coordinar la asistencia a una oficina híbrida.
El primer incremento implementa arranque local, persistencia y acceso con dos perfiles.
El plano, las reservas, los catálogos y los automatismos se desarrollarán conforme al backlog aprobado.

## Probar el paquete de Windows

Extrae el ZIP completo en una carpeta con escritura y ejecuta `INICIAR.cmd`.
Se abre `http://127.0.0.1:5187`; mantén abierta la consola mientras utilizas Nexo.
El paquete incluye el runtime .NET para Windows x64 y recursos locales, sin servicios cloud.
Los datos se crean en `Datos` junto al ejecutable y se conservan al reiniciar.

| Persona | Usuario | Contraseña de demostración | Perfil |
|---|---|---|---|
| Carlos | `carlos` | `Nexo.Carlos2026!` | Empleado |
| Ana | `ana` | `Nexo.Ana2026!` | Administrador |

Son cuentas ficticias; no contienen datos ni credenciales de empresa.
Entra como Carlos y consulta el perfil; cierra sesión y repite como Ana para comprobar la consulta de administración.
Carlos no puede acceder por URL directa a `/Administracion`.

## Desarrollar y verificar

Requiere el SDK .NET 10 indicado en `global.json`.

```powershell
dotnet restore Nexo.sln --locked-mode
dotnet run --project src/Nexo.Web --no-launch-profile
```

```powershell
./scripts/validar.ps1 -Resultados ./artifacts/pruebas-nuevas
dotnet tool restore
dotnet ef migrations list --project src/Nexo.Web
./scripts/publicar.ps1
```

`validar.ps1` ejecuta compilación y pruebas de integración sobre carpetas SQLite temporales.
`publicar.ps1` genera el ZIP autocontenido en `artifacts`; rechaza sobreescribir una publicación existente.
Se puede definir `NEXO_PORT` para elegir otro puerto y `NEXO_OPEN_BROWSER=0` para omitir la apertura del navegador.
`NEXO_DATA_DIR` permite una carpeta alternativa de datos.
Las migraciones se aplican al arrancar; no se precisa un comando de creación manual de base de datos.

## Documentación y seguimiento

- [Primera iteración y criterios pendientes](docs/iteraciones/iteracion-01.md).
- [Arquitectura y contratos](docs/arquitectura.md).
- [Manual de implementación y evidencias](docs/manual/README.md).
- [Tablero de la primera iteración](https://github.com/users/CarlosCorCha/projects/1/views/3).
- [Backlog aprobado](https://github.com/users/CarlosCorCha/projects/1).

Carlos prioriza y verifica el incremento antes de aceptarlo.
Se utiliza asistencia de Codex para implementar, comprobar y documentar el software.

## Versión de referencia de la primera entrega

I01.1, comprobada el 28 de noviembre de 2026, incorpora la interfaz revisada y conserva el alcance de acceso y persistencia técnica.
La rama principal contiene las fuentes de referencia tras la integración de la revisión.
El paquete que acompaña a la entrega es `Nexo-I01.1-win-x64.zip`.
Se entrega en la carpeta de la asignatura; su SHA-256 y las huellas de las fuentes constan en el [manifiesto de versión](docs/entregas/I01.1.json).
Los paquetes anteriores y el ZIP de reproducción del manual son evidencias históricas identificadas en ese manifiesto.

- [Criterio aprobado, comprobación, resultado y remanente](docs/iteraciones/trazabilidad-01.md).
- [Diecisiete pruebas de integración y doce comprobaciones del ZIP](docs/manual/verificacion-I01.1.json).
- [Informe de avance y próxima planificación](docs/iteraciones/cierre-01.md).
- [Guía de creación y decisiones de implementación](docs/manual/creacion-paso-a-paso.md).

Las capturas nuevas se incluyen en el manual Word y PDF; se mantienen locales mientras su publicación externa no esté autorizada.
## Registro histórico de preparación del 29 de noviembre

El [vídeo de avance de 3 min 43 s](https://github.com/CarlosCorCha/nexo/releases/download/I01.1/Nexo-I01-informe-1.mp4) está aprobado por Carlos y publicado con acceso sin sesión.
La [Planificación 1](docs/iteraciones/iteracion-01.md) mantiene ocho elementos, veintiuna tareas y dieciséis horas estimadas.
El [Informe 1 y la Planificación 2](docs/iteraciones/cierre-01.md) registran doce horas personales acumuladas, tres elementos completos y cinco parciales.
La segunda iteración está planificada del **1 al 10/12**, con siete elementos, diecinueve tareas y catorce horas estimadas; el plazo del aula es el 13/12.
El [registro público de la repetición del ZIP](docs/manual/verificacion-20261129.json) conserva sus doce comprobaciones correctas.
La declaración breve de uso de herramientas está incorporada al informe. El envío al aula sigue pendiente.
Las notas y resultados del 27 y 28/11 se conservan como registros históricos.



Para vincular nuevas pruebas y paquetes a una misma versión, seguir el [protocolo de evidencias](docs/verificacion.md). El manual vigente y el histórico fechado están separados; la declaración de uso de IA se conserva en el informe.
