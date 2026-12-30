@echo off
setlocal
title Bonus - use shared hosting
cd /d "%~dp0"
if exist "%ProgramFiles%\dotnet\dotnet.exe" set "PATH=%ProgramFiles%\dotnet;%PATH%"
where dotnet >nul 2>nul
if errorlevel 1 goto nodotnet
if exist key.json goto havekey
copy key.example.json key.json >nul
echo Paste your Ollama key in the file that opens, save it, and close it.
start "" /wait notepad key.json
:havekey
cls
echo Bonus - use shared hosting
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
:stop
echo.
pause
exit /b 1
