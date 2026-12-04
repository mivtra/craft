; ============================================================
;  منطق التثبيت الموحّد لكل تطبيقات المطوّر.
;
;  Comments and directives are in English by design: .iss is compiled by ISCC
;  whose parser is ASCII-oriented for directives. User-facing wizard strings are
;  bilingual (Arabic + English) — the official Arabic.isl / Default.isl
;  translations plus the [CustomMessages] below.
;
;  THIS FILE MUST BE SAVED AS UTF-8 WITH BOM. Inno Setup 6 requires the BOM to
;  read non-ASCII literals; without it the Arabic strings arrive as mojibake and
;  the wizard shows garbage — a failure that compiles cleanly and only shows up
;  on screen.
;
;  Usage — each app's .iss defines its own constants, then includes this file:
;
;      #define AppName      "MyApp"   ; للتوثيق فقط — لا يظهر في أي واجهة تثبيت
;      #define AppNameLatin "Anbar"  ; الاسم الوحيد الظاهر: مسار التثبيت والاختصارات وكل نصّ مرئي
;      #define AppTagline   "نظام إدارة المستودعات"
;      #define AppVersion   "1.0.0"
;      #define AppExe       "MyApp.exe"
;      #define AppId        "7C1E4A62-3B95-4E0D-9F27-1A6D8B5C0E43"
;      #define DistName     "MyApp"
;      #define SetupIcon    "..\src\MyApp\Assets\App.ico"
;      #define OutputName   "AnbarSetup"
;      #include "..\..\Shared\Installer.common.iss"
;
;  كل الأسماء المرئية في المثبّت إنجليزية (AppNameLatin) بقرار صريح — الاختصارات
;  ومجلد قائمة ابدأ وسجلّ البرامج المثبَّتة، لا AppName العربي في أيّ منها. لغة
;  التطبيق نفسه بعد التثبيت غير متأثرة، وتبقى تتبع ويندوز كالمعتاد.
;
;  Requires Inno Setup 6+ (Unicode). Version 5 is ANSI and will mangle Arabic.
; ============================================================

; Company root folder shared by every product — FIXED, no exception.
#ifndef CompanyRoot
  #define CompanyRoot "Developer"
#endif

; Publisher defaults to the company; an app may override it before including.
#ifndef AppPublisher
  #define AppPublisher CompanyRoot
#endif

; The publish tree produced by Shared\Publish.props.
; Each app's .iss now lives at <Project>\deployment\installer\ and defines its own
; SourceDir pointing at <Project>\deployment\publish\win-x64\<DistName>, so the
; product and its installer live inside the same repository.
; The fallback below is the old single shared dist\ root, kept so any .iss that
; has not been moved yet still resolves instead of failing at compile time.
#ifndef SourceDir
  #define SourceDir AddBackslash(SourcePath) + "..\dist\" + DistName
#endif

