@echo off
setlocal
cd /d "%~dp0"
if not exist dist mkdir dist
set "CSC=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
"%CSC%" /nologo /codepage:65001 /optimize+ /target:winexe /platform:x64 ^
  /out:dist\Foxfire.exe /win32icon:assets\Fox.ico ^
  /resource:assets\audio\Sky.wav /resource:assets\audio\Fx.wav ^
  /resource:assets\audio\Wind.wav /resource:assets\audio\Foot.wav /resource:assets\audio\Shard.wav ^
  /reference:System.Drawing.dll /reference:System.Windows.Forms.dll ^
  src\*.cs src\Graphics\*.cs src\Gameplay\*.cs tests\Tests.cs
exit /b %errorlevel%
