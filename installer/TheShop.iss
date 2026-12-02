[Setup]
AppId=TheShop.RHabenicht
AppName=The Shop 2.0
AppVersion=2.0.1
DefaultDirName={localappdata}\Programs\The Shop 2.0
DefaultGroupName=The Shop 2.0
UsePreviousGroup=no
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0
OutputDir=..\installer-output
OutputBaseFilename=The-Shop-2.0-Setup-x64
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
UninstallDisplayIcon={app}\TheShop.Desktop.exe
SetupLogging=yes

[Files]
Source: "..\publish\*"; DestDir: "{app}"; Excludes: "*.pdb,TheShop.Design.exe,TheShop.Design.deps.json,TheShop.Design.runtimeconfig.json"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "INSTALL.txt"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{group}\The Shop 2.0"; Filename: "{app}\TheShop.Desktop.exe"

[InstallDelete]
Type: files; Name: "{autoprograms}\The Shop\The Shop.lnk"
Type: dirifempty; Name: "{autoprograms}\The Shop"

[Run]
Filename: "{app}\TheShop.Desktop.exe"; Description: "Launch The Shop 2.0"; Flags: nowait postinstall skipifsilent
