@echo off
REM Host-Cleanup.bat - Clean HOST build artifacts
echo Cleaning HOST build artifacts...

if exist "SOURCE_CODE\ProcessHuntCTF.Host\bin" rmdir /s /q "SOURCE_CODE\ProcessHuntCTF.Host\bin"
if exist "SOURCE_CODE\ProcessHuntCTF.Host\obj" rmdir /s /q "SOURCE_CODE\ProcessHuntCTF.Host\obj"

echo HOST cleanup completed.