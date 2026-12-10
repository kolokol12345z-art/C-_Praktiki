@echo off
setlocal
cd /d "%~dp0FitnessTracker.Web"
where node >nul 2>&1 || (echo Install Node.js 22 LTS first. & pause & exit /b 1)
where npm >nul 2>&1 || (echo npm not found. Install Node.js with npm. & pause & exit /b 1)
if not exist "node_modules\.bin\vite.cmd" (
  call npm install --no-audit --no-fund
  if errorlevel 1 (pause & exit /b 1)
)
call npm run dev -- --open
set "RESULT=%ERRORLEVEL%"
if not "%RESULT%"=="0" pause
exit /b %RESULT%
