@echo off
echo ==============================================
echo Uploading Shadowlark's Oracle to GitHub...
echo ==============================================

:: Navigate to the project directory just in case it's run from somewhere else
cd /d "%~dp0"

:: Check if git is installed
git --version >nul 2>&1
if %errorlevel% neq 0 (
    echo [ERROR] Git is not installed or not in PATH. Please install Git for Windows.
    pause
    exit /b 1
)

:: Check if .git directory exists, if not initialize it
if not exist ".git" (
    echo [INFO] Initializing new Git repository...
    git init
    git branch -m main
    git remote add origin https://github.com/codefoxsoft/shadowlarkoracle.git
)

:: Ensure origin is set correctly just in case
git remote set-url origin https://github.com/codefoxsoft/shadowlarkoracle.git

:: Always pull first to avoid conflicts if the remote was updated externally
echo [INFO] Pulling latest changes from remote (if any)...
git pull origin main --rebase >nul 2>&1

:: Add all files to staging
echo [INFO] Staging files...
git add .

:: Commit with a timestamp
set datetime=%date% %time%
echo [INFO] Committing changes...
git commit -m "Auto-upload: %datetime%"

:: Push to remote main branch
echo [INFO] Pushing to GitHub...
git push -u origin main

if %errorlevel% equ 0 (
    echo ==============================================
    echo [SUCCESS] Shadowlark's Oracle successfully uploaded to GitHub!
    echo ==============================================
) else (
    echo ==============================================
    echo [FAILED] There was an error pushing to GitHub. Check the output above.
    echo ==============================================
)

pause
