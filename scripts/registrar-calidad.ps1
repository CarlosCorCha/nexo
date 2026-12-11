param(
    [Parameter(Mandatory=$true)][string]$Resultados,
    [Parameter(Mandatory=$true)][string]$Controles,
    [Parameter(Mandatory=$true)][string]$PruebaPaquete,
    [Parameter(Mandatory=$true)][string]$Nombre
)
$ErrorActionPreference = 'Stop'
$qualityRepo = Split-Path $PSScriptRoot -Parent
if ($Nombre -notmatch '^[a-z0-9-]+$') { throw 'Utiliza un nombre de registro sin rutas ni caracteres especiales.' }
$qualityDestination = Join-Path $qualityRepo ('soporte\evidencias\calidad\'+$Nombre)
if ((Test-Path -LiteralPath ($qualityDestination+'.json')) -or (Test-Path -LiteralPath ($qualityDestination+'.md'))) { throw 'El registro ya existe; no se sobrescriben evidencias históricas.' }
$qualityResults = [IO.Path]::GetFullPath($Resultados)
$qualityReport = Get-Content -LiteralPath (Join-Path $qualityResults 'resumen.json') -Raw | ConvertFrom-Json
$qualityMutation = Get-Content -LiteralPath (Join-Path $qualityResults 'mutacion\resumen-mutacion.json') -Raw | ConvertFrom-Json
$qualityControls = @(Get-Content -LiteralPath $Controles -Raw | ConvertFrom-Json)
$qualityPackage = Get-Content -LiteralPath $PruebaPaquete -Raw | ConvertFrom-Json
if ($qualityReport.estado -ne 'Correcto' -or $qualityMutation.estado -ne 'Correcto' -or $qualityMutation.perfiles.Count -ne 2) { throw 'Falta una ejecución completa y correcta de pruebas, cobertura y los dos perfiles de mutación.' }
if ($qualityControls.Count -ne 7 -or @($qualityControls | Where-Object correcto -ne $true).Count) { throw 'Falta la comprobación de los siete controles del agregador.' }
if ($qualityPackage.comprobaciones.Count -lt 12 -or @($qualityPackage.comprobaciones | Where-Object correcta -ne $true).Count) { throw 'Falta una comprobación correcta del paquete publicado.' }
$qualitySurvivors = @()
foreach ($profile in $qualityMutation.perfiles) {
    $raw = Get-Content -LiteralPath $profile.informe -Raw | ConvertFrom-Json -AsHashtable
    foreach ($file in $raw.files.GetEnumerator()) {
        foreach ($mutant in $file.Value.mutants) {
            if ($mutant.status -notin @('Survived','NoCoverage')) { continue }
            $relative = [IO.Path]::GetRelativePath($qualityRepo,$file.Key).Replace('\','/')
            $reason = $null
            if ($relative.EndsWith('/Infrastructure/OfficeTime.cs') -and $mutant.location.start.line -eq 9 -and $mutant.replacement -eq '""') {
                $reason = 'Cultura invariante y es-ES producen el mismo formato numérico con el patrón actual; equivalencia revisada.'
            }
            if ($relative.EndsWith('/Pages/Acceso/Entrar.cshtml.cs') -and $mutant.location.start.line -eq 30 -and $mutant.replacement -eq '"Stryker was here!"') {
                $reason = 'Cambiar la clave del error no altera el mensaje mostrado por el resumen All ni se consulta después; equivalencia revisada en el contexto actual.'
            }
            if (-not $reason -or $mutant.status -ne 'Survived') { throw ('Mutante pendiente de revisión: '+$relative+' '+$mutant.id) }
            $qualitySurvivors += [pscustomobject]@{perfil=$profile.perfil;archivo=$relative;id=$mutant.id;linea=$mutant.location.start.line;estado=$mutant.status;reemplazo=$mutant.replacement;revision=$reason}
        }
    }
}
$qualityEvidencePaths = @((Join-Path $qualityResults 'resumen.json'),(Join-Path $qualityResults 'resumen.html'),(Join-Path $qualityResults 'mutacion\resumen-mutacion.json'),$Controles,$PruebaPaquete)
$qualityEvidencePaths += @($qualityMutation.perfiles | ForEach-Object informe)
$qualityEvidence = @($qualityEvidencePaths | ForEach-Object { [pscustomobject]@{archivo=[IO.Path]::GetRelativePath($qualityRepo,[IO.Path]::GetFullPath($_)).Replace('\','/');sha256=(Get-FileHash -LiteralPath $_ -Algorithm SHA256).Hash.ToLowerInvariant()} })
$qualitySources = [ordered]@{}
foreach ($source in (Get-ChildItem -LiteralPath (Join-Path $qualityRepo 'src'),(Join-Path $qualityRepo 'tests'),(Join-Path $qualityRepo 'scripts'),(Join-Path $qualityRepo 'testing') -File -Recurse | Where-Object { $_.FullName -notmatch '[\\/](bin|obj)[\\/]' -and $_.Extension -in @('.cs','.csproj','.json','.feature','.runsettings','.ps1') } | Sort-Object FullName)) {
    $relative = [IO.Path]::GetRelativePath($qualityRepo,$source.FullName).Replace('\','/')
    $bytes = [Text.Encoding]::UTF8.GetBytes([IO.File]::ReadAllText($source.FullName).Replace("`r`n","`n"))
    $qualitySources[$relative] = [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($bytes)).ToLowerInvariant()
}
foreach ($relative in @('.config/dotnet-tools.json','Directory.Build.props','global.json','Nexo.sln','stryker-config.json')) {
    $bytes = [Text.Encoding]::UTF8.GetBytes([IO.File]::ReadAllText((Join-Path $qualityRepo $relative)).Replace("`r`n","`n"))
    $qualitySources[$relative] = [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($bytes)).ToLowerInvariant()
}
$qualityRecord = [ordered]@{
    fechaRegistroUtc=[DateTimeOffset]::UtcNow.ToString('o');alcance='Acceso y persistencia técnica actuales; no se implementan funciones nuevas ni se cambian criterios del backlog.';
    base='La referencia inicial ejecutó correctamente las diecisiete pruebas de integración existentes.';
    suites=$qualityReport.suites;cobertura=$qualityReport.cobertura;exclusiones=$qualityReport.exclusiones;
    mutacion=$qualityMutation;supervivientesRevisados=$qualitySurvivors;controles=$qualityControls;
    paquete=[ordered]@{archivo=[IO.Path]::GetFileName($qualityPackage.paquete);sha256=(Get-FileHash -LiteralPath $qualityPackage.paquete).Hash.ToLowerInvariant();fechaPruebaUtc=$qualityPackage.fechaUtc;comprobaciones=$qualityPackage.comprobaciones;estado='Paquete de verificación de esta refactorización; no sustituye la referencia histórica I01.1.'};
    evidencias=$qualityEvidence;fuentesNormalizadasLF=$qualitySources;limites=$qualityReport.limites
}
$qualityRecord | ConvertTo-Json -Depth 15 | Set-Content -LiteralPath ($qualityDestination+'.json') -Encoding utf8
$qualityLines = @('# Resultados de calidad de Nexo','',('Registro UTC: '+$qualityRecord.fechaRegistroUtc),$qualityRecord.alcance,'',
    '| Capa | Casos correctos | Fallidos u omitidos |','|---|---:|---:|')
$qualityLines += @($qualityReport.suites | ForEach-Object { '| '+$_.suite+' | '+$_.correctas+' | '+$_.sinSuperar+' |' })
$qualityLines += @('',('Cobertura combinada: '+$qualityReport.cobertura.porcentajeLineas+' % de líneas y '+$qualityReport.cobertura.porcentajeRamas+' % de ramas.'),
    'Configuración del arranque y formato horario: 100 % de líneas y ramas en las dos reglas aisladas. La cobertura global no mide el porcentaje del proyecto académico completado.','',
    '| Perfil de mutación | Detectados / válidos | Puntuación |','|---|---:|---:|')
$qualityLines += @($qualityMutation.perfiles | ForEach-Object { '| '+$_.perfil+' | '+$_.detectados+' / '+$_.validos+' | '+$_.puntuacion+' % |' })
$qualityLines += @('',('Se superan los siete controles del agregador y las '+$qualityPackage.comprobaciones.Count+' comprobaciones del paquete publicado.'),
    'Los supervivientes se conservan en la puntuación, con su revisión; no se han añadido exclusiones ni rebajado el umbral.','')
$qualityLines += @($qualitySurvivors | ForEach-Object { '- '+$_.archivo+':'+$_.linea+' — '+$_.revision })
$qualityLines += @('','[Guía, comandos, exclusiones y procedimiento](README.md).',('[Registro estructurado y huellas]('+ $Nombre +'.json).'),
    '','Los informes históricos I01.1 y las entregas aprobadas permanecen intactos. La revisión visual y aceptación final corresponden a Carlos; estos resultados no sustituyen esa aceptación.')
$qualityLines -join "`n" | Set-Content -LiteralPath ($qualityDestination+'.md') -Encoding utf8
Write-Output ('Registro conservado: '+$qualityDestination)
