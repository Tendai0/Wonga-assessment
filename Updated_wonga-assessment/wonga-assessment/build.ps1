#!/usr/bin/env pwsh
# build.ps1 - Build, test, and run the Wonga assessment solution

param(
    [string]$Action = "up",
    [switch]$NoBuild,
    [switch]$TestOnly
)

$ErrorActionPreference = "Stop"
$RootDir = $PSScriptRoot

function Write-Step($msg) { Write-Host "`n==> $msg" -ForegroundColor Cyan }
function Write-Success($msg) { Write-Host "✓ $msg" -ForegroundColor Green }
function Write-Fail($msg) { Write-Host "✗ $msg" -ForegroundColor Red }

# ─── Run Tests ────────────────────────────────────────────────────────────────
function Run-Tests {
    Write-Step "Running unit tests..."
    dotnet test "$RootDir/tests/Wonga.Auth.UnitTests/Wonga.Auth.UnitTests.csproj" `
        --configuration Release --logger "console;verbosity=normal"
    if ($LASTEXITCODE -ne 0) { Write-Fail "Auth unit tests failed"; exit 1 }
    Write-Success "Auth unit tests passed"

    dotnet test "$RootDir/tests/Wonga.Users.UnitTests/Wonga.Users.UnitTests.csproj" `
        --configuration Release --logger "console;verbosity=normal"
    if ($LASTEXITCODE -ne 0) { Write-Fail "Users unit tests failed"; exit 1 }
    Write-Success "Users unit tests passed"

    Write-Step "Running integration tests..."
    dotnet test "$RootDir/tests/Wonga.Auth.IntegrationTests/Wonga.Auth.IntegrationTests.csproj" `
        --configuration Release --logger "console;verbosity=normal"
    if ($LASTEXITCODE -ne 0) { Write-Fail "Auth integration tests failed"; exit 1 }
    Write-Success "Auth integration tests passed"
}

# ─── Main ─────────────────────────────────────────────────────────────────────
Set-Location $RootDir

switch ($Action) {
    "test" {
        Run-Tests
    }
    "up" {
        if (-not $NoBuild) { Run-Tests }
        Write-Step "Starting Docker Compose (build + up)..."
        docker compose up --build -d
        if ($LASTEXITCODE -ne 0) { Write-Fail "Docker Compose failed"; exit 1 }
        Write-Success "All containers started!"
        Write-Host "`nApplication URLs:" -ForegroundColor Yellow
        Write-Host "  Frontend  → http://localhost:80"
        Write-Host "  Gateway   → http://localhost:8081"
        Write-Host "  Auth API  → http://localhost:5001/swagger"
        Write-Host "  Users API → http://localhost:5002/swagger"
    }
    "down" {
        Write-Step "Stopping containers..."
        docker compose down
        Write-Success "Containers stopped"
    }
    "logs" {
        docker compose logs -f
    }
    "rebuild" {
        Write-Step "Rebuilding all containers..."
        docker compose down
        docker compose up --build -d
        Write-Success "Rebuilt and started"
    }
    default {
        Write-Host "Usage: ./build.ps1 [-Action <up|down|test|logs|rebuild>] [-NoBuild] [-TestOnly]"
    }
}
