param(
    [ValidateSet('Test','Prepare','Build','Capture','PlayTest')]
    [string]$Action = 'Test',
    [string]$Editor = "$env:ProgramFiles\Unity\Hub\Editor\6000.0.85f2\Editor\Unity.exe",
    # Only the tests whose full name matches, for example "Window" or "Farm.*Order".
    [string]$Filter
)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
if (!(Test-Path -LiteralPath $Editor)) { throw "Unity Editor missing: $Editor" }
if (Test-Path -LiteralPath "$root\Temp\UnityLockfile") {
    try { [IO.File]::Open("$root\Temp\UnityLockfile", 'Open', 'ReadWrite', 'None').Dispose() }
    catch { throw 'Close this Unity project before running the batch tools.' }
}
New-Item -ItemType Directory -Force -Path "$root\Logs" | Out-Null
$logFile = "$root\Logs\$Action.log"
$arguments = @('-batchmode','-projectPath',"`"$root`"",'-logFile',"`"$logFile`"")
if ($Action -ne 'PlayTest') { $arguments += '-nographics' }
if ($Action -eq 'Test' -or $Action -eq 'PlayTest') {
    $mode = if ($Action -eq 'Test') {'EditMode'} else {'PlayMode'}
    $arguments += @('-runTests','-testPlatform',$mode,'-testResults',"`"$root\Logs\$Action.xml`"")
    if ($Filter) { $arguments += @('-testFilter',"`"$Filter`"") }
} else {
    $arguments += @('-quit','-buildTarget','StandaloneWindows64','-executeMethod',"CelestialFarm.Editor.ProjectTools.$Action")
}
$proc = Start-Process -WindowStyle Hidden -FilePath $Editor -ArgumentList $arguments -PassThru
$proc.WaitForExit()
if ($proc.ExitCode -ne 0) {
    Get-Content -LiteralPath $logFile | Select-String -Pattern 'error CS|Exception:|BuildFailed|Failed tests|No valid Unity|Aborting|^Error|failed to build' | Select-Object -Last 40
    throw "Unity exited with code $($proc.ExitCode). See $logFile"
}
if ($mode) {
    [xml]$report = Get-Content -Raw -Encoding UTF8 -LiteralPath "$root\Logs\$Action.xml"
    $results = $report.'test-run'
    Write-Output "Tests: $($results.total), passed: $($results.passed), failed: $($results.failed), skipped: $($results.skipped)"
    if ([int]$results.total -eq 0 -or [int]$results.failed -gt 0) { throw "Check $root\Logs\$Action.xml" }
} else {
    Write-Output "Unity $Action succeeded. See $logFile"
}
