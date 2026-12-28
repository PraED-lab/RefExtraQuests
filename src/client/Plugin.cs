using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using EFT;
using EFT.Quests;
using EFT.UI;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;
using UnityEngine.UI;

namespace RefExtraQuestsConfig;

[BepInPlugin("com.praedlab.refextraquests", "RefExtraQuests Settings", "3.0.0")]
public class Plugin : BasePlugin
{
	internal static Plugin Inst;

	internal static ManualLogSource L;

	private readonly System.Collections.Generic.List<KeyValuePair<string, ConfigEntryBase>> all = new System.Collections.Generic.List<KeyValuePair<string, ConfigEntryBase>>();

	private string file;

	private ConfigEntry<bool> reset;

	private bool saving;

	private readonly System.Collections.Generic.List<object[]> attrs = new System.Collections.Generic.List<object[]>();

	private string lang;

	private static RepeatableQuestUpdater updater;

	private float refreshAt = -1f;

	private float saveAt = -1f;

	private float langNext;

	private static readonly System.Collections.Generic.Dictionary<string, HashSet<string>> shown = new System.Collections.Generic.Dictionary<string, HashSet<string>>();

	private static Il2CppSystem.Threading.Tasks.Task<int> daily;

	private static Il2CppSystem.Threading.Tasks.Task<Il2CppSystem.Collections.Generic.List<QuestTemplate>> list;

	private static QuestBook book;

	private static string rewardKey;

	private static bool rewardsOff;

	private static string objectiveKey;

	private static bool newObjectives;

	private static byte[] tarPng;

	private static Sprite tarSprite;

	private ConfigEntry<T> Add<T>(string section, string key, string json, T def, string desc, AcceptableValueBase range = null, int order = 0)
	{
		bool flag = IsLive(section, "1") || section.StartsWith("4") || section.StartsWith("5") || section.StartsWith("6");
		ConfigurationManagerAttributes configurationManagerAttributes = new ConfigurationManagerAttributes();
		configurationManagerAttributes.Order = order;
		ConfigEntry<T> configEntry = base.Config.Bind(section, key, def, new ConfigDescription(desc + ((!flag) ? " (applied on the next game start)" : " (applied live)"), range, configurationManagerAttributes));
		all.Add(new KeyValuePair<string, ConfigEntryBase>(json, configEntry));
		attrs.Add(new object[4]
		{
			json,
			section[0] - 49,
			flag,
			configurationManagerAttributes
		});
		configEntry.SettingChanged += delegate
		{
			if (!saving)
			{
				saveAt = Time.unscaledTime + 0.5f;
			}
		};
		return configEntry;
	}

