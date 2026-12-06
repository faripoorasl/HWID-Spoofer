; Inno Setup script - HWID Spoofer installer
; Compiled automatically by GitHub Actions with version override:
;   ISCC.exe /DAppVersion=x.y.z /O"publish/installer" installer/HwidSpoofer.iss

#ifndef AppVersion
#define AppVersion "1.0.0"
#endif

[Setup]
AppId={{7E1B9F4A-2C6D-4E8B-A5F3-9D0C8B7A6E52}
AppName=HWID Spoofer
AppVersion={#AppVersion}
AppPublisher=faripoorasl
AppPublisherURL=https://github.com/faripoorasl/HWID-Spoofer
AppSupportURL=https://github.com/faripoorasl/HWID-Spoofer/issues
DefaultDirName={autopf}\HWID Spoofer
DefaultGroupName=HWID Spoofer
UninstallDisplayName=HWID Spoofer
UninstallDisplayIcon={app}\HwidSpoofer.exe
OutputDir=publish\installer
OutputBaseFilename=HwidSpoofer-Setup-win-x64
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=admin
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "Create a &desktop shortcut"; GroupDescription: "Additional icons:"

[Files]
Source: "..\publish\portable\HwidSpoofer.exe"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{group}\HWID Spoofer"; Filename: "{app}\HwidSpoofer.exe"
Name: "{group}\Uninstall HWID Spoofer"; Filename: "{uninstallexe}"
Name: "{autodesktop}\HWID Spoofer"; Filename: "{app}\HwidSpoofer.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\HwidSpoofer.exe"; Description: "Launch HWID Spoofer"; Flags: nowait postinstall skipifsilent

[UninstallDelete]
Type: filesandordirs; Name: "{app}\Backups"
