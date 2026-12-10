@echo off
chcp 65001 >nul
echo Close this window to stop the Blazor front. The API runs in its own window: close it too.

rem The Blazor front calls the API from its server (ADR 0021): start the API in a window of its own, then the front.
start "Calorie counter API" dotnet run --project "%~dp0api-dotnet\CaloriesCounter" --launch-profile http

rem Building the front also builds its stylesheet (it installs the Node dependencies in client-blazor\).
dotnet run --project "%~dp0client-blazor\CaloriesCounter.Blazor" --launch-profile http
pause
