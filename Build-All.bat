@echo off
REM Build-All.bat - Build all applications
echo Building all applications...

call Build-Host.bat
if %errorlevel% neq 0 exit /b 1

call Build-Player.bat
if %errorlevel% neq 0 exit /b 1

echo.
echo Building Worker executable...
dotnet publish SOURCE_CODE/ProcessHuntCTF.Worker/ProcessHuntCTF.Worker.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:PublishReadyToRun=true -p:IncludeNativeLibrariesForSelfExtract=true
if %errorlevel% neq 0 (
    echo ERROR: Worker build failed!
    exit /b 1
)

echo.
echo All builds completed successfully!
echo HOST:  SOURCE_CODE/ProcessHuntCTF.Host/bin/Release/net8.0-windows/win-x64/publish/Presenter.exe
echo PLAYER: SOURCE_CODE/ProcessHuntCTF.Player/bin/Release/net8.0-windows/win-x64/publish/ProcessHunt.exe
echo WORKER: SOURCE_CODE/ProcessHuntCTF.Worker/bin/Release/net8.0/win-x64/publish/Worker.exe