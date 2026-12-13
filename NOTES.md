# Frickbear's Coop — NOTES

Target (0.9.0): Five Nights at Frickbear's 3 + Four Layers Down v2.2.4 (GameJolt), GameMaker 2023.11 VM, bytecode 17.
Clean data.win sha256 fe7ec56f1efebc0ba861a6de2fd1ec8d4d6363b534a11245ddd81c1b22d0cba1 (CurrentVersion "_v2-0-0").
Tool: UndertaleModCli 0.9.2.0 (Ubuntu) at /workspace/tools/utmt.

## Approved design (2026-10-28)
- Exactly 2 players, two independent offices (each runs its own office locally), host = clock/night authority.
- Death: global.Lives NOT spent; dead player spectates until end of night. Night won for both if survivor reaches 6AM; game over when both die.
- 3D mazes: both enter together, offices paused.
- Transport: ONE TCP port (default 7777), default IP 127.0.0.1 — primary internet path is Porthole (Steam), which forwards one port; friend connects to 127.0.0.1:<port>. No UDP, no broadcast, no extra ports. Keep traffic small (Valve relay); spectator frame stream must be adaptive (later stage).

## Build
- `./build.sh noop|log|full` -> ../build/data.noop.win | data.log.win | data.win. Reads ../clean/data.win (sha-checked). Deterministic (same sha each run).
- noop round-trip = byte-identical to clean (sha f2cdfb32…), so UMT load/save is lossless.
- log: adds gml_GlobalScript_CoopBoot (appends "coop boot ok" to coop_boot.log in the game save dir at startup).
- full: boot + coop core. tests/verify.csx = static checks; tests/decompile_coop.csx dumps decompiled result for review.

## Hooks (full)
- oSuperGameManager (persistent, in StartupRoom) Create: append spawn of persistent oCoopNet.
- SaveData: create_save / save_permanent_data / save_endless_data start with `if (coop_block_save(..)) exit;` (client never writes progress).
- SimpleScripts win_night(): calls coop_on_win_night() (notifies partner).
- Clock: office time = global.Timer, advanced in oCamera Step (360 = 6AM, ~1/s). Client snaps if |diff|>2 else lerps 25%.
- Night start: host entering room NightOpening sends {night, difficulty, ai, speedup, shuffle}; client copies and room_goto(NightOpening).

## Protocol v1 (JSON per GM-framed TCP packet)
hello{proto,modver,game} -> welcome{proto,slot,game} | reject{why}; ping{ts}/pong{ts} every 1 s; timeout 10 s;
night{...}; clock{timer} every 0.5 s in Office (~40 B); win{night}; bye{why}. Host server max 1 client; extra sockets destroyed.

## Launch flags (bot test)
-coop-host | -coop-join [ip]  -coop-port N  -coop-bot (STATE line in log every 60 frames)  -coop-autonight N (host bot starts night N 3 s after connect)  -coop-log file
Menu: F8 outside Office: IP/Port fields (click, type, Tab), HOST / JOIN / LEAVE, Enter = join.

## Compiler gotchas (UMT 0.9.2 for this GM version)
- `mod` can't be a struct field name (keyword).
- `async_load[? "k"]` decompiled as plain `["k"]` -> used ds_map_find_value explicitly; struct `[$ ]` -> variable_struct_get. Unknown identifiers would compile as variables silently: check decompile dump.

## Wine run results (2026-10-28, wine-10.0, Xvfb :99, build sha 9e6f42cf…)
- log build: coop_boot.log appears — PASS.
- full pair (runA host `-coop-host -coop-bot -coop-autonight 1 -coop-botdoors 8`, runB client `-coop-join -coop-bot -coop-botping -coop-botwin 30`):
  connect PASS (rtt 14–137 ms), both in Office night 1 PASS, clock diff 0.00–0.14 s PASS,
  separate power PASS (host 98.68/87.48 with doors closed, client 100), client save block PASS
  (client forced win_night; "save blocked on client" logged; save files sha256 unchanged, host never won).
- stage 2: snap ~10/s (966 snaps / ~95 s), partner HUD (PWR bar, L/R doors red when closed, CAM/OFFICE/MASK, FAN/LIGHT/T, DEAD), ping P (1 s cooldown, sfxBitCollect + 2 s PING! flash) PASS. Sound call not audible in Xvfb.
- screenshots: ../qa/host.png client.png hud.png menu.png

## Fixes found by running
- WarningScreen stalls bots: bot skips it (apply_settings(false); room_goto(TitleScreenMap)).
- oPauser/oPersistentPauser paused on focus loss + instance_deactivate_all -> host froze. In coop: no focus autopause; oCoopNet re-activated on pause.
  LIMITATION: manual pause on host still stops the shared clock (todo: pause = local only, or pause both).
