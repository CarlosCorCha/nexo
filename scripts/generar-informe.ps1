param(
    [Parameter(Mandatory)][string]$Trx,
    [Parameter(Mandatory)][string]$ResultadoPaquete,
    [Parameter(Mandatory)][string]$Salida
)
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'evidencias.ps1')
$repo = Split-Path $PSScriptRoot -Parent
$identity = Get-NexoIdentity $repo
$testProof = Get-Content -LiteralPath "$Trx.evidencia.json" -Raw | ConvertFrom-Json
$smoke = Get-Content -LiteralPath $ResultadoPaquete -Raw | ConvertFrom-Json
if ($testProof.esquema -ne 1 -or $smoke.esquema -ne 1 -or -not $smoke.vinculada) { throw 'Falta el contrato de procedencia de las evidencias.' }
Assert-NexoIdentity $identity $testProof.fuentes
Assert-NexoIdentity $identity $smoke.fuentes
Assert-NexoHash $Trx $testProof.trx_sha256
Assert-NexoHash $smoke.paquete $smoke.paquete_sha256
$packageProof = Get-Content -LiteralPath "$($smoke.paquete).evidencia.json" -Raw | ConvertFrom-Json
if ($packageProof.esquema -ne 1) { throw 'Contrato de paquete desconocido.' }
Assert-NexoIdentity $identity $packageProof.fuentes
Assert-NexoHash $smoke.paquete $packageProof.paquete_sha256
[xml]$tests = Get-Content -LiteralPath $Trx -Raw
$counters = $tests.TestRun.ResultSummary.Counters
$cases = @($tests.TestRun.Results.UnitTestResult)
if ([int]$counters.total -le 0 -or [int]$counters.passed -ne [int]$counters.total -or [int]$counters.executed -ne [int]$counters.total -or [int]$counters.failed -ne 0 -or $cases.Count -ne [int]$counters.total -or @($cases | Where-Object outcome -ne 'Passed').Count -gt 0) {
    throw 'El TRX no acredita todas las pruebas correctas y ejecutadas.'
}
$checks = @($smoke.comprobaciones)
if ($checks.Count -ne 12 -or @($checks | Where-Object { $_.correcta -ne $true }).Count -gt 0) { throw 'El paquete no acredita las doce comprobaciones correctas.' }
if (Test-Path -LiteralPath $Salida) { throw 'La salida ya existe; conserva el informe anterior y usa otra ruta.' }
$report = [ordered]@{
    esquema = 1
    origen = 'TRX y prueba de paquete explícitos, vinculados a las mismas fuentes y commit'
    fuentes = $identity
    entradas = [ordered]@{
        trx = [IO.Path]::GetFileName($Trx); trx_sha256 = $testProof.trx_sha256
        resultado_paquete = [IO.Path]::GetFileName($ResultadoPaquete)
        resultado_paquete_sha256 = (Get-FileHash -LiteralPath $ResultadoPaquete -Algorithm SHA256).Hash.ToLowerInvariant()
    }
    fechaPruebas = $tests.TestRun.Times.finish
    integracion = @($cases | ForEach-Object { [ordered]@{ prueba = $_.testName; resultado = $_.outcome; duracion = $_.duration } })
    fechaPaqueteUtc = $smoke.fechaUtc
    paquete = [IO.Path]::GetFileName($smoke.paquete)
    sha256 = $smoke.paquete_sha256
    ejecutable = $checks
    limites = @('Este informe automático no acredita aceptación docente ni revisión visual.', 'Las reglas del plano y las reservas mantienen sus pruebas pendientes.', 'No se ha desconectado la red del equipo.')
}
$report | ConvertTo-Json -Depth 9 | Set-Content -LiteralPath $Salida -Encoding utf8
Write-Output "Informe vinculado: $Salida"
