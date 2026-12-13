param([string]$Repo = (Resolve-Path "$PSScriptRoot/..").Path,
      [string]$Work = (Resolve-Path "$Repo/..").Path,
      [string]$Cli = "$Work/tools/utmt/UndertaleModCli.exe")
$ErrorActionPreference = "Stop"
$bases = [ordered]@{
  clean224 = @{ sha = "fe7ec56f1efebc0ba861a6de2fd1ec8d4d6363b534a11245ddd81c1b22d0cba1"; file = "$Work/dl/frickbears3-4ld-v2.2.4/data.win"; stage = "full" }
}
$outDir = "$Work/build/matrix"
New-Item -ItemType Directory -Force -Path $outDir | Out-Null
New-Item -ItemType Directory -Force -Path "$Repo/installer/patches" | Out-Null
$targets = @()
foreach ($bn in $bases.Keys) {
  $b = $bases[$bn]
  $got = (Get-FileHash -LiteralPath $b.file -Algorithm SHA256).Hash.ToLower()
  if ($got -ne $b.sha) { throw "base $bn sha mismatch: $got" }
  foreach ($v in @("std", "unlock")) {
    $out = "$outDir/${bn}_${v}.win"
    $env:COOP_MOD_DIR = $Repo; $env:COOP_STAGE = $b.stage
    $env:COOP_CHEATS = "0"; $env:COOP_UNLOCKALL = $(if ($v -eq "unlock") { "1" } else { "0" })
    & $Cli load $b.file -s "$Repo/scripts/apply.csx" -o $out -f *> "$out.build.log"
    if ($LASTEXITCODE -ne 0) { throw "build $bn/$v failed, see $out.build.log" }
    $env:COOP_STAGE = "full"
    $vt = & $Cli load $out -s "$Repo/tests/verify.csx" 2>&1 | Out-String
    Set-Content "$out.verify.log" $vt
    if ($vt -notmatch "VERIFY OK full") { throw "verify $bn/$v failed: $vt" }
    $sha = (Get-FileHash -LiteralPath $out -Algorithm SHA256).Hash.ToLower()
    $targets += [ordered]@{ base = $bn; variant = $v; out = $sha; patch = "p_${bn}_${v}.xdelta" }
    Write-Output "OK $bn/$v $sha"
  }
}
$manifest = [ordered]@{
  version = "0.10.0"
  bases = @($bases.Keys | ForEach-Object { [ordered]@{ name = $_; sha = $bases[$_].sha } })
  targets = $targets
}
$manifest | ConvertTo-Json -Depth 6 | Set-Content "$Repo/installer/patches/manifest.json" -Encoding UTF8
$iss = @()
foreach ($t in $targets) { $iss += "#define OutSha_$($t.base)_$($t.variant) `"$($t.out)`"" }
foreach ($bn in $bases.Keys) { $iss += "#define BaseSha_$bn `"$($bases[$bn].sha)`"" }
$iss | Set-Content "$Repo/installer/matrix.iss" -Encoding UTF8
Write-Output "MATRIX DONE"