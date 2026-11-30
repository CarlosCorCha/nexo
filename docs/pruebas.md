# Pruebas y procedencia de evidencias

Los registros históricos y el ZIP I01.1 se conservan sin cambios.
Una reconstrucción sirve para reproducir las comprobaciones; no sustituye al binario histórico ni a sus fechas.

## Referencia de esta entrega

I01.1 conserva su compilación, 17 pruebas de integración y doce comprobaciones de paquete. Los resultados incluyen sus fechas y la huella del ZIP.
La estrategia de pruebas unitarias, escenarios Gherkin, cobertura y mutación se incorporará con las versiones que incluyan sus fuentes y configuraciones.

## Nuevas ejecuciones

Ejecutar desde una copia Git con el SDK fijado en global.json y las fuentes de aplicación, pruebas y configuración versionadas y sin cambios.
Los scripts registran el commit y una huella determinista de esos archivos, normalizando CRLF a LF en texto.
Los cambios exclusivamente documentales o de automatización no se confunden con cambios de código del producto; las evidencias del informe deben compartir commit e identidad de fuentes.

```powershell
$run = Join-Path (Get-Location) ('artifacts/pruebas-' + [guid]::NewGuid().ToString('N'))
./scripts/validar.ps1 -Resultados $run
./scripts/publicar.ps1 -Version 'verificacion-nueva'
./scripts/probar-paquete.ps1 -Package './artifacts/Nexo-verificacion-nueva-win-x64.zip'
# Usar la ruta exacta de resultado.json impresa por la prueba anterior.
./scripts/generar-informe.ps1 -Trx "$run/iteracion-01.trx" -ResultadoPaquete 'RUTA-EXACTA/resultado.json' -Salida './artifacts/informe-nuevo.json'
```

Cada publicación requiere un nombre nuevo; cada validación y cada informe requieren una salida nueva.
La prueba del paquete conserva una carpeta exclusiva y los logs de su ejecución.
No se busca el resultado más reciente ni se sobrescriben los informes históricos.
El TRX tiene un archivo adyacente `.evidencia.json`; el ZIP publicado tiene otro con su identidad y huella.
La prueba del ZIP propaga esa procedencia y comprueba su huella antes y después de ejecutar.
El informe rechaza falta de contrato, commits o fuentes distintos, huellas incompatibles, pruebas fallidas u omitidas y comprobaciones del paquete incompletas.
No deduce revisión visual, aceptación docente ni horas personales de una salida automática.

## Revisión del paquete histórico

I01.1 puede probarse mediante `probar-paquete.ps1 -Package RUTA/Nexo-I01.1-win-x64.zip`.
Al no disponer del nuevo archivo de procedencia, su nuevo resultado se identifica como `vinculada: false` y no se admite en el informe combinado.
Su procedencia histórica sigue documentada por el [manifiesto I01.1](../soporte/evidencias/I01.1/manifiesto.json) y los registros originales, que no se convierten retrospectivamente al contrato nuevo.

## Datos de planificación

[reestimacion-02.json](../soporte/planificacion/reestimacion-02.json) es la fuente canónica del cambio de 14 a 32 h previstas.
El plan, cierre e índice de verificación la referencian por ruta relativa y SHA-256.
Las vistas Markdown y los documentos Word/PDF se generan a partir de esas fuentes.
Las 12 h reales confirmadas, los periodos y los casos pendientes no se reconstruyen ni cambian.
