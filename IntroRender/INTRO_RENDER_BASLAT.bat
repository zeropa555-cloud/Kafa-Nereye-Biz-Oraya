@echo off
chcp 65001 >nul
echo Kafa Nereye Biz Oraya - yeni intro render ediliyor (yaklasik 30-40 dakika)...
echo Bu pencereyi kapatma.
"D:\Blender\blender.exe" -b --factory-startup --python "%~dp0surucu3.py"
echo.
echo Bitti! Claude a "bitti" yaz.
pause
