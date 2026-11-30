@echo off
cd /d "%~dp0"
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /codepage:65001 /optimize /target:winexe /out:crosshair.exe /r:System.Windows.Forms.dll /r:System.Drawing.dll crosshair.cs
if exist crosshair.exe (echo Pronto: crosshair.exe criado com sucesso.) else (echo Falhou ao compilar.)
pause
