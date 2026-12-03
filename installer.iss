[Setup]
AppName=Трекер финансов
AppVersion=1.1
AppVerName=Трекер финансов (v1.1)
DefaultDirName={localappdata}\Трекер финансов
PrivilegesRequired=lowest
DisableProgramGroupPage=yes
SetupIconFile=Assets\icon.ico
UninstallDisplayIcon={app}\FinanceTracker.exe
OutputDir=Setup
OutputBaseFilename=win-x64

[Files]
Source: "bin\Release\net10.0\win-x64\publish\*"; DestDir: "{app}"; Excludes: "*.pdb"; Flags: recursesubdirs

[Icons]
Name: "{userdesktop}\Трекер финансов"; Filename: "{app}\FinanceTracker.exe"

[Run]
Filename: "{app}\FinanceTracker.exe"; Description: "Запустить FinanceTracker"; Flags: postinstall nowait