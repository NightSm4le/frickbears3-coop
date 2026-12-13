# Building the Windows installer (Setup.exe)

Requirements: Windows, PowerShell 5.1+, Inno Setup 6 (`winget install --id JRSoftware.InnoSetup -e`),
UndertaleModCli 0.9.2.0, and the supported base `data.win` files (your own game copies / official release assets):

| base name  | SHA-256 (first 12) | where to get it |
|------------|--------------------|-----------------|
| clean224   | fe7ec56f1efe       | clean Five Nights at Frickbear's 3 + Four Layers Down v2.2.4 (current GameJolt build) |

The installer also accepts an already installed co-op build (0.9.0 or 0.10.x) for
reinstall / std ↔ unlock switch as long as `data.win.coop-original` is present. Older bases (v2.1.5,
Coop_Install 0.7.2, co-op 0.8.2) are no longer supported: update the game to v2.2.4 first. The 0.8.6
installer remains available in the v0.8.6 release.

Steps (from the repository root, PowerShell):

```powershell
powershell -ExecutionPolicy Bypass -File scripts\fetch_xdelta.ps1     # official xdelta3 3.1.0, SHA-256 gated
powershell -ExecutionPolicy Bypass -File scripts\build_matrix.ps1    # 2 builds + tests/verify.csx each; writes installer/matrix.iss + installer/patches/manifest.json
powershell -ExecutionPolicy Bypass -File scripts\make_patches.ps1    # 2 xdelta patches, round-trip SHA-256 verified
& "$env:LOCALAPPDATA\Programs\Inno Setup 6\ISCC.exe" installer\Freakbear3Coop.iss
powershell -ExecutionPolicy Bypass -File scripts\make_release.ps1      # FB3-Coop-0.10.0.zip (patches + docs + Addons, no game files)
powershell -ExecutionPolicy Bypass -File scripts\test_installer.ps1  # silent install/restore/repeat/boot matrix on a game COPY
```

`build_matrix.ps1` expects the base file at the path listed in the script (edit `$bases` if yours differs).
Output: `dist/Freakbear3Coop-0.10.0-Setup.exe` and `dist/FB3-Coop-0.10.0.zip` (two levels above the repo root by default).

`installer/tools/xdelta3.exe` is not stored in git (official third-party binary); `fetch_xdelta.ps1`
downloads it from the xdelta-gpl GitHub release and verifies SHA-256
`6855c01cf4a1662ba421e6f95370cf9afa2b3ab6c148473c63efe60d634dfb9a`.

The patches in `installer/patches/` are committed so the installer can be rebuilt without the game bases.
No original game files are part of this repository, the installer, or the release zip.