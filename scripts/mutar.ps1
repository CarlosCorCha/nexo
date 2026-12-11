param([string]$Resultados = '',[ValidateSet('Todas','Reglas','Acceso')][string]$Perfil = 'Todas')
$ErrorActionPreference = 'Stop'
$qualityRepo = Split-Path $PSScriptRoot -Parent
if (-not $Resultados) { $Resultados = Join-Path $qualityRepo ('artifacts\calidad\mutacion-'+[DateTimeOffset]::UtcNow.ToString('yyyyMMdd-HHmmss')+'-'+[Guid]::NewGuid().ToString('N').Substring(0,6)) }
$qualityOutput = [IO.Path]::GetFullPath($Resultados)
$qualityAllowed = [IO.Path]::GetFullPath((Join-Path $qualityRepo 'artifacts')) + [IO.Path]::DirectorySeparatorChar
if (-not $qualityOutput.StartsWith($qualityAllowed,[StringComparison]::OrdinalIgnoreCase)) { throw 'Los informes deben guardarse dentro de artifacts.' }
if (Test-Path -LiteralPath $qualityOutput) { throw 'La carpeta de resultados ya existe; utiliza otra para conservar las evidencias.' }
$qualityProfiles = [ordered]@{Reglas='stryker-config.json';Acceso='testing\stryker-acceso.json'}
$qualityPolicy = Get-Content -LiteralPath (Join-Path $qualityRepo 'testing\quality-policy.json') -Raw | ConvertFrom-Json
$qualityConfiguredScopes = @()
foreach ($qualityConfigFile in $qualityProfiles.Values) {
    $qualityConfig = (Get-Content -LiteralPath (Join-Path $qualityRepo $qualityConfigFile) -Raw | ConvertFrom-Json).'stryker-config'
    if ($qualityConfig.thresholds.break -ne $qualityPolicy.mutationThreshold) { throw 'El umbral de mutación no coincide con la política versionada.' }
    $qualityConfiguredScopes += $qualityConfig.mutate
}
if (Compare-Object ($qualityPolicy.mutationScope | Sort-Object) ($qualityConfiguredScopes | Sort-Object)) { throw 'Los filtros de mutación no coinciden con el alcance versionado.' }
$qualityMutationErrors = [Collections.Generic.List[string]]::new()
$qualityMutationResults = [Collections.Generic.List[object]]::new()
[void](New-Item -ItemType Directory -Path $qualityOutput)
Push-Location $qualityRepo
try {
    dotnet tool restore
    if ($LASTEXITCODE -ne 0) { throw 'No se pudieron restaurar las herramientas bloqueadas.' }
    Push-Location (Join-Path $qualityRepo 'src\Nexo.Web')
    try {
        foreach ($qualityProfile in $qualityProfiles.GetEnumerator()) {
            if ($Perfil -ne 'Todas' -and $Perfil -ne $qualityProfile.Key) { continue }
            $qualityProfileOutput = Join-Path $qualityOutput $qualityProfile.Key.ToLowerInvariant()
            dotnet tool run dotnet-stryker --config-file (Join-Path $qualityRepo $qualityProfile.Value) --output $qualityProfileOutput
            $qualityExitCode = $LASTEXITCODE
            $qualityReports = @(Get-ChildItem -LiteralPath $qualityProfileOutput -Recurse -File -Filter 'mutation-report.json')
            if ($qualityReports.Count -ne 1) { throw ('Falta el informe de mutación del perfil '+$qualityProfile.Key) }
            $qualityReport = Get-Content -LiteralPath $qualityReports[0].FullName -Raw | ConvertFrom-Json -AsHashtable
            $qualityStatuses = @{}
            foreach ($qualityFile in $qualityReport.files.Values) {
                foreach ($qualityMutant in $qualityFile.mutants) {
                    $qualityStatuses[$qualityMutant.status] = 1 + [int]$qualityStatuses[$qualityMutant.status]
                }
            }
            $qualityDetected = [int]$qualityStatuses.Killed + [int]$qualityStatuses.Timeout
            $qualityValid = $qualityDetected + [int]$qualityStatuses.Survived + [int]$qualityStatuses.NoCoverage
            if ($qualityValid -le 0) { throw ('No hay mutantes válidos en '+$qualityProfile.Key) }
            $qualityScore = 100*$qualityDetected/$qualityValid
            $qualityMutationResults.Add([pscustomobject]@{perfil=$qualityProfile.Key;codigoSalida=$qualityExitCode;estados=$qualityStatuses;detectados=$qualityDetected;validos=$qualityValid;puntuacion=[math]::Round($qualityScore,2);informe=$qualityReports[0].FullName;sha256=(Get-FileHash -LiteralPath $qualityReports[0].FullName).Hash.ToLowerInvariant()})
            if ($qualityExitCode -ne 0 -or $qualityScore -lt $qualityPolicy.mutationThreshold) { $qualityMutationErrors.Add(('La mutación del perfil '+$qualityProfile.Key+' falló o no alcanzó el umbral.')) }
        }
        [ordered]@{fechaUtc=[DateTimeOffset]::UtcNow.ToString('o');estado=$(if($qualityMutationErrors.Count){'No conforme'}else{'Correcto'});umbral=$qualityPolicy.mutationThreshold;perfiles=@($qualityMutationResults);errores=@($qualityMutationErrors)} | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath (Join-Path $qualityOutput 'resumen-mutacion.json') -Encoding utf8
        if ($qualityMutationErrors.Count) { throw ($qualityMutationErrors -join ' ') }
    } finally { Pop-Location }
} finally { Pop-Location }
