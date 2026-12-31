param(
    [ValidateSet('Gallery','Tour')] [string] $Mode = 'Gallery',
    [int] $Width = 1600,
    [int] $Height = 900
)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$dir = "$root\Builds\Capture"
$exe = "$dir\CelestialRealmFarm.exe"
if (!(Test-Path -LiteralPath $exe)) { throw 'Build the capture player first with Tools/Unity.ps1 -Action Capture.' }
$log = "$root\Logs\$Mode.log"
$argsList = @('-popupwindow','-force-d3d11','-screen-width',$Width,'-screen-height',$Height,'-screen-fullscreen','0','-logFile',"`"$log`"",("-" + $Mode.ToLowerInvariant()))
$started = Get-Date
$proc = Start-Process -FilePath $exe -ArgumentList $argsList -PassThru -WindowStyle Hidden -WorkingDirectory $dir
$proc.WaitForExit()
$receipt = "$dir\$Mode\result.txt"
if ($proc.ExitCode -ne 0 -or !(Test-Path -LiteralPath $receipt) -or (Get-Item -LiteralPath $receipt).LastWriteTime -lt $started) {
    Get-Content -Path $log -Tail 42
    throw "Failed to capture $Mode. See $log"
}
Get-Content -LiteralPath $receipt -Encoding UTF8
