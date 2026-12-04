; StarterApp installer — identity only; every installer rule lives in build\Installer.common.iss.

#define AppName      "StarterApp"
#define AppNameLatin "StarterApp"
#define AppTagline   ""
#define AppVersion   "1.0.0"
#define AppExe       "StarterApp.exe"
; Fixed from the first release: changing it makes Windows treat the next version as a second product.
; Generate a new GUID once per product (tools\new-product.ps1 does it).
#define AppId        "00000000-0000-0000-0000-000000000000"
#define DistName     "StarterApp"
#define SetupIcon    "..\..\src\StarterApp\Assets\App.ico"
#define OutputName   "StarterAppSetup"
#define CompanyRoot  "Developer"

#define SourceDir AddBackslash(SourcePath) + "..\publish\win-x64\" + DistName

#include "..\..\build\Installer.common.iss"
