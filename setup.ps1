# Vehicle Tracker - one-time project setup
# Run from the "Vehicle tracker" folder:
#   powershell -ExecutionPolicy Bypass -File .\setup.ps1

$ErrorActionPreference = "Stop"
$root = $PSScriptRoot
Set-Location $root

function Step($msg) { Write-Host "`n=== $msg ===" -ForegroundColor Cyan }

# ---------- Checks ----------
Step "Checking tools"
$sdk10 = (dotnet --list-sdks) | Where-Object { $_ -match '^10\.' } | ForEach-Object { ($_ -split ' ')[0] } | Sort-Object { [version]$_ } | Select-Object -Last 1
if (-not $sdk10) { throw ".NET 10 SDK not found. Install it with: winget install Microsoft.DotNet.SDK.10" }
Write-Host ".NET SDK  : $sdk10"
Write-Host "Node      : $(node --version)"
$env:NG_CLI_ANALYTICS = "false"
Write-Host "Angular   : $((ng version 2>$null | Select-String 'Angular CLI') -replace '\s+',' ')"

if (Test-Path "$root\backend") { throw "A 'backend' folder already exists. Rename or remove it, then run again." }
if (Test-Path "$root\frontend") { throw "A 'frontend' folder already exists. Rename or remove it, then run again." }

# ---------- Backend ----------
Step "Creating .NET 10 backend"
New-Item -ItemType Directory "$root\backend" | Out-Null
Set-Location "$root\backend"

# Pin the solution to the .NET 10 SDK (LTS), even if a newer SDK is installed
dotnet new globaljson --sdk-version $sdk10 --roll-forward latestFeature

dotnet new sln -n VehicleTracker
dotnet new webapi    -n VehicleTracker.Api            -o src/VehicleTracker.Api --use-controllers
dotnet new classlib  -n VehicleTracker.Domain         -o src/VehicleTracker.Domain
dotnet new classlib  -n VehicleTracker.Infrastructure -o src/VehicleTracker.Infrastructure
dotnet new xunit     -n VehicleTracker.Tests          -o tests/VehicleTracker.Tests

$sln = (Get-ChildItem -Filter "VehicleTracker.sln*" | Select-Object -First 1).Name
dotnet sln $sln add src/VehicleTracker.Api/VehicleTracker.Api.csproj src/VehicleTracker.Domain/VehicleTracker.Domain.csproj src/VehicleTracker.Infrastructure/VehicleTracker.Infrastructure.csproj tests/VehicleTracker.Tests/VehicleTracker.Tests.csproj

dotnet add src/VehicleTracker.Infrastructure reference src/VehicleTracker.Domain
dotnet add src/VehicleTracker.Api reference src/VehicleTracker.Domain src/VehicleTracker.Infrastructure
dotnet add tests/VehicleTracker.Tests reference src/VehicleTracker.Api

Step "Adding NuGet packages (EF Core 10, JWT, Google auth)"
dotnet add src/VehicleTracker.Infrastructure package Microsoft.EntityFrameworkCore.SqlServer --version "10.0.*"
dotnet add src/VehicleTracker.Api package Microsoft.EntityFrameworkCore.Design --version "10.0.*"
dotnet add src/VehicleTracker.Api package Microsoft.AspNetCore.Authentication.JwtBearer --version "10.0.*"
dotnet add src/VehicleTracker.Api package Google.Apis.Auth

Step "Installing EF Core command-line tool (dotnet-ef 10)"
dotnet tool update --global dotnet-ef --version "10.0.*"

Step "Building backend"
dotnet build $sln

# ---------- Frontend ----------
Step "Creating Angular 22 frontend"
New-Item -ItemType Directory "$root\frontend" | Out-Null
Set-Location "$root\frontend"
ng new vehicle-tracker-web --style=scss --ssr=false --skip-git --package-manager=npm --interactive=false

Set-Location $root
Step "Done"
Write-Host "Backend : $root\backend"
Write-Host "Frontend: $root\frontend\vehicle-tracker-web"
Write-Host "Copy everything above this line if anything failed, and paste it to Claude."
