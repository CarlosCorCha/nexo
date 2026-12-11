param([switch]$Mutacion,[string]$Resultados = '')
$ErrorActionPreference = 'Stop'
& (Join-Path $PSScriptRoot 'calidad.ps1') -Mutacion:$Mutacion -Resultados $Resultados
