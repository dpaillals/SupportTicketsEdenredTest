param(
    [string]$ProjectPath = ".",
    [switch]$InstallDependencies = $false,
    [int]$Port = 4200,
    [switch]$OpenBrowser = $true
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

function Test-CommandAvailable {
    param(
        [string]$Command,
        [string]$ErrorMessage
    )

    if (-not (Get-Command $Command -ErrorAction SilentlyContinue)) {
        throw $ErrorMessage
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
    Test-CommandAvailable -Command "node" -ErrorMessage "No se encontró Node.js en PATH. Instálalo y vuelve a intentar."
    Test-CommandAvailable -Command "npm" -ErrorMessage "No se encontró npm en PATH. Instálalo y vuelve a intentar."

    $ProjectPath = Resolve-ScriptPath $ProjectPath

    if (-not (Test-Path $ProjectPath)) {
        throw "No existe la ruta del frontend: $ProjectPath"
    }

    $PackageJsonPath = Join-Path $ProjectPath "package.json"
    if (-not (Test-Path $PackageJsonPath)) {
        throw "No se encontró package.json en: $ProjectPath"
    }

    Push-Location $ProjectPath

    if ($InstallDependencies -or -not (Test-Path (Join-Path $ProjectPath "node_modules"))) {
        Invoke-Step -Message "Instalar dependencias (npm install)" -Action {
            npm install
        }
    }

    if ($OpenBrowser) {
        Start-Process "http://localhost:$Port"
    }

    Invoke-Step -Message "Levantar frontend Angular" -Action {
        npm run start -- --port $Port
    }
}
catch {
    Write-Host ""
    Write-Host "ERROR: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}
finally {
    Pop-Location -ErrorAction SilentlyContinue
}
