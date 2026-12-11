param([Parameter(Mandatory=$true)][string]$Resultados)
$ErrorActionPreference = 'Stop'
$qualityRepo = Split-Path $PSScriptRoot -Parent
$qualityRoot = [IO.Path]::GetFullPath($Resultados)
$qualityPolicyPath = Join-Path $qualityRepo 'testing\quality-policy.json'
$qualityPolicy = Get-Content -LiteralPath $qualityPolicyPath -Raw | ConvertFrom-Json
if ($qualityPolicy.allowFailedTests -ne $false -or $qualityPolicy.allowSkippedTests -ne $false) {
    throw 'La política debe exigir que todas las pruebas se ejecuten y pasen.'
}
$qualitySuites = @()
$qualityFiles = @{}
$qualityErrors = [Collections.Generic.List[string]]::new()
foreach ($qualitySuite in $qualityPolicy.expectedSuites) {
    $qualitySuiteFolder = Join-Path $qualityRoot $qualitySuite
    $qualityTrx = Join-Path $qualitySuiteFolder 'resultado.trx'
    if (-not (Test-Path -LiteralPath $qualityTrx)) { throw ('Falta el resultado de '+$qualitySuite) }
    [xml]$qualityTestXml = Get-Content -LiteralPath $qualityTrx -Raw
    $qualityCounters = $qualityTestXml.TestRun.ResultSummary.Counters
    $qualityTotal = [int]$qualityCounters.total
    $qualityPassed = [int]$qualityCounters.passed
    $qualityFailed = [int]$qualityCounters.failed
    if ($qualityTotal -le 0 -or $qualityPassed -ne $qualityTotal -or $qualityFailed -ne 0) {
        $qualityErrors.Add(('La suite {0} tiene pruebas fallidas, omitidas o no ejecutadas.' -f $qualitySuite))
    }
    $qualitySuites += [pscustomobject][ordered]@{suite=$qualitySuite;total=$qualityTotal;correctas=$qualityPassed;fallidas=$qualityFailed;sinSuperar=($qualityTotal-$qualityPassed);fechaUtc=([DateTimeOffset]::Parse($qualityTestXml.TestRun.Times.finish).ToUniversalTime().ToString('o'))}
    $qualityCoverageFiles = @(Get-ChildItem -LiteralPath $qualitySuiteFolder -Recurse -File -Filter 'coverage.json')
    if ($qualityCoverageFiles.Count -eq 0) { throw ('Falta el informe de cobertura de '+$qualitySuite) }
    # VSTest conserva una copia del adjunto tanto bajo el GUID como en TestRun/In.
    # Solo se acepta la duplicación si las copias son idénticas; no se promedian ni suman dos veces.
    $qualityCoverageHashes = @($qualityCoverageFiles | Get-FileHash -Algorithm SHA256 | Select-Object -ExpandProperty Hash -Unique)
    if ($qualityCoverageHashes.Count -ne 1) { throw ('Existen informes de cobertura diferentes dentro de '+$qualitySuite) }
    $qualityCoverage = Get-Content -LiteralPath $qualityCoverageFiles[0].FullName -Raw | ConvertFrom-Json -AsHashtable
    foreach ($qualityModule in $qualityCoverage.GetEnumerator()) {
        if (-not $qualityModule.Key.EndsWith('Nexo.Web.dll',[StringComparison]::OrdinalIgnoreCase)) { continue }
        foreach ($qualityDocument in $qualityModule.Value.GetEnumerator()) {
            $qualityRelative = [IO.Path]::GetRelativePath($qualityRepo,$qualityDocument.Key).Replace('\','/')
            if (-not $qualityRelative.StartsWith('src/Nexo.Web/')) { throw ('Fuente fuera del proyecto: '+$qualityRelative) }
            if (-not $qualityFiles.ContainsKey($qualityRelative)) { $qualityFiles[$qualityRelative] = @{lines=@{};branches=@{}} }
            $qualityFile = $qualityFiles[$qualityRelative]
            foreach ($qualityClass in $qualityDocument.Value.GetEnumerator()) {
                foreach ($qualityMethod in $qualityClass.Value.GetEnumerator()) {
                    foreach ($qualityLine in $qualityMethod.Value.Lines.GetEnumerator()) {
                        $qualityKey = [string]$qualityLine.Key
                        $qualityFile.lines[$qualityKey] = [long]$qualityFile.lines[$qualityKey] + [long]$qualityLine.Value
                    }
                    foreach ($qualityBranch in $qualityMethod.Value.Branches) {
                        $qualityKey = '{0}|{1}|{2}|{3}|{4}|{5}' -f $qualityMethod.Key,$qualityBranch.Line,$qualityBranch.Offset,$qualityBranch.EndOffset,$qualityBranch.Path,$qualityBranch.Ordinal
                        $qualityFile.branches[$qualityKey] = [long]$qualityFile.branches[$qualityKey] + [long]$qualityBranch.Hits
                    }
                }
            }
        }
    }
}
if ($qualityFiles.Count -eq 0) { throw 'La cobertura no contiene el código de Nexo.Web.' }
$qualityRows = @()
foreach ($qualityName in ($qualityFiles.Keys | Sort-Object)) {
    $qualityFile = $qualityFiles[$qualityName]
    $qualityLineCount = $qualityFile.lines.Count
    $qualityLineHit = @($qualityFile.lines.Values | Where-Object { $_ -gt 0 }).Count
    $qualityBranchCount = $qualityFile.branches.Count
    $qualityBranchHit = @($qualityFile.branches.Values | Where-Object { $_ -gt 0 }).Count
    $qualityRows += [pscustomobject][ordered]@{archivo=$qualityName;lineas=$qualityLineCount;lineasCubiertas=$qualityLineHit;ramas=$qualityBranchCount;ramasCubiertas=$qualityBranchHit;
        porcentajeLineas=$(if($qualityLineCount){[math]::Round(100*$qualityLineHit/$qualityLineCount,2)}else{$null});
        porcentajeRamas=$(if($qualityBranchCount){[math]::Round(100*$qualityBranchHit/$qualityBranchCount,2)}else{$null})}
}
foreach ($qualityGate in $qualityPolicy.criticalCoverage) {
    $qualityRow = $qualityRows | Where-Object archivo -eq $qualityGate.file
    if (-not $qualityRow) { $qualityErrors.Add(('No aparece la regla crítica '+$qualityGate.file)); continue }
    if ($qualityRow.lineas -le 0 -or $qualityRow.ramas -lt $qualityGate.minimumBranches) {
        $qualityErrors.Add(('Regla crítica sin líneas o ramas instrumentadas: '+$qualityGate.file))
    }
    # Se comparan cantidades exactas para que el redondeo no permita un falso aprobado.
    if (100*$qualityRow.lineasCubiertas -lt $qualityGate.linePercent*$qualityRow.lineas -or
        100*$qualityRow.ramasCubiertas -lt $qualityGate.branchPercent*$qualityRow.ramas) {
        $qualityErrors.Add(('Cobertura insuficiente de '+$qualityGate.file))
    }
}
$qualityLines = ($qualityRows | Measure-Object -Property lineas -Sum).Sum
$qualityLinesHit = ($qualityRows | Measure-Object -Property lineasCubiertas -Sum).Sum
$qualityBranches = ($qualityRows | Measure-Object -Property ramas -Sum).Sum
$qualityBranchesHit = ($qualityRows | Measure-Object -Property ramasCubiertas -Sum).Sum
if ($qualityLines -le 0) { throw 'La cobertura no contiene líneas ejecutables.' }
$qualityReport = [ordered]@{
    fechaUtc=[DateTimeOffset]::UtcNow.ToString('o');estado=$(if($qualityErrors.Count){'No conforme'}else{'Correcto'});ambitoEstado='Pruebas y cobertura; no incluye la evaluación de mutación ni la aceptación visual.';
    origen='Tres ejecuciones reales de dotnet test con Coverlet; unión de líneas y ramas por archivo y método, sin promediar porcentajes.';
    politicaSha256=(Get-FileHash -LiteralPath $qualityPolicyPath -Algorithm SHA256).Hash.ToLowerInvariant();
    suites=$qualitySuites;
    cobertura=[ordered]@{lineas=$qualityLines;lineasCubiertas=$qualityLinesHit;ramas=$qualityBranches;ramasCubiertas=$qualityBranchesHit;
        porcentajeLineas=[math]::Round(100*$qualityLinesHit/$qualityLines,2);
        porcentajeRamas=$(if($qualityBranches){[math]::Round(100*$qualityBranchesHit/$qualityBranches,2)}else{$null});archivos=$qualityRows};
    errores=@($qualityErrors);
    limites=@('La cobertura global es informativa y no equivale a cobertura del backlog.','Los escenarios Gherkin utilizan HTTP y SQLite, sin navegador gráfico.','La mutación se ejecuta por separado y afecta solo a los archivos seleccionados.','Los contratos futuros de reservas y automatismos siguen sin implementarse.');
    exclusiones=$qualityPolicy.coverageExclusions
}
$qualityJson = Join-Path $qualityRoot 'resumen.json'
$qualityReport | ConvertTo-Json -Depth 10 | Set-Content -LiteralPath $qualityJson -Encoding utf8
function Encode($value) { [Net.WebUtility]::HtmlEncode([string]$value) }
$qualitySuiteHtml = ($qualitySuites | ForEach-Object { '<tr><td>'+ (Encode $_.suite) +'</td><td>'+ $_.total +'</td><td>'+ $_.correctas +'</td><td>'+ $_.sinSuperar +'</td></tr>' }) -join "`n"
$qualityCoverageHtml = ($qualityRows | ForEach-Object { '<tr><td>'+ (Encode $_.archivo) +'</td><td>'+ $_.lineasCubiertas +'/'+ $_.lineas +'</td><td>'+ $_.ramasCubiertas +'/'+ $_.ramas +'</td><td>'+ $_.porcentajeLineas +'%</td><td>'+ $_.porcentajeRamas +'%</td></tr>' }) -join "`n"
$qualityHtml = @"
<!doctype html><html lang="es"><meta charset="utf-8"><title>Calidad de Nexo</title>
<style>body{font:16px system-ui,sans-serif;max-width:1100px;margin:32px auto;padding:0 16px;color:#25313b}table{border-collapse:collapse;width:100%;margin:16px 0}th,td{padding:9px;text-align:left;border-bottom:1px solid #ccd5dc}th{background:#eaf1f5}td:first-child{overflow-wrap:anywhere}h1{color:#a84022}.note{line-height:1.6}</style>
<h1>Calidad de Nexo</h1><p>Pruebas y cobertura: $(Encode $qualityReport.estado) · $(Encode $qualityReport.fechaUtc)</p>
<p class="note">$(Encode $qualityReport.ambitoEstado)</p>
<h2>Pruebas ejecutadas</h2><table><tr><th>Suite</th><th>Total</th><th>Correctas</th><th>Sin superar</th></tr>$qualitySuiteHtml</table>
<h2>Cobertura combinada</h2><p>Líneas: $($qualityReport.cobertura.porcentajeLineas)% · Ramas: $($qualityReport.cobertura.porcentajeRamas)%</p>
<table><tr><th>Archivo</th><th>Líneas</th><th>Ramas</th><th>Líneas %</th><th>Ramas %</th></tr>$qualityCoverageHtml</table>
<p class="note">$(Encode $qualityReport.origen)</p><p class="note">Exclusiones: $(Encode $qualityReport.exclusiones)</p>
<h2>Interpretación</h2><p class="note">$(Encode ($qualityReport.limites -join ' '))</p>
<p>Errores de comprobación: $(Encode ($qualityErrors -join '; '))</p></html>
"@
[IO.File]::WriteAllText((Join-Path $qualityRoot 'resumen.html'),$qualityHtml,[Text.UTF8Encoding]::new($false))
$qualitySuites | Format-Table
Write-Output ('Cobertura combinada: líneas {0}%; ramas {1}%.' -f $qualityReport.cobertura.porcentajeLineas,$qualityReport.cobertura.porcentajeRamas)
Write-Output ('Informe: '+(Join-Path $qualityRoot 'resumen.html'))
if ($qualityErrors.Count) { throw ($qualityErrors -join ' ') }