	public override void Load()
	{
		Inst = this;
		L = base.Log;
		file = Path.Combine(BepInEx.Paths.GameRootPath, "SPT_Runtime", "user", "mods", "RefExtraQuests", "config.json");
		Add("1. Ref dailies and weeklies", "Dailies per day", "refDailiesPerDay", 2, "Number of Ref dailies per day (0 = none)", new AcceptableValueRange<int>(0, 10), 7);
		Add("1. Ref dailies and weeklies", "Weeklies per week", "refWeekliesPerWeek", 1, "Number of Ref weeklies per week (0 = none)", new AcceptableValueRange<int>(0, 5), 6);
		Add("1. Ref dailies and weeklies", "GP per daily", "dailyGp", 20f, "Base GP coins for a Ref daily (SPT lowers it a bit with difficulty)", new AcceptableValueRange<float>(0f, 200f), 5);
		Add("1. Ref dailies and weeklies", "GP per weekly", "weeklyGp", 60f, "Base GP coins for a Ref weekly", new AcceptableValueRange<float>(0f, 500f), 4);
		Add("1. Ref dailies and weeklies", "TarCoins per daily", "dailyTarcoins", 50, "TarCoins given by each Ref daily, on top of the rest (0 = none)", new AcceptableValueRange<int>(0, 1000), 3);
		Add("1. Ref dailies and weeklies", "TarCoins per weekly", "weeklyTarcoins", 200, "TarCoins given by each Ref weekly, on top of the rest (0 = none)", new AcceptableValueRange<int>(0, 5000), 2);
		Add("1. Ref dailies and weeklies", "Allow bosses", "allowBosses", def: false, "Allow boss kills in Ref dailies and weeklies", null, 1);
		Add("2. Rewards", "GP multiplier", "gpMultiplier", 1f, "Multiplies GP coin rewards", new AcceptableValueRange<float>(0f, 10f), 8);
		Add("2. Rewards", "TarCoins per quest", "questTarcoins", 0, "TarCoins given by each quest of the mod, on top of the rest (0 = none)", new AcceptableValueRange<int>(0, 1000), 7);
		Add("2. Rewards", "Roubles multiplier", "roublesMultiplier", 1f, "Multiplies rouble rewards", new AcceptableValueRange<float>(0f, 10f), 6);
		Add("2. Rewards", "Dollars/euros multiplier", "dollarsEurosMultiplier", 1f, "Multiplies dollar and euro rewards", new AcceptableValueRange<float>(0f, 10f), 5);
		Add("2. Rewards", "XP multiplier", "xpMultiplier", 1f, "Multiplies experience rewards", new AcceptableValueRange<float>(0f, 10f), 4);
		Add("2. Rewards", "Ref standing multiplier", "standingMultiplier", 1f, "Multiplies trader standing rewards", new AcceptableValueRange<float>(0f, 10f), 3);
		Add("2. Rewards", "Arena crates", "arenaCrates", def: true, "Keep the Arena crates in quest rewards", null, 2);
		Add("3. Objectives", "Headshot objectives", "headshotObjectives", def: true, "Off = headshot kills accept any body part", null, 2);
		Add("3. Objectives", "Extra objectives (196 quests)", "extraObjectiveCount", 0, "Adds up to 4 objectives to the 196 quests of the mod, no weapon or distance rule: survive and extract, 3 Scavs, 2 PMCs, 5 enemies of any kind (0 = none)", new AcceptableValueRange<int>(0, 4));
		Add("3. Objectives", "Objective amount multiplier", "objectiveCountMultiplier", 1f, "Multiplies the kills and items asked by the mod's quests", new AcceptableValueRange<float>(0.1f, 5f), 1);
		Add("1. Ref dailies and weeklies", "Minimum player level", "minPlayerLevel", 1, "Player level needed before Ref dailies and weeklies show up", new AcceptableValueRange<int>(1, 79));
		Add("1. Ref dailies and weeklies", "Free replacements", "freeChanges", 0, "Ref dailies/weeklies you can replace for free", new AcceptableValueRange<int>(0, 10), -1);
		Add("4. Daily and weekly quest types", "Elimination weight (dailies)", "weightElimination", 1, "Share of kill quests (0 = never)", new AcceptableValueRange<int>(0, 5), 8);
		Add("4. Daily and weekly quest types", "Delivery weight (dailies)", "weightCompletion", 1, "Share of item delivery quests (0 = never)", new AcceptableValueRange<int>(0, 5), 7);
		Add("4. Daily and weekly quest types", "Exploration weight (dailies)", "weightExploration", 1, "Share of exploration / extraction quests (0 = never)", new AcceptableValueRange<int>(0, 5), 6);
		Add("4. Daily and weekly quest types", "Pickup weight (dailies)", "weightPickup", 1, "Share of find-an-item quests (0 = never)", new AcceptableValueRange<int>(0, 5), 5);
		Add("4. Daily and weekly quest types", "Elimination weight (weeklies)", "weeklyWeightElimination", 1, "Share of kill quests (0 = never)", new AcceptableValueRange<int>(0, 5), 4);
		Add("4. Daily and weekly quest types", "Delivery weight (weeklies)", "weeklyWeightCompletion", 1, "Share of item delivery quests (0 = never)", new AcceptableValueRange<int>(0, 5), 3);
		Add("4. Daily and weekly quest types", "Exploration weight (weeklies)", "weeklyWeightExploration", 1, "Share of exploration / extraction quests (0 = never)", new AcceptableValueRange<int>(0, 5), 2);
		Add("4. Daily and weekly quest types", "Pickup weight (weeklies)", "weeklyWeightPickup", 1, "Share of find-an-item quests (0 = never)", new AcceptableValueRange<int>(0, 5), 1);
		Add("5. Ref daily and weekly details", "Kill targets", "killTargets", "Both", "Who to kill in elimination quests", new AcceptableValueList<string>("Both", "Scavs", "PMCs"), 10);
		Add("5. Ref daily and weekly details", "Kill amount multiplier", "killCountMultiplier", 1f, "Multiplies the number of kills asked", new AcceptableValueRange<float>(0.1f, 5f), 9);
		Add("5. Ref daily and weekly details", "Weapon type chance (%)", "weaponCategoryChance", -1, "Chance that a weapon type is imposed (-1 = SPT default)", new AcceptableValueRange<int>(-1, 100), 8);
		Add("5. Ref daily and weekly details", "Distance chance (%)", "distanceChance", -1, "Chance that a kill distance is imposed (-1 = SPT default)", new AcceptableValueRange<int>(-1, 100), 7);
		Add("5. Ref daily and weekly details", "Minimum distance (m)", "minDistance", -1, "Shortest imposed kill distance (-1 = SPT default)", new AcceptableValueRange<int>(-1, 300), 6);
		Add("5. Ref daily and weekly details", "Maximum distance (m)", "maxDistance", -1, "Longest imposed kill distance (-1 = SPT default)", new AcceptableValueRange<int>(-1, 300), 5);
		Add("5. Ref daily and weekly details", "Map zone chance (%)", "specificLocationChance", -1, "Chance that kills must happen in a precise map zone (-1 = SPT default)", new AcceptableValueRange<int>(-1, 100), 4);
		Add("5. Ref daily and weekly details", "Deliveries found in raid", "deliveryFoundInRaid", def: true, "Delivered items must be found in raid", null, 3);
		Add("5. Ref daily and weekly details", "Delivery amount multiplier", "deliveryCountMultiplier", 1f, "Multiplies the number of items asked", new AcceptableValueRange<float>(0.1f, 5f), 2);
		Add("5. Ref daily and weekly details", "Specific extract chance (%)", "specificExitChance", -1, "Chance that exploration quests impose an extract (-1 = SPT default)", new AcceptableValueRange<int>(-1, 100), 1);
		Add("5. Ref daily and weekly details", "Extra objectives (dailies)", "dailyExtraObjectiveCount", 0, "Adds up to 4 objectives to Ref dailies, no weapon or distance rule: survive and extract, 3 Scavs, 2 PMCs, 5 enemies of any kind (0 = none)", new AcceptableValueRange<int>(0, 4), -1);
		Add("5. Ref daily and weekly details", "Extra objectives (weeklies)", "weeklyExtraObjectiveCount", 0, "Adds up to 4 objectives to Ref weeklies, no weapon or distance rule: survive and extract, 3 Scavs, 2 PMCs, 5 enemies of any kind (0 = none)", new AcceptableValueRange<int>(0, 4), -2);
		Add("5. Ref daily and weekly details", "Pickup amount multiplier", "pickupCountMultiplier", 1f, "Multiplies the number of items to find", new AcceptableValueRange<float>(0.1f, 5f));
		reset = Add("6. Maintenance", "Reset Ref quests", "resetQuests", def: false, "Tick to restart all the mod's Ref quests from zero (progress is lost, rewards already taken are kept). Done right away, then unticks itself");
		try
		{
			Harmony harmony = new Harmony("com.praedlab.refextraquests.config");
			harmony.Patch(AccessTools.Method(typeof(QuestBook), "UpdateDailyQuests"), new HarmonyMethod(typeof(Plugin), "BeforeDailies"));
			harmony.Patch(AccessTools.PropertyGetter(typeof(ConditionCounterCreator), "FormattedDescription"), null, new HarmonyMethod(typeof(Plugin), "ExtraText"));
			harmony.Patch(AccessTools.Method(typeof(ConditionCounterCreator), "LocalizeDescription"), null, new HarmonyMethod(typeof(Plugin), "ExtraText"));
			harmony.Patch(AccessTools.PropertyGetter(typeof(Condition), "FormattedDescription"), null, new HarmonyMethod(typeof(Plugin), "ExtraTextBase"));
			harmony.Patch(AccessTools.Method(typeof(RepeatableQuestUpdater), "Run"), new HarmonyMethod(typeof(Plugin), "Grab"));
		}
		catch (Exception ex)
		{
			base.Log.LogWarning("live refresh unavailable : " + ex.Message);
		}
		HookCoin(GetType());
		AddComponent<Ticker>();
	}

