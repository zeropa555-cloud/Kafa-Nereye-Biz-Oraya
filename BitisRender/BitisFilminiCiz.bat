@echo off
REM Bitis filmini cizer (yaklasik 25-35 dk). Bitince Assets\Revize\Resources\Bitis icine 3 film yazar.
REM Renders the ending film (about 25-35 min). Writes 3 films into Assets\Revize\Resources\Bitis when done.
"D:\blender\blender.exe" -b --factory-startup --python "%~dp0surucu5.py"
echo.
echo Bitti / Done. log.txt dosyasina bakabilirsin.
pause
