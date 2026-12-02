@echo off
REM Build-Host.bat - Build the HOST (Presenter) application
echo Building HOST application...

dotnet publish SOURCE_CODE/ProcessHuntCTF.Host/ProcessHuntCTF.Host.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:PublishReadyToRun=true -p:IncludeNativeLibrariesForSelfExtract=true

if %errorlevel% neq 0 (
    echo ERROR: HOST build failed!
    exit /b 1
)

echo HOST build completed successfully.
echo Output: SOURCE_CODE/ProcessHuntCTF.Host/bin/Release/net8.0-windows/win-x64/publish/Presenter.exe