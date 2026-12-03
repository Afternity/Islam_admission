[Setup]
AppId=Roster.Exam
AppName=Roster
AppVersion=1.2.0
DefaultDirName={localappdata}\Programs\Roster
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
OutputDir=..\publish
OutputBaseFilename=Roster-setup
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
UninstallDisplayIcon={app}\Roster.exe

[Languages]
Name: "russian"; MessagesFile: "compiler:Languages\Russian.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; Flags: unchecked

[Files]
Source: "..\publish\Roster.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\publish\*.dll"; DestDir: "{app}"; Flags: ignoreversion skipifsourcedoesntexist

[Icons]
Name: "{autoprograms}\Roster"; Filename: "{app}\Roster.exe"
Name: "{autodesktop}\Roster"; Filename: "{app}\Roster.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\Roster.exe"; Description: "{cm:LaunchProgram,Roster}"; Flags: nowait postinstall skipifsilent
