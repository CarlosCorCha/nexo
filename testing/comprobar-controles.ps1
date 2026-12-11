param([Parameter(Mandatory=$true)][string]$Resultados)
$ErrorActionPreference = 'Stop'
$qualityRepo = Split-Path $PSScriptRoot -Parent
$qualitySource = [IO.Path]::GetFullPath($Resultados)
$qualityAllowed = [IO.Path]::GetFullPath((Join-Path $qualityRepo 'artifacts')) + [IO.Path]::DirectorySeparatorChar
if (-not $qualitySource.StartsWith($qualityAllowed,[StringComparison]::OrdinalIgnoreCase)) { throw 'Utiliza una ejecución local dentro de artifacts.' }
$qualityProbeRoot = Join-Path $qualityRepo ('artifacts\calidad\autocomprobacion-'+[Guid]::NewGuid().ToString('N'))
[void](New-Item -ItemType Directory -Path $qualityProbeRoot)
[IO.File]::WriteAllText((Join-Path $qualityProbeRoot 'LEER.txt'),'Datos de control alterados deliberadamente para comprobar los rechazos del agregador. No son nuevas ejecuciones de pruebas de la aplicación.')
$qualityProbeResults = [Collections.Generic.List[object]]::new()

function New-Fixture([string]$Name) {
    $fixture = Join-Path $qualityProbeRoot $Name
    foreach ($suite in @('unitarias','integracion','aceptacion')) {
        $destination = Join-Path $fixture $suite
        [void](New-Item -ItemType Directory -Path $destination)
        Copy-Item -LiteralPath (Join-Path $qualitySource "$suite\resultado.trx") -Destination (Join-Path $destination 'resultado.trx')
        $coverage = Get-ChildItem -LiteralPath (Join-Path $qualitySource $suite) -File -Recurse -Filter coverage.json | Select-Object -First 1
        if (-not $coverage) { throw ('Falta cobertura para el control '+$suite) }
        Copy-Item -LiteralPath $coverage.FullName -Destination (Join-Path $destination 'coverage.json')
    }
    return $fixture
}

function Expect-Rejection([string]$Name,[string]$Fixture,[string]$Expected) {
    $failure = $null
    try { & (Join-Path $qualityRepo 'scripts\resumir-calidad.ps1') -Resultados $Fixture | Out-Null }
    catch { $failure = $_.Exception.Message }
    if (-not $failure -or $failure -notmatch $Expected) { throw ('Control incorrecto: '+$Name+'. Error observado: '+$failure) }
    $qualityProbeResults.Add([pscustomobject]@{control=$Name;correcto=$true;rechazo=$failure})
}

$fixture = New-Fixture 'positivo'
& (Join-Path $qualityRepo 'scripts\resumir-calidad.ps1') -Resultados $fixture | Out-Null
$qualityProbeResults.Add([pscustomobject]@{control='Acepta una ejecución completa válida';correcto=$true;rechazo=$null})

$fixture = New-Fixture 'suite-ausente'
Rename-Item -LiteralPath (Join-Path $fixture 'aceptacion\resultado.trx') -NewName 'resultado-oculto.txt'
Expect-Rejection 'Rechaza una suite ausente' $fixture 'Falta el resultado de aceptacion'

$fixture = New-Fixture 'prueba-fallida'
$trxPath = Join-Path $fixture 'unitarias\resultado.trx'
[xml]$trx = Get-Content -LiteralPath $trxPath -Raw
$trx.TestRun.ResultSummary.Counters.passed = [string]([int]$trx.TestRun.ResultSummary.Counters.passed - 1)
$trx.TestRun.ResultSummary.Counters.failed = '1'
$trx.Save($trxPath)
Expect-Rejection 'Rechaza una prueba fallida' $fixture 'pruebas fallidas, omitidas o no ejecutadas'

$fixture = New-Fixture 'regla-sin-cobertura'
foreach ($suite in @('unitarias','integracion','aceptacion')) {
    $coveragePath = Join-Path $fixture "$suite\coverage.json"
    $coverage = Get-Content -LiteralPath $coveragePath -Raw | ConvertFrom-Json -AsHashtable
    foreach ($module in $coverage.Values) {
        foreach ($document in $module.GetEnumerator()) {
            if ($document.Key -notlike '*LocalStartupConfiguration.cs') { continue }
            foreach ($class in $document.Value.Values) {
                foreach ($method in $class.Values) {
                    foreach ($key in @($method.Lines.Keys)) { $method.Lines[$key] = 0 }
                    foreach ($branch in $method.Branches) { $branch.Hits = 0 }
                }
            }
        }
    }
    $coverage | ConvertTo-Json -Depth 40 | Set-Content -LiteralPath $coveragePath -Encoding utf8
}
Expect-Rejection 'Rechaza una regla crítica sin cobertura' $fixture 'Cobertura insuficiente'

$fixture = New-Fixture 'regla-ausente'
foreach ($suite in @('unitarias','integracion','aceptacion')) {
    $coveragePath = Join-Path $fixture "$suite\coverage.json"
    $coverage = Get-Content -LiteralPath $coveragePath -Raw | ConvertFrom-Json -AsHashtable
    foreach ($module in $coverage.Values) {
        foreach ($key in @($module.Keys)) { if ($key -like '*OfficeTime.cs') { [void]$module.Remove($key) } }
    }
    $coverage | ConvertTo-Json -Depth 40 | Set-Content -LiteralPath $coveragePath -Encoding utf8
}
Expect-Rejection 'Rechaza la desaparición de una regla crítica' $fixture 'No aparece la regla crítica'

$fixture = New-Fixture 'instrumentacion-incompleta'
foreach ($suite in @('unitarias','integracion','aceptacion')) {
    $coveragePath = Join-Path $fixture "$suite\coverage.json"
    $coverage = Get-Content -LiteralPath $coveragePath -Raw | ConvertFrom-Json -AsHashtable
    foreach ($module in $coverage.Values) {
        foreach ($document in $module.GetEnumerator()) {
            if ($document.Key -notlike '*OfficeTime.cs') { continue }
            foreach ($class in $document.Value.Values) { foreach ($method in $class.Values) { $method.Branches = @() } }
        }
    }
    $coverage | ConvertTo-Json -Depth 40 | Set-Content -LiteralPath $coveragePath -Encoding utf8
}
Expect-Rejection 'Rechaza ramas ausentes en una regla que contiene decisiones' $fixture 'sin líneas o ramas instrumentadas'

$fixture = New-Fixture 'copia-contradictoria'
$extraFolder = Join-Path $fixture 'unitarias\copia'
[void](New-Item -ItemType Directory -Path $extraFolder)
[IO.File]::WriteAllText((Join-Path $extraFolder 'coverage.json'),'{}')
Expect-Rejection 'Rechaza adjuntos contradictorios' $fixture 'informes de cobertura diferentes'

$qualityProbeResults | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath (Join-Path $qualityProbeRoot 'controles.json') -Encoding utf8
$qualityProbeResults | Format-Table -Wrap
Write-Output ('Controles correctos: '+$qualityProbeResults.Count+'; evidencia en '+$qualityProbeRoot)
