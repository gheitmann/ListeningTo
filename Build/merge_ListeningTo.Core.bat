@echo off

md tmp

ilmerge /out:tmp\ListeningTo.Core.dll ListeningTo.Core.dll Interop.SKYPE4COMLib.dll
IF EXIST ListeningTo.Core_UNMERGED.exe del ListeningTo.Core_UNMERGED.exe
ren ListeningTo.Core.exe ListeningTo.Core_UNMERGED.exe
IF EXIST ListeningTo.Core_UNMERGED.pdb del ListeningTo.Core_UNMERGED.pdb
ren ListeningTo.Core.pdb ListeningTo.Core_UNMERGED.pdb

move tmp\*.* .
rd tmp
