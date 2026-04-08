del /q .\Release\*.*

echo Waiting for 10 seconds for delete
timeout /t 10
echo Resuming execution

xcopy .\iaabout\bin\Release\net9.0-windows8.0\iaabout.deps.json .\Release
xcopy .\iaabout\bin\Release\net9.0-windows8.0\iaabout.dll .\Release
xcopy .\iaabout\bin\Release\net9.0-windows8.0\iaabout.dll.config .\Release
xcopy .\iaabout\bin\Release\net9.0-windows8.0\iaabout.exe .\Release
xcopy .\iaabout\bin\Release\net9.0-windows8.0\iaabout.runtimeconfig.json .\Release

rem xcopy .\iaadmingui\bin\Release\net9.0-windows8.0\IMGAWizard.dll .\Release
xcopy .\iaadmingui\bin\Release\net9.0-windows8.0\iaadmingui.deps.json .\Release
xcopy .\iaadmingui\bin\Release\net9.0-windows8.0\iaadmingui.dll .\Release
xcopy .\iaadmingui\bin\Release\net9.0-windows8.0\iaadmingui.dll.config .\Release
xcopy .\iaadmingui\bin\Release\net9.0-windows8.0\iaadmingui.exe .\Release
xcopy .\iaadmingui\bin\Release\net9.0-windows8.0\iaadmingui.runtimeconfig.json .\Release
rem xcopy .\iaadmingui\bin\Release\net9.0-windows8.0\iaforms.dll .\Release

xcopy .\iabase\bin\Release\net9.0-windows8.0\iabase.deps.json .\Release
xcopy .\iabase\bin\Release\net9.0-windows8.0\iabase.dll .\Release
xcopy .\iabase\bin\Release\net9.0-windows8.0\iabase.dll.config .\Release
rem xcopy .\iabase\bin\Release\net9.0-windows8.0\iaforms.dll .\Release
xcopy .\iawizardlib\bin\Release\net9.0-windows8.0\iawizardlib.deps.json .\Release
xcopy .\iawizardlib\bin\Release\net9.0-windows8.0\iawizardlib.dll .\Release


xcopy .\iaforms\bin\Release\net9.0-windows8.0\iaforms.deps.json .\Release
xcopy .\iaforms\bin\Release\net9.0-windows8.0\iaforms.dll .\Release

xcopy .\iaimport\bin\Release\net9.0-windows8.0\checkout64.bmp .\Release
xcopy .\iaimport\bin\Release\net9.0-windows8.0\iaimport.deps.json .\Release
xcopy .\iaimport\bin\Release\net9.0-windows8.0\iaimport.dll .\Release
xcopy .\iaimport\bin\Release\net9.0-windows8.0\iaimport.exe .\Release
xcopy .\iaimport\bin\Release\net9.0-windows8.0\iaimport.runtimeconfig.json .\Release
xcopy .\iaimport\bin\Release\net9.0-windows8.0\notCheckout64.bmp .\Release

xcopy .\iaprop\bin\Release\net9.0-windows8.0\iaprop.deps.json .\Release
xcopy .\iaprop\bin\Release\net9.0-windows8.0\iaprop.dll .\Release
xcopy .\iaprop\bin\Release\net9.0-windows8.0\iaprop.exe .\Release
xcopy .\iaprop\bin\Release\net9.0-windows8.0\iaprop.runtimeconfig.json .\Release


xcopy .\iatray\bin\Release\net9.0-windows8.0\iagreen.ico .\Release
xcopy .\iatray\bin\Release\net9.0-windows8.0\iatray.deps.json .\Release
xcopy .\iatray\bin\Release\net9.0-windows8.0\iatray.dll .\Release
xcopy .\iatray\bin\Release\net9.0-windows8.0\iatray.exe .\Release
xcopy .\iatray\bin\Release\net9.0-windows8.0\iatray.runtimeconfig.json .\Release
xcopy .\iatray\bin\Release\net9.0-windows8.0\ImgArchive.ico .\Release
xcopy .\iatray\bin\Release\net9.0-windows8.0\ImgArchivegreen.ico .\Release

xcopy .\iawizard\bin\Release\net9.0-windows8.0\iawizard.deps.json .\Release
xcopy .\iawizard\bin\Release\net9.0-windows8.0\iawizard.dll .\Release
xcopy .\iawizard\bin\Release\net9.0-windows8.0\iawizard.dll.config .\Release
xcopy .\iawizard\bin\Release\net9.0-windows8.0\iawizard.exe .\Release
xcopy .\iawizard\bin\Release\net9.0-windows8.0\iawizard.runtimeconfig.json .\Release
xcopy .\iawizard\bin\Release\net9.0-windows8.0\IMGAWizard.dll .\Release

xcopy .\iachkin\bin\Release\net9.0-windows8.0\iachkin.deps.json .\Release
xcopy .\iachkin\bin\Release\net9.0-windows8.0\iachkin.dll .\Release
xcopy .\iachkin\bin\Release\net9.0-windows8.0\iachkin.dll.config .\Release
xcopy .\iachkin\bin\Release\net9.0-windows8.0\iachkin.exe .\Release
xcopy .\iachkin\bin\Release\net9.0-windows8.0\iachkin.runtimeconfig.json .\Release

xcopy .\iachkout\bin\Release\net9.0-windows8.0\iachkout.deps.json .\Release
xcopy .\iachkout\bin\Release\net9.0-windows8.0\iachkout.dll .\Release
xcopy .\iachkout\bin\Release\net9.0-windows8.0\iachkout.dll.config .\Release
xcopy .\iachkout\bin\Release\net9.0-windows8.0\iachkout.exe .\Release
xcopy .\iachkout\bin\Release\net9.0-windows8.0\iachkout.runtimeconfig.json .\Release

xcopy .\iaexport\bin\Release\net9.0-windows8.0\iaexport.deps.json .\Release
xcopy .\iaexport\bin\Release\net9.0-windows8.0\iaexport.dll .\Release
xcopy .\iaexport\bin\Release\net9.0-windows8.0\iaexport.dll.config .\Release
xcopy .\iaexport\bin\Release\net9.0-windows8.0\iaexport.exe .\Release
xcopy .\iaexport\bin\Release\net9.0-windows8.0\iaexport.runtimeconfig.json .\Release
