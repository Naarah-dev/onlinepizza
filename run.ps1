# Builds the C# class library (copies DLLs into the web site's Bin) and starts the site on IIS Express.
# Requirements: .NET SDK (any recent version, for 'dotnet build') and IIS Express (installed with Visual Studio
# or the standalone "IIS Express" download). Then open http://localhost:8080/
param([int]$Port = 8080)
$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
dotnet build (Join-Path $root "src\OnlinePizza.Data\OnlinePizza.Data.csproj") -c Debug
if ($LASTEXITCODE -ne 0) { throw "Build failed" }
$iis = Join-Path $env:ProgramFiles "IIS Express\iisexpress.exe"
if (!(Test-Path $iis)) { $iis = Join-Path ${env:ProgramFiles(x86)} "IIS Express\iisexpress.exe" }
if (!(Test-Path $iis)) { throw "IIS Express not found. Install it or open OnlinePizza.sln in Visual Studio 2022 and press F5." }
Write-Host "Starting http://localhost:$Port/  (Ctrl+C to stop)"
& $iis /path:(Join-Path $root "src\OnlinePizza.Web") /port:$Port
