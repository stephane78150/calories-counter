@echo off
chcp 65001 >nul
echo Fermez cette fenetre pour arreter l'application.
dotnet run --project "%~dp0CaloriesCounter" --launch-profile http -- --ouvrir
pause
