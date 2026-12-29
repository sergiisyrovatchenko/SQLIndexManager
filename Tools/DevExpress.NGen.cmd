@echo off
rem Compiles the DevExpress assemblies of this folder to native images (NGen), so that application starts
rem without compiling DevExpress on the fly. Needs administrator rights: run it as it is, it asks for them.
rem Once per machine and per DevExpress version: an image serves only the very file it was made of.
rem   NGen.cmd             makes the images
rem   NGen.cmd uninstall   removes them
setlocal
net session >nul 2>&1 && goto :elevated
if "%~1"=="" (powershell -NoProfile -Command "Start-Process -FilePath '%~f0' -Verb RunAs") else (powershell -NoProfile -Command "Start-Process -FilePath '%~f0' -ArgumentList '%~1' -Verb RunAs")
exit /b

:elevated
rem the application runs 64-bit wherever it can (AnyCPU, Prefer32Bit off): the images are made for the 64-bit runtime
set "NGEN=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\ngen.exe"
if not exist "%NGEN%" set "NGEN=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\ngen.exe"
set "ACTION=install"
if /i "%~1"=="uninstall" set "ACTION=uninstall"
for %%f in (
  DevExpress.Data.v25.2.dll
  DevExpress.Data.Desktop.v25.2.dll
  DevExpress.Drawing.v25.2.dll
  DevExpress.Printing.v25.2.Core.dll
  DevExpress.Utils.v25.2.dll
  DevExpress.XtraBars.v25.2.dll
  DevExpress.XtraEditors.v25.2.dll
  DevExpress.XtraGrid.v25.2.dll
  DevExpress.XtraLayout.v25.2.dll
) do call :ngen %%f
echo Done.
pause
exit /b

:ngen
<nul set /p "=%ACTION% %~1 ... "
set "LOG=%TEMP%\NGen.log"
"%NGEN%" %ACTION% "%~dp0%~1" /nologo /silent >"%LOG%" 2>&1
set "RC=%errorlevel%"
powershell -NoProfile -Command "if (%RC% -eq 0) { Write-Host 'OK' -ForegroundColor Green } else { Write-Host 'FAILED' -ForegroundColor Red; $e = Get-Content '%LOG%' | Where-Object { $_.Trim() } | Select-Object -First 1; if ($e) { Write-Host ('  ' + $e.Trim()) -ForegroundColor Yellow } }"
exit /b
