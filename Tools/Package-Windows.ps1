$ErrorActionPreference = "Stop"
Add-Type -AssemblyName System.IO.Compression.FileSystem
$root = Split-Path -Parent $PSScriptRoot
$source = Join-Path $root 'Builds\Windows'
$pkg = Join-Path $root 'Submission'
New-Item -ItemType Directory -Path $pkg -Force | Out-Null
$dest = Join-Path $pkg 'CelestialRealmFarm-Windows.zip'
$stage = Join-Path $root ('.work\Smoke-' + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $stage -Force | Out-Null
$tempZip = Join-Path $stage 'player.zip'
$clean = Join-Path $stage 'Clean player'
[IO.Compression.ZipFile]::CreateFromDirectory($source, $tempZip, [IO.Compression.CompressionLevel]::Optimal, $false)
[IO.Compression.ZipFile]::ExtractToDirectory($tempZip, $clean)
$files = Get-ChildItem -File -Recurse -LiteralPath $source
foreach ($file in $files) {
    $relative = $file.FullName.Substring($source.Length + 1)
    if ($relative -match 'sqlite|Showcase|capture\\|\.bak$|\.log$|\.pdb$') { throw "Unexpected file $relative" }
    $copy = Join-Path $clean $relative
    if ((Get-FileHash -LiteralPath $file.FullName).Hash -ne (Get-FileHash -LiteralPath $copy).Hash) {
        throw "Mismatch extracting $relative"
    }
}
$verified = @('CelestialRealmFarm.exe','UnityPlayer.dll','Licenses\Lora-OFL.txt','Licenses\BeVietnamPro-OFL.txt','HUONG-DAN.txt','CelestialRealmFarm_Data\level0','CelestialRealmFarm_Data\level1','CelestialRealmFarm_Data\level2')
foreach ($file in $verified) { if (!(Test-Path -LiteralPath (Join-Path $clean $file))) {throw "Missing file $file"} }
Copy-Item -LiteralPath $tempZip -Destination $dest -Force
$hash = (Get-FileHash $dest -Algorithm SHA256).Hash.ToLowerInvariant()
$hash + '  CelestialRealmFarm-Windows.zip' | Set-Content -LiteralPath "$dest.sha256" -Encoding ascii
$clean | Set-Content -LiteralPath "$root\Logs\CleanPlayerPath.txt" -Encoding UTF8
Write-Output "Verified $($files.Count) files in $dest"
Write-Output "SHA256 $hash"
