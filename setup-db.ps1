# Creates the onlinepizza database and loads demo data into XAMPP MySQL/MariaDB.
# Usage (PowerShell):  .\setup-db.ps1            (XAMPP in C:\xampp, user root, empty password)
#                      .\setup-db.ps1 -MySqlExe "C:\path\mysql.exe" -User root -Password secret
param(
    [string]$MySqlExe = "C:\xampp\mysql\bin\mysql.exe",
    [string]$User = "root",
    [string]$Password = ""
)
$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
if (!(Test-Path $MySqlExe)) { throw "mysql.exe not found at $MySqlExe. Start XAMPP or pass -MySqlExe." }
$pw = if ($Password -ne "") { "-p$Password" } else { "" }
foreach ($f in @("01_schema.sql", "02_seed.sql")) {
    $path = Join-Path $root "database\$f"
    Write-Host "Running $f ..."
    cmd /c "`"$MySqlExe`" -u $User $pw --default-character-set=utf8mb4 < `"$path`""
    if ($LASTEXITCODE -ne 0) { throw "Failed while running $f" }
}
Write-Host "Database 'onlinepizza' is ready. Demo logins: customer1 / Customer@123, admin / Admin@123"
