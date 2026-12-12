# Contrato compartido por los productores y el informe. No modifica evidencias anteriores.
function Get-NexoIdentity {
    param([string]$Repo)
    $commit = (& git -C $Repo rev-parse HEAD).Trim()
    if ($LASTEXITCODE -ne 0) { throw 'Se requiere una copia Git para identificar las fuentes.' }
    $paths = @(& git -C $Repo ls-files -- src tests .config global.json Nexo.sln Directory.Build.props)
    if ($LASTEXITCODE -ne 0 -or $paths.Count -eq 0) { throw 'No se pudieron inventariar las fuentes.' }
    $changes = @(& git -C $Repo status --porcelain --untracked-files=all -- src tests .config global.json Nexo.sln Directory.Build.props)
    if ($LASTEXITCODE -ne 0 -or $changes.Count -gt 0) { throw 'Las fuentes deben estar versionadas y sin cambios para generar evidencias vinculadas.' }
    $rows = foreach ($path in ($paths | Sort-Object -CaseSensitive)) {
        $bytes = [IO.File]::ReadAllBytes((Join-Path $Repo $path))
        # Git representa texto con LF; se normaliza CRLF para checkouts Windows.
        if ($path -match '\.(cs|cshtml|csproj|json|props|sln|css|js|svg)$') {
            $content = [Text.Encoding]::UTF8.GetString($bytes).Replace("`r`n", "`n")
            $bytes = [Text.Encoding]::UTF8.GetBytes($content)
        }
        $hash = [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($bytes)).ToLowerInvariant()
        "$path=$hash"
    }
    $digest = [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes(($rows -join "`n")))).ToLowerInvariant()
    [ordered]@{ commit = $commit; fuentes_sha256 = $digest; archivos = $rows.Count }
}
function Assert-NexoIdentity {
    param($Expected, $Actual)
    if (-not $Expected.commit -or -not $Expected.fuentes_sha256 -or $Expected.commit -ne $Actual.commit -or $Expected.fuentes_sha256 -ne $Actual.fuentes_sha256) {
        throw 'Las evidencias pertenecen a distintas versiones o fuentes.'
    }
}
function Assert-NexoHash {
    param([string]$Path, [string]$Expected)
    if (-not $Expected -or (Get-FileHash -LiteralPath $Path -Algorithm SHA256).Hash -ne $Expected) {
        throw "La huella de la evidencia no coincide: $Path"
    }
}
