<#
  EyeCare demo runner.
  Creates/updates the database and starts the API with one command:

      powershell -ExecutionPolicy Bypass -File scripts\run-demo.ps1

  Options:
      -Server ".\SQLEXPRESS"   SQL Server instance (found automatically when omitted)
      -Database "EyeCareDb"    database name
      -ShareOnWifi             let phones and laptops on the same Wi-Fi call the API
      -SetupOnly               prepare the database, do not start the API
#>
param(
    [string]$Server,
    [string]$Database = 'EyeCareDb',
    [switch]$ShareOnWifi,
    [switch]$SetupOnly
)

$ErrorActionPreference = 'Stop'
$port = 5214
Set-Location (Split-Path $PSScriptRoot -Parent)
$env:PATH = "$env:ProgramFiles\dotnet;$env:USERPROFILE\.dotnet\tools;$env:PATH"

function Stop-WithMessage($message) { Write-Host "`n[X] $message" -ForegroundColor Red; exit 1 }
function Write-Step($message) { Write-Host "`n==> $message" -ForegroundColor Cyan }

Write-Step 'Checking .NET 10 SDK'
if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    Stop-WithMessage 'The .NET 10 SDK is not installed. Get it from https://dotnet.microsoft.com/download/dotnet/10.0'
}
if (-not (dotnet --list-sdks | Where-Object { $_ -match '^10\.' })) {
    Stop-WithMessage 'The .NET 10 SDK is missing. Get it from https://dotnet.microsoft.com/download/dotnet/10.0'
}
Write-Host 'OK'

Write-Step 'Finding SQL Server'
if (-not $Server) {
    $services = @(Get-Service -Name 'MSSQL$*', 'MSSQLSERVER' -ErrorAction SilentlyContinue | Where-Object Status -eq 'Running')
    $express = $services | Where-Object Name -eq 'MSSQL$SQLEXPRESS'
    if ($express) { $Server = '.\SQLEXPRESS' }
    elseif ($services.Count -gt 0) {
        $name = $services[0].Name
        if ($name -eq 'MSSQLSERVER') { $Server = '.' } else { $Server = '.\' + $name.Substring(6) }
    }
    elseif (Get-Command sqllocaldb -ErrorAction SilentlyContinue) { $Server = '(localdb)\MSSQLLocalDB' }
    else { Stop-WithMessage 'No running SQL Server was found. Install SQL Server Express, or pass -Server "name".' }
}
Write-Host "Server: $Server   Database: $Database"
$env:ConnectionStrings__Default = "Server=$Server;Database=$Database;Trusted_Connection=True;TrustServerCertificate=True"

Write-Step 'Checking the JWT secret (kept in User Secrets on this computer, never in Git)'
$hasSecret = dotnet user-secrets list | Where-Object { $_ -like 'JwtSettings:SecretKey*' }
if (-not $hasSecret -and -not $env:JwtSettings__SecretKey) {
    $secret = [guid]::NewGuid().ToString('N') + [guid]::NewGuid().ToString('N')
    dotnet user-secrets set 'JwtSettings:SecretKey' $secret | Out-Null
    if ($LASTEXITCODE -ne 0) { Stop-WithMessage 'Could not save the JWT secret.' }
    Write-Host 'Created a new random secret'
} else { Write-Host 'OK' }

Write-Step 'Checking the dotnet-ef tool'
if (-not (Get-Command dotnet-ef -ErrorAction SilentlyContinue)) {
    dotnet tool install --global dotnet-ef --version '10.*'
    if ($LASTEXITCODE -ne 0) { Stop-WithMessage 'Could not install dotnet-ef. Check the internet connection.' }
}
Write-Host 'OK'

Write-Step 'Building the project'
dotnet build -nologo -v q
if ($LASTEXITCODE -ne 0) { Stop-WithMessage 'The build failed. Read the error above.' }

Write-Step 'Creating / updating the database with the sample data'
dotnet ef database update --no-build --connection $env:ConnectionStrings__Default
if ($LASTEXITCODE -ne 0) {
    Stop-WithMessage "The database update failed. If '$Database' is an old copy, try: -Database EyeCareDemo"
}

if ($SetupOnly) { Write-Host "`nDatabase is ready." -ForegroundColor Green; exit 0 }

if (Get-NetTCPConnection -LocalPort $port -State Listen -ErrorAction SilentlyContinue) {
    Stop-WithMessage "Port $port is already in use. The API is probably already running in another window."
}

$env:ASPNETCORE_ENVIRONMENT = 'Development'
$urls = "http://localhost:$port"
if ($ShareOnWifi) { $urls = "http://0.0.0.0:$port" }

Write-Host "`nAPI test page : http://localhost:$port/scalar/v1" -ForegroundColor Green
if ($ShareOnWifi) {
    Get-NetIPConfiguration | Where-Object { $_.IPv4DefaultGateway } | ForEach-Object {
        Write-Host "For phones    : http://$($_.IPv4Address.IPAddress):$port" -ForegroundColor Green
    }
    Write-Host 'If Windows asks about the firewall, allow Private networks only.'
}
Write-Host "Press Ctrl+C to stop.`n"
dotnet run --no-build --no-launch-profile --urls $urls
