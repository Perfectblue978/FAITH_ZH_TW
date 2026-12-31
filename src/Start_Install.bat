@echo off
setlocal DisableDelayedExpansion
if not exist "%~dp0Patch.exe" (
  echo Patch.exe is missing. Extract the entire package into the FAITH game folder.
  pause
  exit /b 1
)
"%~dp0Patch.exe" menu "%~dp0."
if errorlevel 1 pause
exit /b %errorlevel%
