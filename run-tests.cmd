@echo off
REM Vehicle Rental Microservice Test Runner for Windows
REM This batch file provides a simple interface for running the PowerShell test script

setlocal enabledelayedexpansion

REM Check if PowerShell is available
where powershell.exe >nul 2>nul
if errorlevel 1 (
    echo ERROR: PowerShell is not available on this system
    echo Please install PowerShell or use run-tests.sh on Unix systems
    exit /b 1
)

REM Default parameters
set CLEANUP_AFTER=
set VERBOSE=
set HELP=

REM Parse command line arguments
:parse_args
if "%~1"=="" goto :end_parse
if /i "%~1"=="--no-cleanup" (
    set CLEANUP_AFTER=-CleanupAfter:$false
    shift
    goto :parse_args
)
if /i "%~1"=="--verbose" (
    set VERBOSE=-Verbose
    shift
    goto :parse_args
)
if /i "%~1"=="-v" (
    set VERBOSE=-Verbose
    shift
    goto :parse_args
)
if /i "%~1"=="--help" (
    set HELP=true
    shift
    goto :parse_args
)
if /i "%~1"=="-h" (
    set HELP=true
    shift
    goto :parse_args
)
echo Unknown option: %~1
echo Use --help for usage information
exit /b 1

:end_parse

if defined HELP (
    echo Usage: %~nx0 [OPTIONS]
    echo.
    echo Options:
    echo   --no-cleanup      Don't stop MongoDB after tests
    echo   --verbose, -v     Show detailed test output
    echo   --help, -h        Show this help message
    echo.
    echo This is a wrapper for run-tests.ps1 PowerShell script
    exit /b 0
)

REM Check if the PowerShell script exists
if not exist "run-tests.ps1" (
    echo ERROR: run-tests.ps1 not found in current directory
    echo Please run this script from the project root directory
    exit /b 1
)

echo Vehicle Rental Microservice - Test Runner (Windows)
echo Running PowerShell test script...
echo.

REM Execute PowerShell script with parameters
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "run-tests.ps1" %CLEANUP_AFTER% %VERBOSE%

REM Pass through the exit code from PowerShell
exit /b !errorlevel!