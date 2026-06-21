@echo off
REM Setup script for Partner Management application
REM Used for Windows development environment

echo.
echo ===================================
echo Partner Management System - SETUP
echo ===================================
echo.

REM Check .NET SDK
dotnet --version >nul 2>&1
if errorlevel 1 (
    echo ERROR: .NET SDK is not installed!
    echo Download .NET 8.0 SDK from https://dotnet.microsoft.com/download
    exit /b 1
)

echo [OK] .NET SDK found

REM Check Git
git --version >nul 2>&1
if errorlevel 1 (
    echo WARNING: Git is not installed or not in PATH
    echo Git is not required, but recommended
)

REM Install NuGet packages
echo.
echo Installing NuGet packages...
dotnet restore
if errorlevel 1 (
    echo ERROR: Package restore failed!
    exit /b 1
)

echo [OK] Packages installed

REM Build
echo.
echo Building project...
dotnet build
if errorlevel 1 (
    echo ERROR: Build failed!
    exit /b 1
)

echo [OK] Project built

REM Display message
echo.
echo ===================================
echo Setup completed successfully!
echo ===================================
echo.
echo Next steps:
echo 1. Initialize the database:
echo    - Open SQL Server Management Studio
echo    - Execute Data/InitializeDatabase.sql
echo.
echo 2. Update connection string in appsettings.json
echo    (if needed)
echo.
echo 3. Run the application:
echo    dotnet run
echo.
echo 4. Open browser:
echo    https://localhost:5001
echo.
pause
