@echo off
cd /d "%~dp0"
title Wellness Hub - Docker Up
echo Pornire Wellness Hub in Docker (PostgreSQL + ASP.NET Core)...
powershell -ExecutionPolicy Bypass -File "scripts\docker-up.ps1"
if errorlevel 1 (
    echo.
    echo Eroare la pornirea Docker. Verifica daca Docker Desktop este pornit.
    pause
) else (
    echo.
    echo Deschide http://localhost:8080 in browser.
    pause
)
