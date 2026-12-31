param([string] $FFmpeg = 'ffmpeg.exe')
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$inputDir = "$root\Builds\Capture\Tour"
$receipt = Get-Content "$inputDir\result.txt" -Raw
if ($receipt -notmatch 'Frames (\d+) \| Audio (\d+)') { throw 'Run Capture.ps1 -Mode Tour first.' }
$frames = [int] $Matches[1]
$rate = [int] $Matches[2]
if ($frames -le 0 -or (Get-Item "$inputDir\mix.f32").Length -le 0) { throw 'Empty capture' }
$duration = ($frames / 30).ToString([Globalization.CultureInfo]::InvariantCulture)
$fade = (($frames / 30) - 0.65).ToString([Globalization.CultureInfo]::InvariantCulture)
New-Item -Path "$root\Submission" -ItemType Directory -Force | Out-Null
$dest = "$root\Submission\Demo-Linh-Duoc-Coc.mp4"
& $FFmpeg -hide_banner -loglevel error -y -framerate 30 -i "$inputDir\Frames\%05d.jpg" -f f32le -ar $rate -ac 2 -i "$inputDir\mix.f32" -t $duration -c:v libx264 -preset medium -crf 17 -pix_fmt yuv420p -af "volume=5dB,afade=t=in:st=0:d=0.25,afade=t=out:st=$fade`:d=0.65" -c:a aac -b:a 192k -movflags +faststart $dest
if ($LASTEXITCODE -ne 0) { throw 'Video encoding failed' }
& $FFmpeg -v error -xerror -i $dest -f null -
if ($LASTEXITCODE -ne 0) { throw 'Video decode check failed' }
Get-Item $dest | Select-Object Name,Length
