@echo off
setlocal
title Build Your Own AI in C# - install
echo.
echo  BUILD YOUR OWN AI IN C#  -  One Bridge Technologies
echo.
echo  This file installs what the course needs:
echo    1. .NET 10 SDK    runs the code
echo    2. VS Code        to read and change the code
echo    3. Ollama         runs the AI on this PC
echo    4. Three AI models, about 3.6 GB
echo.
echo  It skips everything that you already have.
echo  You need Windows 10 (22H2) or 11, 8 GB of RAM and about 15 GB of free space.
echo  If it asks you to agree to terms, read them, then type Y and press Enter.
echo.
pause

where winget >nul 2>nul
if errorlevel 1 goto nowinget

:dotnet
echo.
echo [1 of 4] .NET 10 SDK
call :hasdotnet
if not errorlevel 1 goto dotnetok
winget install --exact --id Microsoft.DotNet.SDK.10 --source winget
call :hasdotnet
if errorlevel 1 goto nodotnet
:dotnetok
echo Ready.

echo.
echo [2 of 4] VS Code
call :hascode
if not errorlevel 1 goto codeok
winget install --exact --id Microsoft.VisualStudioCode --source winget
call :hascode
if errorlevel 1 echo VS Code is not installed yet. You can get it later from https://code.visualstudio.com
if errorlevel 1 goto ollama
:codeok
echo Ready.

:ollama
echo.
echo [3 of 4] Ollama
call :findollama
if defined OL goto ollamaok
winget install --exact --id Ollama.Ollama --source winget
call :findollama
if not defined OL goto noollama
:ollamaok
call :waitollama
if errorlevel 1 goto notrunning
echo Ready.

echo.
echo [4 of 4] AI models. The first time, this can take a while.
call :model llama3.2
if errorlevel 1 goto nomodel
call :model llama3.2:1b
if errorlevel 1 goto nomodel
call :model nomic-embed-text
if errorlevel 1 goto nomodel

echo.
echo  FINISHED. Your PC is ready.
echo  Now open the folder Day_01 and double-click RUN.bat
echo.
pause
exit /b 0

:hasdotnet
set "DN=dotnet"
where dotnet >nul 2>nul
if errorlevel 1 set "DN=%ProgramFiles%\dotnet\dotnet.exe"
"%DN%" --list-sdks 2>nul | findstr /b "10." >nul
exit /b %errorlevel%

:hascode
where code >nul 2>nul
if not errorlevel 1 exit /b 0
if exist "%LOCALAPPDATA%\Programs\Microsoft VS Code\Code.exe" exit /b 0
if exist "%ProgramFiles%\Microsoft VS Code\Code.exe" exit /b 0
exit /b 1

:findollama
set "OL="
if exist "%LOCALAPPDATA%\Programs\Ollama\ollama.exe" set "OL=%LOCALAPPDATA%\Programs\Ollama\ollama.exe"
if defined OL exit /b 0
where ollama >nul 2>nul
if not errorlevel 1 set "OL=ollama"
exit /b 0

:waitollama
curl -s -o nul --noproxy localhost http://localhost:11434
if not errorlevel 1 exit /b 0
if exist "%LOCALAPPDATA%\Programs\Ollama\ollama app.exe" start "" "%LOCALAPPDATA%\Programs\Ollama\ollama app.exe"
for /l %%i in (1,1,30) do (
  curl -s -o nul --noproxy localhost http://localhost:11434 && exit /b 0
  timeout /t 2 /nobreak >nul
)
exit /b 1

:model
"%OL%" show %1 >nul 2>nul
if not errorlevel 1 echo %1: ready
if not errorlevel 1 exit /b 0
echo Downloading %1
"%OL%" pull %1
exit /b %errorlevel%

:nowinget
echo.
echo I can't find winget, the Windows installer tool.
echo Install "App Installer" from the Microsoft Store, then start this file again.
echo Or install these three yourself:
echo   .NET 10 SDK  https://dotnet.microsoft.com/download
echo   VS Code      https://code.visualstudio.com
echo   Ollama       https://ollama.com/download
goto stop
:nodotnet
echo.
echo The .NET 10 SDK is not installed yet.
echo Get it from https://dotnet.microsoft.com/download, then start this file again.
goto stop
:noollama
echo.
echo Ollama is not installed yet.
echo Get it from https://ollama.com/download, then start this file again.
goto stop
:notrunning
echo.
echo Ollama is not running. Open Ollama from the Start menu, then start this file again.
goto stop
:nomodel
echo.
echo A model did not download. Check your internet, then start this file again.
:stop
echo.
pause
exit /b 1
