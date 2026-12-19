@echo off
setlocal
set "ROOT=%~dp0.."
for %%I in ("%ROOT%") do set "ROOT=%%~fI"
set "DATA_PROJECT=%ROOT%\src\Transferlotse.Data\Transferlotse.Data.csproj"
set "STARTUP_PROJECT=%ROOT%\src\Transferlotse.API\Transferlotse.API.csproj"

if "%~1"=="" (
  echo Usage: scripts\update-db.bat MigrationName
  echo Example: scripts\update-db.bat AddRefreshTokenTable
  exit /b 2
)

dotnet ef migrations add "%~1" --project "%DATA_PROJECT%" --startup-project "%STARTUP_PROJECT%"
if errorlevel 1 exit /b 1

dotnet ef database update --project "%DATA_PROJECT%" --startup-project "%STARTUP_PROJECT%"
if errorlevel 1 exit /b 1

echo Database migrations applied.
endlocal