	private static string Culture()
	{
		try
		{
			return ((Il2CppObjectBase)LocalizationManager.Instance == (Il2CppObjectBase)null) ? null : LocalizationManager.Instance.Culture;
		}
		catch
		{
			return null;
		}
	}

	private static void ExtraText(ConditionCounterCreator __instance, ref string __result)
	{
		try
		{
			string text = ((Il2CppSystem.Object)(object)__instance.id).ToString();
			if (text != null && text.Length == 24 && text.StartsWith("ef0e0"))
			{
				int num = Convert.ToInt32(text.Substring(5, 1), 16);
				string text2 = Culture();
				if (text2 == null || !Tr.Extra.TryGetValue(text2, out var value))
				{
					value = Tr.Extra["en"];
				}
				if (num >= 0 && num < value.Length)
				{
					__result = value[num];
				}
			}
		}
		catch
		{
		}
	}

	private static void ExtraTextBase(Condition __instance, ref string __result)
	{
		ConditionCounterCreator conditionCounterCreator = __instance?.TryCast<ConditionCounterCreator>();
		if ((Il2CppObjectBase)conditionCounterCreator != (Il2CppObjectBase)null)
		{
			ExtraText(conditionCounterCreator, ref __result);
		}
	}

	private static void Grab(RepeatableQuestUpdater __instance)
	{
		updater = __instance;
	}

