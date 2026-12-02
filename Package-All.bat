@echo off
REM Package-All.bat - Create all distribution packages
echo Creating all distribution packages...

call Package-Host.bat
if %errorlevel% neq 0 exit /b 1

call Package-Player.bat
if %errorlevel% neq 0 exit /b 1

echo.
echo Creating full development package...

REM Create full package structure
if exist "PROCESS_HUNT_CTF_2.0_FULL" rmdir /s /q "PROCESS_HUNT_CTF_2.0_FULL"

mkdir PROCESS_HUNT_CTF_2.0_FULL
xcopy /E /I /Y HOST PROCESS_HUNT_CTF_2.0_FULL\HOST\
xcopy /E /I /Y PLAYER PROCESS_HUNT_CTF_2.0_FULL\PLAYER\
xcopy /E /I /Y SOURCE_CODE PROCESS_HUNT_CTF_2.0_FULL\SOURCE_CODE\
xcopy /E /I /Y BUILD PROCESS_HUNT_CTF_2.0_FULL\BUILD\
xcopy /E /I /Y CLEANUP PROCESS_HUNT_CTF_2.0_FULL\CLEANUP\
xcopy /E /I /Y TESTS PROCESS_HUNT_CTF_2.0_FULL\TESTS\
copy README.md PROCESS_HUNT_CTF_2.0_FULL\ 2>nul

echo.
echo All packages created successfully!
echo HOST-only:       HOST\
echo PLAYER-only:     PLAYER\
echo Full development: PROCESS_HUNT_CTF_2.0_FULL\