@echo off
setlocal
set CSC=C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe
if not exist "%CSC%" (
    echo ERROR: Could not find C# compiler at %CSC%
    exit /b 1
)
"%CSC%" /nologo /target:winexe /optimize+ /platform:anycpu ^
    /out:"%~dp0AlwaysOnTopTray.exe" ^
    /r:System.dll ^
    /r:System.Core.dll ^
    /r:System.Drawing.dll ^
    /r:System.Windows.Forms.dll ^
    "%~dp0AlwaysOnTopTray.cs"
if errorlevel 1 (
    echo Build FAILED.
    exit /b 1
)
echo Built "%~dp0AlwaysOnTopTray.exe" successfully.
endlocal
