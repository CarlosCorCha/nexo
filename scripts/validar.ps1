param([Parameter(Mandatory)][string]$Resultados)
$ErrorActionPreference = 'Stop'
$repo = Split-Path $PSScriptRoot -Parent
. (Join-Path $PSScriptRoot 'evidencias.ps1')
$identity = Get-NexoIdentity $repo
$Resultados = [IO.Path]::GetFullPath($Resultados)
if (Test-Path -LiteralPath $Resultados) { throw 'Usa una carpeta nueva para conservar los resultados anteriores.' }
New-Item -ItemType Directory -Path $Resultados | Out-Null
Push-Location $repo
try {
    dotnet restore Nexo.sln --locked-mode
    if ($LASTEXITCODE -ne 0) { throw 'Falló la restauración de dependencias.' }
    dotnet build Nexo.sln --no-restore -c Release
    if ($LASTEXITCODE -ne 0) { throw 'Falló la compilación.' }
    dotnet test Nexo.sln --no-build --no-restore -c Release --logger 'trx;LogFileName=iteracion-01.trx' --results-directory $Resultados
    if ($LASTEXITCODE -ne 0) { throw 'Hay pruebas fallidas. Revisa el informe TRX.' }
    Assert-NexoIdentity $identity (Get-NexoIdentity $repo)
    $trx = Join-Path $Resultados 'iteracion-01.trx'
    [ordered]@{ esquema=1; fuentes=$identity; trx_sha256=(Get-FileHash -LiteralPath $trx -Algorithm SHA256).Hash.ToLowerInvariant() } |
        ConvertTo-Json -Depth 5 | Set-Content -LiteralPath "$trx.evidencia.json" -Encoding utf8
} finally { Pop-Location }