	private void Translate()
	{
		if (Time.unscaledTime < langNext)
		{
			return;
		}
		langNext = Time.unscaledTime + 2f;
		string text = Culture();
		if (string.IsNullOrEmpty(text) || text == lang)
		{
			return;
		}
		lang = text;
		string[] value;
		string[] value2;
		bool flag = Tr.Sections.TryGetValue(text, out value) & Tr.Items.TryGetValue(text, out value2);
		foreach (object[] attr in attrs)
		{
			ConfigurationManagerAttributes configurationManagerAttributes = (ConfigurationManagerAttributes)attr[3];
			int num = Array.IndexOf(Tr.Keys, (string)attr[0]);
			if (!flag || num < 0)
			{
				configurationManagerAttributes.Category = null;
				configurationManagerAttributes.DispName = null;
				configurationManagerAttributes.Description = null;
			}
			else
			{
				configurationManagerAttributes.Category = value[(int)attr[1]];
				configurationManagerAttributes.DispName = value2[num * 2];
				configurationManagerAttributes.Description = value2[num * 2 + 1] + " " + ((!(bool)attr[2]) ? value[7] : value[6]);
			}
		}
	}

	internal void Tick()
	{
		Translate();
		Follow(file);
		if (saveAt >= 0f && Time.unscaledTime >= saveAt)
		{
			saveAt = -1f;
			Save();
			refreshAt = Time.unscaledTime + 0.5f;
		}
		if (refreshAt < 0f || Time.unscaledTime < refreshAt)
		{
			return;
		}
		refreshAt = -1f;
		try
		{
			if ((Il2CppObjectBase)updater != (Il2CppObjectBase)null)
			{
				daily = updater.GetDailyQuests();
			}
		}
		catch (Exception ex)
		{
			base.Log.LogWarning("live refresh failed : " + ex.Message);
		}
	}

	private static System.Collections.Generic.List<T> ToList<T>(Il2CppSystem.Collections.Generic.IEnumerable<T> src) where T : Il2CppSystem.Object
	{
		System.Collections.Generic.List<T> list = new System.Collections.Generic.List<T>();
		if (src == null)
		{
			return list;
		}
		Il2CppSystem.Collections.Generic.IEnumerator<T> enumerator = src.GetEnumerator();
		Il2CppSystem.Collections.IEnumerator val = ((IIl2CppObjectBase)enumerator).Cast<Il2CppSystem.Collections.IEnumerator>();
		while (val.MoveNext())
		{
			list.Add(enumerator.Current);
		}
		return list;
	}

