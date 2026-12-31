param(
    [ValidateSet('Gallery','Tour')] [string] $Mode = 'Gallery',
    [int] $Width = 1600,
    [int] $Height = 900,
    [string] $Name = $Mode
)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$dir = "$root\Builds\Capture"
$exe = "$dir\CelestialRealmFarm.exe"
if (!(Test-Path -LiteralPath $exe)) { throw 'Build the capture player first with Tools/Unity.ps1 -Action Capture.' }
$log = "$root\Logs\$Name.log"
$argsList = @('-popupwindow','-force-d3d11','-screen-width',$Width,'-screen-height',$Height,'-screen-fullscreen','0','-logFile',"`"$log`"",("-" + $Mode.ToLowerInvariant()),'-folder',$Name)
$started = Get-Date
$proc = Start-Process -FilePath $exe -ArgumentList $argsList -PassThru -WindowStyle Hidden -WorkingDirectory $dir
$proc.WaitForExit()
$receipt = "$dir\$Name\result.txt"
if ($proc.ExitCode -ne 0 -or !(Test-Path -LiteralPath $receipt) -or (Get-Item -LiteralPath $receipt).LastWriteTime -lt $started) {
    Get-Content -Path $log -Tail 42
    throw "Failed to capture $Name. See $log"
}
Get-Content -LiteralPath $receipt -Encoding UTF8
