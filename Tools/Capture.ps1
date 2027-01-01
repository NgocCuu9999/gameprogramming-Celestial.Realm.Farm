param(
    [ValidateSet('Gallery','Tour')] [string] $Mode = 'Gallery',
    [int] $Width = 1600,
    [int] $Height = 900,
    [string] $Name = $Mode,
    # The parts of the gallery run side by side, each in its own player. A tour is one recording and stays in one piece.
    [string[]] $Parts = @('start','master','journey','wonders','demons','end','hud'),
    [int] $AtOnce = 3
)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$dir = "$root\Builds\Capture"
$exe = "$dir\CelestialRealmFarm.exe"
if (!(Test-Path -LiteralPath $exe)) { throw 'Build the capture player first with Tools/Unity.ps1 -Action Capture.' }
New-Item -ItemType Directory -Force -Path "$root\Logs" | Out-Null
# powershell.exe -File hands over "a,b" as one word.
$Parts = @($Parts -split ',')
if ($Mode -eq 'Tour') { $Parts = @('') }
$started = Get-Date
$running = @()
foreach ($part in $Parts) {
    while (@($running | Where-Object { !$_.Process.HasExited }).Count -ge $AtOnce) { Start-Sleep -Milliseconds 200 }
    $tail = if ($part) { "-$part" } else { '' }
    $log = "$root\Logs\$Name$tail.log"
    $list = @('-popupwindow','-force-d3d11','-screen-width',$Width,'-screen-height',$Height,'-screen-fullscreen','0','-logFile',"`"$log`"",("-" + $Mode.ToLowerInvariant()),'-folder',$Name)
    if ($part) { $list += @('-part',$part) }
    $process = Start-Process -FilePath $exe -ArgumentList $list -PassThru -WindowStyle Hidden -WorkingDirectory $dir
    # Without this the exit code is lost once the process has ended.
    $null = $process.Handle
    $running += [pscustomobject]@{ Process = $process; Log = $log; Receipt = "$dir\$Name\result$tail.txt" }
}
foreach ($player in $running) {
    $player.Process.WaitForExit()
    if ($player.Process.ExitCode -ne 0 -or !(Test-Path -LiteralPath $player.Receipt) -or (Get-Item -LiteralPath $player.Receipt).LastWriteTime -lt $started) {
        Get-Content -Path $player.Log -Tail 42
        throw "Failed to capture $Name. See $($player.Log)"
    }
    Get-Content -LiteralPath $player.Receipt -Encoding UTF8
}
