@echo off
rem Builds and runs the tests of SQLIndexManager.Core alone, without those of the windows, then the report in the browser:
rem TestResults\test-report.html, the failed tests grouped by cause and the time of every test. No SQL Server is needed
rem More switches go through: RunCoreTests.cmd -NoBuild
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0TestReport.ps1" -Core -Open %*
set RESULT=%ERRORLEVEL%
rem Started by a double click: keep the window until a key is pressed
echo %cmdcmdline% | find /i "%~nx0" >nul && pause
exit /b %RESULT%
