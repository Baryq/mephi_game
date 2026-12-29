$ErrorActionPreference = 'Stop'
$seven = (Get-Command 7z.exe -ErrorAction SilentlyContinue).Source
if (!$seven) { $seven = Join-Path $env:ProgramFiles '7-Zip\7z.exe' }
$release = Join-Path (Split-Path $PSScriptRoot) 'Releases'
New-Item -ItemType Directory -Force -Path $release | Out-Null
function Publish-GameArchive([string]$folder, [string]$platform, [string[]]$items) {
    $target = Join-Path $release "LastLecture_$platform.zip"
    $temp = Join-Path $release ([guid]::NewGuid().ToString()+'.zip')
    Push-Location $folder
    try {
        foreach ($item in $items) {
            if (!(Test-Path $item)) { throw "Missing $item" }
        }
        & $seven a -tzip -mx=3 -bsp0 -bso0 $temp @items
        if ($LASTEXITCODE) { throw "Cannot create $target" }
        & $seven t -bsp0 -bso0 $temp
        if ($LASTEXITCODE) { throw "Invalid archive $temp" }
        Move-Item -LiteralPath $temp -Destination $target -Force
        Get-Item $target | Select-Object Name,Length
    } finally {
        Pop-Location
        if (Test-Path -LiteralPath $temp) { Remove-Item -LiteralPath $temp }
    }
}
$win = Join-Path $PSScriptRoot 'Builds\Windows'
if (!(Test-Path "$win\LastLecture.exe")) { throw 'Build Windows first' }
Publish-GameArchive $win Windows @('*')
Publish-GameArchive $PSScriptRoot Unity @('Art','Assets','Packages','ProjectSettings','README_RU.md','Package.ps1','References','Reports/CampusPreviews','Reports/Campus.html','Reports/PerformanceCampus.md','Reports/Performance.md','Reports/room-dimensions.csv','Tests')
