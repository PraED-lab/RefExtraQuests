# 🎯 Ref Extra Quests 1.12.1

**196 extra quests for Ref (the Arena trader) in SPT 4.1.x, plus 2 Ref daily quests every day.** A long, level-gated quest line with unusual objectives, and texts in 16 languages.

![version](https://img.shields.io/badge/version-1.12.1-blue) ![SPT](https://img.shields.io/badge/SPT-4.1.x-green) ![license](https://img.shields.io/badge/license-MIT-lightgrey)

![Ref quests](https://raw.githubusercontent.com/PraED-lab/RefExtraQuests/main/screenshots/quest.png)

## ✨ What you get
- **196 quests** for Ref. The first quest is available from level 10, with no Ref prerequisite.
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
- Rewards: XP, roubles, dollars or euros, GP coins and Ref reputation, scaled to the quest level (up to 100 GP and 150,000 roubles per quest, more for "Legend of Ref"). The hardest quests give a **Lega Medal**, and **Arena crates** are kept for the end of each quest line and the hardest quests. The end of some chains also gives a **TerraGroup Labs access keycard**.
- **Quest pictures** taken from the game: weapon pictures for deliveries, map pictures for the others.

## 📅 Ref daily quests
- **2 Ref daily quests every day**, so you keep earning GP once all the quests are done.
- Random daily objectives (find and hand over items, extract, kills...), **no boss kills**.
- About **9 to 25 GP** per quest depending on difficulty. Roubles are half of a normal daily.
- They only appear once Ref is unlocked.
- Daily quest texts come from the game, so they work in every language.

## 🌍 Languages
English, Français, Русский, Deutsch, Español (ES + LATAM), 中文, 日本語, 한국어, Polski, Português, Čeština, Türkçe, Italiano, Magyar, Română, Slovenčina.

The mod uses your SPT language automatically. English is the fallback.

> Translations are machine-style and may contain mistakes. Spotted one? Open an issue, corrections are welcome.

## 📦 Compatibility
- SPT 4.1.x
- **acidphantasm-reffriendlyquests** is **not required**, but the two mods work very well together.
- Arena crates are base-game items. The BoxesAtRef mod is compatible and sells them at Ref.

## 🔧 Installation
Copy the `SPT_Runtime` folder into your SPT folder (it merges with the existing one):

```
SPT_Runtime/user/mods/RefExtraQuests/
```

**Updating from an older version:** replace the `RefExtraQuests` folder. Quest IDs are unchanged.

## ⚠️ Before you play
Back up your profile first (`SPT/user/profiles/<your_id>.json`). Once a quest is accepted it is written in the profile, so do not remove the mod afterwards.

## 📝 Changelog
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

## 🐞 Feedback
Found a bug or a translation mistake? Open an issue.

## 📄 License
MIT
