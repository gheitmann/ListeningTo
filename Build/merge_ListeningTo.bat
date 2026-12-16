@echo off

md tmp

ilmerge /out:tmp\ListeningTo.dll ListeningTo.dll ListeningTo.Core.dll
IF EXIST ListeningTo_UNMERGED.dll del ListeningTo_UNMERGED.dll
ren ListeningTo.dll ListeningTo_UNMERGED.dll
IF EXIST ListeningTo_UNMERGED.pdb del ListeningTo_UNMERGED.pdb
ren ListeningTo.pdb ListeningTo_UNMERGED.pdb

move tmp\*.* .
rd tmp