- GUI invisible: game enables z-test; draw in Draw GUI End (Draw_75) with ztest/zwrite off, depth -10000.
- Both copies share one save dir under a single WINEPREFIX -> test save isolation by hash; restore from qa/save_backup.
- Bot flags: -coop-bot, -coop-autonight N, -coop-botping, -coop-botwin N, -coop-botdoors N (xdotool input into Wine game is unreliable).
- Todo small: partner HUD shows "?" after partner reaches NightClear -> show "SURVIVED 6AM".

## Protocol additions (stage 2)
- "snap" every 100 ms: rm alive pw d0 d1 cu cam mk fan fl tp tm (receiver computes clockDiff = Timer - tm).
- "alert": ping, 1 s cooldown.

## Stage 3 (NEXT, after stage 2): SHARED ANIMATRONICS
Rule: one animatronic for both. If Bonnie is attacking / at the door of one player, he cannot attack the other at that moment.
- Host-authoritative "attack token" per animatronic. Intercept points: DoorOccupant / doorway_available / occupy_doorway (SimpleScripts)
  and each animatronic's attack/move step. Before occupying a doorway or starting an attack -> "claim" {anim}; host grants if free -> "grant"/"deny";
  on retreat/jumpscare/night end -> "release". Non-owner: AI frozen or reset to start position (keeps move-timer RNG local).
- Timeouts: token auto-released after N s without heartbeat (disconnect safety).
Promised related mechanics:
1. Repelled animatronic (e.g. Foxy) may run to partner's office + warning on partner's HUD ("FOXY -> YOU").
2. Shared generator: doors closed long on one side add a small extra to Usage for both (hook in oCamera_Step_0 Usage sum; send doorClosedTime in snap).
3. Vent animatronic picks the office whose cameras are off (cu=0 from snap) — host decides.
4. Sound lure at home can pull an animatronic out of partner's office (lure event -> host moves token holder).
5. If one player dies, the killer animatronic becomes more aggressive for the survivor (AILevels[x] += k on survivor).
Night win: night passes for both if at least one survives to 6 AM (spectator mode, no Lives spent).

## Not yet verified by running
- game boots with log/full builds; coop_boot.log appears; oCoopNet spawns and survives rooms.
- GM framed TCP through Porthole; network_connect_async on Win runner under Wine.
- night follow on client (global.Night alone may be insufficient for story nights / Custom Night setup), -coop-autonight path.
- menu input: game also receives the keys/clicks while menu is open (no input blocking yet); font global.FontW97White rendering.
- Two instances on one PC share the save dir (%LOCALAPPDATA%\Frickbears3 or Wine equivalent) — client save block protects progress; logs need distinct -coop-log names.

## Stage 3 — shared animatronics (2026-10-28)
Hooks (apply.csx): jumpscare -> coop_jumpscare_gate; block_tokens -> coop_on_block; occupy_doorway -> coop_on_occupy; oCamera Usage += coop_gen_extra(); title menu "Co-op".
Door path check: kills go through jumpscare(), door blocks through block_tokens (both hooked, seen in logs). occupy_doorway is NOT called by Bonnie/Chica/Withered Chica/Marionette in tests (occupy=0) — hook kept, not relied on.
Fixes: global.Deaths is 0 when a night starts outside New Game/Continue -> coop_prepare_night() makes it an array (fixed Code Error in count_jumpscare / oNightClear). UnknownEnum ids are int64 -> is_numeric, not is_real. Token TIMEOUT runs even when host is dying/link silent; coop_drop_partner releases client tokens.
Results: qa/stage3_run1..3 logs+png. PASS: roster, advance, lure, shared generator, token claim/grant/deny, repelled->partner w/ alert, vent redirect, killer + aggro alert, jumpscare gate, TIMEOUT (client SIGSTOP), client save blocked, no Code Error.
Known: client GameOver on death (observer mode not implemented yet); aggro capped at AI 20; overlay BR corner overlaps subtitle band, BL covers poster; Wine timer ~0.3x with two copies.
Bot flags: -coop-botai id=lvl,... -coop-botdoors 0|1 -coop-botcam -coop-botrepel N -coop-botkick S -coop-botlure S -coop-botshots a,b,...

## Stage 4 — spectator + help (modver 0.4.0, proto 2)
Build: sha256 704cb413b9f4a190220ded828b02b6f8c2dff29b228f49f3b0b516e9cfdd0248, VERIFY OK full.
- Death in coop while partner alive in Office: count_jumpscare skipped (no lives/Deaths spent), oGameOver Create hijacked
  (CoopSpec) -> spectator view: partner's frame streamed over the same TCP socket (binary [u8 1][u32 seq][u16 w][u16 h][u8 lvl][zlib]),
  per-frame ack, up to 1920x1080 at a 60 FPS target; resolution adapts down through 1280x720 to 256x144 on RTT/in-flight/bandwidth pressure
  (-coop-budget KB/s, default 65536). FPS targets 60; actual rate depends on both games' render performance and connection stability.
  HUD of partner on top, P = ping. Partner reaches 6 AM -> spectator also gets win_night (normal progress on host).
  Both dead -> skipped death is counted, real GameOver on both.
