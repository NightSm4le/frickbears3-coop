# Freakbear 3 Co-op — 0.9.0

Unofficial Co-op Modification for Freakbear 3. (Five Nights at Frickbear's 3 + Four Layers Down v2.2.4)

### Game update support

- **Updated for the current Game Jolt build v2.2.4** (the previous release targeted v2.1.5). Every co-op feature from 0.8.6 carries over unchanged: two offices, shared night/clock, host authority, spectator stream with audio, boss roles, maze sync, saves, custom character art.
- **Every vanilla hook is re-verified against the new `data.win`.** The build now audits all find/replace anchors and lists any that disappeared instead of silently skipping them. On 2.2.4 only one became obsolete — the game's author removed the `RAGE:` debug print from Happy Frog — so that old workaround was deleted; the other 50 anchors still match.
- **The game's own 2.2.x fixes now apply to co-op too:** Scraptrap block crash, Salvage fight crash, 4LD custom-night custom-guard crash, custom guard power/token multipliers, custom camera backgrounds on FredTV, Mimic skin timeout jumpscare crash, character gallery with more than 202 mods, and the 2.2.x skin-template updates.
- Network protocol unchanged (proto 8). Both players must run 0.9.0 on game v2.2.4; a mixed 0.8.6/0.9.0 connection is rejected at the handshake with a clear message.

### Installer

- `Freakbear3Coop-0.9.0-Setup.exe` (Inno Setup) validates the game folder and base `data.win` by SHA-256, backs up the original as `data.win.coop-original` (never overwritten), applies an xdelta patch to a staged copy, verifies the result hash, then replaces `data.win`. Uninstall restores the original.
- Supported bases: clean v2.2.4 (`fe7ec56f1efe…`) and reinstall / variant switch over an already installed 0.9.0. A v2.1.5 folder is rejected with an "update the game first" message; the old 0.8.6 installer remains in the v0.8.6 release for that build.
- No original game files are distributed: only xdelta patches, the official xdelta3 tool, launchers, docs and co-op character art.
- Silent mode: `Setup.exe /SILENT /SUPPRESSMSGBOXES /DIR="<game folder>" /VARIANT=std|unlock /LOG="<file>"`.

### Installation

1. Update the game to v2.2.4 through Game Jolt and download `Freakbear3Coop-0.9.0-Setup.exe` from this release (both players).
2. Close the game and run the installer; choose Standard or Unlock All (same variant on both PCs).
3. Select your game folder (the one containing `Frickbears3.exe` and `data.win`, v2.2.4).
4. Finish the wizard; the installer verifies the patched file by SHA-256 and keeps your original as `data.win.coop-original`.
5. Launch via `Host.bat` (host) / `Join.bat` (join), or the in-game Co-op menu (F8). See `CONNECT_RU.md` for playing over the internet with Porthole.

### Testing

- Static verification (`tests/verify.csx`) passes on both targets, `VERIFY OK full`. Hook audit on clean 2.2.4: 50 find/replace operations, 0 missing (51 before the obsolete Happy Frog hook was removed).
- Both xdelta patches round-trip verified: decode(base, patch) SHA-256 equals the verified build hash (`925fd3a7…` Standard, `7c167e77…` Unlock All).
- Installer tested on a copy of v2.2.4: clean-base install (both variants), repeat install over 0.9.0, variant switch, uninstall restore (hash-exact), wrong-folder and unsupported-base rejection, added-file cleanup, and a boot test of the patched copy.
- Live pair test on Windows (two game instances, localhost, 2.2.4 build, bot flags): connect, night 1 start, clock sync, partner win and NightClear, no Code Errors in `host.log` / `client.log`.
- Not tested: a live human two-player session over the internet.

---

# Freakbear 3 Co-op — 0.9.0 (Русский)

Неофициальная кооперативная модификация для Freakbear 3. (Five Nights at Frickbear's 3 + Four Layers Down v2.2.4)

### Поддержка обновления игры

- **Мод обновлён под актуальную сборку Game Jolt v2.2.4** (прошлый релиз был под v2.1.5). Все возможности 0.8.6 сохранены без изменений: два офиса, общая ночь и часы, главенство хоста, поток наблюдателя со звуком, роли в боссе, синхронизация лабиринта, сохранения, кастомные арты персонажей.
- **Все ванильные хуки заново проверяются по новому `data.win`.** Сборка теперь проводит аудит всех строк поиска и перечисляет исчезнувшие, а не пропускает их молча. На 2.2.4 устарел только один — автор игры убрал отладочный вывод `RAGE:` из Happy Frog, — поэтому этот старый обход удалён; остальные 50 строк находятся.
- **Собственные исправления игры из 2.2.x теперь действуют и в коопе:** падение при блоке Скраптрапа, падение в бою Salvage, падение кастомного охранника в кастомной ночи 4LD, множители силы/жетонов у кастомных охранников, кастомные фоны камер на FredTV, падение скримера при таймауте скина Mimic, галерея персонажей при более чем 202 модах и обновления шаблонов скинов 2.2.x.
- Сетевой протокол не изменён (proto 8). Обоим игрокам нужна 0.9.0 на игре v2.2.4; соединение 0.8.6 с 0.9.0 отклоняется на handshake с понятным сообщением.

### Установщик

- `Freakbear3Coop-0.9.0-Setup.exe` (Inno Setup) проверяет папку игры и базу `data.win` по SHA-256, сохраняет оригинал как `data.win.coop-original` (никогда не перезаписывает), применяет xdelta-патч к копии файла, проверяет хеш результата и только затем заменяет `data.win`. Удаление возвращает оригинал.
- Поддерживаемые базы: чистая v2.2.4 (`fe7ec56f1efe…`) и переустановка / смена варианта поверх уже установленного 0.9.0. Папка v2.1.5 отклоняется с сообщением «сначала обновите игру»; старый установщик 0.8.6 остаётся в релизе v0.8.6.
- Оригинальные файлы игры не распространяются: только xdelta-патчи, официальный инструмент xdelta3, лаунчеры, документы и арты кооп-персонажей.
- Тихий режим: `Setup.exe /SILENT /SUPPRESSMSGBOXES /DIR="<папка игры>" /VARIANT=std|unlock /LOG="<файл>"`.

### Установка

1. Обновите игру до v2.2.4 через Game Jolt и скачайте `Freakbear3Coop-0.9.0-Setup.exe` из этого релиза (оба игрока).
2. Закройте игру и запустите установщик; выберите Standard или Unlock All (одинаковый вариант на обоих ПК).
3. Укажите папку игры (ту, где лежат `Frickbears3.exe` и `data.win`, v2.2.4).
4. Завершите мастер; установщик проверит пропатченный файл по SHA-256 и сохранит оригинал как `data.win.coop-original`.
5. Запускайте через `Host.bat` (хост) / `Join.bat` (подключение) или через внутриигровое меню Co-op (F8). Игра по интернету через Porthole описана в `CONNECT_RU.md`.

### Проверки

- Статический набор проверок (`tests/verify.csx`) проходит на обеих целях, `VERIFY OK full`. Аудит хуков на чистой 2.2.4: 50 операций поиска/замены, 0 пропусков (было 51 до удаления устаревшего хука Happy Frog).
- Оба xdelta-патча проверены обратным применением: SHA-256 результата decode(base, patch) равен хешу проверенной сборки (`925fd3a7…` Standard, `7c167e77…` Unlock All).
- Установщик протестирован на копии v2.2.4: установка на чистую базу (оба варианта), повторная установка поверх 0.9.0, смена варианта, удаление с восстановлением оригинала (хеш-в-хеш), отказ на неверной папке и неподдерживаемой базе, очистка добавленных файлов и boot-тест патченной копии.
- Живой парный тест на Windows (два экземпляра игры, localhost, сборка 2.2.4, флаги тест-ботов): подключение, старт ночи 1, синхронизация часов, победа напарника и NightClear, без Code Error в `host.log` / `client.log`.
- Не проверено: живая сессия двух людей через интернет.
