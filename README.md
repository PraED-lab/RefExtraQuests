![RefExtraQuests + Arena Quest Rework 3.0.0](https://raw.githubusercontent.com/PraED-lab/RefExtraQuests/main/screenshots/banner.png)

<h1 align="center">RefExtraQuests + Arena Quest Rework</h1>

<p align="center"><b>Make Ref worth playing again.</b><br>
196 extra quests, his 11 Arena quests playable in raid, dailies, weeklies and TarCoins.<br>
Every setting changes live from F12.</p>

![version 3.0.0](https://img.shields.io/badge/version-3.0.0-d9a441?style=for-the-badge) ![SPT 5.0.x](https://img.shields.io/badge/SPT-5.0.x-2ea44f?style=for-the-badge) ![16 languages](https://img.shields.io/badge/languages-16-3b82f6?style=for-the-badge) ![MIT license](https://img.shields.io/badge/license-MIT-6b7280?style=for-the-badge)

<p align="center">
<a href="#whats-new-in-30">What's new</a> ·
<a href="#installation">Installation</a> ·
<a href="#arena-quest-rework">Arena rework</a> ·
<a href="#ref-dailies-and-weeklies">Dailies & weeklies</a> ·
<a href="#tarcoins">TarCoins</a> ·
<a href="#the-196-quests">196 quests</a> ·
<a href="#settings">Settings</a> ·
<a href="#faq">FAQ</a> ·
<a href="#changelog">Changelog</a>
</p>

> [!IMPORTANT]
> **3.0.0 is for SPT 5.0.x only.** Still on SPT 4.1? Stay on version 2.0.1.

---

## What's new in 3.0

| | Before (2.0) | Now (3.0) |
|---|---|---|
| 🚀 **SPT version** | SPT 4.1 | **SPT 5.0**, server mod and F12 plugin |
| 🔁 **Ref's 11 Arena quests** | Impossible, SPT has no Arena | **Playable in raid**, same rewards, new texts in 16 languages |
| 🪙 **TarCoins** | None | **Earned from Ref**, with 3 sliders and a gold coin icon |
| ⚡ **Settings of the 196 quests** | Applied at the next game start | **Live**, no restart |
| 🎚️ **Daily and weekly quest types** | Same sliders for both | **Separate sliders** |
| 📅 **Changing a daily setting** | Also replaced your weeklies | **Only replaces your dailies**, and the other way round |
| 💰 **Reward multipliers** | Also changed dailies and weeklies | **Only the 196 quests** |
| 🔍 **"Find and extract" tasks** | Removed by SPT 5.0 at each server start | **Kept** |
| 🎛️ **F12 menu** | 34 settings | **41 settings** |

---

## Installation

1. **Back up your profile** (`SPT_Runtime/user/profiles/`).
2. Copy both folders from the archive into your SPT folder (they merge with the existing ones):

```
SPT_Runtime/user/mods/RefExtraQuests/       <- server mod (quests)
BepInEx/plugins/RefExtraQuestsConfig.dll    <- F12 settings
```

3. Start the server and the game, press **F12** and open **RefExtraQuests Settings**.

- 💡 The F12 plugin is **strongly recommended**: it gives you the menu, the live refresh and the TarCoins icon, and it writes the text of the extra objectives on Ref dailies and weeklies. Without it, the mod still works with the settings from `config.json` (you can edit that file by hand).
- 🔄 **Updating from 2.x**: replace the `RefExtraQuests` folder and the plugin with the new ones.
- ⚠️ **Uninstalling**: don't remove the mod from a profile that has quests from the mod in progress or finished. Once a quest is accepted, it is written into the profile.

---

## Arena Quest Rework

Ref has 11 base quests that ask you to play Arena. SPT has no Arena, so you could never finish them. **Now you do them in raid.**

![To Great Heights! - Part 1 with its new text and raid objective](https://raw.githubusercontent.com/PraED-lab/RefExtraQuests/main/screenshots/arena-rework.png)

*To Great Heights! - Part 1: a new text from Ref, and 3 PMCs to kill in a single raid.*

- **Same rewards, same order** as the original quests. Only the objectives and the texts change.
- **New texts**: Ref's introductions and completion messages are rewritten for raids, in all 16 languages. Titles and objectives the game had left in English are translated too.
- **No more Arena fail conditions.**
- **Always on.** There is no switch, since the originals can't be done in SPT.
- The sliders of the 196 quests don't change these 11 quests.

<details>
<summary><b>See the 11 quests and their new objectives</b></summary>
<br>

| Quest | New objective |
|---|---|
| Arena Business | Complete Professional Fitness - Part 2, To Great Heights! - Part 6 and Hold the Lead |
| Professional Fitness - Part 1 | Kill 5 PMCs on Factory |
| Professional Fitness - Part 2 | Kill 20 enemies of any kind, on any map |
| To Great Heights! - Part 1 | Kill 3 PMCs in a single raid |
| To Great Heights! - Part 2 | Kill 5 PMCs on Interchange |
| To Great Heights! - Part 3 | Kill 10 PMCs, on any map |
| To Great Heights! - Part 4 | Hand over 1,000,000 roubles, then survive and extract 5 times |
| To Great Heights! - Part 5 | Kill any boss |
| To Great Heights! - Part 6 | Kill 4 PMCs in a single raid, and survive and extract once |
| Hold the Lead | Kill 30 PMCs |
| Against the Conscience - Part 2 | Kill 50 enemies of any kind, on any map |

</details>

---

## Ref dailies and weeklies

**2 dailies every day and 1 weekly every week**, so Ref keeps paying you once his quests are done.

![A Ref daily with its objectives and rewards](https://raw.githubusercontent.com/PraED-lab/RefExtraQuests/main/screenshots/ref-daily.png)

*A Ref daily: find the items in raid, extract with them, and get paid in roubles, GP and TarCoins.*

You'll find them in the **Operational tasks** list of Ref's quests. The timer tells you which is which:

![A daily with 23 hours left and a weekly with 6 days left](https://raw.githubusercontent.com/PraED-lab/RefExtraQuests/main/screenshots/ref-tasks.png)

*Top: a daily, less than 24 hours left. Bottom: a weekly, 6 days left.*

- **4 quest types**: ☠️ kills, 📦 deliveries, 🚪 extractions and 🔍 items to find. No boss kills by default.
- **GP and TarCoins on each of them.** Daily roubles are half of a normal daily.
- They appear once **Ref is unlocked**, and from the minimum level you set.
- **"Find and extract" tasks stay**: SPT 5.0 removed them from Ref each time the server started, the mod keeps them. Tasks that ask for an item that really no longer exists are still cleaned up by SPT.

**Make them your own.** For example, impose a kill distance:

![A Ref daily with an imposed kill distance](https://raw.githubusercontent.com/PraED-lab/RefExtraQuests/main/screenshots/ref-daily-distance.png)

---

## TarCoins

TarCoins are the currency of the SPT 5.0 shop. **With this mod, you earn them by working for Ref.**

| Who pays | Default | Range | Where to change it |
|---|:---:|:---:|---|
| Each Ref **daily** | **50** | 0 to 1000 | Section 1, *TarCoins per daily* |
| Each Ref **weekly** | **200** | 0 to 5000 | Section 1, *TarCoins per weekly* |
| Each of the **196 quests** | **0** | 0 to 1000 | Section 2, *TarCoins per quest* |

![Contract: Streets giving 310 TarCoins](https://raw.githubusercontent.com/PraED-lab/RefExtraQuests/main/screenshots/quest-tarcoins.png)

*One of the 196 quests, with "TarCoins per quest" set to 310.*

- They come **on top of** the other rewards. 0 means none.
- Every quest of the same kind gives the same amount, easy or hard. The reward multipliers don't change it.
- **Gold coin icon**: the blurry white logo is replaced by a picture taken from the game's own shop. This applies to TarCoins rewards from every trader.

---

## The 196 quests

The first quest opens at **level 10**. After that, each map has its own quest line, and you pick the order.

| | |
|---|---|
| 🗺️ **10 maps** | Customs, Woods, Shoreline, Reserve, Lighthouse, Streets, Ground Zero, Factory, Labs and Labyrinth, each with its own rules |
| 🔫 **Combat** | Weapon challenges, long range, night fights, Rogues, Raiders, Cultists, boss guards, extraction streaks |
| 📦 **50 deliveries** | Hand weapons over to Ref, from pistols to the AXMC |
| 📜 **34 Ref's Contracts** | 6 chains: collection, exits, dress code, boss guards, skills, full contracts |
| 🎁 **Rewards** | XP, money, GP coins and Ref reputation, plus Lega Medals, Arena crates and Labs keycards on the hardest quests and at the end of chains |

<details>
<summary><b>See the whole quest line: maps, weapon contracts, deliveries, contracts, rewards</b></summary>
<br>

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

</details>

**Want more to do in each quest?** Add up to 4 extra objectives with one slider:

![A quest with an extra objective: survive and extract](https://raw.githubusercontent.com/PraED-lab/RefExtraQuests/main/screenshots/extra-objectives.png)

---

## Settings

Press **F12** in game and open **RefExtraQuests Settings**. The menu follows your game language.

**All 41 settings are live.** Let go of the slider, wait a moment, and it's done:

| What you change | What happens |
|---|---|
| A **daily** setting | Only your Ref dailies are replaced by new ones |
| A **weekly** setting | Only your Ref weeklies are replaced by new ones |
| A setting **shared by both** (section 5, bosses, minimum level, free replacements) | Your Ref dailies and weeklies are replaced |
| **Rewards** of the 196 quests | Updated on all of them, accepted or not |
| **Objectives** of the 196 quests | Updated on the quests you haven't accepted yet. Quests in progress keep theirs, and take the new settings the next time you start the game |

> [!TIP]
> A quest open on screen? Click another one and come back to see the new values.

<details>
<summary><b>📸 See the whole F12 menu</b></summary>
<br>

![The whole F12 menu of the mod](https://raw.githubusercontent.com/PraED-lab/RefExtraQuests/main/screenshots/f12-settings.png)

</details>

<details>
<summary><b>📅 1. Ref dailies and weeklies (9 settings)</b></summary>
<br>

| Setting | Default | What it does |
|---|---|---|
| Dailies per day | 2 | Number of Ref dailies (0 to 10, 0 = none) |
| Weeklies per week | 1 | Number of Ref weeklies (0 to 5, 0 = none) |
| GP per daily | 20 | Base GP of a Ref daily (0 to 200, SPT lowers it a bit with difficulty) |
| GP per weekly | 60 | Base GP of a Ref weekly (0 to 500) |
| TarCoins per daily | 50 | TarCoins given by each Ref daily (0 to 1000, 0 = none) |
| TarCoins per weekly | 200 | TarCoins given by each Ref weekly (0 to 5000, 0 = none) |
| Allow bosses | Off | Allow boss kills in Ref dailies and weeklies |
| Minimum player level | 1 | Level needed before Ref dailies and weeklies show up (1 to 79) |
| Free replacements | 0 | Ref dailies/weeklies you can replace for free (0 to 10) |

</details>

<details>
<summary><b>💰 2. Rewards of the 196 quests (7 settings)</b></summary>
<br>

These settings only touch the 196 quests of the mod, not the dailies, the weeklies or Ref's base quests.

| Setting | Default | What it does |
|---|---|---|
| GP multiplier | 1 | Multiplies GP coin rewards (0 to 10) |
| TarCoins per quest | 0 | TarCoins given by each quest of the mod (0 to 1000, 0 = none) |
| Roubles multiplier | 1 | Multiplies rouble rewards (0 to 10) |
| Dollars/euros multiplier | 1 | Multiplies dollar and euro rewards (0 to 10) |
| XP multiplier | 1 | Multiplies experience rewards (0 to 10) |
| Ref standing multiplier | 1 | Multiplies Ref reputation rewards (0 to 10) |
| Arena crates | On | Off = no more Arena crates in the rewards |

</details>

<details>
<summary><b>🎯 3. Objectives of the 196 quests (3 settings)</b></summary>
<br>

| Setting | Default | What it does |
|---|---|---|
| Headshot objectives | On | Off = headshot kills accept any body part |
| Objective amount multiplier | 1 | Multiplies the kills and items asked (0.1 to 5) |
| Extra objectives (196 quests) | 0 | Adds 0 to 4 objectives, see "Extra objectives" below |

</details>

<details>
<summary><b>🎲 4. Daily and weekly quest types (8 settings)</b></summary>
<br>

The share of each type (0 to 5, 0 = never), with **one set for dailies and one for weeklies**. Example: 3 / 1 / 1 / 0 gives mostly kill quests and no pickup quests. Put one type at 5 and the others at 0 to get only that type.

| Setting | Dailies | Weeklies | Quest type |
|---|---|---|---|
| Elimination weight | 1 | 1 | ☠️ Kill quests |
| Delivery weight | 1 | 1 | 📦 Hand items over to Ref |
| Exploration weight | 1 | 1 | 🚪 Extraction quests |
| Pickup weight | 1 | 1 | 🔍 Find items in raid |

</details>

<details>
<summary><b>🔍 5. Ref daily and weekly details (13 settings)</b></summary>
<br>

Shared by dailies and weeklies, except the two extra objective sliders. **-1 = keep SPT's own value.** Leave everything at -1 and nothing changes.

| Setting | Default | What it does |
|---|---|---|
| Kill targets | Both | Who to kill: Both, Scavs or PMCs (works at every level) |
| Kill amount multiplier | 1 | Multiplies the number of kills asked (0.1 to 5) |
| Weapon type chance (%) | -1 | Chance that a weapon type is imposed |
| Distance chance (%) | -1 | Chance that a kill distance is imposed |
| Minimum distance (m) | -1 | Shortest imposed kill distance (up to 300) |
| Maximum distance (m) | -1 | Longest imposed kill distance (up to 300) |
| Map zone chance (%) | -1 | Chance that kills must happen in a precise map zone |
| Deliveries found in raid | On | Delivered items must be found in raid |
| Delivery amount multiplier | 1 | Multiplies the number of items asked (0.1 to 5) |
| Specific extract chance (%) | -1 | Chance that exploration quests impose an extract |
| Pickup amount multiplier | 1 | Multiplies the number of items to find (0.1 to 5) |
| Extra objectives (dailies) | 0 | Adds 0 to 4 objectives to Ref dailies |
| Extra objectives (weeklies) | 0 | Adds 0 to 4 objectives to Ref weeklies |

> 💡 "Chance" settings are dice rolls: at 50 %, about half of the quests get the rule. **Set 100 to get it on every quest.** Distance limits only matter when a distance is imposed, so raise "Distance chance" too.

</details>

<details>
<summary><b>🧰 6. Maintenance (1 setting)</b></summary>
<br>

| Setting | What it does |
|---|---|
| Reset Ref quests | Restarts all 196 quests from zero and replaces the current Ref dailies and weeklies. **Quest progress is lost**, rewards already received are kept. The box unticks itself. |

</details>

<details>
<summary><b>➕ How the extra objectives work</b></summary>
<br>

No weapon, body part or distance rule. Each level adds one more line under the quest:

| Quest type | +1 | +2 | +3 | +4 |
|---|---|---|---|---|
| ☠️ Kill quests | Survive and extract | 2 PMC kills | 3 Scav kills | 5 kills of any enemy |
| 📦 Delivery / collection / pickup | 3 Scav kills | Survive and extract | 2 PMC kills | 5 kills of any enemy |
| 🚪 Extraction quests | 2 PMC kills | 3 Scav kills | 5 kills of any enemy | — |
| 🔍 Exploration (reach a spot) | 3 Scav kills | Survive and extract | 2 PMC kills | 5 kills of any enemy |

- 🗺️ If the quest has a location, the extra objectives must be done there; otherwise on any location.
- 🎚️ **3 separate sliders**: 196 quests (section 3), dailies and weeklies (section 5).
- 🚫 Quests that already mix kills and an extraction, and skill or loyalty quests, are left as they are.
- 🌍 Every extra line is translated in all 16 languages. Changing the setting keeps your progress on the other objectives.

</details>

Your settings are saved in `SPT_Runtime/user/mods/RefExtraQuests/config.json`.

### Ready-made setups

| Style | What to set |
|---|---|
| 🧘 **Chill** | Dailies per day 1, Kill amount multiplier 0.5, Deliveries found in raid Off |
| 🎯 **Sniper** | Elimination weight 5 (others 0), Distance chance 100, Minimum distance 100 |
| 🔫 **PvP hunter** | Kill targets PMCs, Kill amount multiplier 1.5, Extra objectives (dailies) 2 |
| 💀 **Hardcore** | Kill amount multiplier 2, Weapon type chance 100, Map zone chance 100, Extra objectives 4 everywhere, GP multiplier 0.5 |
| 💰 **Grinder** | Dailies per day 5, Weeklies per week 3, Free replacements 3 |

---

## FAQ

<details>
<summary><b>My dailies were replaced when I moved a slider?</b></summary>
<br>

That's how live settings work: a daily setting makes new dailies. Set everything first, then start your tasks.

</details>

<details>
<summary><b>I changed an objective setting but my quest didn't move?</b></summary>
<br>

You have already accepted it, so it keeps its objectives until the next game start. Quests you haven't accepted change right away.

</details>

<details>
<summary><b>The new reward doesn't show?</b></summary>
<br>

Click another quest and come back.

</details>

<details>
<summary><b>I don't see any reward on a daily or weekly?</b></summary>
<br>

Accept it first: the game only shows the rewards of these tasks once they are accepted.

</details>

<details>
<summary><b>I set a distance but the quest has none?</b></summary>
<br>

Raise **Distance chance** to 100: the limits only apply when a distance is imposed.

</details>

<details>
<summary><b>I don't get the quest type I want?</b></summary>
<br>

Types are picked by weight. Put that type at 5 and the others at 0, for dailies or for weeklies.

</details>

<details>
<summary><b>How do I turn the TarCoins off?</b></summary>
<br>

Set the TarCoins sliders to 0.

</details>

<details>
<summary><b>Can I get Ref's original Arena quests back?</b></summary>
<br>

No: they need Arena, which SPT doesn't have.

</details>

<details>
<summary><b>Extra objective lines are empty on dailies?</b></summary>
<br>

Install the F12 plugin: it writes their text.

</details>

<details>
<summary><b>Ref dailies don't show on a new profile?</b></summary>
<br>

They only appear once Ref is unlocked.

</details>

---

## Good to know

### Performance
- **Server**: the settings file is only read again when it changes. Applying a change took about 50 to 70 ms in testing, and memory stayed flat after 200 changes in a row.
- **Game**: the F12 plugin only makes a few tiny checks per frame. The real work happens when you change a setting, and the file is written once when you let go of the slider.
- **In raid**: the mod adds nothing to the raid itself. Its objectives are normal game objectives, counted by the game.
- **Logs**: one line at server start, then only real problems.

### Languages
English, Français, Русский, Deutsch, Español (ES + LATAM), 中文, 日本語, 한국어, Polski, Português, Čeština, Türkçe, Italiano, Magyar, Română, Slovenčina.

The mod and the **F12 menu** follow your game language automatically, with English as the fallback (a language change shows up within a couple of seconds, next time you open F12).

> Translations are machine-style and may contain mistakes. Spotted one? Open an issue, corrections are welcome.

### Compatibility
- **SPT 5.0.x**, tested on 5.0.0 and 5.0.1. For SPT 4.1.x, use version 2.0.1.
- Fika: not tested.
- Mods that change Ref's 11 Arena quests, or his dailies and weeklies, may conflict with this one.
- Tested on a **fresh profile** (developer edition, level 69).

> [!WARNING]
> This mod is standalone and made by one person. It is tested, but I am not responsible for crashes, conflicts with other mods or lost progress. Always keep a backup of your profile.

---

## Changelog

### 3.0.0
- **Now for SPT 5.0.x** (server mod and F12 plugin). SPT 4.1 is no longer supported.
- New: **Arena Quest Rework**. Ref's 11 base quests that needed Arena now have raid objectives, with the same rewards and the same order. Introductions and completion messages rewritten in 16 languages, and the titles and objectives left in English by the game are translated.
- New: **TarCoins** on Ref dailies (50) and weeklies (200), with a slider for each.
- New: **TarCoins per quest** slider for the 196 quests (0 by default).
- New: gold coin icon for TarCoins rewards, instead of the blurry white logo.
- New: the rewards and objectives of the 196 quests change **live**, no restart. Accepted quests keep their objectives until the next game start.
- New: separate quest type weights for dailies and weeklies (8 sliders instead of 4).
- Change: a daily setting only replaces the dailies, a weekly setting only replaces the weeklies.
- Change: the reward multipliers (section 2) only touch the 196 quests, no longer the dailies and weeklies.
- Fix: Ref pickup tasks (find items in raid) are no longer removed when an SPT 5.0 server restarts.
- F12 menu: 41 settings, all translated in 16 languages.

<details>
<summary><b>Older versions</b></summary>
<br>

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

</details>

---

## Feedback
Found a bug or a translation mistake? [Open an issue](https://github.com/PraED-lab/RefExtraQuests/issues).

## License
MIT