	private static void BeforeDailies(QuestBook __instance, Il2CppSystem.Collections.Generic.IEnumerable<RepeatableQuestsRange> questsRanges)
	{
		book = __instance;
		try
		{
			System.Collections.Generic.List<RepeatableQuestsRange> source = ToList(questsRanges);
			string[] array = new string[2] { "Daily_Ref", "Weekly_Ref" };
			foreach (string name in array)
			{
				RepeatableQuestsRange repeatableQuestsRange = source.FirstOrDefault((RepeatableQuestsRange x) => (Il2CppObjectBase)x != (Il2CppObjectBase)null && x.Name == name);
				HashSet<string> now = new HashSet<string>();
				if ((Il2CppObjectBase)repeatableQuestsRange != (Il2CppObjectBase)null && (Il2CppObjectBase)(object)repeatableQuestsRange.Quests != (Il2CppObjectBase)null)
				{
					foreach (RepeatableQuestTemplate item in (Il2CppArrayBase<RepeatableQuestTemplate>)(object)repeatableQuestsRange.Quests)
					{
						if ((Il2CppObjectBase)item != (Il2CppObjectBase)null)
						{
							now.Add(item.Id);
						}
					}
				}
				if (shown.TryGetValue(name, out var value))
				{
					System.Collections.Generic.List<string> gone = value.Where((string id) => !now.Contains(id)).ToList();
					if (gone.Count > 0)
					{
						foreach (QuestTemplate item2 in (from t in ToList(ConditionalTemplatesStorage.Instance.GetAllProfileQuestTemplates(__instance.ProfileId).Cast<Il2CppSystem.Collections.Generic.IEnumerable<QuestTemplate>>())
							where gone.Contains(t.Id)
							select t).ToList())
						{
							__instance.RemoveQuestTemplate(item2);
						}
					}
				}
				shown[name] = now;
			}
		}
		catch
		{
		}
	}

	private void Save()
	{
		try
		{
			if (!Directory.Exists(Path.GetDirectoryName(file)))
			{
				base.Log.LogWarning("RefExtraQuests server mod not found next to the game, settings not written : " + file);
				return;
			}
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			StringBuilder stringBuilder = new StringBuilder("{\n");
			for (int i = 0; i < all.Count; i++)
			{
				object boxedValue = all[i].Value.BoxedValue;
				string value = ((boxedValue is string text) ? ("\"" + text + "\"") : ((!(boxedValue is bool)) ? ((!(boxedValue is float num)) ? Convert.ToString(boxedValue, invariantCulture) : num.ToString("0.###", invariantCulture)) : (((bool)boxedValue) ? "true" : "false")));
				stringBuilder.Append("  \"").Append(all[i].Key).Append("\": ")
					.Append(value)
					.Append((i >= all.Count - 1) ? "\n" : ",\n");
			}
			stringBuilder.Append("}\n");
			File.WriteAllText(file, stringBuilder.ToString());
			if (reset != null && reset.Value)
			{
				saving = true;
				reset.Value = false;
				saving = false;
			}
		}
		catch (Exception ex)
		{
			base.Log.LogError("RefExtraQuests settings : " + ex.Message);
		}
	}

	private static void Warn(string s)
	{
		L.LogWarning(s);
	}

	private static bool IsLive(string section, string first)
	{
		return true;
	}

	private static string Pick(string file, string[] names)
	{
		if (!File.Exists(file))
		{
			return "";
		}
		string text = "";
		string[] array = File.ReadAllLines(file);
		for (int i = 0; i < array.Length; i++)
		{
			string text2 = array[i].Trim().TrimEnd(',');
			foreach (string text3 in names)
			{
				if (text2.StartsWith("\"" + text3 + "\""))
				{
					text = text + text2 + ";";
				}
			}
		}
		return text;
	}

