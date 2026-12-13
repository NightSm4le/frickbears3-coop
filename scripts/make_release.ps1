param(
  [string]$Repo = (Resolve-Path "$PSScriptRoot/..").Path,
  [string]$Work = (Resolve-Path "$Repo/..").Path,
  [string]$Version = "0.10.0"
)
$ErrorActionPreference = "Stop"
function Sha($p) { (Get-FileHash -LiteralPath $p -Algorithm SHA256).Hash.ToLower() }
$src = Join-Path $Repo "release_src"
$pkg = Join-Path $Work "build/pkg/FB3-Coop-$Version"
$dist = Join-Path $Work "dist"
Remove-Item $pkg -Recurse -Force -ErrorAction SilentlyContinue
New-Item -ItemType Directory -Force -Path $pkg, $dist | Out-Null

Copy-Item -LiteralPath (Join-Path $Repo "installer/tools/xdelta3.exe") -Destination $pkg
Copy-Item -LiteralPath (Get-ChildItem (Join-Path $Repo "installer/patches") -Filter "*.xdelta").FullName -Destination $pkg
Copy-Item -LiteralPath (Join-Path $Repo "installer/patches/manifest.json") -Destination $pkg

# PowerShell 5.1 needs a UTF-8 BOM for the Cyrillic strings in install.ps1.
$body = [IO.File]::ReadAllText((Join-Path $src "install.ps1.in"), [Text.Encoding]::UTF8)
[IO.File]::WriteAllText((Join-Path $pkg "install.ps1"), $body, (New-Object Text.UTF8Encoding($true)))

Copy-Item -LiteralPath (Get-ChildItem (Join-Path $src "tmpl") -Filter "*.bat").FullName -Destination $pkg
foreach ($f in @("README_RU.txt", "XDELTA_LICENSE.txt", "CUSTOM_CHARACTERS_RU.md", "CONNECT_RU.md")) {
  Copy-Item -LiteralPath (Join-Path $src $f) -Destination $pkg
}
Copy-Item -LiteralPath (Join-Path $Repo "addons/CoopChars") -Destination (Join-Path $pkg "Addons") -Recurse

$sums = @()
foreach ($f in @("xdelta3.exe") + (Get-ChildItem $pkg -Filter "*.xdelta" | ForEach-Object Name) + @("install.ps1", "manifest.json")) {
  $sums += "$(Sha (Join-Path $pkg $f))  $f"
}
Set-Content -LiteralPath (Join-Path $pkg "SHA256SUMS.txt") -Value $sums -Encoding ASCII

$zip = Join-Path $dist "FB3-Coop-$Version.zip"
Remove-Item $zip -Force -ErrorAction SilentlyContinue
Compress-Archive -LiteralPath $pkg -DestinationPath $zip -Force
Write-Output "OK zip $zip sha $(Sha $zip)"
