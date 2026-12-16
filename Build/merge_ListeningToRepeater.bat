@echo off

md tmp

ilmerge /out:tmp\ListeningToRepeater.exe ListeningToRepeater.exe ListeningTo.Core.dll
IF EXIST ListeningToRepeater_UNMERGED.exe del ListeningToRepeater_UNMERGED.exe
ren ListeningToRepeater.exe ListeningToRepeater_UNMERGED.exe
IF EXIST ListeningToRepeater_UNMERGED.pdb del ListeningToRepeater_UNMERGED.pdb
ren ListeningToRepeater.pdb ListeningToRepeater_UNMERGED.pdb

move tmp\*.* .
rd tmp