[Setup]
; A fixed GUID identifies the product across versions. Never change it: a new
; GUID makes Windows treat an upgrade as a second, separate product and the old
; version stays installed alongside.
AppId={{{#AppId}}
AppName={#AppNameLatin}
AppVersion={#AppVersion}
AppVerName={#AppNameLatin} {#AppVersion}
AppPublisher={#AppPublisher}
VersionInfoVersion={#AppVersion}

; Every product installs under {autopf}\<CompanyRoot>\<Product>, each in its own
; subfolder. Two products sharing one folder would overwrite each other's runtime
; DLLs (all of them ship PresentationFramework, e_sqlite3, ...) and the second
; install would silently break the first.
DefaultDirName={autopf}\{#CompanyRoot}\{#AppNameLatin}

; The user may relocate the whole company tree, but not scatter one product out of
; it — DisableDirPage keeps the wizard from offering a per-product path.
DisableDirPage=auto

; كل الأسماء المرئية إنجليزية — قرار صريح، لا سهو: كانت هذه الأسطر تستعمل
; ‏{#AppName} (عربي لستة من عشرة منتجات) فتظهر اختصارات سطح المكتب وقائمة ابدأ
; باسم عربي رغم أن مجلد التثبيت والملف التنفيذي إنجليزيان أصلاً — تناقض مباشر.
; ‏{#AppNameLatin} هو الهوية الإنجليزية الوحيدة لكل منتج، ولا حاجة لقرار تسمية
; جديد: هي نفسها اسم مجلد التثبيت. لغة التطبيق نفسه بعد التشغيل غير متأثرة
; بهذا إطلاقاً — تتبع ويندوز كما هي، هذا يخصّ نصوص المثبّت فقط.
DefaultGroupName={#AppNameLatin}
; The product name only, like every well-known program : no tagline in Apps & features, shortcuts or the Start menu. AppTagline stays
; defined in each app .iss for docs; nothing visible uses it.
UninstallDisplayName={#AppNameLatin}
UninstallDisplayIcon={app}\{#AppExe}

; مخرَج المثبّت يجاور بقية منتجات التوزيع داخل المستودع نفسه:
; ‏<المشروع>\deployment\packages\ — مستبعَد من Git لأنه عشرات الميغابايتات.
#ifndef OutputDir
  #define OutputDir "..\packages"
#endif
OutputDir={#OutputDir}
OutputBaseFilename={#OutputName}-{#AppVersion}
SetupIconFile={#SetupIcon}

; The payload is a few hundred MB of mostly compressible IL. lzma2/max cuts it
; hard; the extra compression time is paid once by us, the download size by all.
Compression=lzma2/max
SolidCompression=yes

; x64 only: every app is published win-x64 and cannot run on x86.
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible

; Per-machine install needs elevation; admin asks once, up front.
PrivilegesRequired=admin
WizardStyle=modern
DisableProgramGroupPage=yes
AllowNoIcons=yes

; Follows Windows, does not force: Inno preselects the wizard language matching
; the system locale, so an Arabic Windows opens in Arabic and an English one in
; English — the same rule the apps themselves now follow. The dialog still shows
; so the user can override, exactly like the in-app language switch.
ShowLanguageDialog=yes

[Languages]
; Two wizard languages to mirror the apps' bilingual AR/EN UI. Both files ship
; with Inno Setup 6/7 as full official translations: Arabic.isl already declares
; RightToLeft=yes in its own [LangOptions], and Default.isl is the built-in
; English. Hand-writing the wizard strings here would duplicate ~40 messages,
; drift from the upstream translations on every Inno update, and miss the ones we
; forgot to override.
Name: "ar"; MessagesFile: "compiler:Languages\Arabic.isl"
Name: "en"; MessagesFile: "compiler:Default.isl"

[CustomMessages]
; Only what Arabic.isl does not already provide. CreateDesktopIcon,
; AdditionalIcons, UninstallProgram and LaunchProgram come from it — redefining
; them here would fork the translation for no gain.
ar.DataKept=ملاحظة: بياناتك ونسخك الاحتياطية لم تُحذف — تبقى في مجلد البيانات لتجدها إن أعدت التنصيب.
ar.AppRunning=البرنامج يعمل حالياً. أغلقه ثم أعد المحاولة.
en.DataKept=Note: your data and backups were not deleted — they remain in the data folder so you can find them if you reinstall.
en.AppRunning=The application is currently running. Close it and try again.


[Tasks]
; Checked by default — deliberately, not by omission. With "unchecked" the box
; renders empty, and anyone who clicks Next without noticing it ends up with no
; desktop shortcut and no idea why.
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
; recursesubdirs picks up any runtime subfolder the SDK emits. Nothing here is
; hand-listed: a hand-written list silently drops a DLL the day a package adds one.
Source: "{#SourceDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\{#AppNameLatin}"; Filename: "{app}\{#AppExe}"
Name: "{group}\{cm:UninstallProgram,{#AppNameLatin}}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#AppNameLatin}"; Filename: "{app}\{#AppExe}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#AppExe}"; Description: "{cm:LaunchProgram,{#AppNameLatin}}"; Flags: nowait postinstall skipifsilent

[UninstallDelete]
; Only what the installer itself did not place: the apps write nothing into
; {app}, but a stray log or crash dump should not block folder removal.
Type: dirifempty; Name: "{app}"

[Code]
{ User data (databases, config, backups) lives under %AppData%\<Product> by
  design — it survives uninstall and reinstall. We never touch those folders
  here: an uninstaller that deletes the customer's data is a catastrophe, not a
  cleanup. }

function IsAppRunning(): Boolean;
var
  ResultCode: Integer;
begin
  { tasklist is present on every supported Windows and needs no elevation. }
  Result := Exec('cmd.exe', '/C tasklist /FI "IMAGENAME eq {#AppExe}" | find /I "{#AppExe}"',
                 '', SW_HIDE, ewWaitUntilTerminated, ResultCode) and (ResultCode = 0);
end;

function InitializeSetup(): Boolean;
begin
  Result := True;
  { Installing over a running exe leaves half-replaced DLLs and a broken app. }
  if IsAppRunning() then
  begin
    MsgBox(ExpandConstant('{cm:AppRunning}'), mbError, MB_OK);
    Result := False;
  end;
end;

function InitializeUninstall(): Boolean;
begin
  Result := True;
  if IsAppRunning() then
  begin
    MsgBox(ExpandConstant('{cm:AppRunning}'), mbError, MB_OK);
    Result := False;
  end;
end;

procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
begin
  { Say plainly that the data stays — otherwise the user reinstalls expecting a
    clean slate, finds the old data, and thinks the uninstall failed. }
  if CurUninstallStep = usPostUninstall then
    MsgBox(ExpandConstant('{cm:DataKept}'), mbInformation, MB_OK);
end;
