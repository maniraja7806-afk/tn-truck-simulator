@echo off
title TN Truck Simulator - Roads of Tamil Nadu
cd /d "%~dp0"
if exist "TNTruckSimulator_Preview.exe" (
    TNTruckSimulator_Preview.exe 2>nul
    if %errorlevel% equ 0 exit /b 0
)
powershell -NoProfile -ExecutionPolicy Bypass -STA -File "%~dp0Launch_Preview.ps1"
