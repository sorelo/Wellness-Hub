@echo off
cd /d "%~dp0"
title Wellness Hub - Docker Down
powershell -ExecutionPolicy Bypass -File "scripts\docker-down.ps1"
pause
