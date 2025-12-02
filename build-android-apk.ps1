# Build Android APK - GuessTheNumber
# This script builds an unsigned APK for testing

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  Building GuessTheNumber Android APK  " -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Set error action
$ErrorActionPreference = "Stop"

# Project configuration
$ProjectFile = "GuessTheNumber.csproj"
$OutputDir = ".\android-apk-output"
$Configuration = "Release"
$Framework = "net9.0-android"

# Clean previous output
Write-Host "[1/5] Cleaning previous builds..." -ForegroundColor Yellow
if (Test-Path $OutputDir) {
    Remove-Item -Recurse -Force $OutputDir
}
dotnet clean -c $Configuration -f $Framework
Write-Host "? Clean completed" -ForegroundColor Green
Write-Host ""

# Restore packages
Write-Host "[2/5] Restoring NuGet packages..." -ForegroundColor Yellow
dotnet restore $ProjectFile
Write-Host "? Restore completed" -ForegroundColor Green
Write-Host ""

# Build the project
Write-Host "[3/5] Building project in Release mode..." -ForegroundColor Yellow
dotnet build $ProjectFile -c $Configuration -f $Framework --no-restore
Write-Host "? Build completed" -ForegroundColor Green
Write-Host ""

# Publish APK
Write-Host "[4/5] Publishing APK..." -ForegroundColor Yellow
dotnet publish $ProjectFile -c $Configuration -f $Framework -o $OutputDir --no-restore
Write-Host "? Publish completed" -ForegroundColor Green
Write-Host ""

# Find and display APK location
Write-Host "[5/5] Locating APK file..." -ForegroundColor Yellow
$ApkFiles = Get-ChildItem -Path $OutputDir -Filter "*.apk" -Recurse
if ($ApkFiles.Count -gt 0) {
    Write-Host "? APK created successfully!" -ForegroundColor Green
    Write-Host ""
    Write-Host "========================================" -ForegroundColor Cyan
    Write-Host "           BUILD SUCCESSFUL             " -ForegroundColor Green
    Write-Host "========================================" -ForegroundColor Cyan
    Write-Host ""
    
    foreach ($apk in $ApkFiles) {
        $sizeInMB = [math]::Round($apk.Length / 1MB, 2)
        Write-Host "?? APK File: $($apk.Name)" -ForegroundColor Cyan
        Write-Host "?? Location: $($apk.FullName)" -ForegroundColor Cyan
        Write-Host "?? Size: $sizeInMB MB" -ForegroundColor Cyan
        Write-Host ""
    }
    
    Write-Host "Next Steps:" -ForegroundColor Yellow
    Write-Host "1. Transfer APK to your Android device" -ForegroundColor White
    Write-Host "2. Enable 'Install from Unknown Sources' on your device" -ForegroundColor White
    Write-Host "3. Install the APK" -ForegroundColor White
    Write-Host ""
    Write-Host "Or install via ADB:" -ForegroundColor Yellow
    Write-Host "   adb install `"$($ApkFiles[0].FullName)`"" -ForegroundColor Gray
    Write-Host ""
    
    # Open output folder
    Write-Host "Opening output folder..." -ForegroundColor Yellow
    Start-Process explorer.exe -ArgumentList $OutputDir
    
} else {
    Write-Host "? APK file not found!" -ForegroundColor Red
    Write-Host "Check the build output for errors." -ForegroundColor Red
}

Write-Host ""
Write-Host "Press any key to exit..."
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
