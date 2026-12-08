# 🎯 Ref Extra Quests 2.0.0

<p align="center"><b>🏟️ 196 extra quests for Ref, the Arena trader · 📅 Ref dailies & weeklies · 🎛️ everything adjustable live from F12</b></p>

> 😎 **Too easy?** Turn it up.<br>
> 😅 **Too hard?** Turn it down.<br>
> 🎲 **Not varied enough?** Change the mix.
>
> **Your raids, your rules.** Open F12, move a slider, and your Ref quests change in a second, no restart needed. 🚀

| 🎯 196 quests | 🗺️ 10 maps | 📅 Dailies & weeklies | 🎛️ 34 settings | 🌍 16 languages |
|:---:|:---:|:---:|:---:|:---:|

![version](https://img.shields.io/badge/version-2.0.0-blue) ![SPT](https://img.shields.io/badge/SPT-4.1.x-green) ![license](https://img.shields.io/badge/license-MIT-lightgrey)

![Ref quests](https://raw.githubusercontent.com/PraED-lab/RefExtraQuests/main/screenshots/quest.png)

---

## 🆕 What's new in 2.0
- **A full settings menu in F12**: 34 settings in 6 sections, from the number of Ref dailies to the kill distance in each quest.
- **Live settings**: most changes apply in a second, with no game restart. Your Ref dailies and weeklies are rebuilt with the new settings and appear in the Tasks screen.
- **Ref weekly quests**, with their own GP reward.
- **Quest details**: choose who to kill (Scavs, PMCs or both), how many kills, imposed weapon types, kill distance, map zones, found-in-raid deliveries, imposed extracts and more.
- **Up to 4 extra objectives**, with 3 separate sliders: the 196 quests, Ref dailies (live) and Ref weeklies (live): survive and extract, Scav kills, PMC kills, any enemy kills.
- **Reset button** to restart all of Ref's quests from zero.
- **F12 menu in 16 languages**, following your game language.

![Ref daily with an imposed kill distance](https://raw.githubusercontent.com/PraED-lab/RefExtraQuests/main/screenshots/ref-daily-distance.png)
*A Ref daily built with "Distance chance" at 100 %: the kill distance is imposed.*

![Extra objective on a quest](https://raw.githubusercontent.com/PraED-lab/RefExtraQuests/main/screenshots/extra-objectives.png)
*"Extra objectives" at 1: the quest gets a "Survive and extract" line under its main objective.*

![Ref daily set to PMC targets](https://raw.githubusercontent.com/PraED-lab/RefExtraQuests/main/screenshots/ref-daily-pmc.png)
*"Kill targets" on PMCs: the Ref daily asks for PMC kills (game in French).*

![Ref pickup daily](https://raw.githubusercontent.com/PraED-lab/RefExtraQuests/main/screenshots/ref-daily-pickup.png)
*A Ref pickup daily: find items in raid and extract (game in French).*

![F12 settings](https://raw.githubusercontent.com/PraED-lab/RefExtraQuests/main/screenshots/f12-settings.png)
*The F12 settings menu.*

---

## ⚔️ The quest line
- **196 quests** for Ref. The first one is available from level 10, with no Ref prerequisite.
- **One quest line per map**: Customs, Woods, Shoreline, Reserve, Lighthouse, Streets of Tarkov, Ground Zero (from level 11), Factory, Labs and Labyrinth. The lines unlock after the first quest, so you pick the order.
- **Unusual objectives**: weapon-type challenges (pistol only, SMG, shotgun, marksman rifle, bolt-action, machine gun, grenades), Rogues, Raiders, night Cultists, and **3-extractions-in-a-row streaks**.
- **Every map has its own rules**: long-range duels on Lighthouse, night fights on Streets, shotgun brawls on Factory, PMC + Scav mixes, survival runs with extra kills.
- **Weapon contracts**: get kills with a specific weapon (AKM, M4A1, Mosin, AK-74, SKS, MP5, SV-98, Saiga-12K), then hand one over to Ref.
- **Supply runs**: bring Ref items found in raid (snacks, batteries and lamps, hunting supplies, cleaning products).
- **Scouting runs**: reach a precise spot on the map, then extract (Sanitar's workshop on Labs, the prototype weapon lab in the Labyrinth, the Shestyorochka shop on Streets, the underground bunker on Reserve).
- **50 "Delivery" quests**: hand weapons over to Ref, from pistols to the AXMC (roubles + GP, any attachments allowed).

  ![Delivery quest](https://raw.githubusercontent.com/PraED-lab/RefExtraQuests/main/screenshots/delivery.png)

- **34 "Ref's Contracts"** with new kinds of objectives, in 6 chains from easiest to hardest:
  - 📦 **Collection**: items found in raid (bar, VIP buffet, infirmary, dogtags, electronics, Lab loot)
  - 🚪 **Exits**: extract through a specific exit (paid cars, Factory gate, Klimov Street flare, Reserve cliff)
  - 👔 **Dress code**: kills while wearing a Scav outfit, an ushanka, a cowboy hat, Tagilla's mask, Killa's helmet
  - 💀 **Boss guards**: Reshala, Shturman, Sanitar, Glukhar, Kaban, Kollontay
  - 📈 **Skills and loyalty**: Vitality, Stress Resistance, Attention, Search, Health, Ref loyalty 3
  - 🎯 **Full contracts**: kills + items + a specific exit in one quest
- **"Legend of Ref"** has extra objectives: headshots, long range, night kills and any boss.
- **Original chain**: Scav, BEAR, USEC and PMC hunts, extractions.
- **Rewards**: XP, roubles, dollars or euros, GP coins and Ref reputation, scaled to the quest level (up to 100 GP and 150,000 roubles per quest by default, more for "Legend of Ref"). The hardest quests give a **Lega Medal**, and **Arena crates** are kept for the end of each quest line and the hardest quests. The end of some chains also gives a **TerraGroup Labs access keycard**.
- **Quest pictures** taken from the game: weapon pictures for deliveries, map pictures for the others.

---

## 📅 Ref daily and weekly quests
- By default, **2 Ref dailies every day** and **1 Ref weekly every week**, so you keep earning GP once the quest line is done.
- Random objectives built by SPT (kills, deliveries, extractions, items to find), **no boss kills** by default.
- GP on every daily and weekly. Daily roubles are half of a normal daily.
- They only appear once Ref is unlocked (and from the minimum level you set).
- Their texts come from the game, so they work in every language.

---

## ⚙️ Settings (F12)
Press **F12** in game and open **RefExtraQuests Settings** (shown in your game language, English names below). Every setting is saved on its own into `SPT_Runtime/user/mods/RefExtraQuests/config.json`.

- **"applied live"**: the change applies about a second after you let go of the slider. Your current Ref dailies and weeklies are replaced by new ones built with the new settings.
- **"applied on the next game start"**: the change is saved now and used the next time you start the game.

### 📅 1. Ref dailies and weeklies *(live)*
| Setting | Default | What it does |
|---|---|---|
| Dailies per day | 2 | Number of Ref dailies (0 to 10, 0 = none) |
| Weeklies per week | 1 | Number of Ref weeklies (0 to 5, 0 = none) |
| GP per daily | 20 | Base GP of a Ref daily (SPT lowers it a bit with difficulty) |
| GP per weekly | 60 | Base GP of a Ref weekly |
| Allow bosses | Off | Allow boss kills in Ref dailies and weeklies |
| Minimum player level | 1 | Level needed before Ref dailies and weeklies show up |
| Free replacements | 0 | Ref dailies/weeklies you can replace for free |

### 💰 2. Rewards *(next game start)*
| Setting | Default | What it does |
|---|---|---|
| GP multiplier | 1 | Multiplies GP coin rewards (0 to 10) |
| Roubles multiplier | 1 | Multiplies rouble rewards |
| Dollars/euros multiplier | 1 | Multiplies dollar and euro rewards |
| XP multiplier | 1 | Multiplies experience rewards |
| Ref standing multiplier | 1 | Multiplies Ref reputation rewards |
| Arena crates | On | Keep the Arena crates in quest rewards |

These apply to the 196 quests and to the Ref dailies and weeklies.

### 🎯 3. Objectives *(next game start)*
| Setting | Default | What it does |
|---|---|---|
| Headshot objectives | On | Off = headshot kills accept any body part |
| Objective amount multiplier | 1 | Multiplies the kills and items asked by the 196 quests (0.1 to 5) |
| Extra objectives (196 quests) | 0 | Adds 0 to 4 objectives to the 196 quests, see below |

➕ **Extra objectives** (no weapon, body part or distance rule). Each level adds one more:

| Quest type | +1 | +2 | +3 | +4 |
|---|---|---|---|---|
| ☠️ Kill quests | Survive and extract | 2 PMC kills | 3 Scav kills | 5 kills of any enemy |
| 📦 Delivery / collection | 3 Scav kills | Survive and extract | 2 PMC kills | 5 kills of any enemy |
| 🚪 Extraction quests | 2 PMC kills | 3 Scav kills | 5 kills of any enemy | — |
| 🔍 Exploration (reach a spot) | 3 Scav kills | Survive and extract | 2 PMC kills | 5 kills of any enemy |

- When the quest has a location, the extra objectives must be done there; otherwise on any location.
- Extraction quests already ask you to extract, so they get 3 extras at most.
- Quests that already mix kills and an extraction, and skill or loyalty quests, are left as they are.
- Each extra objective has its own line under the quest, translated in all 16 languages. Changing the setting keeps your progress on the other objectives.
- 🎚️ **Three separate sliders**: one for the 196 quests (section 3), one for Ref dailies and one for Ref weeklies (section 5). Each one is set on its own.
- ⚡ **Dailies and weeklies change live**: move their slider and they are rebuilt with their extra objectives within a second.
- 🔄 **The 196 quests need a game restart, on purpose.** The game loads them once at launch; changing quests you already accepted in the middle of a session would mess up their progress.

### 🎲 4. Daily and weekly quest types *(live)*
The share of each quest type in Ref dailies and weeklies (0 to 5, 0 = never). For example 3 / 1 / 1 / 0 gives mostly kill quests and no pickup quests.

| Setting | Default | Quest type |
|---|---|---|
| Elimination weight | 1 | Kill quests |
| Delivery weight | 1 | Hand items over to Ref |
| Exploration weight | 1 | Extraction quests |
| Pickup weight | 1 | Find items in raid |

### 🔍 5. Ref daily and weekly details *(live)*
**-1 means "keep SPT's own value".** Leave everything at -1 and nothing changes.

| Setting | Default | What it does |
|---|---|---|
| Kill targets | Both | Who to kill in elimination quests: Both, Scavs or PMCs |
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
| Extra objectives (dailies) | 0 | Adds 0 to 4 objectives to Ref dailies (same list as below) |
| Extra objectives (weeklies) | 0 | Adds 0 to 4 objectives to Ref weeklies (same list as below) |

> 💡 The "chance" settings are dice rolls: at 50 %, about half of the quests get the rule. **Set a chance to 100 to get the rule on every quest.** The distance limits only matter when a distance is imposed, so raise "Distance chance" too.

### 🧰 6. Maintenance *(live)*
| Setting | What it does |
|---|---|
| Reset Ref quests | Restarts all 196 quests from zero and replaces the current Ref dailies and weeklies. **Quest progress is lost**, rewards already received are kept. The box unticks itself once done. |

---

## ⚡ Performance
- **Server**: the settings file is only read again when it changes. Nothing runs between requests.
- **Game**: the F12 plugin does nothing while you play. It only works for a moment when you change a setting, and writes the file once when you let go of the slider.
- **In raid**: no effect, the mod adds nothing that runs during a raid.

---

## 🌍 Languages
English, Français, Русский, Deutsch, Español (ES + LATAM), 中文, 日本語, 한국어, Polski, Português, Čeština, Türkçe, Italiano, Magyar, Română, Slovenčina.

The mod uses your SPT language automatically, with English as the fallback. **The F12 menu is translated too** 🎛️: section names, setting names and descriptions follow your game language (a language change shows up within a couple of seconds, next time you open F12).

> Translations are machine-style and may contain mistakes. Spotted one? Open an issue, corrections are welcome.

---

## 📦 Compatibility
- SPT 4.1.x
- Arena crates are base-game items. The BoxesAtRef mod is compatible and sells them at Ref.
- Tested on a **fresh profile** and on an existing one.

---

## 🔧 Installation
Copy both folders into your SPT folder (they merge with the existing ones):

```
SPT_Runtime/user/mods/RefExtraQuests/       <- server mod (quests)
BepInEx/plugins/RefExtraQuestsConfig.dll    <- F12 settings
```

The F12 plugin is strongly recommended: it gives you the settings menu, the live refresh, and it writes the text of the extra objectives on Ref dailies and weeklies. Without it, the mod still works with the settings from `config.json`.

**Updating from 1.x:** replace the `RefExtraQuests` folder and add the plugin. Quest IDs are unchanged, so your progress is kept.

**Uninstalling:** don't remove the mod from a profile that has Ref quests in progress or finished (see below).

---

## ⚠️ Before you play
Back up your profile first (`SPT/user/profiles/<your_id>.json`). Once a quest is accepted it is written into the profile, so do not remove the mod afterwards.

## 🛡️ Disclaimer
This mod is standalone and made by one person. It is tested, but I am not responsible for crashes, conflicts with other mods or lost progress. Always keep a backup of your profile.

---

## 📝 Changelog
### 2.0.0
- New: F12 settings menu (34 settings in 6 sections), most of them applied live without restarting the game.
- New: Ref weekly quests, with their own GP reward.
- New: quest details for Ref dailies and weeklies: kill targets, kill amount, weapon types, kill distance, map zones, found-in-raid deliveries, item amounts, imposed extracts.
- New: quest type weights, minimum player level, free replacements.
- New: reward multipliers (GP, roubles, dollars/euros, XP, standing), Arena crates on/off, headshot objectives on/off, objective amount multiplier.
- New: up to 4 extra objectives, with 3 separate sliders: the 196 quests, Ref dailies (live) and Ref weeklies (live) (survive and extract, Scav kills, PMC kills, any enemy kills), translated in 16 languages.
- New: reset button for all Ref quests.
- New: the F12 menu is translated in all 16 languages and follows the game language.
- Big thanks to **MyCaeL**: asking to limit Ref dailies is what inspired this whole update!

### 1.12.1
- 12 quests replaced (same IDs): 4 supply runs (items found in raid), 4 weapon contracts (SKS, MP5, SV-98, Saiga-12K) and 4 scouting runs (reach a precise spot, then extract).
- Rewards lowered: GP about halved (21,645 → 10,020 in total, max 100 per quest) and roubles capped at 150,000 per quest (14.7M → 9.8M in total).
- Repetitive quests reworked: each map now has its own rules (weapon types, long range, night, PMC + Scav mixes, extra kills on survival quests).
- New weapon contracts: kills with an AKM, M4A1, Mosin or AK-74, then hand the weapon over to Ref.
- Fewer mandatory headshots (head or chest, long range or pistol instead), only 4 headshot quests left.
- Big kill counts lowered (e.g. 40 Scavs → 15 Scavs + 3 PMCs).
- Arena crates now only on the end of each quest line and the hardest quests (155 crates removed).
- Thanks to **BinkoBunko**, **Damion** and **seb** for the feedback!
- Note: progress on a modified objective may restart from zero.

### 1.10.3
- New: 2 Ref daily quests every day (about 9 to 25 GP each, half roubles, no boss kills). They only appear once Ref is unlocked.
- Balance: rewards of the 50 "Delivery" quests halved (XP, roubles, GP).
- Thanks to **BinkoBunko** for the feedback on the rewards!

### 1.9.0
- 34 new "Ref's Contracts" (196 quests in total) with new objectives: items found in raid, specific exits, dress code, boss guards, skills and loyalty, full contracts. Each chain goes from the easiest to the hardest quest.
- The hardest quests give a Lega Medal, 50% more roubles and GP, and an Epic crate.

### 1.8.0
- 27 new "Delivery" quests (50 in total) in 3 new chains: sidearms & SMGs, assault rifles, precision & heavy weapons.
- Crates, GP and roubles, Labs access keycard at the end of each new chain.
- Quest pictures from the game instead of one single picture.

### 1.7.1
- All new quest texts translated into the 15 other languages.

### 1.7.0
- 15 new quests: weapon challenges, Rogues / Raiders / Cultists, 3-extractions-in-a-row streaks.
- Ground Zero quests now form their own chain from level 11.
- "Legend of Ref": extra objectives (headshots, long range, night, any boss).
- 23 "Delivery" quests (roubles + GP).
- Rewards: Lega Medal on the hardest quests, Arena crates on the others.

### 1.6.x
- New quest chains for Ground Zero, Factory, Labs and Labyrinth.

### 1.5.3 / 1.5.2
- GP rewards halved (rounded to tens).
- Map-name fix (case-sensitive IDs): Ground Zero, Woods, Shoreline, Interchange, Lighthouse, Reserve and Streets quests now progress correctly.

### 1.5.0
- Quest texts translated into 15 more languages, all in one package.

### 1.4.0
- 44 new quests (Customs, Woods, Shoreline, Reserve, Lighthouse, Streets of Tarkov, special orders).
- First quest now available from level 10.
- Rouble rewards on the original quests halved.

---

## 🐞 Feedback
Found a bug or a translation mistake? Open an issue on GitHub.

## 📄 License
MIT
