param([switch]$Mutacion,[string]$Resultados = '')
$ErrorActionPreference = 'Stop'
$qualityRepo = Split-Path $PSScriptRoot -Parent
if (-not $Resultados) { $Resultados = Join-Path $qualityRepo ('artifacts\calidad\'+[DateTimeOffset]::UtcNow.ToString('yyyyMMdd-HHmmss')+'-'+[Guid]::NewGuid().ToString('N').Substring(0,6)) }
$qualityOutput = [IO.Path]::GetFullPath($Resultados)
$qualityAllowed = [IO.Path]::GetFullPath((Join-Path $qualityRepo 'artifacts')) + [IO.Path]::DirectorySeparatorChar
if (-not $qualityOutput.StartsWith($qualityAllowed,[StringComparison]::OrdinalIgnoreCase)) { throw 'Los informes deben guardarse dentro de artifacts.' }
if (Test-Path -LiteralPath $qualityOutput) { throw 'La carpeta de resultados ya existe; utiliza otra para conservar las evidencias.' }
[void](New-Item -ItemType Directory -Path $qualityOutput)
Push-Location $qualityRepo
try {
    dotnet restore Nexo.sln --locked-mode
    if ($LASTEXITCODE -ne 0) { throw 'Falló la restauración bloqueada.' }
    dotnet build Nexo.sln --no-restore -c Release
    if ($LASTEXITCODE -ne 0) { throw 'Falló la compilación.' }
    $qualityProjects = [ordered]@{
        unitarias='tests/Nexo.UnitTests/Nexo.UnitTests.csproj'
        integracion='tests/Nexo.Web.Tests/Nexo.Web.Tests.csproj'
        aceptacion='tests/Nexo.AcceptanceTests/Nexo.AcceptanceTests.csproj'
    }
    foreach ($qualityEntry in $qualityProjects.GetEnumerator()) {
        dotnet test $qualityEntry.Value --no-build --no-restore -c Release --collect 'XPlat Code Coverage' `
            --settings (Join-Path $qualityRepo 'testing\coverage.runsettings') --logger 'trx;LogFileName=resultado.trx' `
            --results-directory (Join-Path $qualityOutput $qualityEntry.Key)
        if ($LASTEXITCODE -ne 0) { throw ('Falló la suite '+$qualityEntry.Key) }
    }
    & (Join-Path $PSScriptRoot 'resumir-calidad.ps1') -Resultados $qualityOutput
    if ($Mutacion) { & (Join-Path $PSScriptRoot 'mutar.ps1') -Resultados (Join-Path $qualityOutput 'mutacion') }
    # Mantiene el comando histórico de generación del informe de integración.
    # El registro copiado es solo el de integración; no mezcla unidades ni escenarios.
    $qualityLegacy = Join-Path $qualityRepo 'artifacts\pruebas'
    [void](New-Item -ItemType Directory -Path $qualityLegacy -Force)
    Copy-Item -LiteralPath (Join-Path $qualityOutput 'integracion\resultado.trx') -Destination (Join-Path $qualityLegacy 'iteracion-01.trx') -Force
    Write-Output ('Resultados conservados en '+$qualityOutput)
} finally { Pop-Location }
