# PET-62 / OPS-08: reset the local data to the fake seed data (Windows PowerShell).
#
#   scripts\reset-data.ps1          Docker: remove the container and its data volume,
#                                   rebuild, start, wait for /health, print the seeded counts.
#   scripts\reset-data.ps1 -Local   dotnet run: delete the local SQLite applications file;
#                                   restart `dotnet run` afterwards to reseed.
param([switch]$Local)
$ErrorActionPreference = 'Stop'

$repoRoot = Split-Path -Parent $PSScriptRoot
Set-Location $repoRoot
$baseUrl = if ($env:BASE_URL) { $env:BASE_URL } else { 'http://localhost:8080' }

if ($Local) {
    $db = Join-Path $repoRoot 'src/PetAdoption.Api/App_Data/applications.db'
    if (Test-Path $db) {
        Remove-Item -LiteralPath $db
        Write-Host "Deleted $db"
    } else {
        Write-Host "Nothing to delete: $db does not exist."
    }
    Write-Host "Now stop and restart 'dotnet run --project src/PetAdoption.Api' to load the fake seed data again."
    exit 0
}

docker info *> $null
if ($LASTEXITCODE -ne 0) {
    Write-Error 'Docker is not running. Start Docker Desktop, or use: scripts\reset-data.ps1 -Local'
}

Write-Host 'Removing the container and the app-data volume...'
docker compose down -v
if ($LASTEXITCODE -ne 0) { exit 1 }
Write-Host 'Rebuilding and starting...'
docker compose up -d --build
if ($LASTEXITCODE -ne 0) { exit 1 }

Write-Host "Waiting for $baseUrl/health ..."
$health = $null
for ($i = 0; $i -lt 60 -and -not $health; $i++) {
    try { $health = Invoke-RestMethod "$baseUrl/health" } catch { Start-Sleep -Seconds 1 }
}
if (-not $health) {
    docker compose logs api | Select-Object -Last 20
    Write-Error 'Health check failed.'
}
Write-Host "Health: $($health | ConvertTo-Json -Compress)"

$animals = @(Invoke-RestMethod "$baseUrl/api/animals")
Write-Host "Available animals listed by /api/animals: $($animals.Count)"
$seedLine = docker compose logs api | Select-String 'Fake seed data loaded:.*' | Select-Object -Last 1
if ($seedLine) { Write-Host $seedLine.Matches[0].Value } else { Write-Host 'Seed log line not found (is ASPNETCORE_ENVIRONMENT=Development?)' }
Write-Host 'Reset complete.'
