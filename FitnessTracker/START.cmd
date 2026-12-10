@echo off
setlocal
cd /d "%~dp0"
start "FitnessTracker API" cmd /d /c ""%~dp0START-BACKEND.cmd""
start "FitnessTracker Web" cmd /d /c ""%~dp0START-WEB.cmd""
