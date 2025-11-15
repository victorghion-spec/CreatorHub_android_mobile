; ============================================================================
; Script do Inno Setup para criar instalador do Creator Hub Launcher
; ============================================================================
; IMPORTANTE: Compile o launcher ANTES de criar o instalador:
;   cd launcher-pc
;   dotnet build -c Release
; ============================================================================
; IMPORTANTE: Abra este arquivo diretamente no Inno Setup Compiler
; O script deve estar na pasta launcher-pc junto com a pasta bin
; ============================================================================

[Setup]
AppId={{A1B2C3D4-E5F6-7890-ABCD-EF1234567890}}
AppName=Creator Hub Launcher
AppVersion=1.0.0
AppPublisher=Creator Hub
AppPublisherURL=https://creatorhub.com
AppSupportURL=https://creatorhub.com/support
AppUpdatesURL=https://creatorhub.com/updates
DefaultDirName={autopf}\CreatorHub\Launcher
DefaultGroupName=Creator Hub
AllowNoIcons=yes
LicenseFile=
OutputDir=installer
OutputBaseFilename=CreatorHubLauncher-Setup
; SetupIconFile={src}\icon.ico
Compression=lzma
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=admin
ArchitecturesInstallIn64BitMode=x64

[Languages]
Name: "portuguese"; MessagesFile: "compiler:Languages\Portuguese.isl"
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked
Name: "quicklaunchicon"; Description: "{cm:CreateQuickLaunchIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked; OnlyBelowVersion: 6.1

[Files]
Source: "bin\Release\net8.0-windows\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs; Excludes: "*.pdb"

[Icons]
Name: "{group}\Creator Hub Launcher"; Filename: "{app}\CreatorHubLauncher.exe"; WorkingDir: "{app}"
Name: "{group}\{cm:UninstallProgram,Creator Hub Launcher}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\Creator Hub Launcher"; Filename: "{app}\CreatorHubLauncher.exe"; Tasks: desktopicon; WorkingDir: "{app}"
Name: "{userappdata}\Microsoft\Internet Explorer\Quick Launch\Creator Hub Launcher"; Filename: "{app}\CreatorHubLauncher.exe"; Tasks: quicklaunchicon; WorkingDir: "{app}"

[Run]
Filename: "{app}\CreatorHubLauncher.exe"; Description: "{cm:LaunchProgram,Creator Hub Launcher}"; Flags: nowait postinstall skipifsilent; WorkingDir: "{app}"

[Code]
var
  DotNetMissing: Boolean;

function InitializeSetup(): Boolean;
var
  ErrorCode: Integer;
  NetFrameworkVersion: String;
begin
  Result := True;
  DotNetMissing := False;
  
  if RegQueryStringValue(HKLM, 'SOFTWARE\dotnet\Setup\InstalledVersions\x64\sharedhost', 'Version', NetFrameworkVersion) then
  begin
    Result := True;
    Exit;
  end;
  
  if RegQueryStringValue(HKLM, 'SOFTWARE\WOW6432Node\dotnet\Setup\InstalledVersions\x64\sharedhost', 'Version', NetFrameworkVersion) then
  begin
    Result := True;
    Exit;
  end;
  
  DotNetMissing := True;
  
  if MsgBox('Atenção: .NET 8.0 Runtime não foi detectado.' + #13#10 + #13#10 +
            'O Creator Hub Launcher requer o .NET 8.0 Runtime para funcionar.' + #13#10 + #13#10 +
            'Deseja continuar a instalação mesmo assim?' + #13#10 +
            '(Você pode instalar o .NET 8.0 Runtime depois)', 
            mbConfirmation, MB_YESNO) = IDNO then
  begin
    ShellExec('open', 'https://dotnet.microsoft.com/download/dotnet/8.0', '', '', SW_SHOWNORMAL, ewNoWait, ErrorCode);
    Result := False;
  end
  else
  begin
    Result := True;
  end;
end;

procedure CurStepChanged(CurStep: TSetupStep);
begin
  if CurStep = ssPostInstall then
  begin
    if DotNetMissing then
    begin
      MsgBox('Instalação concluída!' + #13#10 + #13#10 +
             'Lembre-se: Você precisa instalar o .NET 8.0 Runtime' + #13#10 +
             'para o launcher funcionar corretamente.' + #13#10 + #13#10 +
             'Baixe em: https://dotnet.microsoft.com/download/dotnet/8.0',
             mbInformation, MB_OK);
    end;
  end;
end;
