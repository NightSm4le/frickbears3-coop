# Freakbear 3 Co-op — 0.10.0

Unofficial Co-op Modification for Freakbear 3. (Five Nights at Frickbear's 3 + Four Layers Down v2.2.4)

> Release notes for 0.10.0. Both installation options and their SHA-256 sums are listed below.

### Co-op Modes

`Co-op Settings` now has a **Mode preset** row and six switches. The host chooses; the client sees the host's values and cannot change rows 0–12 (mask / developer mode / character stay local).

| Mode | Effect |
| --- | --- |
| **Shared Power** | One power pool for both offices. The host pays an approximate drain for the partner's doors and cameras; the client mirrors the host's power bar. |
| **Team Life** | The first death ends the night for both players. Spectator mode, revives and helper power are off; a `teamfail` packet makes the partner die too. |
| **Hardcore** | No co-op help: G (power), L (lure), H help buttons, M (mark), V (revive), spectator power gift and the joint-door event are disabled. |
| **Chaos** | The shared animatronic attack token is bypassed, so the same animatronic can threaten both offices instead of being gated to one. |
| **Double Time** | The night clock runs at 2x. The host doubles the game's own clock increment; the client follows the host through the existing `clock` packets. |
| **Nightmare** | +2 AI to every animatronic that is already active, once per night, on both sides. |

Presets: **Classic** (all off), **Hardcore** (Team Life + Hardcore), **Chaos** (Chaos + Nightmare), **Speedrun** (Double Time), **Custom** (any manual combination). The active mode tag is shown at the bottom centre of the co-op HUD.

### Sync and compatibility

- The `cfg` packet carries all six flags and the preset; the host is authoritative.
- The `night` payload now marks whether AI levels already include the Nightmare boost. A mid-night reconnect therefore cannot apply it twice, and a mid-night visit to the maze/boss rooms does not stack it.
- Double Time uses the existing clock sync; no new packet types. Network protocol stays proto 8.
- `modver` is bumped to **0.10.0**: both players must update, a 0.9.0 peer is rejected at the handshake with a clear message.
- Game version: clean **v2.2.4** only.

### Testing

- Static verification `VERIFY OK full`; hook audit on clean 2.2.4: 50 find/replace operations, 0 missing.
- Live pair tests (two instances, localhost, bot flags), 0 `Code Error` in every log:
  - shared power: both power bars matched while both doors were closed (68.18 ↔ 68.19), host paid the partner's drain;
  - team life: client death sent `teamfail`, host was force-killed by a jumpscare, both reached GameOver;
  - chaos: forced high AI, the chaos gate let a jumpscare through without an attack token;
  - nightmare: night 5 control AI 6/6, with Nightmare AI 8/8 on both host and client (exactly +2);
  - double time: host clock advanced 62.92 → 72.92 in 5 s (2.0/s) and the client tracked it within ~2 units, 0 errors;
  - reconnect mid-night with modes on: AI stays at the boosted value instead of +4.
  - HUD badge: in the Office with DT+NM the bottom-centre badge shows "DT+NM" without covering the Power/Temperature bars, 0 errors.
- Not tested: a live human two-player session over the internet.

### Files and installer

- Base: clean v2.2.4 `data.win` `fe7ec56f1efe…` (SHA-256, 31,994,768 bytes).
- Built targets: Standard `bb6dd7f9216ea889017dc5eed9750aa3c3d32c2ec78d148db04c6090e99b8a9c`, Unlock All `1c3246917abba04bc388c4316ffc07829d591a5c4e8f145aa12a58feb21e1dbe`.
- xdelta patches: `p_clean224_std.xdelta` `94154356…`, `p_clean224_unlock.xdelta` `5a9ff471…`, both round-trip verified.
- `Freakbear3Coop-0.10.0-Setup.exe` SHA-256 `49783bcff413f0a09c5c5cf4d168bc66b6ddcd6926875b2bc641b70a91006e83`.
- Legacy zip `FB3-Coop-0.10.0.zip` SHA-256 `f79bdfcd687ac5ec554c94aab4d75f47a8a69779e9c301f3992877ae87846a6e`.
- The installer validates the game folder and base `data.win` by SHA-256, keeps the original as `data.win.coop-original`, applies the patch to a staged copy, verifies the result hash, and restores the original on uninstall (Inno Setup 6).
- Supported bases: clean v2.2.4 and an already installed co-op build with `data.win.coop-original` (reinstall / Standard ↔ Unlock All switch).
- No original game files are distributed: only xdelta patches, the official xdelta3 tool, launchers, docs and co-op character art.

### Installation

1. Update the game to v2.2.4 and download `Freakbear3Coop-0.10.0-Setup.exe` from this release (both players).
2. Close the game and run the installer; choose Standard or Unlock All (same variant on both PCs).
3. Select the game folder (the one with `Frickbears3.exe` and `data.win`).
4. Launch via `Host.bat` / `Join.bat` or the in-game Co-op menu (F8).

---

# Freakbear 3 Co-op — 0.10.0 (Русский)

Неофициальная кооперативная модификация для Freakbear 3. (Five Nights at Frickbear's 3 + Four Layers Down v2.2.4)

> Заметки к релизу 0.10.0. Оба способа установки и их SHA-256 указаны ниже.

### Режимы кооператива

В `Co-op Settings` появилась строка **Mode preset** и шесть переключателей. Выбирает хост; клиент видит значения хоста и не может менять строки 0–12 (маска, режим разработчика и персонаж остаются локальными).

| Режим | Что делает |
| --- | --- |
| **Shared Power** | Одна шкала энергии на два офиса. Хост платит примерный расход за двери и камеры напарника; клиент зеркалит шкалу хоста. |
| **Team Life** | Первая смерть завершает ночь для обоих. Наблюдатель, ревайв и помощь силой отключены; пакет `teamfail` заставляет напарника умереть. |
| **Hardcore** | Нет кооп-помощи: G (сила), L (приманка), кнопки H, M (метка), V (ревайв), подарок силы зрителю и совместная дверь отключены. |
| **Chaos** | Общий токен атаки аниматроников отключён: один и тот же аниматроник может угрожать обоим офисам. |
| **Double Time** | Часы ночи идут x2. Хост удваивает собственный шаг игровых часов, клиент следует за хостом по существующим пакетам `clock`. |
| **Nightmare** | +2 AI всем уже активным аниматроникам, один раз за ночь, на обеих сторонах. |

Пресеты: **Classic** (всё выключено), **Hardcore** (Team Life + Hardcore), **Chaos** (Chaos + Nightmare), **Speedrun** (Double Time), **Custom** (любая ручная комбинация). Активный режим показывается бейджем внизу по центру кооп-оверлея.

### Синхронизация и совместимость

- Пакет `cfg` передаёт все шесть флагов и пресет; главный — хост.
- Ночной payload теперь помечает, что AI-уровни уже включают буст Nightmare. Поэтому реконнект посреди ночи не применяет его второй раз, а заход в лабиринт/босса и возврат в офис не накапливает +2.
- Double Time использует существующую синхронизацию часов; новых типов пакетов нет. Сетевой протокол остаётся proto 8.
- `modver` поднят до **0.10.0**: оба игрока должны обновиться, пир 0.9.0 отклоняется на рукопожатии с понятным сообщением.
- Версия игры: только чистая **v2.2.4**.

### Проверки

- Статическая проверка `VERIFY OK full`; аудит хуков на чистой 2.2.4: 50 операций поиска/замены, 0 пропусков.
- Живые парные тесты (два экземпляра, localhost, флаги ботов), 0 `Code Error` во всех логах:
  - shared power: шкалы совпали при закрытых дверях у обоих (68.18 ↔ 68.19), хост платил расход напарника;
  - team life: смерть клиента отправила `teamfail`, хост погиб от принудительного скримера, оба попали в GameOver;
  - chaos: при принудительно высоком AI скример прошёл без токена атаки;
  - nightmare: контроль на ночи 5 — AI 6/6, с Nightmare — AI 8/8 у хоста и клиента (ровно +2);
  - double time: часы хоста прошли 62.92 → 72.92 за 5 с (2.0/с), клиент держался в пределах ~2 единиц, 0 ошибок;
  - реконнект посреди ночи с включёнными режимами: AI остаётся с одним бустом, а не +4.
  - бейдж HUD: в офисе с DT+NM внизу по центру виден «DT+NM», шкалы Power/Temperature не перекрыты, 0 ошибок.
- Не проверено: живая сессия двух людей через интернет.

### Файлы и установщик

- База: чистая v2.2.4 `data.win` `fe7ec56f1efe…` (SHA-256, 31 994 768 байт).
- Собранные цели: Standard `bb6dd7f9216ea889017dc5eed9750aa3c3d32c2ec78d148db04c6090e99b8a9c`, Unlock All `1c3246917abba04bc388c4316ffc07829d591a5c4e8f145aa12a58feb21e1dbe`.
- xdelta-патчи: `p_clean224_std.xdelta` `94154356…`, `p_clean224_unlock.xdelta` `5a9ff471…`, оба проверены обратным применением.
- `Freakbear3Coop-0.10.0-Setup.exe` SHA-256 `49783bcff413f0a09c5c5cf4d168bc66b6ddcd6926875b2bc641b70a91006e83`.
- Старый zip `FB3-Coop-0.10.0.zip` SHA-256 `f79bdfcd687ac5ec554c94aab4d75f47a8a69779e9c301f3992877ae87846a6e`.
- Установщик проверяет папку игры и базу `data.win` по SHA-256, сохраняет оригинал как `data.win.coop-original`, применяет патч к копии, проверяет хеш результата и возвращает оригинал при удалении (Inno Setup 6).
- Поддерживаемые базы: чистая v2.2.4 и уже установленный кооп-билд с `data.win.coop-original` (переустановка / смена Standard ↔ Unlock All).
- Оригинальные файлы игры не распространяются: только xdelta-патчи, официальный xdelta3, лаунчеры, документы и арт кооп-персонажей.

### Установка

1. Обновите игру до v2.2.4 и скачайте `Freakbear3Coop-0.10.0-Setup.exe` из этого релиза (оба игрока).
2. Закройте игру и запустите установщик; выберите Standard или Unlock All (одинаковый вариант на обоих ПК).
3. Укажите папку игры (ту, где лежат `Frickbears3.exe` и `data.win`).
4. Запускайте через `Host.bat` / `Join.bat` или внутриигровое меню Co-op (F8).
