# Checks this PC, builds ITACHI if needed, and adds shortcuts. Safe to run again. Needs no administrator rights.
#   .\setup.ps1                     check, build if missing, add a Start menu shortcut
#   .\setup.ps1 -Desktop            also a desktop shortcut
#   .\setup.ps1 -StartWithWindows   also start when you sign in
#   .\setup.ps1 -Models             also download optional CPU voice and small AI models (about 4.4 GB)
#   .\setup.ps1 -Remove             remove the shortcuts (your data stays)
param([switch]$Desktop, [switch]$StartWithWindows, [switch]$Models, [switch]$Remove, [string]$MenuFolder = [Environment]::GetFolderPath('Programs'), [string]$DesktopFolder = [Environment]::GetFolderPath('Desktop'), [string]$StartupFolder = [Environment]::GetFolderPath('Startup'))
$ErrorActionPreference = 'Stop'; $root = $PSScriptRoot; $exe = Join-Path $root 'dist\v2\ItachiSpatial.exe'
$links = @{ Menu = Join-Path $MenuFolder 'ITACHI.lnk'; Desktop = Join-Path $DesktopFolder 'ITACHI.lnk'; Startup = Join-Path $StartupFolder 'ITACHI.lnk' }
function Say($ok, $text) { Write-Host ("  {0}  {1}" -f ($(if ($ok) { 'ok  ' } else { 'need' })), $text) -ForegroundColor $(if ($ok) { 'Gray' } else { 'Yellow' }) }
function Add-Link($path, $arguments = '') { $s = (New-Object -ComObject WScript.Shell).CreateShortcut($path); $s.TargetPath = $exe; $s.Arguments = $arguments; $s.WorkingDirectory = Split-Path $exe; $s.Description = 'ITACHI'; $s.Save(); Say $true "shortcut: $path" }

if ($Remove) { foreach ($l in $links.Values) { if (Test-Path $l) { Remove-Item $l; Say $true "removed $l" } }; Write-Host "Your data is still in $root\data. Delete that folder yourself if you want it gone."; return }

Write-Host "Checking this PC"
$build = [Environment]::OSVersion.Version.Build; Say ($build -ge 19041) "Windows 11, or Windows 10 version 2004 or newer (build $build)"
$sdk = (Get-Command dotnet -ErrorAction SilentlyContinue) -and ((dotnet --list-sdks) -match '^10\.'); $run = (Get-Command dotnet -ErrorAction SilentlyContinue) -and ((dotnet --list-runtimes) -match 'WindowsDesktop\.App 10\.')
Say ([bool]$run) ".NET 10 desktop runtime (https://dotnet.microsoft.com/download/dotnet/10.0)"
Say ([bool](Get-Command ffmpeg -ErrorAction SilentlyContinue)) "FFmpeg, for removing silence and making subtitles"
try { $ram = (Get-CimInstance Win32_ComputerSystem -ErrorAction Stop).TotalPhysicalMemory; Say ($ram -ge 6GB) ("System memory: {0:0.#} GB; CPU models are optional and need the amount listed in Settings, Offline." -f ($ram / 1GB)) } catch { Say $false "Could not read system memory here; CPU models remain optional and Settings will show the available memory." }
Say (Test-Path (Join-Path $root 'models\llm\*.gguf')) "local reasoning model"; Say (Test-Path (Join-Path $root 'models\asr\*.bin')) "speech recognition model"; Say (Test-Path (Join-Path $root 'models\audio\kokoro-multi-lang-v1_0\model.onnx')) "offline voice"

$bash = @("$env:ProgramFiles\Git\bin\bash.exe") | Where-Object { Test-Path $_ } | Select-Object -First 1
if ($Models) { if (-not $bash) { throw 'Downloading the models needs Git for Windows.' }; & $bash (Join-Path $root 'scripts/get-models.sh') all; if ($LASTEXITCODE) { throw 'A download failed. Run this again; it continues where it stopped.' } }
if (-not (Test-Path $exe)) {
    if (-not $sdk) { throw 'ITACHI is not built yet, and building needs the .NET 10 SDK.' }
    Write-Host "Building"; foreach ($p in 'Itachi.Shell', 'Itachi.Service', 'Itachi.Cli', 'Itachi.Control') { dotnet build (Join-Path $root "src\$p") -c Release -v q --nologo -o (Join-Path $root 'dist\app'); if ($LASTEXITCODE) { throw "Building $p failed." } }
    dotnet build (Join-Path $root 'src\Itachi.Spatial') -c Release -v q --nologo -o (Join-Path $root 'dist\v2'); if ($LASTEXITCODE) { throw 'Building the screen failed.' }
}
Add-Link $links.Menu; if ($Desktop) { Add-Link $links.Desktop }; if ($StartWithWindows) { Add-Link $links.Startup '--quiet-start --rest' }
Write-Host "Ready. Open ITACHI from the Start menu, then press Ctrl+Alt+Space to type (Ctrl+Alt+I if another program uses that) or Ctrl+Alt+V to talk."
