@echo off
setlocal
title Day 22 - Your first web page in C#
cd /d "%~dp0"
if exist "%ProgramFiles%\dotnet\dotnet.exe" set "PATH=%ProgramFiles%\dotnet;%PATH%"
where dotnet >nul 2>nul
if errorlevel 1 goto nodotnet
cls
echo Day 22 - Your first web page in C#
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