	private static string RewardKey(string file)
	{
		return Pick(file, "gpMultiplier roublesMultiplier dollarsEurosMultiplier xpMultiplier standingMultiplier arenaCrates questTarcoins".Split(' '));
	}

	private static string ObjectiveKey(string file)
	{
		return Pick(file, "headshotObjectives extraObjectiveCount objectiveCountMultiplier".Split(' '));
	}

	private static void CopyObjectives(QuestTemplate to, QuestTemplate from)
	{
		to.Conditions = from.Conditions;
		to.progressSource = from.progressSource;
		to.gameModes = from.gameModes;
		to.arenaLocationIds = from.arenaLocationIds;
		to.Localization = from.Localization;
	}

	private static void ShowObjectives(Il2CppSystem.Collections.Generic.List<QuestTemplate> fresh)
	{
		if (fresh == null || book == null)
		{
			return;
		}
		System.Collections.Generic.Dictionary<string, QuestTemplate> dictionary = new System.Collections.Generic.Dictionary<string, QuestTemplate>();
		for (int i = 0; i < fresh.Count; i++)
		{
			QuestTemplate questTemplate = fresh[i];
			if (questTemplate != null && questTemplate.TraderId == "6617beeaa9cfa777ca915b7c")
			{
				dictionary[questTemplate.Id] = questTemplate;
			}
		}
		int num = 0;
		string text = "";
		foreach (QuestTemplate item in ToList(ConditionalTemplatesStorage.Instance.GetAllProfileQuestTemplates(book.ProfileId).Cast<Il2CppSystem.Collections.Generic.IEnumerable<QuestTemplate>>()))
		{
			if (item == null || !dictionary.TryGetValue(item.Id, out var value))
			{
				continue;
			}
			Quest conditional = book.GetConditional(item.Id);
			if (conditional == null)
			{
				CopyObjectives(item, value);
				continue;
			}
			int questStatus = (int)conditional.QuestStatus;
			if (questStatus != 0 && questStatus != 1 && questStatus != 9)
			{
				continue;
			}
			try
			{
				conditional.DisconnectConditions();
				CopyObjectives(item, value);
				if (conditional.Template != null)
				{
					CopyObjectives(conditional.Template, value);
				}
				conditional.ProgressCheckers.Clear();
				conditional.CreateConditionHandlers();
				book.SetupQuestLocalization(conditional);
			}
			catch (Exception ex)
			{
				num++;
				text = ex.Message;
			}
		}
		if (num > 0)
		{
			Warn(num + " quest objectives not refreshed : " + text);
		}
	}

	private static void ShowRewards(Il2CppSystem.Collections.Generic.List<QuestTemplate> fresh)
	{
		if (fresh == null || book == null)
		{
			return;
		}
		System.Collections.Generic.Dictionary<string, QuestTemplate> dictionary = new System.Collections.Generic.Dictionary<string, QuestTemplate>();
		for (int i = 0; i < fresh.Count; i++)
		{
			QuestTemplate questTemplate = fresh[i];
			if (questTemplate != null && questTemplate.TraderId == "6617beeaa9cfa777ca915b7c")
			{
				dictionary[questTemplate.Id] = questTemplate;
			}
		}
		foreach (QuestTemplate item in ToList(ConditionalTemplatesStorage.Instance.GetAllProfileQuestTemplates(book.ProfileId).Cast<Il2CppSystem.Collections.Generic.IEnumerable<QuestTemplate>>()))
		{
			if (item != null && dictionary.TryGetValue(item.Id, out var value))
			{
				item.Rewards = value.Rewards;
				item.RewardsInfo = value.RewardsInfo;
			}
		}
		foreach (KeyValuePair<string, QuestTemplate> item2 in dictionary)
		{
			Quest conditional = book.GetConditional(item2.Key);
			if (conditional != null && conditional.Template != null)
			{
				conditional.Template.Rewards = item2.Value.Rewards;
				conditional.Template.RewardsInfo = item2.Value.RewardsInfo;
			}
		}
	}

