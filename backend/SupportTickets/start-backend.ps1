param(
    [string]$SolutionPath = "SupportTickets.slnx",
    [string]$StartupProject = "SupportTickets.API\SupportTickets.API.csproj",
    [switch]$ApplyMigrations = $true,
    [string]$Environment = "Development",
    [string]$Urls = "https://localhost:7017;http://localhost:5074",
    [string]$SwaggerUrl = "https://localhost:7017/swagger"
)

$ErrorActionPreference = "Stop"
$ScriptRoot = Split-Path -Parent $PSCommandPath

function Resolve-ScriptPath {
    param(
        [string]$Path
    )

    if ([System.IO.Path]::IsPathRooted($Path)) {
        return $Path
    }

    return Join-Path $ScriptRoot $Path
}

function Test-DotnetInstalled {
    try {
        $null = dotnet --version
    }
    catch {
        throw "No se encontró dotnet en PATH. Instala .NET SDK 8 y vuelve a intentar."
    }
}

function Invoke-Step {
    param(
        [string]$Message,
        [scriptblock]$Action
    )
    Write-Host ""
    Write-Host "==> $Message" -ForegroundColor Cyan
    & $Action
    Write-Host "OK: $Message" -ForegroundColor Green
}

try {
    Test-DotnetInstalled

    $SolutionPath = Resolve-ScriptPath $SolutionPath
    $StartupProject = Resolve-ScriptPath $StartupProject

    if (-not (Test-Path $SolutionPath)) {
        throw "No existe la solución en: $SolutionPath"
    }

    if (-not (Test-Path $StartupProject)) {
        throw "No existe el proyecto API en: $StartupProject"
    }

    Invoke-Step -Message "Restaurar paquetes NuGet" -Action {
        dotnet restore $SolutionPath
    }

    Invoke-Step -Message "Compilar solución" -Action {
        dotnet build $SolutionPath -c Debug --no-restore
    }

    Invoke-Step -Message "Levantar API" -Action {
        $env:ASPNETCORE_ENVIRONMENT = $Environment
        Start-Process $SwaggerUrl
        dotnet run --project $StartupProject --urls $Urls
    }
}
catch {
    Write-Host ""
    Write-Host "ERROR: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}