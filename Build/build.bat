@ECHO OFF


REM Select program path based on current machine environment
set ProgramDir=%ProgramFiles%
if not "%ProgramFiles(x86)%".=="". set ProgramDir=%ProgramFiles(x86)%


REM set logfile where the infos are written to, and clear that file
set LOG=build.log
echo. > %LOG%


echo.
echo -= ListeningTo =-
echo -===============-
echo.


echo.
echo Building ListeningTo...
"%WINDIR%\Microsoft.NET\Framework\v4.0.30319\MSBUILD.exe" /target:Rebuild /property:Configuration=Release;AllowUnsafeBlocks=true "..\ListeningTo.sln" >> %LOG%


echo.
echo Reading the version number...
set plugindll=..\ListeningTo\bin\Release\ListeningTo.dll
if not exist "%plugindll%" goto version_error
for /f "Tokens=5" %%a in ('filever "%plugindll%"') do set version=%%a
goto :version_done
:version_error
echo "ListeningTo.dll not found. version could not be read" >> %LOG%
goto :EOF
:version_done


echo.
echo Building MpeExtension package...
IF EXIST ..\MpeRelease\Update.xml DEL ..\MpeRelease\Update.xml
"%ProgramDir%\Team MediaPortal\MediaPortal\MpeMaker.exe" "..\MpeRelease\ListeningTo.xmp2" /V=%version% /B /UpdateXML >> %LOG%