	private static void FollowRewards(string file)
	{
		try
		{
			if (rewardKey == null)
			{
				rewardKey = RewardKey(file);
				objectiveKey = ObjectiveKey(file);
			}
			if (daily != null)
			{
				if (!daily.IsCompleted)
				{
					return;
				}
				daily = null;
				string text = RewardKey(file);
				string text2 = ObjectiveKey(file);
				if ((!(text == rewardKey) || !(text2 == objectiveKey)) && updater._session != null)
				{
					if (text2 != objectiveKey)
					{
						newObjectives = true;
					}
					rewardKey = text;
					objectiveKey = text2;
					list = updater._session.RequestQuestsTemplates(withCompleted: true);
				}
			}
			else if (list != null && list.IsCompleted)
			{
				Il2CppSystem.Collections.Generic.List<QuestTemplate> result = list.Result;
				list = null;
				ShowRewards(result);
				if (newObjectives)
				{
					newObjectives = false;
					ShowObjectives(result);
				}
			}
		}
		catch (Exception ex)
		{
			daily = null;
			list = null;
			Warn("quest rewards refresh failed : " + ex.Message);
		}
	}

	private static void Follow(string file)
	{
		if (rewardsOff)
		{
			return;
		}
		try
		{
			FollowRewards(file);
		}
		catch (Exception ex)
		{
			rewardsOff = true;
			Warn("quest rewards refresh switched off : " + ex.Message);
		}
	}

	private static void HookCoin(Type self)
	{
		try
		{
			using (Stream stream = self.Assembly.GetManifestResourceStream("tarcoin.png"))
			{
				using MemoryStream memoryStream = new MemoryStream();
				stream.CopyTo(memoryStream);
				tarPng = memoryStream.ToArray();
			}
			Harmony harmony = new Harmony("com.praedlab.refextraquests.coin");
			Type[] args = new Type[1] { typeof(QuestReward) };
			HookOne(harmony, self, typeof(StatView), "Show", args, "CoinStat");
			HookOne(harmony, self, typeof(CommonHorizontalRewardView), "Show", args, "CoinCommon");
		}
		catch (Exception ex)
		{
			tarPng = null;
			Warn("TarCoins icon unavailable : " + ex.Message);
		}
	}

	private static void HookOne(Harmony harmony, Type self, Type view, string name, Type[] args, string after)
	{
		try
		{
			harmony.Patch(AccessTools.Method(view, name, args), null, new HarmonyMethod(self, after));
		}
		catch (Exception ex)
		{
			Warn("TarCoins icon, " + name + " skipped : " + ex.Message);
		}
	}

	private static void CoinStat(StatView __instance, QuestReward __0)
	{
		try
		{
			if (__0 != null && __0.type == ERewardType.Tarcoin)
			{
				PutCoin(__instance._icon);
			}
		}
		catch (Exception ex)
		{
			CoinOff(ex);
		}
	}

	private static void CoinCommon(CommonHorizontalRewardView __instance, QuestReward __0)
	{
		try
		{
			if (__0 != null && __0.type == ERewardType.Tarcoin)
			{
				PutCoin(__instance._icon);
			}
		}
		catch (Exception ex)
		{
			CoinOff(ex);
		}
	}

	private static void CoinOff(Exception ex)
	{
		if (tarPng != null)
		{
			Warn("TarCoins icon switched off : " + ex.Message);
		}
		tarPng = null;
	}

	private static void PutCoin(Image image)
	{
		if (tarPng == null || image == null)
		{
			return;
		}
		if (tarSprite == null)
		{
			Texture2D texture2D = new Texture2D(2, 2, TextureFormat.RGBA32, m: false);
			if (!ImageConversion.LoadImage(texture2D, new Il2CppStructArray<byte>(tarPng)))
			{
				throw new Exception("picture not read");
			}
			texture2D.hideFlags = HideFlags.HideAndDontSave;
			tarSprite = Sprite.Create(texture2D, new Rect(0f, 0f, 96f, 96f), new Vector2(0.5f, 0.5f), 240f);
			tarSprite.hideFlags = HideFlags.HideAndDontSave;
		}
		if (!(image.sprite == tarSprite))
		{
			image.sprite = tarSprite;
		}
	}
}
