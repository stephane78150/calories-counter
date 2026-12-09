@echo off
chcp 65001 >nul
echo Close this window to stop the application.

rem Builds the React app into api-dotnet\CaloriesCounter\wwwroot (ADR 0009), then starts the application.
pushd "%~dp0client-react"
call pnpm install --frozen-lockfile
if errorlevel 1 goto failed
call pnpm build
if errorlevel 1 goto failed
popd

dotnet run --project "%~dp0api-dotnet\CaloriesCounter" --launch-profile http -- --open
pause
exit /b 0

:failed
popd
echo The React app could not be built. The application was not started.
pause
exit /b 1
