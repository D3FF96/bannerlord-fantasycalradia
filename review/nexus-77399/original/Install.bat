@echo off
setlocal
cd /d "%~dp0"
set PYTHONUTF8=1

where py >nul 2>&1
if %ERRORLEVEL%==0 (
  py -3.11 -c "import sys" >nul 2>&1
  if %ERRORLEVEL%==0 (
    py -3.11 install.py %*
    goto :done
  )
  py -3 install.py %*
  goto :done
)

where python >nul 2>&1
if %ERRORLEVEL%==0 (
  python install.py %*
  goto :done
)

echo Python 3.11 or newer was not found.
echo Install Python from https://www.python.org/downloads/
echo Enable the Python launcher during setup, then run Install.bat again.

:done
echo.
pause
