@echo off
cd /d "%~dp0"
title Wellness Hub - Localhost
echo Pornire Wellness Hub pe http://localhost:5150 ...
echo Apasa Ctrl+C in aceasta fereastra pentru a opri serverul.
echo.
dotnet run --project "WellnessHub\WellnessHub.csproj" --launch-profile http
if errorlevel 1 (
    echo.
    echo A aparut o eroare la pornire.
    pause
)
