param([Parameter(Mandatory)][string]$Trx, [Parameter(Mandatory)][string]$ResultadoPaquete)
$ErrorActionPreference = 'Stop'
$repo = Split-Path (Split-Path $PSScriptRoot -Parent) -Parent
$generator = Join-Path $repo 'scripts/generar-informe.ps1'
$suite = Join-Path $repo ('artifacts/contrato-' + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $suite | Out-Null
$results = [Collections.Generic.List[object]]::new()
function Fixture([string]$Name) {
    $dir = Join-Path $suite $Name
    New-Item -ItemType Directory -Path $dir | Out-Null
    $trxCopy = Join-Path $dir 'pruebas.trx'
    $smokeCopy = Join-Path $dir 'resultado.json'
    Copy-Item -LiteralPath $Trx -Destination $trxCopy
    Copy-Item -LiteralPath "$Trx.evidencia.json" -Destination "$trxCopy.evidencia.json"
    Copy-Item -LiteralPath $ResultadoPaquete -Destination $smokeCopy
    @{ dir=$dir; trx=$trxCopy; smoke=$smokeCopy; output=(Join-Path $dir 'informe.json') }
}
function Save($Path,$Value) { $Value | ConvertTo-Json -Depth 15 | Set-Content -LiteralPath $Path -Encoding utf8 }
function Reject($Fixture,[string]$Reason,[string]$Pattern) {
    $errorFound = $null
    try { & $generator -Trx $Fixture.trx -ResultadoPaquete $Fixture.smoke -Salida $Fixture.output | Out-Null } catch { $errorFound=$_.Exception.Message }
    if (-not $errorFound -or $errorFound -notmatch $Pattern) { throw "No rechazó correctamente '$Reason': $errorFound" }
    if ((Test-Path -LiteralPath $Fixture.output) -and $Reason -ne 'Salida existente') { throw 'Se escribió un informe tras un rechazo.' }
    $results.Add(@{ caso=$Reason; correcto=$true })
}
$valid = Fixture 'valida'
& $generator -Trx $valid.trx -ResultadoPaquete $valid.smoke -Salida $valid.output | Out-Null
$report = Get-Content -LiteralPath $valid.output -Raw | ConvertFrom-Json
if ($report.integracion.Count -ne 17 -or $report.ejecutable.Count -ne 12) { throw 'Informe positivo incompleto.' }
$results.Add(@{caso='Entradas reales compatibles';correcto=$true})
foreach ($key in @('commit','fuentes_sha256')) {
    $f=Fixture $key; $data=Get-Content -LiteralPath $f.smoke -Raw | ConvertFrom-Json
    $data.fuentes.$key='incompatible';Save $f.smoke $data
    Reject $f "Identidad incompatible: $key" 'distintas versiones o fuentes'
}
$f=Fixture 'trx-alterado';Add-Content -LiteralPath $f.trx -Value 'alteración de fixture'
Reject $f 'TRX alterado' 'huella'
$f=Fixture 'sin-contrato';Remove-Item -LiteralPath "$($f.trx).evidencia.json"
Reject $f 'Contrato ausente' 'does not exist|no existe|Cannot find|no se encuentra'
$f=Fixture 'sin-vinculo';$data=Get-Content -LiteralPath $f.smoke -Raw | ConvertFrom-Json;$data.vinculada=$false;Save $f.smoke $data
Reject $f 'Paquete histórico sin vínculo nuevo' 'contrato de procedencia'
$f=Fixture 'zip-alterado';$data=Get-Content -LiteralPath $f.smoke -Raw | ConvertFrom-Json
$data.paquete=Join-Path $f.dir 'paquete-fixture.zip';Set-Content -LiteralPath $data.paquete -Value 'Fixture deliberadamente alterado';Save $f.smoke $data
Reject $f 'ZIP alterado' 'huella'
foreach ($variant in @('incompleta','fallida')) {
    $f=Fixture "smoke-$variant";$data=Get-Content -LiteralPath $f.smoke -Raw | ConvertFrom-Json
    if ($variant -eq 'incompleta') { $data.comprobaciones=@($data.comprobaciones | Select-Object -First 11) } else { $data.comprobaciones[0].correcta=$false }
    Save $f.smoke $data;Reject $f "Comprobación de paquete $variant" 'doce comprobaciones'
}
foreach ($variant in @('Failed','NotExecuted')) {
    $f=Fixture "trx-$variant";[xml]$xml=Get-Content -LiteralPath $f.trx -Raw
    $xml.TestRun.Results.UnitTestResult[0].outcome=$variant
    $xml.Save($f.trx)
    $proof=Get-Content -LiteralPath "$($f.trx).evidencia.json" -Raw | ConvertFrom-Json
    $proof.trx_sha256=(Get-FileHash -LiteralPath $f.trx -Algorithm SHA256).Hash;Save "$($f.trx).evidencia.json" $proof
    Reject $f "Prueba $variant" 'todas las pruebas correctas'
}
$before=(Get-FileHash -LiteralPath $valid.output -Algorithm SHA256).Hash
Reject $valid 'Salida existente' 'salida ya existe'
if ((Get-FileHash -LiteralPath $valid.output -Algorithm SHA256).Hash -ne $before) { throw 'Se sobrescribió un informe.' }
[ordered]@{ naturaleza='Regresión del contrato; fixtures negativos sintéticos separados de la evidencia real'; comprobaciones=$results } |
    ConvertTo-Json -Depth 6 | Set-Content -LiteralPath (Join-Path $suite 'resultado-contrato.json') -Encoding utf8
Write-Output "$($results.Count) comprobaciones del contrato correctas. Evidencia: $suite"
