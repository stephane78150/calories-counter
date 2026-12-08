@echo off
chcp 65001 >nul
echo Close this window to stop the application.
dotnet run --project "%~dp0CaloriesCounter" --launch-profile http -- --open
pause
