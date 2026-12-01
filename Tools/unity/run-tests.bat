@echo off
rem Runs the Unity tests in a separate Unity, so the open editor stays responsive (Tools\unity\run-tests.ps1).
rem   run-tests.bat                 EditMode, every test
rem   run-tests.bat -Quick          EditMode without the per-level Content cases (a few minutes)
rem   run-tests.bat -Platform PlayMode
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0run-tests.ps1" %*
