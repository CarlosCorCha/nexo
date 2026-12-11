# Nexo Oficinas híbridas

Aplicación académica para coordinar la asistencia a una oficina híbrida.
La versión actual permite arrancar en Windows x64, conservar los datos en SQLite y acceder con los perfiles Empleado y Administrador. Incluye los catálogos de organización, empleados y equipos; el plano y el circuito de reservas siguen pendientes.

## Evaluar la entrega

1. Descargar el ZIP ejecutable de [I02, organización y empleados](https://github.com/CarlosCorCha/nexo/releases/tag/I02-revision-20261211), o de [I03, avance de equipos](https://github.com/CarlosCorCha/nexo/releases/tag/I03-equipos-20261211). La [guía de equipos](docs/iteraciones/equipos-03.md) contiene el recorrido de revisión.
2. [Product Backlog y seguimiento](https://github.com/users/CarlosCorCha/projects/1).
3. [Arquitectura](docs/arquitectura.md), [implementación y SQLite](docs/implementacion.md) y [pruebas reproducibles](docs/pruebas.md).

La [entrega del 30/11, con documentos y vídeo](docs/entregas/final-20261130.md), conserva su referencia I01.1.

## Ejecutar la aplicación

Extraer el ZIP autocontenido completo en una carpeta con escritura y ejecutar `INICIAR.cmd`.
La aplicación utiliza `http://127.0.0.1:5187`; mantener abierta la consola.
Las cuentas ficticias de Carlos y Ana se indican en la pantalla de acceso. Los datos se conservan en `Datos` al reiniciar.

## Desarrollar

Requiere el SDK .NET 10 fijado en `global.json`.

```powershell
dotnet restore Nexo.sln --locked-mode
dotnet run --project src/Nexo.Web --no-launch-profile
./scripts/validar.ps1 -Resultados ./artifacts/pruebas-nuevas
```

La [documentación de pruebas](docs/pruebas.md) explica publicación, validación y procedencia de resultados.
Las [fuentes documentales y evidencias](soporte/README.md) permiten profundizar en el seguimiento.

## Seguimiento y herramientas

Priorizo el trabajo y contrasto el incremento con sus criterios de aceptación.
Utilizo Codex para generar y revisar propuestas de implementación, pruebas y documentación y para ejecutar comprobaciones automatizadas.

## Estado del 11 de diciembre

[Segunda iteración](docs/iteraciones/iteracion-02.md): organización y empleados aceptados por Carlos el 11/12; ajuste de calendario aceptado por el profesor según confirmación de Carlos. Cierre formal previsto el 14, con informe y vídeo todavía pendientes.
La revisión técnica del 11 actualiza dependencias y corrige las cuatro zonas de demostración, sin modificar bases existentes durante el arranque ordinario. La copia de I02 queda separada de la [preparación de equipos para I03](docs/iteraciones/equipos-03.md).

Equipos incorpora alta, consulta, cambio y baja lógica, sin editor de pertenencias; está pendiente de aceptación personal. Pasan 170 pruebas y doce controles del ZIP local. El [borrador de I03](docs/iteraciones/iteracion-03.md) mantiene el alcance y las estimaciones; su calendario se concretará el 14.

Código, capturas, documentación y ZIP de revisión publicados el 11/12 con autorización expresa. [Descarga I02](https://github.com/CarlosCorCha/nexo/releases/tag/I02-revision-20261211) · [Avance de equipos I03](https://github.com/CarlosCorCha/nexo/releases/tag/I03-equipos-20261211). Las Releases incluyen ZIP ejecutable y manifiesto; las ramas publicadas conservan cada versión. Las etiquetas de las Releases fijan las fuentes de cada paquete. La integración de los cambios se registra en el [PR #68](https://github.com/CarlosCorCha/nexo/pull/68).
