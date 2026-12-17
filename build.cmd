@echo off
setlocal
cd /d "%~dp0"
set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist bin mkdir bin
if /i "%~1"=="test" goto test
"%CSC%" /nologo /target:winexe /optimize+ /out:bin\Mili.exe Kitten.cs
if errorlevel 1 exit /b 1
echo Built bin\Mili.exe
exit /b 0
:test
"%CSC%" /nologo /optimize+ /define:TEST /out:bin\Test.exe Kitten.cs
if errorlevel 1 exit /b 1
bin\Test.exe
