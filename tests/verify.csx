// Static checks on a built data.win (no game run).
using System; using System.Linq;
EnsureDataLoaded();
string stage = Environment.GetEnvironmentVariable("COOP_STAGE") ?? "full";
bool adminCheats = Environment.GetEnvironmentVariable("COOP_CHEATS") == "1";
var bad = new System.Collections.Generic.List<string>();
void need(bool c, string m) { if (!c) bad.Add(m); }
need(Data.Code.ByName("gml_Object_oSuperGameManager_Create_0") != null, "SGM create missing");
if (stage != "noop") need(Data.Code.ByName("gml_GlobalScript_CoopBoot") != null, "CoopBoot missing");
if (stage == "full")
{
    var o = Data.GameObjects.ByName("oCoopNet");
    need(o != null && o.Persistent, "oCoopNet missing/not persistent");
    foreach (var n in new[] { "gml_GlobalScript_CoopNet", "gml_Object_oCoopNet_Create_0", "gml_Object_oCoopNet_Step_0", "gml_Object_oCoopNet_Other_68", "gml_Object_oCoopNet_Draw_75" })
        need(Data.Code.ByName(n) != null, n + " missing");
    var dec = new Underanalyzer.Decompiler.DecompileContext(new UndertaleModLib.Decompiler.GlobalDecompileContext(Data), Data.Code.ByName("gml_GlobalScript_SaveData"), Data.ToolInfo.DecompilerSettings).DecompileToString();
    need(dec.Split("coop_block_save").Length - 1 == 3, "save guards != 3");
    var sgm = new Underanalyzer.Decompiler.DecompileContext(new UndertaleModLib.Decompiler.GlobalDecompileContext(Data), Data.Code.ByName("gml_Object_oSuperGameManager_Create_0"), Data.ToolInfo.DecompilerSettings).DecompileToString();
    need(sgm.Contains("oCoopNet"), "spawn hook missing");
    foreach (var n in new[] { "gml_GlobalScript_CoopAnim", "gml_GlobalScript_CoopUI", "gml_Object_oCoopNet_Step_2" })
        need(Data.Code.ByName(n) != null, n + " missing");
    string D(string n) => new Underanalyzer.Decompiler.DecompileContext(new UndertaleModLib.Decompiler.GlobalDecompileContext(Data), Data.Code.ByName(n), Data.ToolInfo.DecompilerSettings).DecompileToString();
    var ss = D("gml_GlobalScript_SimpleScripts");
    need(ss.Contains("coop_jumpscare_gate(arg0)"), "jumpscare gate missing");
    need(ss.Contains("coop_on_block("), "block_tokens hook missing");
    need(ss.Contains("coop_on_occupy("), "occupy hook missing");
    need(D("gml_Object_oCamera_Step_0").Contains("coop_gen_extra()"), "generator hook missing");
    need(D("gml_Object_oTitleMenu_Create_0").Split("\"Co-op\"").Length - 1 >= 3, "title Co-op entries missing");
    need(D("gml_Object_oTitleMenu_Step_0").Contains("coop_title_select()"), "title select hook missing");
    foreach (var n in new[] { "gml_GlobalScript_CoopSpec", "gml_Object_oCoopNet_Step_1" })
        need(Data.Code.ByName(n) != null, n + " missing");
    need(ss.Contains("coop_spec_skip_count(arg0)"), "count_jumpscare spectator hook missing");
    need(D("gml_Object_oGameOver_Create_0").Contains("coop_spec_gameover_create()"), "GameOver create hook missing");
    need(D("gml_Object_oGameOver_Draw_0").Contains("CoopSpec"), "GameOver draw hook missing");
    need(D("gml_Object_oGameOver_CleanUp_0").Contains("CoopSpec"), "GameOver cleanup hook missing");
    need(D("gml_Object_oCoopNet_Other_68").Contains("coop_stream_on_frame"), "binary frame branch missing");
    var endlessPicker = D("gml_Object_oEndless_DifficultyPicker_Draw_0");
    need(endlessPicker.Contains("while (array_length(global.RunsAttempted) <= GuardID)") && endlessPicker.Contains("while (array_length(global.RunsWon) <= GuardID)"), "Endless custom-guard run-history bounds fix missing");
    // 0.5.0: co-op save redirect + features
    need(dec.Split("global.CoopSaveTag").Length - 1 >= 9, "co-op save tag not on every save file name");
    need(!dec.Contains("global.CurrentVersion + \".wario\"") && !dec.Contains("global.CurrentVersion + \".txt\""), "untagged save file name left");
    foreach (var n in new[] { "gml_GlobalScript_CoopFeat", "gml_GlobalScript_CoopIcons" })
        need(Data.Code.ByName(n) != null, n + " missing");
    var net = D("gml_GlobalScript_CoopNet");
    need(net.Split("coop_save_enter()").Length - 1 >= 2, "coop_save_enter not called from host+join");
    need(net.Contains("coop_feat_packet("), "feature packets not dispatched");
    need(net.Contains("case \"clockrewind\"") && net.Contains("function coop_clock_rewind()"), "Ultra Clock timer effect is not synchronized through the host");
    need(D("gml_Object_oShopItemUltra_Clock_Draw_77").Contains("coop_clock_rewind()"), "Ultra Clock use hook missing");
    need(net.Contains("client used Ultra Clock; host timer reset"), "host did not apply the client's Ultra Clock effect");
    var more = D("gml_GlobalScript_CoopMore");
    need(more.Contains("devmode") && more.Contains("Developer mode: "), "saved developer mode setting missing");
    need(more.Contains("var _g = global.CoopCfg;") && more.Contains("Co-op settings. Host decides for both;"), "Co-op Settings description scope guard missing");
    need(more.Contains("expected six 32x64 frames"), "custom co-op art validation missing");
    var spec = D("gml_GlobalScript_CoopSpec");
    need(spec.Contains("DEV STREAM") && spec.Contains("Frames received"), "spectator developer diagnostics missing");
    need(spec.Contains("budget: 1024"), "spectator bandwidth budget missing");
    need(spec.Contains("level: 3") && spec.Contains("if (_inflight >= 4)"), "spectator stream is not rate-limited to protect control traffic");
    need(spec.Contains("1920, 1080") && spec.Contains("1280, 720"), "1080p adaptive spectator levels missing");
    need(spec.Contains("specgiveack") && spec.Contains("POWER USED"), "spectator once-per-night power assist missing");
    need(spec.Contains("Lure sent to partner; it only works on a nearby animatronic") && spec.Contains("L (partner)"), "L action purpose is unclear");
    need(!spec.Contains("keyboard_check_pressed(ord(\"H\"))") && !spec.Contains("\"H !\""), "H warning binding still exposed");
    var anim = D("gml_GlobalScript_CoopAnim");
    need(anim.Contains("no nearby target or the lure missed"), "L lure failure feedback missing");
    need(anim.Contains("attack token is reserved for partner") && anim.Contains("cancelled until host grants token"), "shared animatronic token race guards missing");
    need(anim.Contains("emergency claim at jumpscare gate") && anim.Contains("_a.granted[_id]") && anim.Contains("client is using host grant"), "jumpscare gate does not require and retain host token grant");
    need(anim.Contains("name: coop_anim_name(_a.lastKiller)") && anim.Contains("Partner killed by \" + _name"), "killer name is not preserved across clients");
    var sync = D("gml_GlobalScript_CoopSync");
    need(sync.Contains("tbreq") && sync.Contains("coop_tb_request(arg1)"), "host-authoritative dialogue input missing");
    need(sync.Contains("method(id, game_text)"), "dialogue branch does not bind game_text to its textbox");
    var moreChecks = D("gml_GlobalScript_CoopMore");
    need(moreChecks.Contains("SCRAPTRAP  done ") && moreChecks.Contains("Partner finished: ") && moreChecks.Contains("instance_find(oCamera3DMaze"), "shared task explanation or guarded maze HUD missing");
    var ui = D("gml_GlobalScript_CoopUI");
    need(ui.Contains("coop_draw_scene_participants") && (ui.Contains("P\" + string(_me)") || ui.Contains("PLAYER \" + string(_me)")), "co-op participants are not shown during story dialogs");
    need(ui.Contains("function coop_draw_night_participants()") && ui.Contains("coop_scene_mod_sprite(_otherName)"), "both players are not drawn on the night location card");
    need(ui.Contains("addons/") && ui.Contains("/selection.png") && ui.Contains("sprite_add(_path, 2"), "location card does not load a modded guard selection sprite");
    need(ui.Contains("string_pos(\"..\", arg0)") && ui.Contains("string_pos(\"\\\\\", arg0)"), "remote mod sprite path is not validated");
    need(ui.Contains(": \"SEATED\""), "co-op HUD does not indicate the partner is seated in the Office");
    need(net.Contains("_s.gn = guard_name(global.Guard)"), "partner guard name is not sent for mod sprite lookup");
    need(net.Contains("function coop_pause_packet") && net.Contains("t: \"pause\""), "synchronized pause protocol missing");
    need(net.Contains("array_create(_need, 0)") && net.Contains("while (array_length(global.Deaths) < _need)"), "Deaths array is not initialized for the selected character");
    need(ss.Contains("coop_prepare_night();\n    if (coop_spec_skip_count(arg0))"), "death path does not initialize the Deaths array");
    foreach (var n in new[] { "gml_Object_oPauser_Step_2", "gml_Object_oPersistentPauser_Step_2" })
    {
        var pz = D(n);
        need(pz.Contains("coop_pause_requested(") && pz.Contains("coop_pause_on_close()"), n + " pause sync hooks missing");
    }
    // 0.7.7
    need(D("gml_Object_oTitleMenu_Draw_77").Contains("coop_set_row_visible("), "S9-1 Co-op Settings header clip hook missing");
    need(more.Contains("function coop_set_row_visible(") && more.Contains("hostDiff"), "S9-1/S9-2 settings helpers missing");
    need(more.Contains("function coop_maze_set_sit(") && more.Contains("coop_maze_set_sit(true, \"bot\")") && more.Contains("coop_maze_set_sit(false, \"bot\")"), "S10-1 bot sit must use the shared sit path");
    need(net.Contains("botImplied") && net.Contains("implied by "), "S11-1 -coop-bot* flags must imply bot mode");
    // 0.8.0 (215-sync / 215-boss)
    var story = D("gml_GlobalScript_CoopStory");
    need(story.Contains("function coop_story_apply(") && story.Contains("function coop_story_merge_in(") && story.Contains("CCStory"), "215-sync host story mirror missing");
    need(net.Contains("coop_story_packet("), "215-sync packets not dispatched");
    need(net.Contains("story = coop_story_collect()"), "215-sync story not in the night payload");
    need(net.Contains("coop_story_apply("), "215-sync night payload not applied");
    need(net.Contains("coop_story_save_merge("), "215-sync save merge missing");
    need(D("gml_Object_oCoopNet_Step_0").Contains("coop_story_step()"), "215-sync step hook missing");
    var boss = D("gml_GlobalScript_CoopBoss");
    need(boss.Contains("function coop_boss_roles_step(") && boss.Contains("MoveTimer") && boss.Contains("HPDrainRate") && boss.Contains("function coop_boss_roles_draw("), "215-boss role mechanics missing");
    need(more.Contains("coop_boss_roles_step()") && net.Contains("_s.bf = coop_boss_flashing()"), "215-boss roles not wired");
    // 0.8.1 (S13-1 / S13-2)
    need(boss.Contains("function coop_boss_partner_dead(") && boss.Contains("awayAt"), "S13-1 SOLO grace missing");
    need(boss.Contains("function coop_bot_clock(") && boss.Contains("function coop_boss_revive_enter(") && boss.Contains("function coop_boss_restore_step("), "S13-2 revive boss restore missing");
    need(more.Contains("coop_boss_revive_enter()") && more.Contains("coop_boss_restore_step()") && more.Contains("deadDmg"), "S13-2 revive re-entry not wired");
    need(D("gml_GlobalScript_CoopFeat").Contains("coop_bot_clock()") && D("gml_GlobalScript_CoopFeat").Contains("brq") && net.Contains("brq"), "S13-2 bot revive clock / request missing");
    // 0.8.2 (S14-1 / S14-2)
    need(D("gml_Object_oCoopNet_Step_0").Contains("officeAt = current_time") && D("gml_Object_oCoopNet_Step_0").Contains("revivedEnter"), "S14-1 officeAt / botdie reset order missing");
    need(D("gml_GlobalScript_CoopSpec").Contains("botDieAt") && D("gml_GlobalScript_CoopSpec").Contains("forceJs") && D("gml_GlobalScript_CoopSpec").Contains("jumpscare(120"), "S14-2 local Salvage botdie missing");
    // 0.8.3 (UX-S16)
    need(D("gml_GlobalScript_CoopSpec").Contains("function coop_spec_dying_draw(") && D("gml_GlobalScript_CoopSpec").Contains("armedAt") && net.Contains("coop_spec_dying_draw()") && net.Contains("room == Office && global.CoopS.armed"), "S16-B2/B3 dying overlay / alive latch missing");
    need(net.Contains("PAUSE: refused - dialog open") && more.Contains("Finish the dialog first"), "S16-M2 maze dialog pause guard missing");
    need(D("gml_GlobalScript_CoopUI").Contains("Co-op HUD hidden (Tab to show)") && D("gml_Object_oCoopNet_Step_0").Contains("F8: co-op menu is closed during a night") && D("gml_Object_oCoopNet_Step_0").Contains("hintSeen"), "S16-O1/O2 HUD hint / key feedback missing");
    // 0.8.4 (CRASH-TB / CRASH-GO)
    var sync4 = D("gml_GlobalScript_CoopSync");
    need(sync4.Contains("function coop_tb_run_page_funcs(") && sync4.Contains("variable_instance_exists(id, \"CGPFunction\")") && !sync4.Contains("array_length(CGPFunction) > 0"), "CRASH-TB: CGPFunction read without exists guard (oTextBox_Fredbear)");
    need(sync4.Contains("function coop_tb_arr_at(") && sync4.Contains("SYNC tb: forward failed on "), "CRASH-TB: guarded textbox field reads missing");
    need(!D("gml_GlobalScript_CoopMore").Contains("array_length(CGPFunction) > 0") && D("gml_GlobalScript_CoopMore").Contains("coop_tb_run_page_funcs()"), "CRASH-TB: bot textbox forward still reads CGPFunction");
    need(net.Contains("Endless -> global.Deaths back to a number") && net.Contains("global.Night == \"Endless\")\n    {\n        if (!variable_global_exists(\"Deaths\"))"), "CRASH-GO: coop_prepare_night turns Endless Deaths into an array");
    need(D("gml_GlobalScript_CoopSpec").Contains("var _s = global.CoopS;\n    coop_prepare_night();\n    if (!_s.armed)"), "CRASH-GO: oGameOver Create hook does not fix Deaths first");
    need(D("gml_Object_oCoopNet_Step_0").Contains("if (room == Office && variable_global_exists(\"Night\"))\n    {\n        coop_prepare_night();\n    }"), "CRASH-GO: Office entry does not prepare Deaths");
    need(D("gml_GlobalScript_CoopMore").Contains("invalid -> using night "), "botmaze night clamp missing");
    // 0.8.5 (boss-fight systems)
    need(more.Contains("var _runTitle") && more.Contains("TaskRunning = _i;"), "CRASH-SCRAP: stasks does not remap TaskRunning");
    need(more.Contains("_B.scrapSent = false;") && more.Contains("_B.scrapTotal = 0;"), "SCRAP-DESYNC: per-night scrap state reset missing");
    need(more.Contains("!coop_is_maze_room(_X.prevRoom) && _X.prevRoom != SalvageResults"), "MAZE-RETURN: Office-entry reset wipes same-night boss state");
    need(net.Contains("modver: \"0.10.0\""), "modver not 0.10.0");
    // 0.8.6 (live-play fixes: 6AM softlock, restart desync, spectator P/M removal, audio + quality)
    var spec6 = D("gml_GlobalScript_CoopSpec");
    var feat6 = D("gml_GlobalScript_CoopFeat");
    var anim6 = D("gml_GlobalScript_CoopAnim");
    var step6 = D("gml_Object_oCoopNet_Step_0");
    need(anim6.Contains("array_contains(end_of_night_killers(), arg0)"), "6AM-FIX: end-of-night killers still token-gated");
    need(more.Contains("oCamera.Block6AMTransition = false"), "6AM-FIX: Block6AMTransition watchdog missing");
    need(net.Contains("case \"nrestart\":") && net.Contains("coop_spec_follow_restart()") && step6.Contains("t: \"nrestart\"") && step6.Contains("lastOfficeTimer"), "RESTART-FIX: same-night restart sync missing");
    need(net.Contains("mod version ") && net.Contains("bad mod version"), "RESTART-FIX: modver handshake check missing");
    need(!spec6.Contains("P: ping") && !feat6.Contains("key M spectator") && !feat6.Contains("botSpecMark"), "SPEC-PM: spectator ping/mark not removed");
    need(spec6.Contains("function coop_audio_play(") && spec6.Contains("case \"snd\":") && spec6.Contains("_r = audio_play_sound(arg0, arg1, arg2);") && spec6.Contains("return _r;"), "SPEC-AUDIO: forwarding wrappers/receiver missing or sound id not returned");
    need(D("gml_Object_oShopItemUltra_Clock_Draw_77").Contains("coop_audio_play("), "SPEC-AUDIO: vanilla audio calls not rewritten");
    need(spec6.Contains("budget: 1024") && spec6.Contains("[640, 360, 33, 2]") && spec6.Contains("_inflight >= 4"), "SPEC-QUALITY: stream tuning missing");
    need(spec6.Contains("framesWin") && spec6.Contains("_eff * 0.8") && spec6.Contains("_eff * 0.95") && spec6.Contains("[480, 270, 16, 1]") && spec6.Contains("tickN") && spec6.Contains("60 / _lv") && spec6.Contains("warmUntil"), "SPEC-FPS: achieved-fps feedback / saturation upshift / frame-quantized cadence / warm-up skip missing");
    need(more.Contains("if (coop_is_maze_room(room))") && more.Contains("peers="), "MAZE-PAUSE: peer tracking survives pause deactivation (ESC clone fix)");
    var s3 = D("gml_GlobalScript_CoopS3");
    need(s3.Contains("if (!coop_is_maze_room(room))") && s3.Contains("if (!instance_exists(oCamera3DMaze))"), "MAZE-TP: spawn state must survive pause deactivation (ESC teleport fix)");
    need(net.Contains("-coop-botmaze") && step6.Contains("botMaze"), "MAZE-PAUSE: maze test flag missing");
    need(more.Contains("run tasks on the control panel"), "SCRAP-HUD: task location hint missing");
    need(more.Contains("_B.scrapTotal > 0 && global.AILevels[63] > 0"), "SCRAP-AI: HUD must hide on nights where Scraptrap is inactive (AI 0)");
    // 0.10.0: co-op mode modifiers
    need(more.Contains("coop_modes_night_apply") && more.Contains("coop_shared_power_step") && more.Contains("coop_preset_apply") && more.Contains("coop_modes_key") && more.Contains("coop_modes_step"), "0.10.0 mode helpers missing");
    need(net.Contains("modesDone") && net.Contains("coop_modes_key"), "0.10.0 mode boost not signalled in the night payload");
    need(step6.Contains("coop_modes_step()"), "0.10.0 double time clock step not hooked");
    need(anim.Contains("chaos mode - jumpscare") && anim.Contains("!coop_mode_on(3)"), "0.10.0 chaos mode not wired");
    need(spec6.Contains("coop_team_fail_kill") && spec6.Contains("case \"teamfail\"") && spec6.Contains("MODE team life"), "0.10.0 team life not wired");
    need(spec6.Contains("coop_mode_on(2)") && D("gml_GlobalScript_CoopFeat").Contains("coop_mode_on(2)"), "0.10.0 hardcore gate missing");
    need(step6.Contains("coop_shared_power_step()") && step6.Contains("coop_modes_night_apply()"), "0.10.0 shared power / night modes not hooked");
    need(more.Contains("-coop-mode") && more.Contains("-coop-modepreset"), "0.10.0 mode test flags missing");
    bool unlockBuild = Environment.GetEnvironmentVariable("COOP_UNLOCKALL") == "1";
    var ncreate = D("gml_Object_oCoopNet_Create_0");
    need(unlockBuild == ncreate.Contains("global.CoopF.unlockBuild = true"), unlockBuild ? "S9-6 Unlock All build does not default to _coop_unlockall" : "Unlock All save tag leaked into the standard build");
    if (adminCheats)
    {
        need(Data.Code.ByName("gml_GlobalScript_CoopAdmin") != null, "admin cheats script missing");
        need(D("gml_Object_oCoopNet_Step_0").Contains("coop_admin_step()"), "admin cheats step hook missing");
        need(D("gml_Object_oCoopNet_Draw_75").Contains("coop_admin_draw()"), "admin cheats HUD hook missing");
        need(D("gml_Object_oCoopNet_Create_0").Contains("saveTagArg = \"_admin\""), "admin save slot is not isolated");
        need(D("gml_GlobalScript_CoopFeat").Contains("!coop_admin_save_active()"), "admin save slot is not retained");
        Console.WriteLine(bad.Count == 0 ? "VERIFY OK full-admin" : "VERIFY FAIL: " + string.Join("; ", bad));
        return;
    }
    need(Data.Code.ByName("gml_GlobalScript_CoopAdmin") == null, "admin cheats leaked into the standard build");
}
Console.WriteLine(bad.Count == 0 ? "VERIFY OK " + stage : "VERIFY FAIL: " + string.Join("; ", bad));
