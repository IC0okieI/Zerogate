@echo off
setlocal
set "ROOT=%~dp0.."
for %%I in ("%ROOT%") do set "ROOT=%%~fI"
set "DATA_PROJECT=%ROOT%\src\Transferlotse.Data\Transferlotse.Data.csproj"
set "STARTUP_PROJECT=%ROOT%\src\Transferlotse.API\Transferlotse.API.csproj"
set "MIGRATIONS_DIR=%ROOT%\src\Transferlotse.Data\Migrations"
set "DB_FILE=%ROOT%\src\Transferlotse.API\transferlotse.sqlite"

echo WARNING: This will permanently delete the SQLite database and all migration files.
set /p "CONFIRM=Type RESET to continue: "
if /I not "%CONFIRM%"=="RESET" (
  echo Cancelled.
  exit /b 1
)

dotnet tool list --global | findstr /I "dotnet-ef" >nul
if errorlevel 1 dotnet tool install --global dotnet-ef
if errorlevel 1 exit /b 1

if exist "%DB_FILE%" del /q "%DB_FILE%"
if exist "%DB_FILE%-shm" del /q "%DB_FILE%-shm"
if exist "%DB_FILE%-wal" del /q "%DB_FILE%-wal"
if exist "%MIGRATIONS_DIR%" rmdir /s /q "%MIGRATIONS_DIR%"
mkdir "%MIGRATIONS_DIR%"

dotnet ef migrations add InitialCreate --project "%DATA_PROJECT%" --startup-project "%STARTUP_PROJECT%" --output-dir Migrations
if errorlevel 1 exit /b 1

dotnet ef database update --project "%DATA_PROJECT%" --startup-project "%STARTUP_PROJECT%"
if errorlevel 1 exit /b 1

echo Database reset complete.
endlocal
