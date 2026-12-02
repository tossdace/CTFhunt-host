@echo off
REM Package-Host.bat - Create HOST distribution package
echo Creating HOST distribution package...

REM Clean previous package
if exist "HOST" rmdir /s /q "HOST"

mkdir HOST
mkdir HOST\Assets\Icons
mkdir HOST\Assets\Images
mkdir HOST\Data\Sessions
mkdir HOST\Data\Participants
mkdir HOST\AnswerKeys\PrivateAnswers
mkdir HOST\Scoreboard
mkdir HOST\Logs\HostLogs
mkdir HOST\Documentation

REM Copy executables and configs
copy "SOURCE_CODE\ProcessHuntCTF.Host\bin\Release\net8.0-windows\win-x64\publish\Presenter.exe" "HOST\Presenter.exe"
copy "SOURCE_CODE\ProcessHuntCTF.Host\bin\Release\net8.0-windows\win-x64\publish\HostConfig.json" "HOST\HostConfig.json"

REM Copy documentation
copy "DOCUMENTATION\Host-Manual.pdf" "HOST\Documentation\" 2>nul

echo HOST package created in HOST\ directory