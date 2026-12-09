# 🎯 Ref Extra Quests 2.0.1

<p align="center"><b>🏟️ 196 extra quests for Ref, the Arena trader · 📅 Ref dailies & weeklies · 🎛️ everything adjustable live from F12</b></p>

😎 **Too easy?** Turn it up. 😅 **Too hard?** Turn it down. 🎲 **Not varied enough?** Change the mix.

**Your raids, your rules.** Open F12, move a slider, and your Ref quests change in a second, no restart needed. 🚀

| 🎯 196 quests | 🗺️ 10 maps | 📅 Dailies & weeklies | 🎛️ 34 settings | 🌍 16 languages |
|:---:|:---:|:---:|:---:|:---:|

![version](https://img.shields.io/badge/version-2.0.1-blue) ![SPT](https://img.shields.io/badge/SPT-4.1.x-green) ![license](https://img.shields.io/badge/license-MIT-lightgrey)

---

## 🆕 What's new in 2.0
- 🎛️ **F12 settings menu**: 34 settings in 6 sections, in 16 languages.
- ⚡ **Live**: Ref dailies and weeklies are rebuilt a second after you change a setting. No restart.
- 📅 **Ref weekly quests**, with their own GP reward.
- 🔍 **Quest details**: who to kill (Scavs, PMCs or both), how many, weapon types, kill distance, map zones, found-in-raid deliveries, imposed extracts, item amounts.
- ➕ **Up to 4 extra objectives**, with 3 separate sliders: the 196 quests, Ref dailies and Ref weeklies.
- 📦 **Ref pickup quests** (find items in raid) now work, with their texts in every language.
- 🧰 **Reset button** to restart all of Ref's quests.

---

## 📸 Screenshots

**⚙️ F12 settings**

![F12 settings](https://raw.githubusercontent.com/PraED-lab/RefExtraQuests/main/screenshots/f12-settings.png)

**🎯 Imposed kill distance**

![Imposed kill distance](https://raw.githubusercontent.com/PraED-lab/RefExtraQuests/main/screenshots/ref-daily-distance.png)

**➕ Extra objective**

![Extra objective](https://raw.githubusercontent.com/PraED-lab/RefExtraQuests/main/screenshots/extra-objectives.png)

---

## 🔧 Installation
1. **Back up your profile** (`SPT/user/profiles/<your_id>.json`).
2. Copy both folders from the archive into your SPT folder (they merge with the existing ones):

```
SPT_Runtime/user/mods/RefExtraQuests/       <- server mod (quests)
BepInEx/plugins/RefExtraQuestsConfig.dll    <- F12 settings
```

3. Start the game, press **F12** and open **RefExtraQuests Settings**.

- 💡 The F12 plugin is **strongly recommended**: it gives you the menu, the live refresh, and it writes the text of the extra objectives on Ref dailies and weeklies. Without it, the mod still works with the settings from `config.json` (you can edit that file by hand).
- 🔄 **Updating from 1.x**: replace the `RefExtraQuests` folder and add the plugin. Quest IDs are unchanged, your progress is kept.
- 🔄 **Updating from 2.0.0**: the plugin changed its internal ID, so the F12 menu may show the default values once. Set your settings again.
- ⚠️ **Uninstalling**: don't remove the mod from a profile that has Ref quests in progress or finished. Once a quest is accepted it is written into the profile.

---

## ⚔️ The quest line
- **196 quests** for Ref. The first one is available from **level 10**, with no Ref prerequisite.
- **One quest line per map**: Customs, Woods, Shoreline, Reserve, Lighthouse, Streets of Tarkov, Ground Zero (from level 11), Factory, Labs and Labyrinth. The lines unlock after the first quest, so you pick the order.
- **Every map has its own rules**: long-range duels on Lighthouse, night fights on Streets, shotgun brawls on Factory, PMC + Scav mixes, survival runs with extra kills.
- **Unusual objectives**: weapon-type challenges (pistol only, SMG, shotgun, marksman rifle, bolt-action, machine gun, grenades), Rogues, Raiders, night Cultists, and **3-extractions-in-a-row streaks**.
- **Weapon contracts**: get kills with a specific weapon (AKM, M4A1, Mosin, AK-74, SKS, MP5, SV-98, Saiga-12K), then hand one over to Ref.
- **Supply runs**: bring Ref items found in raid (snacks, batteries and lamps, hunting supplies, cleaning products).
- **Scouting runs**: reach a precise spot on the map, then extract (Sanitar's workshop on Labs, the prototype weapon lab in the Labyrinth, the Shestyorochka shop on Streets, the underground bunker on Reserve).
- **50 "Delivery" quests**: hand weapons over to Ref, from pistols to the AXMC (roubles + GP, any attachments allowed).
- **34 "Ref's Contracts"**, in 6 chains from easiest to hardest:
  - 📦 **Collection**: items found in raid (bar, VIP buffet, infirmary, dogtags, electronics, Lab loot)
  - 🚪 **Exits**: extract through a specific exit (paid cars, Factory gate, Klimov Street flare, Reserve cliff)
  - 👔 **Dress code**: kills while wearing a Scav outfit, an ushanka, a cowboy hat, Tagilla's mask, Killa's helmet
  - 💀 **Boss guards**: Reshala, Shturman, Sanitar, Glukhar, Kaban, Kollontay
  - 📈 **Skills and loyalty**: Vitality, Stress Resistance, Attention, Search, Health, Ref loyalty 3
  - 🎯 **Full contracts**: kills + items + a specific exit in one quest
- **"Legend of Ref"**: extra objectives (headshots, long range, night kills, any boss).
- **Original chain**: Scav, BEAR, USEC and PMC hunts, extractions.
- 🎁 **Rewards**: XP, roubles, dollars or euros, GP coins and Ref reputation, scaled to the quest level (up to 100 GP and 150,000 roubles per quest by default, more for "Legend of Ref"). The hardest quests give a **Lega Medal**, **Arena crates** reward the end of each quest line and the hardest quests, and some chains end with a **TerraGroup Labs access keycard**.
- 🖼️ **Quest pictures** from the game: weapon pictures for deliveries, map pictures for the others.

---

## 📅 Ref dailies and weeklies
- By default, **2 Ref dailies every day** and **1 Ref weekly every week**, so you keep earning GP once the quest line is done.
- 4 quest types: ☠️ kills, 📦 deliveries, 🚪 extractions and 🔍 items to find. **No boss kills** by default.
- GP on every daily and weekly. Daily roubles are half of a normal daily.
- They appear **once Ref is unlocked**, and from the minimum level you set.
- Their texts come from the game, so they work in every language.

---

## ⚙️ Settings (F12)
Press **F12** in game and open **RefExtraQuests Settings**. The menu follows your game language (English names below). Every change is saved into `SPT_Runtime/user/mods/RefExtraQuests/config.json`.

| Tag | Meaning |
|---|---|
| ⚡ **live** | Applied about a second after you let go of the slider: your current Ref dailies and weeklies are replaced by new ones. |
| 🔄 **next start** | Saved now, used the next time you start the game. |

### 📅 1. Ref dailies and weeklies ⚡ live
| Setting | Default | What it does |
|---|---|---|
| Dailies per day | 2 | Number of Ref dailies (0 to 10, 0 = none) |
| Weeklies per week | 1 | Number of Ref weeklies (0 to 5, 0 = none) |
| GP per daily | 20 | Base GP of a Ref daily (SPT lowers it a bit with difficulty) |
| GP per weekly | 60 | Base GP of a Ref weekly |
| Allow bosses | Off | Allow boss kills in Ref dailies and weeklies |
| Minimum player level | 1 | Level needed before Ref dailies and weeklies show up |
| Free replacements | 0 | Ref dailies/weeklies you can replace for free |

### 💰 2. Rewards 🔄 next start
- **196 quests**: all six settings, on the next game start.
- **Ref dailies and weeklies**: the GP, roubles, XP and standing multipliers apply too, and those are **live** (dailies and weeklies are rebuilt right away).

| Setting | Default | What it does |
|---|---|---|
| GP multiplier | 1 | Multiplies GP coin rewards (0 to 10) |
| Roubles multiplier | 1 | Multiplies rouble rewards |
| Dollars/euros multiplier | 1 | Multiplies dollar and euro rewards |
| XP multiplier | 1 | Multiplies experience rewards |
| Ref standing multiplier | 1 | Multiplies Ref reputation rewards |
| Arena crates | On | Keep the Arena crates in quest rewards |

### 🎯 3. Objectives (196 quests) 🔄 next start
| Setting | Default | What it does |
|---|---|---|
| Headshot objectives | On | Off = headshot kills accept any body part |
| Objective amount multiplier | 1 | Multiplies the kills and items asked (0.1 to 5) |
| Extra objectives (196 quests) | 0 | Adds 0 to 4 objectives, see "Extra objectives" below |

### 🎲 4. Daily and weekly quest types ⚡ live
The share of each type (0 to 5, 0 = never). Example: 3 / 1 / 1 / 0 gives mostly kill quests and no pickup quests. Put one type at 5 and the others at 0 to get only that type.

| Setting | Default | Quest type |
|---|---|---|
| Elimination weight | 1 | ☠️ Kill quests |
| Delivery weight | 1 | 📦 Hand items over to Ref |
| Exploration weight | 1 | 🚪 Extraction quests |
| Pickup weight | 1 | 🔍 Find items in raid |

### 🔍 5. Ref daily and weekly details ⚡ live
**-1 = keep SPT's own value.** Leave everything at -1 and nothing changes.

| Setting | Default | What it does |
|---|---|---|
| Kill targets | Both | Who to kill: Both, Scavs or PMCs (works at every level) |
| Kill amount multiplier | 1 | Multiplies the number of kills asked (0.1 to 5) |
| Weapon type chance (%) | -1 | Chance that a weapon type is imposed |
| Distance chance (%) | -1 | Chance that a kill distance is imposed |
| Minimum distance (m) | -1 | Shortest imposed kill distance |
| Maximum distance (m) | -1 | Longest imposed kill distance |
| Map zone chance (%) | -1 | Chance that kills must happen in a precise map zone |
| Deliveries found in raid | On | Delivered items must be found in raid |
| Delivery amount multiplier | 1 | Multiplies the number of items asked |
| Specific extract chance (%) | -1 | Chance that exploration quests impose an extract |
| Pickup amount multiplier | 1 | Multiplies the number of items to find |
| Extra objectives (dailies) | 0 | Adds 0 to 4 objectives to Ref dailies |
| Extra objectives (weeklies) | 0 | Adds 0 to 4 objectives to Ref weeklies |

> 💡 "Chance" settings are dice rolls: at 50 %, about half of the quests get the rule. **Set 100 to get it on every quest.** Distance limits only matter when a distance is imposed, so raise "Distance chance" too.

### 🧰 6. Maintenance ⚡ live
| Setting | What it does |
|---|---|
| Reset Ref quests | Restarts all 196 quests from zero and replaces the current Ref dailies and weeklies. **Quest progress is lost**, rewards already received are kept. The box unticks itself. |

### ➕ Extra objectives
No weapon, body part or distance rule. Each level adds one more line under the quest:

| Quest type | +1 | +2 | +3 | +4 |
|---|---|---|---|---|
| ☠️ Kill quests | Survive and extract | 2 PMC kills | 3 Scav kills | 5 kills of any enemy |
| 📦 Delivery / collection / pickup | 3 Scav kills | Survive and extract | 2 PMC kills | 5 kills of any enemy |
| 🚪 Extraction quests | 2 PMC kills | 3 Scav kills | 5 kills of any enemy | — |
| 🔍 Exploration (reach a spot) | 3 Scav kills | Survive and extract | 2 PMC kills | 5 kills of any enemy |

- 🗺️ If the quest has a location, the extra objectives must be done there; otherwise on any location.
- 🎚️ **3 separate sliders**: 196 quests (section 3), dailies and weeklies (section 5).
- ⚡ Dailies and weeklies get them **live**.
- 🔄 The 196 quests need a **game restart, on purpose**: the game loads them once at launch, and changing accepted quests mid-session would mess up their progress.
- 🚫 Quests that already mix kills and an extraction, and skill or loyalty quests, are left as they are.
- 🌍 Every extra line is translated in all 16 languages. Changing the setting keeps your progress on the other objectives.

---

## 🎮 Ready-made setups
| Style | What to set |
|---|---|
| 🧘 **Chill** | Dailies per day 1, Kill amount multiplier 0.5, Deliveries found in raid Off |
| 🎯 **Sniper** | Elimination weight 5 (others 0), Distance chance 100, Minimum distance 100 |
| 🔫 **PvP hunter** | Kill targets PMCs, Kill amount multiplier 1.5, Extra objectives (dailies) 2 |
| 💀 **Hardcore** | Kill amount multiplier 2, Weapon type chance 100, Map zone chance 100, Extra objectives 4 everywhere, GP multiplier 0.5 |
| 💰 **Grinder** | Dailies per day 5, Weeklies per week 3, Free replacements 3 |

---

## ❓ FAQ
- **My daily didn't change after a setting change?** Dailies are rebuilt when a **live** setting changes. Move a slider in sections 1, 4 or 5 and wait a second. Ref must be unlocked.
- **I set a distance but the quest has none?** Raise **Distance chance** to 100: the limits only apply when a distance is imposed.
- **I don't get the quest type I want?** Types are picked by weight. Put that type at 5 and the others at 0.
- **The extra objectives don't show on the 196 quests?** Restart the game: that slider (section 3) applies on the next start.
- **Extra objective lines are empty on dailies?** Install the F12 plugin: it writes their text.
- **Ref dailies don't show on a new profile?** They only appear once Ref is unlocked.

---

## ⚡ Performance
- **Server**: the settings file is only read again when it changes. Nothing runs between requests.
- **Game**: the F12 plugin does nothing while you play. It works for a moment when you change a setting and writes the file once when you let go of the slider.
- **In raid**: no effect. Extra objectives are normal game objectives, counted by the game itself.

## 🌍 Languages
English, Français, Русский, Deutsch, Español (ES + LATAM), 中文, 日本語, 한국어, Polski, Português, Čeština, Türkçe, Italiano, Magyar, Română, Slovenčina.

The mod and the **F12 menu** follow your game language automatically, with English as the fallback (a language change shows up within a couple of seconds, next time you open F12).

> Translations are machine-style and may contain mistakes. Spotted one? Open an issue, corrections are welcome.

## 📦 Compatibility
- SPT 4.1.x
- Fika: not tested.
- Arena crates are base-game items. The BoxesAtRef mod is compatible and sells them at Ref.
- Tested on a **fresh profile** and on an existing one.

## 🛡️ Disclaimer
This mod is standalone and made by one person. It is tested, but I am not responsible for crashes, conflicts with other mods or lost progress. Always keep a backup of your profile.

---

## 📝 Changelog
### 2.0.1
- Fix: the F12 plugin now uses the same ID as the mod (Forge check). Your F12 settings may show their defaults once: set them again if needed.

### 2.0.0
- New: F12 settings menu (34 settings in 6 sections), most of them applied live without restarting the game.
- New: Ref weekly quests, with their own GP reward.
- New: quest details for Ref dailies and weeklies: kill targets, kill amount, weapon types, kill distance, map zones, found-in-raid deliveries, item amounts, imposed extracts.
- New: quest type weights, minimum player level, free replacements.
- New: reward multipliers (GP, roubles, dollars/euros, XP, standing), Arena crates on/off, headshot objectives on/off, objective amount multiplier.
- New: up to 4 extra objectives with 3 separate sliders (196 quests, Ref dailies live, Ref weeklies live), translated in 16 languages.
- New: reset button for all Ref quests.
- New: the F12 menu is translated in all 16 languages and follows the game language.
- Fix: Ref pickup quests (find items in raid) now work, with their texts in every language.
- Big thanks to **MyCaeL**: asking to limit Ref dailies is what inspired this whole update!

### 1.12.1
- 12 quests replaced (same IDs): 4 supply runs, 4 weapon contracts (SKS, MP5, SV-98, Saiga-12K) and 4 scouting runs.
- Rewards lowered: GP about halved (21,645 → 10,020 in total, max 100 per quest), roubles capped at 150,000 per quest (14.7M → 9.8M in total).
- Repetitive quests reworked: each map has its own rules (weapon types, long range, night, PMC + Scav mixes, extra kills on survival quests).
- New weapon contracts: kills with an AKM, M4A1, Mosin or AK-74, then hand the weapon over to Ref.
- Fewer mandatory headshots, only 4 headshot quests left.
- Big kill counts lowered (e.g. 40 Scavs → 15 Scavs + 3 PMCs).
- Arena crates only on the end of each quest line and the hardest quests (155 crates removed).
- Thanks to **BinkoBunko**, **Damion** and **seb** for the feedback!
- Note: progress on a modified objective may restart from zero.

### 1.10.3
- New: 2 Ref daily quests every day (about 9 to 25 GP each, half roubles, no boss kills), once Ref is unlocked.
- Balance: rewards of the 50 "Delivery" quests halved.
- Thanks to **BinkoBunko** for the feedback on the rewards!

### 1.9.0
- 34 new "Ref's Contracts" (196 quests in total): items found in raid, specific exits, dress code, boss guards, skills and loyalty, full contracts.
- The hardest quests give a Lega Medal, 50% more roubles and GP, and an Epic crate.

### 1.8.0
- 27 new "Delivery" quests (50 in total) in 3 chains: sidearms & SMGs, assault rifles, precision & heavy weapons.
- Crates, GP, roubles and a Labs keycard at the end of each new chain. Quest pictures from the game.

### 1.7.x
- 15 new quests: weapon challenges, Rogues / Raiders / Cultists, 3-extractions-in-a-row streaks.
- Ground Zero chain from level 11, "Legend of Ref" extra objectives, 23 "Delivery" quests.
- Lega Medal on the hardest quests, Arena crates on the others. New texts translated into the 15 other languages.

### 1.6.x and older
- 1.6: chains for Ground Zero, Factory, Labs and Labyrinth.
- 1.5.2 / 1.5.3: GP halved; map-name fix so all map quests progress correctly.
- 1.5.0: texts in 15 more languages.
- 1.4.0: 44 new quests, first quest from level 10, original rouble rewards halved.

---

## 🐞 Feedback
Found a bug or a translation mistake? Open an issue on GitHub.

## 📄 License
MIT

