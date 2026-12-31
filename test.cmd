@echo off
setlocal
cd /d "%~dp0"
call build.cmd
if errorlevel 1 exit /b 1
if not exist artifacts\tests mkdir artifacts\tests
if /I "%1"=="search" (
  "%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /codepage:65001 /optimize+ /out:artifacts\tests\Verify.exe src\Gameplay\*.cs tests\Verify.cs
  if errorlevel 1 exit /b 1
  pushd artifacts\tests
  Verify.exe > routes.txt
  if errorlevel 1 exit /b 1
  Verify.exe trails >> routes.txt
  if errorlevel 1 exit /b 1
  Verify.exe sites >> routes.txt
  if errorlevel 1 exit /b 1
  type routes.txt
  findstr /C:"FAIL" /C:"False" routes.txt >nul && exit /b 1
) else (
  copy /y tests\routes\*.bin artifacts\tests\ >nul || exit /b 1
  pushd artifacts\tests
)
type nul > results.txt
start "" /wait "..\..\dist\Foxfire.exe" --test
if errorlevel 1 exit /b 1
type results.txt
findstr /x "PASS" results.txt >nul || exit /b 1
popd
exit /b 0
