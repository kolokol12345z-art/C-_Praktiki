@echo off
setlocal
where dotnet >nul 2>&1 || (echo Install .NET 8 SDK first. & pause & exit /b 1)
set "BACKEND="
for /d %%D in ("%~dp0*") do if exist "%%~fD\FitnessTracker\FitnessTracker.csproj" set "BACKEND=%%~fD\FitnessTracker"
if not defined BACKEND (echo Backend project not found. & pause & exit /b 1)
cd /d "%BACKEND%"
if /i "%~1"=="postgres" (set "Database__Provider=PostgreSQL") else (set "Database__Provider=Sqlite")
dotnet run --launch-profile http
set "RESULT=%ERRORLEVEL%"
if not "%RESULT%"=="0" pause
exit /b %RESULT%
