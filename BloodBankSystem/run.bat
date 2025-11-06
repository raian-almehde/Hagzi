@echo off
chcp 65001 > nul
echo ==================================
echo Blood Bank Management System
echo نظام إدارة بنك الدم
echo ==================================
echo.

REM Check if .NET is installed
where dotnet >nul 2>nul
if %ERRORLEVEL% NEQ 0 (
    echo ❌ .NET SDK is not installed!
    echo ❌ .NET SDK غير مثبت!
    echo.
    echo Please install .NET 6.0 or higher from: https://dotnet.microsoft.com/download
    echo الرجاء تثبيت .NET 6.0 أو أحدث من: https://dotnet.microsoft.com/download
    pause
    exit /b 1
)

REM Display .NET version
echo ✓ .NET SDK Found
echo ✓ تم العثور على .NET SDK
dotnet --version
echo.

REM Build the project
echo Building project...
echo جاري بناء المشروع...
dotnet build --verbosity quiet

if %ERRORLEVEL% EQU 0 (
    echo ✓ Build successful
    echo ✓ تم البناء بنجاح
    echo.
    echo Starting Blood Bank System...
    echo جاري تشغيل نظام بنك الدم...
    echo.
    echo ==================================
    echo.

    REM Run the project
    dotnet run
) else (
    echo ❌ Build failed
    echo ❌ فشل البناء
    pause
    exit /b 1
)
