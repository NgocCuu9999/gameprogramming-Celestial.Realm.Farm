param([string] $FFmpeg = 'ffmpeg.exe')
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$inputDir = "$root\Builds\Capture\Tour"
$receipt = Get-Content "$inputDir\result.txt" -Raw
if ($receipt -notmatch 'Frames (\d+) \| Audio (\d+)') { throw 'Run Capture.ps1 -Mode Tour first.' }
$frames = [int] $Matches[1]
$rate = [int] $Matches[2]
if ($frames -le 0 -or (Get-Item "$inputDir\mix.f32").Length -le 0) { throw 'Empty capture' }
if (@(Get-ChildItem "$inputDir\Frames" -Filter '*.jpg').Count -ne $frames) { throw "The recording should have $frames pictures" }
$duration = ($frames / 30).ToString([Globalization.CultureInfo]::InvariantCulture)
$fade = (($frames / 30) - 0.65).ToString([Globalization.CultureInfo]::InvariantCulture)
New-Item -Path "$root\Submission" -ItemType Directory -Force | Out-Null
$dest = "$root\Submission\Demo-Linh-Duoc-Coc.mp4"
& $FFmpeg -hide_banner -loglevel error -xerror -y -framerate 30 -i "$inputDir\Frames\%05d.jpg" -f f32le -ar $rate -ac 2 -i "$inputDir\mix.f32" -t $duration -c:v libx264 -preset medium -crf 25 -pix_fmt yuv420p -af "volume=6dB,alimiter=limit=0.9:level=0,afade=t=in:st=0:d=0.25,afade=t=out:st=$fade`:d=0.65" -c:a aac -b:a 192k -movflags +faststart $dest
if ($LASTEXITCODE -ne 0) { throw 'Video encoding failed' }
# Decodes the whole file again and counts its pictures.
$counted = & $FFmpeg -v error -xerror -i $dest -map 0:v -f null -progress - NUL | Select-String '^frame=\s*(\d+)' | Select-Object -Last 1
if ($LASTEXITCODE -ne 0 -or !$counted -or [int] $counted.Matches[0].Groups[1].Value -ne $frames) { throw 'Video check failed' }
Get-Item $dest | Select-Object Name,Length
