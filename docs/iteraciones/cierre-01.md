# Informe 1 y planificación 2 de Nexo

Versión documental 1.2 preparada el 30/11/2026. Cierre documental de la primera iteración, periodo 25–30/11/2026. Referencia técnica I01.1 verificada originalmente el 28/11.

El incremento ejecuta Nexo desde una carpeta Windows x64, conserva los datos técnicos en SQLite y permite acceder y salir con Carlos como empleado y Ana como administradora.
El plano, las reservas, los catálogos y los automatismos conservan sus criterios pendientes.

## Estado y trazabilidad

| Elemento | Estado al 30/11 |
|---|---|
| GE01 | Hecho |
| GE02 | En curso |
| ET01 | Hecho |
| ET02 | En curso |
| ET05 | En curso |
| HU01 | En curso |
| HU02 | Hecho |
| HU03 | En curso |

Avance general: 6 de 121 PH, 5,0 % redondeado; no se computan aportaciones parciales.
Se conservan los diecinueve criterios originales y las veintiuna tareas, con las veintiuna tareas del subconjunto completadas al 29/11. Las dos tareas de informe y revisión con vídeo se completan en esta fecha; el corte técnico del 28/11 se conserva como histórico.
[Matriz de criterios, tareas y actualización del cierre del 30/11](trazabilidad-01.md).

## Evidencias de la versión

Compilación Release del 28/11: cero errores y advertencias; diecisiete pruebas de integración y doce comprobaciones del ZIP correctas.
La revisión visual del paquete comprende acceso, perfil, administración y adaptación móvil.
El 29/11 se han repetido las doce comprobaciones sobre el mismo ZIP, todas correctas.
No se atribuyen al ZIP I01.1 métricas de pruebas del código de trabajo posterior.
[Código de referencia](https://github.com/CarlosCorCha/nexo/tree/d3cd4f3576354fd0f5496f30299214242a5e278e) · [Resultados](../manual/verificacion-I01.1.json) · [Manifiesto y SHA-256](../entregas/I01.1.json).

## Esfuerzo y calendario

La planificación conserva 16 horas estimadas para el conjunto de tareas.
Carlos confirma 12 horas personales acumuladas al 29/11, incluyendo las 2 horas de planificación y 1 de pruebas comunicadas antes; las 9 restantes no se distribuyen artificialmente por tarea.
Los ámbitos son distintos y no permiten calcular una desviación de cuatro horas ni una mejora de productividad.
El primer periodo conserva su inicio real del 25/11 y se cierra documentalmente el 30/11, con la comprobación final del incremento.
El periodo de la primera iteración técnica comprende del 25 al 30 de noviembre de 2026, seis días naturales, para ajustar el arranque al plazo de entrega. Solicito la aceptación excepcional de esta duración, inferior al intervalo requerido de siete a veintiún días. La segunda iteración se mantiene del 1 al 10 de diciembre.

## Problemas y retrospectiva

El calendario inicial terminaba el 8/12 y se corrigió al plazo del aula, sin prórroga.
La revisión visual inicial no demostraba permisos ni reinicio; se completaron ambas comprobaciones con resultado correcto.
El ZIP autocontenido y las dos cuentas ficticias facilitan evaluar el incremento.
La siguiente iteración registrará desde el principio criterio, escenario, resultado y versión; los remanentes seguirán abiertos.

## Próxima planificación

La [segunda iteración](iteracion-02.md) se ejecutará del 1 al 10/12, antes del plazo del aula del 13/12.
Incluye siete elementos originales, diecinueve tareas y catorce horas estimadas: modelo completo, datos de demostración y mantenimientos de organización y empleados, con validaciones, autorización y persistencia.
Se programan dos de los cinco CRUD aprobados; no se amplía el alcance.
El cierre permite la tercera iteración del 11 al 17/12 y mantiene el parón del 18/12 al 6/1.

## Uso de herramientas

He utilizado Codex como apoyo para la implementación, la interfaz, las pruebas y la documentación del incremento. He dirigido la planificación y realizado pruebas de uso con los dos perfiles de demostración. Las decisiones de alcance y la comprobación final de la entrega me corresponden.

El PDF conserva una selección de dos solicitudes técnicas reales; no constituye una transcripción completa de la conversación.

## Vídeo de avance

[Descargar y reproducir el vídeo de 3 min 43 s](https://github.com/CarlosCorCha/nexo/releases/download/I01.1/Nexo-I01-informe-1.mp4).
Vídeo aprobado por Carlos y publicado el 29/11/2026.
Página pública y descarga verificadas sin iniciar sesión; el archivo coincide por SHA-256 con el aprobado.
[Página de publicación y huella](https://github.com/CarlosCorCha/nexo/releases/tag/I01.1).

## Presentación en el aula

Informe y planificación siguiente preparados en un único PDF.
La Planificación 1 se presenta en su actividad independiente.
Los textos del aula incluyen los enlaces de seguimiento, código y vídeo correspondientes.
No se ha registrado un envío al aula.

## Registro histórico de la revisión previa del 29/11

Comprobaciones ejecutadas el **29/11/2026**, previas al cierre previsto del 30/11.
Estado en esa fecha: revisión previa completada; el cierre del periodo y el envío estaban pendientes.
El mismo ZIP supera doce comprobaciones con acceso local. El recorrido en navegador verifica Carlos, Ana, Administración, cierre de sesión y conservación del perfil tras reiniciar.
Las dos vistas y el código son accesibles sin sesión; la descarga pública del vídeo conserva su SHA-256.
[Resultados de esta revisión previa](../manual/revision-previa-cierre-20261130.json).
Las evidencias técnicas anteriores y las doce horas personales confirmadas el 29/11 mantienen sus fechas y ámbito.

## Cierre del 30/11/2026

Se ejecutan hoy doce comprobaciones del mismo ZIP I01.1 y un recorrido real con ambos perfiles, acceso directo restringido, reinicio y salida, con resultado correcto.
La fecha del informe y de la revisión de la planificación pasa al 30/11; las pruebas y el vídeo anteriores conservan sus fechas.
Las doce horas personales siguen siendo el total confirmado el 29/11; no se añaden horas sin confirmación.
El cierre documental de la primera iteración queda completado; la gestión transversal continúa para las siguientes iteraciones y el envío al aula permanece pendiente.
[Resultados del cierre](../manual/verificacion-cierre-20261130.json) · [Cronología y calendario vigente](../entregas/cierre-20261130.md).
