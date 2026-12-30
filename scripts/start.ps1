#Requires -Version 5.1
[CmdletBinding()]
param([switch]$Build, [switch]$NoBrowser)
$ErrorActionPreference = 'Stop'
Set-Location (Split-Path $PSScriptRoot -Parent)
if (-not (Test-Path .env)) {
    Copy-Item docker/.env.example .env
}
if (-not (Select-String -Quiet -Path .env -Pattern '^JWT_SECRET_KEY=.+')) {
    $bytes = New-Object byte[] 48
    $rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
    try { $rng.GetBytes($bytes) } finally { $rng.Dispose() }
    Add-Content -Path .env -Encoding ASCII -Value ("`r`nJWT_SECRET_KEY=" + [Convert]::ToBase64String($bytes))
}
$files = @('--env-file','.env','-f','docker/docker-compose.yml','-f','docker/docker-compose.local.yml')
docker compose @files up -d --build
if ($LASTEXITCODE -ne 0) { throw 'Failed to start FinTracker. Check Docker Desktop.' }
$binding = docker compose @files port frontend 80
if ($LASTEXITCODE -ne 0) { throw 'Cannot determine frontend port.' }
$url = 'http://localhost:' + ($binding.Split(':')[-1])
for ($i = 0; $i -lt 60; $i++) {
    try {
        $null = Invoke-WebRequest "$url/api/User/me" -UseBasicParsing -TimeoutSec 3
        break
    } catch {
        if ($_.Exception.Response.StatusCode -eq 401) { break }
        Start-Sleep -Seconds 1
    }
}
if ($i -eq 60) { throw 'API did not start. Check the Docker logs.' }
Write-Host "FinTracker v2 is ready at $url"
if (-not $NoBrowser) { Start-Process $url }
