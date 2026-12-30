@echo off
setlocal
title Day 25 - A separate chat for every visitor
cd /d "%~dp0"
if exist "%ProgramFiles%\dotnet\dotnet.exe" set "PATH=%ProgramFiles%\dotnet;%PATH%"
where dotnet >nul 2>nul
if errorlevel 1 goto nodotnet
set "OL="
if exist "%LOCALAPPDATA%\Programs\Ollama\ollama.exe" set "OL=%LOCALAPPDATA%\Programs\Ollama\ollama.exe"
if defined OL goto haveollama
where ollama >nul 2>nul
if errorlevel 1 goto noollama
set "OL=ollama"
:haveollama
curl -s -o nul --noproxy localhost http://localhost:11434
if not errorlevel 1 goto running
echo Starting Ollama...
if exist "%LOCALAPPDATA%\Programs\Ollama\ollama app.exe" start "" "%LOCALAPPDATA%\Programs\Ollama\ollama app.exe"
for /l %%i in (1,1,30) do (
  curl -s -o nul --noproxy localhost http://localhost:11434 && goto running
  timeout /t 2 /nobreak >nul
)
echo Ollama is not running. Open Ollama from the Start menu, then start this file again.
goto stop
:running
"%OL%" show llama3.2 >nul 2>nul
if errorlevel 1 "%OL%" pull llama3.2
if errorlevel 1 goto nomodel
cls
echo Day 25 - A separate chat for every visitor
echo.
echo Your browser opens http://localhost:5000 in a few seconds.
echo If the page is not there yet, wait a moment and refresh it.
echo To stop, press Ctrl + C.
echo.
start "" /min cmd /c "timeout /t 8 /nobreak >nul & start http://localhost:5000"
dotnet run
echo.
pause
exit /b 0

:nodotnet
echo .NET is not installed. Go back one folder and double-click INSTALL.bat first.
goto stop
:noollama
echo Ollama is not installed. Go back one folder and double-click INSTALL.bat first.
goto stop
:nomodel
echo The AI model did not download. Check your internet, then start this file again.
:stop
echo.
pause
exit /b 1
