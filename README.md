# Nexo Oficinas híbridas

Aplicación académica para coordinar la asistencia a una oficina híbrida.
El incremento I01.1 permite arrancar en Windows x64, conservar los datos técnicos en SQLite y acceder con los perfiles Empleado y Administrador.

## Evaluar la entrega

1. [Documentos, aplicación y vídeo de la entrega del 30/11](docs/entregas/final-20261130.md).
2. [Product Backlog y seguimiento](https://github.com/users/CarlosCorCha/projects/1).
3. [Arquitectura](docs/arquitectura.md), [implementación y SQLite](docs/implementacion.md) y [pruebas reproducibles](docs/pruebas.md).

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

## Iteración en curso

[Segunda iteración, revisión del 2/12](docs/iteraciones/iteracion-02.md): inicio real 2/12, revisión personal prevista 11/12 y cierre previsto 14/12. Se mantienen 19 tareas y 32 h estimadas. El [modelo de datos](docs/modelo-datos.md) sirve de base al [avance de catálogos preparado para revisión](docs/iteraciones/catalogos-02.md). El circuito de reservas conserva su trabajo pendiente.

Código de la segunda iteración preparado en local; publicación en GitHub pendiente de autorización expresa para las cuentas ficticias de demostración. La referencia publicada I01.1 permanece separada.

### Avance posterior del 2 de diciembre

[Guía del incremento de catálogos](docs/iteraciones/catalogos-02.md): organización, empleados y restablecimiento preparados para revisar. Pasan 141 pruebas y doce controles del ZIP local final. La revisión personal del 11 y el cierre del 14 siguen pendientes; la publicación del código continúa pendiente de autorización expresa para las cuentas ficticias.