- Help (Office, partner alive & fresh): G give 10% power (needs >=15, cd 20s, refunded part not accepted),
  H/J close partner's L/R door 8s for 6% (cd 15s shared, refunded if already closed), L remote lure 3% (cd 15s).
  Buttons in coop panel (click, Begin Step, mouse_clear only on hit); keys skipped if bound in ControlsOptions; 8s key hint banner.
- Bot flags: -coop-botlag ms, -coop-bothelp T, -coop-botdie T, -coop-budget KB.
- Runs: qa/stage4_run{2..6}_{host,client}.log (run1 crashed on builtin `fps` name, artefacts removed).
- Limitations: relay lag simulated (botlag); xdotool clicks don't reach the game under Wine (button path untested by real input);
  remote lure only verified as delivered (no active animatronic near on test nights); Endless mode lives untested.
- Developer mode is a local saved Co-op Settings toggle; in spectate it shows stream level, frame size/rate, RTT,
  receive rate, last packet size/age, and total received frames. See coop_art/README.md for the custom PNG skin format.

## 0.4.1 — H warn replaces door help (2026-10-28)
Door help (H/J close partner's door) REMOVED. H = warn partner: free, cd 20 s; partner sees for 2.8 s a red edge frame+arrow at L/R door,
"VENT: name" box, or "PARTNER: ALL CLEAR" (coop_warn_threat: DoorOccupant first, then near-by-kind). J is free. Buttons "G+pw" "H !" "L lure".
Build d69818939bdb08ec555e8e0a9680b582e9a66c71d6d0f12e2e93813bf076bf7f VERIFY OK. Test run7: warn PASS (client "threat L (Bonnie)", qa/help_warn.png),
give+refund PASS, spectator win PASS. qa/help_door*_OBSOLETE.png = old door help. Lure with active AI: still not proven (host died to Foxy first).

## Stage 5 (A) — sprite SKETCHES only, not in data.win
art/make_sprites.py (16x32 guard pixel maps in GB palette D(0,47,51) M(52,104,86) L(136,192,112) H(224,248,208), P1 blue / P2 orange accents,
4 dirs x (idle+2 walk), 32x64 billboard via scale2x, 16x16 icons head/ping/dead, 48x48 portraits), make_sheet.py -> qa/sprites_sheet.png,
make_mock.py -> qa/sprites_mock.png. References: sMinigamePlayer (16x32 f16), sTitleTex_GuardSilhouettes, sCustomNightGuardFaces, sMazeFreddy.

## Stage C — test package (release_src/, output /workspace/frickbears/release/FB3-Coop-test.zip, no game files)
make_release.sh: official xdelta3 3.1.0 exe (GPG-verified, sha 6855c01c…) under Wine creates fb3coop.xdelta clean->build; install.ps1 (BOM) checks
hashes of xdelta3/patch/source data.win, copies game to sibling frickbears3-coop[-N], patches only copy, verifies output sha, re-checks source.
Tested: pwsh 7.6.9 (linux) + xdelta3.exe under Wine on a read-only game copy — see qa/installer_test.txt. install.bat path / Windows PS 5.1 untested.

## 0.5.0 — co-op saves, compact warn icons, marks, revive, joint door, night score (2026-10-29)
- Saves: SaveData filenames get global.CoopSaveTag (apply.csx FindReplace, 9 sites). coop_save_enter() on co-op start (host+client):
  copy savedata/records/endlessdata -> *_coop[_tag].* only if missing, then reload; coop_save_leave() restores "" and reloads.
  -coop-savetag X for tests. Proof: sha256 of the original .wario in prefA/prefB identical before/after runs 1-4 (qa/save_hash_*.txt).
- H warn: pixel icons (art/icons.py -> CoopIcons.gml, palette K/W/R/G), 15x12 px, alpha pulse 0.7..1, outlined label, font restored after draw.
  coop_threat_of(): DoorOccupant -> L/R; Freddy/Bonnie/Chica Stage+Side; Foxy Mode -> L; oVentParent VentY/Mode -> V; Marionette MusicTimer<=20 -> M;
  Plushtrap/Dreadbear/Nightmarionne Side; in-office kinds -> "!". Selftest -coop-botwarnself T sets REAL instance state, restores it (qa/help_warn_v2.png).
- M mark (cd 1 s, 8 s, pin on cam map + "PARTNER MARK", spectator can mark), V revive (hold 3 s, 1/night, reviver doors forced open,
  revived: 35% power, 6 s invulnerable via gate), joint door (host, 5 s warning + 3 s window, fail = forced jumpscare both),
  score panel at NightClear / GameOver (rep, warn, rev, give, jd, total). Lure L now free.
- Bot flags: -coop-botwarnself, -coop-botmark, -coop-botspecmark, -coop-botrevive, -coop-botjd, -coop-botjdclose 0/1, -coop-botrlure, -coop-botkick.
- Runs: qa/v050/r1..r4 (*.png, *_shots.txt).

## Bosses — analysis only (not implemented)
- oSalvage (Salvage boss night): HP/MaxHP=100, lose_hp() via shocks/powerout * HPDrainRate, siphon heals +1/120 per step, phases 6-ceil(HP/MaxHP*5).
- oFredbear (final route boss, music phases), oScraptrap (task list / TimeToKill, not HP), oPhonyBoss_Crony + oPhonyAttack_Window, BossMyWayRoom,
  oExtras_Bosses (boss selector sets global.Route + AllTimeSalvages).
- Plan A (shared HP): host owns HP; client sends "dmg" events (its lose_hp args), host applies and broadcasts HP/Phase at 5 Hz; client sets HP each step
  (local lose_hp only predicted). Death: boss +1 aggression (HPDrainRate*0.9, shorter cooldowns), dead player = spectator, can mark, can be revived (V).
- Plan B: each fights own boss copy, win when SUM of damage reaches MaxHP (no per-step sync, robust on bad links).
- Plan C: role split — one player damages (shocks), other defends (doors/vents) with remote help; boss HP only on host.
- Scraptrap (no HP): shared task progress instead of HP. Risks: phase transitions/cutscenes must be host-driven; endings write saves (co-op tag ok).

## LATER (user notes, do not do yet)
- Sprites: players in animatronic masks, game pixel style, P1/P2 different colors; always 2–3 drafts first, final only after approval.
- Stage 7: host sets one difficulty for both; money/upgrades per player, shop shows partner's purchases; night reward for both incl. spectator;
  co-op progress in a SEPARATE save per player, normal saves untouched.
- Co-op settings screen (host, game style), sent in welcome, applies to both, stored in separate co-op config: wallet shared/separate (default separate);
  spectator reward full/50%/0; revives off/1/2 per night; toggles: animatronic crossover, shared generator, "both hold the door" event,
  vent animatronic chooses office without cameras; survivor killer-rage weak/normal/strong.
- DONE in 0.5.0: marks, revive, joint door, night score, separate co-op saves. Still LATER: co-op settings screen, stage 7 (shared difficulty,
  per-player money/upgrades), shared boss HP implementation (plan above), Stage 6: 3D co-op in MinigameMaze_1. Mask sprites: drafts only
  (qa/sprites_masks_sheet.png, qa/sprites_masks_mock.png), final after user approval.

## 0.6.5 — spectator assist, Endless history guard, and custom skin importer (2026-10-30)
- Spectator can send +10% power once per story night / Endless round with G or the on-screen button; confirmation arrives from the survivor.
- Removed the H warning action and its panel button/key hint.
- Endless custom guard selection now extends RunsAttempted before indexing the custom guard's row.
- `scripts/import_addon_skin.py` converts a game's static selection art to a six-frame co-op billboard and imports its portrait/icon;
  animated skins can be edited in the documented 192x64 template format.

## 0.6.6 — two-player night location card
- The pre-night location card now draws both players with P1/P2 labels.
- Each side sends its selected guard name; when the matching `addons/<guard name>/selection.png` exists locally, that add-on sprite is used. Missing or invalid remote names fall back to the configured co-op portrait.
- Both players need the same add-on installed to see its sprite. This only changes the card display, not which guard the game has selected.

## v2.1.5 migration work
- `scripts/build.ps1` builds from a supplied clean `data.win` without replacing it, then runs `tests/verify.csx`.
- Fixed missing co-op settings context, dialogue `game_text` instance binding, and initialization/extension of the Deaths array for custom guards.
- Updated the v2.1.5 Endless picker history bounds fix for both `RunsAttempted` and `RunsWon`.
- Animatronic kills on the client now wait for a host attack-token grant; spectator streaming starts at 640x360 and is capped at two unacknowledged frames to reduce TCP head-of-line delay.
- Office HUD labels a partner who is not using the camera/panel as `SEATED`; this is a status indicator, not a new animated player model.
- Static build verification passed on the supplied v2.1.5 `data.win`; an in-game two-player/network test has not been run. Addon import remains 2D PNG skin conversion, not 3D model loading.

## 0.8.0
- 215-sync: gml_GlobalScript_CoopStory — host-authoritative story mirror (packets story/stup/streq; story also inside the night payload).
  Exact from host: Route, ShuffleMode/ShuffleData, Deaths, Guard (numeric nights), UnlockedAnimatronics[128..], masks/scraps/minigames, UnlockFlags (non-CCStory), ClearedEndings, ShuffleCallsHeard.
  Client gains in the session go up (stup) and are union-merged on the host. Client keeps its own permanent unlocks at save_permanent_data (union, then host state re-applied).
  Not synced: shop (RunEarnings/Upgrades/CCStory_*), maze-run state, maze/menu textbox paging. Only numeric nights.
- 215-boss: gml_GlobalScript_CoopBoss — Salvage roles: P1 distract (pushback x1.6, dmg x0.6, slows P2's Salvage while flashing), P2 hit (dmg x1.3 / x1.7 in the window). SOLO when the partner is down; host death now enrages too. Snapshot field bf.
- proto 8.

## 0.8.1
- S13-1: roles SOLO only on confirmed death (partner snapshot sp=1 / alive=0) or >4 s away from Office (awayAt); reset on every Office entry.
- S13-2: boss nights keep global.Timer = (Phase-1)*60 -> bot flags use coop_bot_clock() (seconds since Office entry on boss nights). Dead bot sets snapshot brq=1 (optional field, proto stays 8); bot survivor holds V.
  Revive re-entry (CoopF.revivedEnter) keeps revLeft/aggro, host restores HP = hpKeep - deadDmg (bdmg received while dead), enrage re-applied to the new Salvage (coop_boss_restore_step).

## 0.8.2
- S14-1: `officeAt` is set in the oCoopNet Step room-change block (before `coop_spec_step`); botdie needs >=1 s in this Office,
  a fresh partner snapshot with rm=="Office" (when connected); boss night waits for oSalvage (<=20 s, then anim fallback);
  `botDieDone` is not reset on revive re-entry (`CoopF.revivedEnter`), so one botdie per night.
- S14-2: botdie sets `CoopF.forceJs` around the kill (bypasses the client token gate: the client only sent a claim and retreated
  its Salvage) and calls `jumpscare(120, 0, Phase)` directly inside `with (oSalvage)` (no beartrap save). 4 s later a WARNING
  is logged if still alive.
- proto 8 unchanged.

## 0.8.3 (S16 human playtest UX)
- S1/S2: `CoopB.scrapTotal` (host: `array_length(oScraptrap.Tasks)`, client: from `stasks`); strip "SCRAPTRAP  done X/Y (N left)"
  identical on both sides, drawn only once `scrapTotal > 0` (the oScraptrap spawn itself stays vanilla). `stask` -> `coop_alert("Partner finished: ...")`.
- B2: `coop_spec_dying_draw()` (Draw GUI End, after the Office overlay) while `CoopS.armed` in the Office: SPECTATING banner at once,
  black card from +500 ms (`armedAt`) over jumpscare / red transition / death art until the GameOver room spectator view.
- B3: `coop_alive()` false in the Office while armed -> snapshot alive=0 / `died` sent early -> partner pill DEAD/SPECTATING, not SEATED.
  `armed` reset in `coop_anim_night_start`.
- O1: key hint once per session (`CoopS.hintSeen`, 6 s), moved to the bottom band (`_gh-44`); re-shown 4 s after Tab show / F8 in the Office.
- O2: Tab / F9 / F8 (Office) give `coop_alert` feedback.
- M2: `coop_pause_requested(local)` refuses in a maze room while oTextBox exists (`CoopM.pauseBlockAt`, maze HUD message 2.5 s);
  remote pause packets still open the menu. M1 (Rabbit/Purple crouch obstacle) skipped. M3 bot-only, no change.
- proto 8 unchanged, modver 0.8.3.

## 0.8.4 (user crashes 2026-11-05)
- CRASH-TB: `oTextBox_Fredbear` has its own Create/`initialize()` without `CGPFunction`; `coop_tb_forward_self` (host applying a client
  `tbreq`) read it -> "Variable oTextBox_Fredbear.CGPFunction not set" in oCoopNet Networking. Now `coop_tb_run_page_funcs()` reads
  `Function`/`CGPFunction` only via `variable_instance_exists` + `coop_tb_arr_at()`; `coop_tb_can` checks every field; the forward is in
  try/catch (logs "SYNC tb: forward failed"). Same helper in `coop_bot_textbox_forward`.
- CRASH-GO: Endless keeps `global.Deaths` a NUMBER (vanilla oGameOver Create: `global.Deaths += Repeats`). `coop_prepare_night()`
  (called by every count_jumpscare) made it an array -> "DoAdd :2: illegal array use" on every Endless death. Now Endless -> number
  (array summed back), other nights -> array. Called at the start of `coop_spec_gameover_create` (and after the late count), on every
  Office entry and in `coop_apply_night` Endless.
- `-coop-botmaze` without a night number: clamp 1..5 (was `_rooms[-1]`).
- proto 8 unchanged, modver 0.8.4.

## 0.8.5 (boss-fight systems, 2026-11-16)
- CRASH-SCRAP: `stasks` replaced the client's `oScraptrap.Tasks` wholesale while `oControlPanel` Draw_77 reads
  `Tasks[TaskRunning]` every frame -> index past the new list end = Code Error mid-fight. The running task is now
  remapped by title (or dropped) before the replacement.
- SCRAP-DESYNC: `scrapSent/scrapTitles/scrapTotal` survived into the next night (coop_scrap_step only resets them
  while in Office without oScraptrap), so a second Scraptrap night never resynced the list/total. Reset on every
  non-revive Office entry that is not a maze return.
- MAZE-RETURN: the non-revive Office-entry reset also fired when coming back from a maze mid-night, wiping enrage,
  hpKeep/lastHP and refilling revLeft. The reset now skips maze / SalvageResults returns (same night).
- Host-death enrage alert said "partner died" on both sides; now "host down".
- proto 8 unchanged, modver 0.8.5.
- Release tooling: `installer/Freakbear3Coop.iss` (Inno Setup 6) builds `Freakbear3Coop-0.8.5-Setup.exe`;
  `scripts/build_matrix.ps1` builds+verifies 4 bases x {std, unlock} and writes `installer/matrix.iss` +
  `installer/patches/manifest.json`; `scripts/make_patches.ps1` encodes+round-trip-verifies the 8 xdelta patches;
  `scripts/test_installer.ps1` runs the silent install/restore/repeat/boot test matrix on a game copy.
  Supported bases: clean v2.1.5 c254b690…, Coop_Install 0.7.2@2.1.5 12405aa0…, 0.8.2 std 726022da…, 0.8.2 unlock 73a46750….
  Tester base 988a… is not published: bridge via the official v0.8.2 patch first.
  Backup name `data.win.coop-original` (never overwritten); uninstall restores it. No game files in installer/zip.

## 0.8.6 (live-play fixes, 2026-11-17)
- 6AM-SOFTLOCK: `coop_jumpscare_gate` cancelled the vanilla end-of-night killers (`end_of_night_killers()` = 6, 26, 42, 62, 73, 72, 80, 81, plus 119)
  while `oCamera` had already latched `Block6AMTransition` (BeartrapTanks < 0) -> clock ran past 6 AM forever. Those kills now bypass the token gate
  and revive invulnerability (and set `lastKiller`, so the death name survives). Safety net: `coop_more_step` watchdog clears a stuck
  `oCamera.Block6AMTransition` after 5 s with no `oJumpscare`/`oFredbear_EndingScare` running ("6AM: Block6AMTransition cleared").
- RESTART-DESYNC: pause-menu "restart night" is a `room_restart` inside Office (no room change), so a dead partner kept spectating the old night.
  `oCoopNet` is persistent: a Timer drop > 10 s between two Office steps (guarded by `clockResetAt` for Ultra Clock / win / Endless round resets,
  and by clock-sync drops updating `lastOfficeTimer`) sends `nrestart`; the receiver follows: spectator -> `coop_spec_follow_restart()`
  (fresh night, death stays uncounted), alive -> `room_restart()`. Handshake now rejects a mismatched `modver` ("bad mod version").
- SPEC-PM: spectator P ping overlay and M mark removed (keys, receiver branch, bot spec-mark flag); footer keeps only the win-rule hint.
- SPEC-QUALITY / SPEC-FPS: stream budget 512 -> 1024 KB/s, inflight cap 2 -> 4 (2 frames in flight capped fps at ~2/RTT). Three successive root causes were
  found from live reports and sender instrumentation (`stream: win` logs cap/cmp ms, call gap, send gap): (a) `buffer_compress` of the raw RGBA frame is
  CPU-bound (~200 ms at 1080p, ~12 ms at 360p on the test box) so the sender stalls while lat/kbps look fine; (b) the old `lat < 150` upshift gate froze
  high-RTT links at the bottom tier; (c) THE cadence bug: the sender runs in Draw GUI End at game fps and frame times jitter 12-32 ms, so ANY ms-based
  interval gate loses whole frames whenever the accumulated integer-ms diff lands 1 ms short (16 ms tier sent every 33 ms, 33 ms every 49, 66 ms every
  85 - exactly the live "11 fps at 360p" and "20 fps at 144p" reports). Cadence is now frame-quantized: COOP_LV rows carry N ticks per send
  (1 -> 60 fps, 2 -> 30, 3 -> 20, 6 -> 10 at a 60 fps game). Controller measures achieved send fps per 3 s window, targets 60/N capped by the ack-window
  capacity (4 frames / RTT), downshifts below 80% (blacklists the tier 60 s, also on kbps > budget), upshifts only at >= 95% saturation with kbps < 60%
  budget, and skips fps judgement in the first 4 s warm-up window (surface/GPU stall used to blacklist the starting tier on every restart).
  Measured on the test box: 640x360 ~27-30 fps stable (the sender's own zlib cost loads the game to ~54 fps, so 30 is the ceiling there), 480x270 ~50 fps,
  320x180 60 fps; under 220 ms simulated ack lag 640x360 ~14 fps (window-limited). 1080p60 is NOT possible in this engine: single-threaded zlib, no video
  codec; 1080p sustains only ~10 fps even on a fast CPU. Faster PCs/links probe upward automatically.
- MAZE-PAUSE (ESC clone): pause = `instance_deactivate_all(true)` + oCoopNet re-activated (0.6.x freeze fix). `instance_exists()` is false for deactivated
  instances, so `coop_maze_step`'s !_inMaze cleanup reset `_M.peer = noone` while the deactivated billboard survived (the destroy guard missed it too);
  every resume then created a second oCoopMazePeer - one clone per ESC (user log: 80 "partner billboard created", one per pause cycle). Fix: when the room is
  still a maze room but the camera is deactivated, return without touching peer tracking. MAZE sync log now prints `peers=` for evidence.
- MAZE-TP (ESC teleport): the same deactivation trap in `coop_maze_spawn_step` (CoopS3): camera missing => spawn state reset, so every resume re-applied
  the client's 96 px spawn offset from its CURRENT position (user log: "client spawn moved 96 px" ~30 ms after each "partner resumed", alternating
  830,374 <-> 926,374). Fix: reset spawn state only when the room is not a maze room; a merely deactivated camera keeps the state. Live T8: one spawn
  move at maze entry, zero across three real ESC cycles, position identical before/after each resume.
- SPEC-AUDIO: vanilla `audio_play_sound/stop_sound/stop_all` calls rewritten to `coop_audio_play/stop/stop_all` wrappers (apply.csx, all non-Coop
  entries); wrappers forward `snd/sndstop/sndall` packets while streaming and RETURN the sound id (oEnnard Create does audio_sound_gain on it -
  first smoke build crashed there without the return). Receiver plays only while spectating; `audio_stop_all` on every spec-exit path and on stream stop.
- SCRAP-HUD: oScraptrap is a REGULAR vanilla animatronic (id 63), not a boss; tasks run on the control panel at the back of the office.
- SCRAP-AI: the oScraptrap instance is PLACED in the Office room every night (room instance id 100087, no creation code) and its Create builds the 9
  tasks even at AI 0, so the 0.8.6 first cut's existence-only gate advertised "SCRAPTRAP done 0/9" on nights where he is inactive (live report
  "Scraptrap isn't here but the message shows"; user roster log nights 3-4: Scraptrap(63,...,AI0)). The HUD line now also requires
  `global.AILevels[63] > 0` (AI levels sync host->client in the periodic snap, so both sides agree). The vanilla control panel still lists the tasks
  at AI 0 - untouched, that is original behaviour. Verify check SCRAP-AI failed on the pre-fix build, passes after; live screenshots s1 (night 1, AI0:
  no line on either side) and s2 (-coop-botscrap forces AI 10: line on both sides).
  HUD line now says "run tasks on the control panel, back of office".
- Test flags: `-coop-botrestart T` (room_restart at timer T), `-coop-bot6am T` (clock to 5:59 + Blank id 80 active), `-coop-botlatch T`
  (clock to 5:59 with Block6AMTransition stuck, no killer), `-coop-botmaze T` (room_goto MinigameMaze_1 at timer T; ESC pauses sent by the test harness).
- Live pair tests (two Windows instances, localhost, bot flags): T1 death->spectator + audio packets + stable adaptive stream + host restart followed by the
  dead partner; T2/T3 alive partner follows a restart in both directions; T4 6AM kill passes the gate on both sides, killer name kept, GameOver,
  clock frozen at 362.5; T5 stuck latch cleared by the watchdog on both sides -> win_night -> NightClear; T6 maze + three real ESC pause/resume cycles
  (SendKeys): exactly one partner billboard per side, `peers=1` in every sync line after each resume (pre-fix: one clone per cycle), and the client
  spawn offset applied exactly once at maze entry with positions unchanged across resumes (pre-fix: 96 px teleport per resume); T7 spectator with
  220 ms simulated ack lag: single quality probe, then a stable tier with forwarded audio, no oscillation.
- proto 8 unchanged, modver 0.8.6 (now enforced at handshake).

## 0.9.0 (game v2.2.4, 2026-12-12)
- Base: clean Five Nights at Frickbear's 3 + Four Layers Down v2.2.4 (GameJolt, hotfix), data.win sha256 fe7ec56f1efe…d0cba1,
  31,994,768 bytes. UMT 0.9.2.0 noop round-trip is byte-identical for this build as well.
- Permanent hook audit: `COOP_AUDIT=1` makes `scripts/apply.csx` print `HOOK MISS | <entry> | <search>` for every FindReplace that
  no longer matches and a final `[audit] find/replace ops=N missing=M`; the audio-rewrite block is skipped under audit.
  Reason: `CodeImportGroup` silently skips a find/replace whose search string is gone (and `ThrowOnNoOpFindReplace = true` aborts
  on the first obsolete one), so after a game update a missing hook would otherwise ship as a silent feature regression.
- Audit result on 2.2.4: 51 queued ops, 1 miss — the 0.6.2 `show_debug_message($"RAGE: {KillTimer}")` removal in
  `oHappyFrog_Draw_77`; the author dropped that debug print in 2.2.x, so the obsolete hook is deleted from apply.csx
  (re-run: 50 ops, 0 misses).
  All other anchors (SaveData, office clock/pauser, camera, maze crouch, TextboxScripts, oTitleMenu, unlock, audio wrappers,
  room PreCreate loops) still match unchanged.
- Release matrix is now a single base clean224 x {std, unlock}: `p_clean224_std.xdelta`, `p_clean224_unlock.xdelta`;
  out hashes 925fd3a7… (std) and 7c167e77… (unlock).
- Installer: supports clean v2.2.4 and an already installed 0.9.0 (reinstall / std<->unlock switch via the backup);
  a v2.1.5 folder is rejected with the "update the game first" message (old bases can no longer be patched to 0.9.0).
- Release tooling: `scripts/make_release.ps1` packs `FB3-Coop-0.9.0.zip` on Windows (same contents as
  `release_src/make_release.sh`); `scripts/test_installer.ps1` and `scripts/test_legacy_zip.ps1` now use the
  clean224 base and the 0.9.0 artifacts.
- Tests: `VERIFY OK full`; live two-instance run (host `-coop-host -coop-bot -coop-autonight 1`, client
  `-coop-join -coop-bot -coop-botping -coop-botwin 30`) — connect, night start, clock sync, partner win and NightClear, no
  Code Errors in host.log/client.log.
- proto 8 unchanged, modver 0.9.0.

## 0.10.0 (co-op modes and modifiers, 2026-12-13)
- Six host-authoritative modifiers in `Co-op Settings` (rows 6-12): preset + Shared Power (`sp`), Team Life (`tl`),
  Hardcore (`hc`), Chaos (`ch`), Double Time (`dt`), Nightmare (`nm`). Client rows 0-12 are read-only; flags travel in
  `cfg` and the `night` payload. Presets: 0 classic, 1 hardcore (tl+hc), 2 chaos (ch+nm), 3 speedrun (dt), 4 custom.
- Shared power: host subtracts an approximate partner drain every 1 s (0.02 + 0.05/door + 0.03/camera) while the partner
  is alive in the Office; the client mirrors the host's `Power` from the snapshot (`pw`).
- Team Life: first death sends `teamfail`; the survivor is force-killed through `global.CoopF.forceJs`. Revives,
  spectator power, marks, help buttons, G/L and the joint door are gated off in Hardcore (`coop_mode_on(2)`).
- Chaos skips the shared attack token (`coop_jumpscare_gate` and the animatronic claim loop in `CoopAnim`).
- Nightmare: `coop_modes_night_apply` adds +2 to every active `AILevels[i]` (cap 20) once per `Night|EndlessRound`.
  `modeKey` is cleared on a fresh night/restart, NOT on leaving the Office, so maze/boss visits do not stack it.
  `night.modesDone` marks AI that already includes the boost: a mid-night reconnect sets `modeKey` instead of +4.
- Double Time: first implementation raised `NightSpeedup`, which does not change the clock rate in 2.2.4 (measured
  1.0/s). Now the host doubles the game's own `Timer` per-step increment (`coop_modes_step`, delta-preserving, capped at
  360); the client follows through the existing `clock` packets. Live: host 62.92 → 72.92 in 5 s, client within ~2 units.
- Mode application moved to the end of `coop_apply_night`, after the Endless branch rebuilds `AILevels`.
- HUD: `coop_modes_tag()` badge bottom-centre (e.g. `DT+NM`), verified visually in the Office; no overlap with the
  Power/Temperature bars.
- Bot flags: `-coop-mode sharedpower,teamlife,...` and `-coop-modepreset 0..3`; preset cycling fixed for CUSTOM.
- Tests (two instances, localhost, 0 Code Errors): T1 DT+NM, T2 chaos gate, T3 hardcore keys, T4 teamfail -> both
  GameOver, T5 shared power 68.18 ↔ 68.19, N5 control AI 6/6 vs Nightmare 8/8 on both sides, reconnect keeps 8/8.
  std smoke on the final matrix build: night 5, AI 8/8, clock 2.0/s.
- Builds: std `bb6dd7f9…`, unlock `1c324691…`; patches `94154356…` / `5a9ff471…`; Setup `49783bcf…`, zip `f79bdfcd…`.
  `test_installer.ps1`: all 8 cases passed on the final Setup (install, both variants, reinstall, switch, uninstall
  restore, wrong folder, unsupported base, boot capture).
- proto 8 unchanged, modver 0.10.0.
