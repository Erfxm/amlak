@echo off
REM AmlaakArab Setup Script
REM تنظیمات اولیه برنامه

echo.
echo ============================================
echo      AmlaakArab Setup
echo      سیستم مدیریت فایلینگ ملک
echo ============================================
echo.

REM بررسی وجود پوشه‌ها
if not exist "AmlaakArab.Models" (
    echo Error: AmlaakArab.Models folder not found!
    pause
    exit /b 1
)

if not exist "AmlaakArab.Data" (
    echo Error: AmlaakArab.Data folder not found!
    pause
    exit /b 1
)

if not exist "AmlaakArab.Business" (
    echo Error: AmlaakArab.Business folder not found!
    pause
    exit /b 1
)

if not exist "AmlaakArab.UI" (
    echo Error: AmlaakArab.UI folder not found!
    pause
    exit /b 1
)

echo [OK] All folders found successfully!
echo.
echo [INFO] Creating database directory...

if not exist "Database" mkdir Database

echo [OK] Database directory created!
echo.
echo [SUCCESS] Setup completed successfully!
echo.
echo Next steps:
echo 1. Open this project in Visual Studio
echo 2. Restore NuGet packages
echo 3. Build the solution
echo 4. Run the application
echo.
pause