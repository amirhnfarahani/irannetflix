@echo off
start "IranNetflix Backend" cmd /k "cd /d "%~dp0IranNetflix.Api" && dotnet run"
start "IranNetflix Frontend" cmd /k "cd /d "%~dp0" && npm run dev"
timeout /t 6 /nobreak >nul
start http://localhost:3000
