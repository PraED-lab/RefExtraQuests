using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using HarmonyLib;
using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Controllers;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Helpers.Profile;
using SPTarkov.Server.Core.Helpers.Server;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Models.Spt.Config;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Utils.Collections;
using SPTarkov.Server.Core.Utils.Json;

namespace RefExtraQuests;

[Injectable(InjectionType.Transient, int.MaxValue, TypePriority = 1000100)]
public class RefExtraQuests(TemplateTable templateTable, LocaleTable localeTable, ModHelper modHelper, ISptLogger<RefExtraQuests> logger, QuestConfig questConfig, ProfileHelper profileHelper) : IOnLoad
{
	private TemplateTable Templates => templateTable;

	private sealed class Closure(MethodInfo merge, Dictionary<string, string> english, Dictionary<string, string> strings)
	{
		public T? Invoke<T>(T? dict) where T : class
		{
			if (dict == null)
			{
				return dict;
			}
			merge.Invoke(null, new object[2] { dict, english });
			if (strings != english)
			{
				merge.Invoke(null, new object[2] { dict, strings });
			}
			if (dict is IDictionary<string, string> dictionary)
			{
				List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>();
				foreach (KeyValuePair<string, string> item in dictionary)
				{
					if (item.Key.StartsWith("628f588ebb558574b2260fe5") && item.Key.Contains("579dc571d53a0658a154fbec"))
					{
						list.Add(new KeyValuePair<string, string>(item.Key.Replace("579dc571d53a0658a154fbec", "6617beeaa9cfa777ca915b7c"), item.Value));
						list.Add(new KeyValuePair<string, string>(item.Key.Replace("579dc571d53a0658a154fbec", "54cb50c76803fa8b248b4571"), item.Value));
					}
				}
				foreach (KeyValuePair<string, string> item2 in list)
				{
					if (!dictionary.ContainsKey(item2.Key))
					{
						dictionary[item2.Key] = item2.Value;
					}
				}
			}
			return dict;
		}
	}

	public sealed class Settings
	{
		private int _weeklyWeightElimination = 1;

		private int _weeklyWeightCompletion = 1;

		private int _weeklyWeightExploration = 1;

		private int _weeklyWeightPickup = 1;

		private int _dailyTarcoins = 50;

		private int _weeklyTarcoins = 200;

		private int _questTarcoins = 0;

		public int RefDailiesPerDay { get; set; } = 2;

		public int RefWeekliesPerWeek { get; set; } = 1;

		public double DailyGp { get; set; } = 20.0;

		public double WeeklyGp { get; set; } = 60.0;

		public bool AllowBosses { get; set; }

		public double GpMultiplier { get; set; } = 1.0;

		public double RoublesMultiplier { get; set; } = 1.0;

		public double DollarsEurosMultiplier { get; set; } = 1.0;

		public double XpMultiplier { get; set; } = 1.0;

		public double StandingMultiplier { get; set; } = 1.0;

		public bool ArenaCrates { get; set; } = true;

		public bool HeadshotObjectives { get; set; } = true;

		public double ObjectiveCountMultiplier { get; set; } = 1.0;

		public int WeightElimination { get; set; } = 1;

		public int WeightCompletion { get; set; } = 1;

		public int WeightExploration { get; set; } = 1;

		public int WeightPickup { get; set; } = 1;

		public int MinPlayerLevel { get; set; } = 1;

		public string KillTargets { get; set; } = "Both";

		public int WeaponCategoryChance { get; set; } = -1;

		public int DistanceChance { get; set; } = -1;

		public int MinDistance { get; set; } = -1;

		public int MaxDistance { get; set; } = -1;

		public int SpecificLocationChance { get; set; } = -1;

		public double KillCountMultiplier { get; set; } = 1.0;

		public bool DeliveryFoundInRaid { get; set; } = true;

		public double DeliveryCountMultiplier { get; set; } = 1.0;

		public int SpecificExitChance { get; set; } = -1;

		public double PickupCountMultiplier { get; set; } = 1.0;

		public int ExtraObjectiveCount { get; set; }

		public int DailyExtraObjectiveCount { get; set; }

		public int WeeklyExtraObjectiveCount { get; set; }

		public int FreeChanges { get; set; }

		public bool ResetQuests { get; set; }

		public int WeeklyWeightElimination
		{
			get
			{
				return _weeklyWeightElimination;
			}
			set
			{
				_weeklyWeightElimination = value;
			}
		}

		public int WeeklyWeightCompletion
		{
			get
			{
				return _weeklyWeightCompletion;
			}
			set
			{
				_weeklyWeightCompletion = value;
			}
		}

		public int WeeklyWeightExploration
		{
			get
			{
				return _weeklyWeightExploration;
			}
			set
			{
				_weeklyWeightExploration = value;
			}
		}

		public int WeeklyWeightPickup
		{
			get
			{
				return _weeklyWeightPickup;
			}
			set
			{
				_weeklyWeightPickup = value;
			}
		}

		public int DailyTarcoins
		{
			get
			{
				return _dailyTarcoins;
			}
			set
			{
				_dailyTarcoins = value;
			}
		}

		public int WeeklyTarcoins
		{
			get
			{
				return _weeklyTarcoins;
			}
			set
			{
				_weeklyTarcoins = value;
			}
		}

		public int QuestTarcoins
		{
			get
			{
				return _questTarcoins;
			}
			set
			{
				_questTarcoins = value;
			}
		}
	}

	private static Settings cfg;

	private const string Gp = "5d235b4d86f7742e017bc88a";

	private const string Rub = "5449016a4bdc2d6f028b456f";

	private const string Usd = "5696686a4bdc2da3298b456a";

	private const string Eur = "569668774bdc2da2298b4568";

	private static readonly HashSet<string> ArenaTpl;

	private static readonly Dictionary<string, int> s_extraText;

	private static readonly Dictionary<string, string[]> ExtraTr;

	private static Pickup s_pickup;

	private const string RefTraderId = "6617beeaa9cfa777ca915b7c";

	private const string FenceId = "579dc571d53a0658a154fbec";

	private const string PickupTpl = "628f588ebb558574b2260fe5";

	private const string PraporId = "54cb50c76803fa8b248b4571";

	private const string RefDailyName = "Daily_Ref";

	private const string RefWeeklyName = "Weekly_Ref";

	private static QuestConfig s_questConfig;

	private static ProfileHelper s_profileHelper;

	private static readonly List<RepeatableQuestConfig> s_removed;

	private static readonly object s_lock;

	private static readonly HashSet<string> s_modQuestIds;

	private static bool s_resetPending;

	private static string s_configPath;

	private static RepeatableQuestConfig s_daily;

	private static RepeatableQuestConfig s_weekly;

	private static TraderWhitelist s_refEntry;

	private static RefExtraQuests s_self;

	private static DateTime s_cfgTime;

	private static bool s_regen;

	private static bool s_regenDaily;

	private static bool s_regenWeekly;

	private static Dictionary<string, object[]> s_arenaBase;

	private static string s_arenaError;

	private ISptLogger<RefExtraQuests> Log => logger;

	private void LoadSettings()
	{
		string path = System.IO.Path.Combine(ModFolder(), "config.json");
		JsonSerializerOptions options = new JsonSerializerOptions
		{
			PropertyNameCaseInsensitive = true,
			ReadCommentHandling = JsonCommentHandling.Skip,
			AllowTrailingCommas = true
		};
		try
		{
			if (File.Exists(path))
			{
				cfg = JsonSerializer.Deserialize<Settings>(File.ReadAllText(path), options) ?? new Settings();
			}
			else
			{
				File.WriteAllText(path, JsonSerializer.Serialize(cfg, new JsonSerializerOptions
				{
					WriteIndented = true,
					PropertyNamingPolicy = JsonNamingPolicy.CamelCase
				}));
			}
		}
		catch (Exception ex)
		{
			logger.Warning("[RefExtraQuests] config.json unreadable, default settings used : " + ex.Message);
			cfg = new Settings();
		}
		cfg.RefDailiesPerDay = Math.Max(0, Math.Min(10, cfg.RefDailiesPerDay));
		cfg.RefWeekliesPerWeek = Math.Max(0, Math.Min(5, cfg.RefWeekliesPerWeek));
		cfg.MinPlayerLevel = Math.Max(1, Math.Min(79, cfg.MinPlayerLevel));
		cfg.FreeChanges = Math.Max(0, Math.Min(10, cfg.FreeChanges));
		try
		{
			string path2 = System.IO.Path.Combine(ModFolder(), "applied.key");
			string text = RepeatKey();
			string text2 = (File.Exists(path2) ? File.ReadAllText(path2) : DefaultKey());
			if (text2 != text)
			{
				MarkRegen(text2, text);
				s_regen = true;
			}
			if (!File.Exists(path2) || text2 != text)
			{
				File.WriteAllText(path2, text);
			}
		}
		catch
		{
		}
		s_resetPending = cfg.ResetQuests;
		s_configPath = path;
		try
		{
			s_cfgTime = (File.Exists(path) ? File.GetLastWriteTimeUtc(path) : DateTime.MinValue);
		}
		catch
		{
		}
	}

	private static double MoneyMul(string tpl)
	{
		switch (tpl)
		{
		default:
			return 1.0;
		case "5696686a4bdc2da3298b456a":
		case "569668774bdc2da2298b4568":
			return cfg.DollarsEurosMultiplier;
		case "5449016a4bdc2d6f028b456f":
			return cfg.RoublesMultiplier;
		case "5d235b4d86f7742e017bc88a":
			return cfg.GpMultiplier;
		}
	}

	private string PrepareQuestsFile()
	{
		string text = System.IO.Path.Combine(ModFolder(), "db");
		if (cfg.GpMultiplier == 1.0 && cfg.RoublesMultiplier == 1.0 && cfg.DollarsEurosMultiplier == 1.0 && cfg.XpMultiplier == 1.0 && cfg.StandingMultiplier == 1.0 && cfg.ArenaCrates && cfg.HeadshotObjectives && cfg.ObjectiveCountMultiplier == 1.0 && cfg.ExtraObjectiveCount == 0)
		{
			return text;
		}
		JsonNode jsonNode = JsonNode.Parse(File.ReadAllText(System.IO.Path.Combine(text, "quests.json")));
		foreach (KeyValuePair<string, JsonNode> item in jsonNode.AsObject())
		{
			object obj = item.Value?["rewards"]?["Success"];
			JsonArray jsonArray = (JsonArray)((obj is JsonArray) ? obj : null);
			if (jsonArray != null)
			{
				for (int num = jsonArray.Count - 1; num >= 0; num--)
				{
					JsonNode jsonNode2 = jsonArray[num];
					string text2 = (string?)jsonNode2?["type"];
					if (text2 == "Experience" && cfg.XpMultiplier != 1.0)
					{
						jsonNode2["value"] = (long)Math.Round((double)jsonNode2["value"] * cfg.XpMultiplier);
					}
					else if (text2 == "TraderStanding" && cfg.StandingMultiplier != 1.0)
					{
						jsonNode2["value"] = Math.Round((double)jsonNode2["value"] * cfg.StandingMultiplier, 3);
					}
					else
					{
						JsonNode jsonNode3 = jsonNode2?["items"];
						JsonArray jsonArray2 = (JsonArray)((jsonNode3 is JsonArray) ? jsonNode3 : null);
						if (jsonArray2 != null && jsonArray2.Count != 0)
						{
							string text3 = (string?)jsonArray2[0]?["_tpl"];
							if (!cfg.ArenaCrates && ArenaTpl.Contains(text3))
							{
								jsonArray.RemoveAt(num);
							}
							else
							{
								double num2 = MoneyMul(text3);
								if (num2 != 1.0)
								{
									long num3 = (long)Math.Max(1.0, Math.Round((double)jsonNode2["value"] * num2));
									jsonNode2["value"] = num3;
									if (jsonArray2[0]["upd"] != null)
									{
										jsonArray2[0]["upd"]["StackObjectsCount"] = num3;
									}
								}
							}
						}
					}
				}
			}
			object obj2 = item.Value?["conditions"]?["AvailableForFinish"];
			JsonArray jsonArray3 = (JsonArray)((obj2 is JsonArray) ? obj2 : null);
			if (jsonArray3 == null)
			{
				continue;
			}
			foreach (JsonNode item2 in jsonArray3)
			{
				string text4 = (string?)item2?["conditionType"];
				if (cfg.ObjectiveCountMultiplier != 1.0)
				{
					switch (text4)
					{
					case "CounterCreator":
					case "HandoverItem":
					case "FindItem":
						if (item2["value"] != null)
						{
							item2["value"] = (long)Math.Max(1.0, Math.Round((double)item2["value"] * cfg.ObjectiveCountMultiplier));
						}
						break;
					}
				}
				if (cfg.HeadshotObjectives)
				{
					continue;
				}
				object obj3 = item2?["counter"]?["conditions"];
				JsonArray jsonArray4 = (JsonArray)((obj3 is JsonArray) ? obj3 : null);
				if (jsonArray4 == null)
				{
					continue;
				}
				foreach (JsonNode item3 in jsonArray4)
				{
					JsonObject jsonObject = (JsonObject)((item3 is JsonObject) ? item3 : null);
					if (jsonObject != null && jsonObject.ContainsKey("bodyPart"))
					{
						jsonObject.Remove("bodyPart");
					}
				}
			}
			if (cfg.ExtraObjectiveCount > 0)
			{
				AddExtraObjective(item.Key, jsonArray3, Math.Min(4, cfg.ExtraObjectiveCount));
			}
		}
		string text5 = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "RefExtraQuests");
		Directory.CreateDirectory(text5);
		File.WriteAllText(System.IO.Path.Combine(text5, "quests.json"), jsonNode.ToJsonString());
		return text5;
	}

	private static string NewId(string seed)
	{
		return Convert.ToHexString(MD5.HashData(Encoding.UTF8.GetBytes("refextra-" + seed))).ToLowerInvariant().Substring(0, 24);
	}

	private static JsonObject Kill(string id, string target)
	{
		return new JsonObject
		{
			["bodyPart"] = new JsonArray(),
			["compareMethod"] = ">=",
			["conditionType"] = "Kills",
			["daytime"] = new JsonObject
			{
				["from"] = 0,
				["to"] = 0
			},
			["distance"] = new JsonObject
			{
				["compareMethod"] = ">=",
				["value"] = 0
			},
			["dynamicLocale"] = false,
			["enemyEquipmentExclusive"] = new JsonArray(),
			["enemyEquipmentInclusive"] = new JsonArray(),
			["enemyHealthEffects"] = new JsonArray(),
			["id"] = id,
			["resetOnSessionEnd"] = false,
			["savageRole"] = new JsonArray(),
			["target"] = target,
			["value"] = 1,
			["weapon"] = new JsonArray(),
			["weaponCaliber"] = new JsonArray(),
			["weaponModsExclusive"] = new JsonArray(),
			["weaponModsInclusive"] = new JsonArray()
		};
	}

	private static void AddExtraObjective(string qid, JsonArray fin, int count)
	{
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		JsonNode jsonNode = null;
		foreach (JsonNode item in fin)
		{
			string text = (string?)item?["conditionType"];
			if (text == "HandoverItem" || text == "FindItem")
			{
				continue;
			}
			if (text != "CounterCreator")
			{
				flag3 = true;
				continue;
			}
			object obj = item?["counter"]?["conditions"];
			JsonArray jsonArray = (JsonArray)((obj is JsonArray) ? obj : null);
			if (jsonArray == null)
			{
				continue;
			}
			foreach (JsonNode item2 in jsonArray)
			{
				switch ((string?)item2?["conditionType"])
				{
				case "Kills":
					flag = true;
					break;
				case "ExitStatus":
				case "ExitName":
					flag2 = true;
					break;
				case "Location":
					if (jsonNode == null)
					{
						jsonNode = item2["target"];
					}
					break;
				}
			}
		}
		if (flag3 || (flag && flag2))
		{
			return;
		}
		bool flag4 = jsonNode != null;
		string text2 = ((!flag) ? (flag2 ? "CBD" : "BACD") : "ACBD");
		int num = 0;
		string text3 = text2;
		foreach (char c in text3)
		{
			if (num >= Math.Abs(count))
			{
				break;
			}
			if (c == 'A' && flag2)
			{
				continue;
			}
			string text4 = NewId(qid + "x" + c);
			string key = text4;
			s_extraText[key] = c switch
			{
				'C' => flag4 ? 2 : 5, 
				'B' => (!flag4) ? 1 : 4, 
				'A' => (!flag4) ? 3 : 0, 
				_ => flag4 ? 6 : 7, 
			};
			num++;
			if (count >= 0)
			{
				JsonArray jsonArray2 = new JsonArray();
				JsonArray jsonArray3;
				if (c == 'A')
				{
					JsonObject obj2 = new JsonObject
					{
						["conditionType"] = "ExitStatus",
						["dynamicLocale"] = false,
						["id"] = NewId(qid + "s" + c)
					};
					JsonNode reference = "Survived";
					obj2["status"] = new JsonArray(new ReadOnlySpan<JsonNode>(in reference));
					jsonArray2.Add(obj2);
				}
				else
				{
					jsonArray3 = jsonArray2;
					key = NewId(qid + "k" + c);
					jsonArray3.Add(Kill(key, c switch
					{
						'C' => "AnyPmc", 
						'B' => "Savage", 
						_ => "Any", 
					}));
				}
				if (flag4)
				{
					jsonArray2.Add(new JsonObject
					{
						["conditionType"] = "Location",
						["dynamicLocale"] = false,
						["id"] = NewId(qid + "l" + c),
						["target"] = jsonNode.DeepClone()
					});
				}
				jsonArray3 = fin;
				JsonObject jsonObject = new JsonObject();
				jsonObject["completeInSeconds"] = 0;
				jsonObject["conditionType"] = "CounterCreator";
				jsonObject["counter"] = new JsonObject
				{
					["conditions"] = jsonArray2,
					["id"] = NewId(qid + "n" + c)
				};
				jsonObject["doNotResetIfCounterCompleted"] = false;
				jsonObject["dynamicLocale"] = false;
				jsonObject["globalQuestCounterId"] = "";
				jsonObject["id"] = text4;
				jsonObject["index"] = fin.Count;
				jsonObject["isNecessary"] = false;
				jsonObject["isResetOnConditionFailed"] = false;
				jsonObject["oneSessionOnly"] = false;
				jsonObject["parentId"] = "";
				jsonObject["type"] = ((c == 'A') ? "Completion" : "Elimination");
				JsonObject jsonObject2 = jsonObject;
				jsonObject2["value"] = c switch
				{
					'C' => 2, 
					'B' => 3, 
					'A' => 1, 
					_ => 5, 
				};
				jsonObject["visibilityConditions"] = new JsonArray();
				jsonArray3.Add(jsonObject);
			}
		}
	}

	private static List<EliminationConfig> TuneElim(List<EliminationConfig> src)
	{
		return src.Select(delegate(EliminationConfig e)
		{
			List<ProbabilityObject<string, BossInfo>> list = e.Targets.Where((ProbabilityObject<string, BossInfo> t) => cfg.AllowBosses || t.Data == null || t.Data.IsBoss != true).ToList();
			List<ProbabilityObject<string, BossInfo>> list2 = ((cfg.KillTargets == "Scavs") ? list.Where((ProbabilityObject<string, BossInfo> t) => t.Key == "Savage" || isBoss(t)).ToList() : ((cfg.KillTargets == "PMCs") ? list.Where((ProbabilityObject<string, BossInfo> t) => t.Key == "AnyPmc" || isBoss(t)).ToList() : list));
			if (cfg.KillTargets == "PMCs" && !list2.Any((ProbabilityObject<string, BossInfo> t) => t.Key == "AnyPmc"))
			{
				list2.Insert(0, new ProbabilityObject<string, BossInfo>("AnyPmc", 1.0, new BossInfo
				{
					IsBoss = false,
					IsPmc = true
				}));
			}
			if (cfg.KillTargets == "Scavs" && !list2.Any((ProbabilityObject<string, BossInfo> t) => t.Key == "Savage"))
			{
				list2.Insert(0, new ProbabilityObject<string, BossInfo>("Savage", 1.0, new BossInfo
				{
					IsBoss = false
				}));
			}
			if (list2.Count == 0)
			{
				list2 = list;
			}
			return e with
			{
				Targets = list2,
				WeaponCategoryRequirementChance = ((cfg.WeaponCategoryChance >= 0) ? cfg.WeaponCategoryChance : e.WeaponCategoryRequirementChance),
				DistanceProbability = ((cfg.DistanceChance >= 0) ? ((double)cfg.DistanceChance) : e.DistanceProbability),
				MinDistance = ((cfg.MinDistance >= 0) ? ((double)cfg.MinDistance) : e.MinDistance),
				MaxDistance = Math.Max((cfg.MaxDistance >= 0) ? ((double)cfg.MaxDistance) : e.MaxDistance, (cfg.MinDistance >= 0) ? ((double)cfg.MinDistance) : e.MinDistance),
				SpecificLocationChance = ((cfg.SpecificLocationChance >= 0) ? cfg.SpecificLocationChance : e.SpecificLocationChance),
				MinKills = km(e.MinKills),
				MaxKills = km(e.MaxKills),
				MinPmcKills = km(e.MinPmcKills),
				MaxPmcKills = km(e.MaxPmcKills)
			};
		}).ToList();
		static bool isBoss(ProbabilityObject<string, BossInfo> t)
		{
			if (t.Data != null)
			{
				return t.Data.IsBoss == true;
			}
			return false;
		}
		static int km(int v)
		{
			return Math.Max(1, (int)Math.Round((double)v * cfg.KillCountMultiplier));
		}
	}

	private static RepeatableQuestTypesConfig TuneTypes(RepeatableQuestTypesConfig qc)
	{
		if (qc.Pickup == null)
		{
			qc = qc with
			{
				Pickup = s_pickup
			};
		}
		return qc with
		{
			Elimination = TuneElim(qc.Elimination),
			CompletionConfig = qc.CompletionConfig.Select((CompletionConfig c) => c with
			{
				RequiredItemsAreFiR = cfg.DeliveryFoundInRaid,
				RequestedItemCount = new MinMax<int>(dm(c.RequestedItemCount.Min), dm(c.RequestedItemCount.Max))
			}).ToList(),
			Pickup = ((qc.Pickup == null || qc.Pickup.ItemTypeToFetchWithMaxCount == null) ? qc.Pickup : qc.Pickup with
			{
				ItemTypeToFetchWithMaxCount = qc.Pickup.ItemTypeToFetchWithMaxCount.Select((PickupTypeWithMaxCount p) => p with
				{
					MinimumPickupCount = (p.MinimumPickupCount.HasValue ? new int?(Math.Max(1, (int)Math.Round((double)p.MinimumPickupCount.Value * cfg.PickupCountMultiplier))) : ((int?)null)),
					MaximumPickupCount = (p.MaximumPickupCount.HasValue ? new int?(Math.Max(1, (int)Math.Round((double)p.MaximumPickupCount.Value * cfg.PickupCountMultiplier))) : ((int?)null))
				}).ToList(),
				MaxItemFetchCount = (qc.Pickup.MaxItemFetchCount.HasValue ? new int?(Math.Max(1, (int)Math.Round((double)qc.Pickup.MaxItemFetchCount.Value * cfg.PickupCountMultiplier))) : ((int?)null))
			}),
			ExplorationConfig = qc.ExplorationConfig.Select((ExplorationConfig x) => (cfg.SpecificExitChance >= 0) ? x with
			{
				SpecificExits = x.SpecificExits with
				{
					Chance = cfg.SpecificExitChance
				}
			} : x).ToList()
		};
		static int dm(int v)
		{
			return Math.Max(1, (int)Math.Round((double)v * cfg.DeliveryCountMultiplier));
		}
	}

	private static List<string> TypeList()
	{
		List<string> list = new List<string>();
		for (int i = 0; i < cfg.WeightElimination; i++)
		{
			list.Add("Elimination");
		}
		for (int j = 0; j < cfg.WeightCompletion; j++)
		{
			list.Add("Completion");
		}
		for (int k = 0; k < cfg.WeightExploration; k++)
		{
			list.Add("Exploration");
		}
		if (s_pickup != null)
		{
			for (int l = 0; l < cfg.WeightPickup; l++)
			{
				list.Add("Pickup");
			}
		}
		if (list.Count == 0)
		{
			list.Add("Elimination");
		}
		return list;
	}

	public Task OnLoadAsync(CancellationToken cancellationToken)
	{
		LoadSettings();
		try
		{
			AddQuests();
			try
			{
				foreach (KeyValuePair<string, JsonNode> item in JsonNode.Parse(File.ReadAllText(System.IO.Path.Combine(ModFolder(), "db", "quests.json"))).AsObject())
				{
					object obj = item.Value?["conditions"]?["AvailableForFinish"];
					JsonArray jsonArray = (JsonArray)((obj is JsonArray) ? obj : null);
					if (jsonArray != null)
					{
						AddExtraObjective(item.Key, jsonArray, -4);
					}
				}
			}
			catch
			{
			}
			AddLocales();
		}
		catch (Exception ex)
		{
			logger.Error("[RefExtraQuests] loading failed, quests not added : " + ex, ex);
		}
		try
		{
			AddRefDailies();
		}
		catch (Exception ex2)
		{
			logger.Error("[RefExtraQuests] Ref dailies failed : " + ex2, ex2);
		}
		return Task.CompletedTask;
	}

	private static Type CoreType(string name)
	{
		return typeof(IOnLoad).Assembly.GetType(name, throwOnError: true);
	}

	private string ModFolder()
	{
		return System.IO.Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
	}

	private void AddQuests(bool quiet = false)
	{
		Type type = CoreType("SPTarkov.Server.Core.Models.Eft.Common.Tables.Quest");
		Type type2 = CoreType("SPTarkov.Server.Core.Models.Common.MongoId");
		Type type3 = typeof(Dictionary<, >).MakeGenericType(type2, type);
		IDictionary obj = (IDictionary)modHelper.GetType().GetMethods().First((MethodInfo m) => m.Name == "GetJsonDataFromFile" && m.IsGenericMethodDefinition && m.GetParameters().Length == 2)
			.MakeGenericMethod(type3)
			.Invoke(modHelper, new object[2]
			{
				PrepareQuestsFile(),
				"quests.json"
			});
		IDictionary dictionary = (IDictionary)templateTable.GetType().GetProperty("Quests").GetValue(templateTable);
		int num = 0;
		foreach (DictionaryEntry item in obj)
		{
			s_modQuestIds.Add(item.Key.ToString());
			dictionary[item.Key] = item.Value;
			num++;
		}
		if (ArenaFailed(templateTable, modHelper, ModFolder()))
		{
			logger.Warning(s_arenaError);
		}
		if (!quiet)
		{
			logger.Info($"[RefExtraQuests] {num} quests loaded");
		}
	}

	private static T Merge<T>(T dict, Dictionary<string, string> add) where T : class, IDictionary<string, string>
	{
		foreach (KeyValuePair<string, string> item in add)
		{
			dict[item.Key] = item.Value;
		}
		return dict;
	}

	private void AddLocales()
	{
		string path = System.IO.Path.Combine(ModFolder(), "db", "locales");
		Dictionary<string, string> dictionary = ReadLocale(System.IO.Path.Combine(path, "en.json")) ?? new Dictionary<string, string>();
		IDictionary obj = (IDictionary)localeTable.GetType().GetProperty("Global").GetValue(localeTable);
		MethodInfo method = typeof(RefExtraQuests).GetMethod("Merge", BindingFlags.Static | BindingFlags.NonPublic);
		int num = 0;
		IDictionaryEnumerator dictionaryEnumerator = obj.GetEnumerator();
		try
		{
			string[] value = null;
			while (dictionaryEnumerator.MoveNext())
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)dictionaryEnumerator.Current;
				string text = (string)dictionaryEntry.Key;
				Dictionary<string, string> dictionary2 = ReadLocale(System.IO.Path.Combine(path, text + ".json")) ?? new Dictionary<string, string>(dictionary);
				if (s_extraText.Count > 0)
				{
					string[] array = (ExtraTr.TryGetValue(text, out value) ? value : ExtraTr["en"]);
					foreach (KeyValuePair<string, int> item in s_extraText)
					{
						dictionary2[item.Key] = array[item.Value];
						dictionary[item.Key] = ExtraTr["en"][item.Value];
					}
				}
				object value2 = dictionaryEntry.Value;
				MethodInfo method2 = value2.GetType().GetMethod("AddTransformer");
				Type parameterType = method2.GetParameters()[0].ParameterType;
				Type type = parameterType.GetGenericArguments()[0];
				Closure firstArgument = new Closure(method.MakeGenericMethod(type), dictionary, dictionary2);
				Delegate obj2 = Delegate.CreateDelegate(parameterType, firstArgument, typeof(Closure).GetMethod("Invoke").MakeGenericMethod(type));
				method2.Invoke(value2, new object[1] { obj2 });
				num++;
			}
		}
		finally
		{
			IDisposable disposable = dictionaryEnumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
	}

	private Dictionary<string, string>? ReadLocale(string path)
	{
		if (!File.Exists(path))
		{
			return null;
		}
		return JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(path));
	}

	private static string DefaultKey()
	{
		Settings settings = cfg;
		cfg = new Settings();
		string result = RepeatKey();
		cfg = settings;
		return result;
	}

	private static string RepeatKey()
	{
		object[] array = new object[28]
		{
			cfg.DailyExtraObjectiveCount, cfg.WeeklyExtraObjectiveCount, cfg.KillTargets, cfg.WeaponCategoryChance, cfg.DistanceChance, cfg.MinDistance, cfg.MaxDistance, cfg.SpecificLocationChance, cfg.KillCountMultiplier, cfg.DeliveryFoundInRaid,
			cfg.DeliveryCountMultiplier, cfg.SpecificExitChance, cfg.PickupCountMultiplier, cfg.RefDailiesPerDay, cfg.RefWeekliesPerWeek, cfg.DailyGp, cfg.WeeklyGp, cfg.AllowBosses, null, null,
			null, null, null, null, null, null, null, null
		};
		_ = cfg;
		array[18] = 1.0;
		_ = cfg;
		array[19] = 1.0;
		_ = cfg;
		array[20] = 1.0;
		_ = cfg;
		array[21] = 1.0;
		array[22] = cfg.MinPlayerLevel;
		array[23] = cfg.FreeChanges;
		array[24] = cfg.WeightElimination;
		array[25] = cfg.WeightCompletion;
		array[26] = cfg.WeightExploration;
		array[27] = cfg.WeightPickup;
		return AddWeekly(string.Join("|", array));
	}

	private void AddRefDailies()
	{
		List<RepeatableQuestConfig> repeatableQuests = questConfig.RepeatableQuests;
		s_daily = repeatableQuests.FirstOrDefault((RepeatableQuestConfig r) => r.Name == "Daily");
		s_weekly = repeatableQuests.FirstOrDefault((RepeatableQuestConfig r) => r.Name == "Weekly");
		if (s_daily == null)
		{
			logger.Warning("[RefExtraQuests] Ref dailies : SPT Daily category not found, nothing added");
			return;
		}
		s_pickup = repeatableQuests.FirstOrDefault((RepeatableQuestConfig r) => r.QuestConfig?.Pickup?.ItemTypeToFetchWithMaxCount != null && r.QuestConfig.Pickup.ItemTypeToFetchWithMaxCount.Count > 0)?.QuestConfig.Pickup;
		try
		{
			RepeatableQuestTemplates repeatableQuestTemplates = questConfig.RepeatableQuestTemplates;
			MongoId value = default(MongoId);
			if (repeatableQuestTemplates?.Pmc != null && repeatableQuestTemplates.Scav != null && !repeatableQuestTemplates.Pmc.ContainsKey("Pickup") && repeatableQuestTemplates.Scav.TryGetValue("Pickup", out value))
			{
				repeatableQuestTemplates.Pmc["Pickup"] = value;
			}
		}
		catch
		{
		}
		s_refEntry = s_daily.TraderWhitelist.FirstOrDefault((TraderWhitelist t) => ((object)t.TraderId).ToString() == "6617beeaa9cfa777ca915b7c");
		if (s_refEntry == null)
		{
			TraderWhitelist traderWhitelist = s_daily.TraderWhitelist?.FirstOrDefault((TraderWhitelist t) => t.TraderId.ToString() == "54cb50c76803fa8b248b4571") ?? s_daily.TraderWhitelist?.FirstOrDefault();
			if (traderWhitelist != null)
			{
				s_refEntry = traderWhitelist with
				{
					TraderId = new MongoId("6617beeaa9cfa777ca915b7c"),
					Name = "ref"
				};
			}
		}
		if (s_refEntry == null)
		{
			logger.Warning("[RefExtraQuests] Ref dailies : Ref missing from SPT dailies, nothing added");
			return;
		}
		s_questConfig = questConfig;
		s_profileHelper = profileHelper;
		s_self = this;
		if (PatchRepeatables())
		{
			BuildRefCategories();
		}
	}

	private static void BuildRefCategories()
	{
		List<RepeatableQuestConfig> repeatableQuests = s_questConfig.RepeatableQuests;
		repeatableQuests.RemoveAll((RepeatableQuestConfig r) => r.Name == "Daily_Ref" || r.Name == "Weekly_Ref");
		RepeatableQuestConfig repeatableQuestConfig = s_daily;
		if (cfg.RefDailiesPerDay > 0)
		{
			RewardScaling rewardScaling = repeatableQuestConfig.RewardScaling with
			{
				GpCoins = ((IEnumerable<double>)repeatableQuestConfig.RewardScaling.GpCoins).Select((Func<double, double>)delegate
				{
					double dailyGp = cfg.DailyGp;
					_ = cfg;
					return dailyGp * 1.0;
				}).ToList(),
				Experience = repeatableQuestConfig.RewardScaling.Experience.Select(delegate(double x)
				{
					_ = cfg;
					return x * 1.0;
				}).ToList(),
				Reputation = repeatableQuestConfig.RewardScaling.Reputation.Select(delegate(double x)
				{
					_ = cfg;
					return x * 1.0;
				}).ToList(),
				Roubles = repeatableQuestConfig.RewardScaling.Roubles.Select(delegate(double r)
				{
					double num = r / 2.0;
					_ = cfg;
					return Math.Round(num * 1.0);
				}).ToList()
			};
			RepeatableQuestConfig repeatableQuestConfig2 = repeatableQuestConfig with
			{
				Id = new MongoId("67a5e0f1c2b3d4e5f6071829"),
				Name = "Daily_Ref",
				NumQuests = cfg.RefDailiesPerDay,
				MinPlayerLevel = Math.Max(repeatableQuestConfig.MinPlayerLevel, cfg.MinPlayerLevel),
				FreeChanges = cfg.FreeChanges,
				FreeChangesAvailable = cfg.FreeChanges,
				RewardScaling = rewardScaling,
				Types = TypeList()
			};
			List<TraderWhitelist> list = new List<TraderWhitelist>();
			list.Add(s_refEntry with
			{
				QuestTypes = new HashSet<string>(TypeList())
			});
			repeatableQuestConfig2.TraderWhitelist = list;
			repeatableQuestConfig2.QuestConfig = TuneTypes(repeatableQuestConfig.QuestConfig);
			repeatableQuests.Add(repeatableQuestConfig2);
		}
		RepeatableQuestConfig repeatableQuestConfig3 = s_weekly;
		if (cfg.RefWeekliesPerWeek > 0 && repeatableQuestConfig3 != null)
		{
			TraderWhitelist traderWhitelist = repeatableQuestConfig3.TraderWhitelist.FirstOrDefault((TraderWhitelist t) => ((object)t.TraderId).ToString() == "6617beeaa9cfa777ca915b7c") ?? s_refEntry;
			RewardScaling rewardScaling2 = repeatableQuestConfig3.RewardScaling with
			{
				GpCoins = ((IEnumerable<double>)repeatableQuestConfig3.RewardScaling.GpCoins).Select((Func<double, double>)delegate
				{
					double weeklyGp = cfg.WeeklyGp;
					_ = cfg;
					return weeklyGp * 1.0;
				}).ToList(),
				Experience = repeatableQuestConfig3.RewardScaling.Experience.Select(delegate(double x)
				{
					_ = cfg;
					return x * 1.0;
				}).ToList(),
				Reputation = repeatableQuestConfig3.RewardScaling.Reputation.Select(delegate(double x)
				{
					_ = cfg;
					return x * 1.0;
				}).ToList(),
				Roubles = repeatableQuestConfig3.RewardScaling.Roubles.Select(delegate(double r)
				{
					_ = cfg;
					return Math.Round(r * 1.0);
				}).ToList()
			};
			RepeatableQuestConfig repeatableQuestConfig4 = repeatableQuestConfig3 with
			{
				Id = new MongoId("67a5e0f1c2b3d4e5f607182a"),
				Name = "Weekly_Ref",
				NumQuests = cfg.RefWeekliesPerWeek,
				MinPlayerLevel = Math.Max(repeatableQuestConfig3.MinPlayerLevel, cfg.MinPlayerLevel),
				FreeChanges = cfg.FreeChanges,
				FreeChangesAvailable = cfg.FreeChanges,
				RewardScaling = rewardScaling2,
				Types = TypeListWeekly()
			};
			List<TraderWhitelist> list2 = new List<TraderWhitelist>();
			list2.Add(traderWhitelist with
			{
				QuestTypes = new HashSet<string>(TypeListWeekly())
			});
			repeatableQuestConfig4.TraderWhitelist = list2;
			repeatableQuestConfig4.QuestConfig = TuneTypes(repeatableQuestConfig3.QuestConfig);
			repeatableQuests.Add(repeatableQuestConfig4);
		}
	}

	private static void ReloadIfChanged()
	{
		try
		{
			if (s_self != null && s_configPath != null && File.Exists(s_configPath) && !(File.GetLastWriteTimeUtc(s_configPath) == s_cfgTime))
			{
				s_self.LoadSettings();
				BuildRefCategories();
				s_self.AddQuests(quiet: true);
			}
		}
		catch (Exception ex)
		{
			s_self?.Log.Warning("[RefExtraQuests] settings reload failed : " + ex.Message);
		}
	}

	private bool PatchRepeatables()
	{
		PatchKeepPickup();
		try
		{
			Harmony harmony = new Harmony("com.praedlab.refextraquests.refdailies");
			MethodInfo methodInfo = AccessTools.Method(typeof(RepeatableQuestController), "GetClientRepeatableQuests");
			if (methodInfo == null)
			{
				logger.Warning("[RefExtraQuests] Ref dailies disabled : SPT method not found");
				return false;
			}
			harmony.Patch(methodInfo, new HarmonyMethod(typeof(RefExtraQuests), "BeforeRepeatables"), null, null, new HarmonyMethod(typeof(RefExtraQuests), "AfterRepeatables"), null);
			MethodInfo methodInfo2 = AccessTools.Method(typeof(RepeatableQuestController), "TryGenerateRandomRepeatable");
			if (methodInfo2 != null)
			{
				harmony.Patch(methodInfo2, null, new HarmonyMethod(typeof(RefExtraQuests), "AfterGenerate"));
			}
			return true;
		}
		catch (Exception ex)
		{
			logger.Warning("[RefExtraQuests] Ref dailies disabled : " + ex.Message);
			return false;
		}
	}

	private static void BeforeRepeatables(MongoId sessionID)
	{
		Monitor.Enter(s_lock);
		try
		{
			s_removed.Clear();
			ReloadIfChanged();
			PmcData pmcData = s_profileHelper?.GetPmcProfile(sessionID);
			if (pmcData == null || pmcData.TradersInfo == null)
			{
				return;
			}
			if (s_resetPending)
			{
				s_resetPending = false;
				pmcData.Quests?.RemoveAll((QuestStatus q) => s_modQuestIds.Contains(((object)q.QId).ToString()));
				if (pmcData.RepeatableQuests != null)
				{
					foreach (PmcDataRepeatableQuest repeatableQuest in pmcData.RepeatableQuests)
					{
						if (repeatableQuest.Name == "Daily_Ref" || repeatableQuest.Name == "Weekly_Ref")
						{
							repeatableQuest.EndTime = 0L;
						}
					}
				}
				try
				{
					if (s_configPath != null && File.Exists(s_configPath))
					{
						JsonNode jsonNode = JsonNode.Parse(File.ReadAllText(s_configPath));
						jsonNode["resetQuests"] = false;
						File.WriteAllText(s_configPath, jsonNode.ToJsonString(new JsonSerializerOptions
						{
							WriteIndented = true
						}));
						s_cfgTime = File.GetLastWriteTimeUtc(s_configPath);
					}
				}
				catch
				{
				}
			}
			if (s_regen)
			{
				s_regen = false;
				if (pmcData.RepeatableQuests != null)
				{
					foreach (PmcDataRepeatableQuest repeatableQuest2 in pmcData.RepeatableQuests)
					{
						if (ShouldRegen(repeatableQuest2.Name) || ShouldRegen(repeatableQuest2.Name))
						{
							repeatableQuest2.EndTime = 0L;
						}
					}
				}
			}
			pmcData.RepeatableQuests?.RemoveAll((PmcDataRepeatableQuest r) => (r.Name == "Daily_Ref" || r.Name == "Weekly_Ref") && !s_questConfig.RepeatableQuests.Any((RepeatableQuestConfig c) => c.Name == r.Name));
			bool flag = false;
			foreach (KeyValuePair<MongoId, TraderInfo> item in pmcData.TradersInfo)
			{
				if (((object)item.Key).ToString() == "6617beeaa9cfa777ca915b7c")
				{
					flag = item.Value != null && item.Value.Unlocked == true;
					break;
				}
			}
			if (flag)
			{
				return;
			}
			foreach (RepeatableQuestConfig item2 in s_questConfig.RepeatableQuests.Where((RepeatableQuestConfig r) => r.Name == "Daily_Ref" || r.Name == "Weekly_Ref").ToList())
			{
				s_questConfig.RepeatableQuests.Remove(item2);
				s_removed.Add(item2);
			}
		}
		catch
		{
		}
	}

	private static void AfterGenerate(object __result, object questTypePool, RepeatableQuestConfig repeatableConfig)
	{
		AddTarcoins(__result, repeatableConfig);
		try
		{
			if (__result is RepeatableQuest rq && repeatableConfig != null && (repeatableConfig.Name == "Daily_Ref" || repeatableConfig.Name == "Weekly_Ref") && ((repeatableConfig.Name == "Daily_Ref") ? cfg.DailyExtraObjectiveCount : cfg.WeeklyExtraObjectiveCount) > 0)
			{
				AddExtraToRepeatable(rq, Math.Min(4, (repeatableConfig.Name == "Daily_Ref") ? cfg.DailyExtraObjectiveCount : cfg.WeeklyExtraObjectiveCount));
			}
		}
		catch
		{
		}
		try
		{
			if (__result == null && !(repeatableConfig == null) && (!(repeatableConfig.Name != "Daily_Ref") || !(repeatableConfig.Name != "Weekly_Ref")) && questTypePool != null)
			{
				Traverse.Create(questTypePool).Property("Types").SetValue(new List<string>());
			}
		}
		catch
		{
		}
	}

	private static string RandHex()
	{
		return Convert.ToHexString(RandomNumberGenerator.GetBytes(12)).ToLowerInvariant();
	}

	private static void AddExtraToRepeatable(RepeatableQuest rq, int count)
	{
		List<QuestCondition> list = rq.Conditions?.AvailableForFinish;
		if (list == null || list.Count == 0)
		{
			return;
		}
		bool flag = false;
		bool flag2 = false;
		List<string> list2 = null;
		foreach (QuestCondition item in list)
		{
			if (item.Counter?.Conditions == null)
			{
				continue;
			}
			foreach (QuestConditionCounterCondition condition in item.Counter.Conditions)
			{
				if (condition.ConditionType == "Kills")
				{
					flag = true;
				}
				else if (condition.ConditionType == "ExitStatus" || condition.ConditionType == "ExitName")
				{
					flag2 = true;
				}
				else if (condition.ConditionType == "Location" && list2 == null && condition.Target != null)
				{
					List<string> list3;
					if (!condition.Target.IsList)
					{
						list3 = new List<string>();
						list3.Add(condition.Target.Item);
					}
					else
					{
						list3 = condition.Target.List;
					}
					list2 = list3;
				}
			}
		}
		if (list2 != null && (list2.Count == 0 || list2.Contains("any")))
		{
			list2 = null;
		}
		string text = ((!flag) ? (flag2 ? "CBD" : "BACD") : "ACBD");
		int num = 0;
		string text2 = text;
		foreach (char c in text2)
		{
			if (num >= count)
			{
				break;
			}
			if (!(c == 'A' && flag2))
			{
				num++;
				List<QuestConditionCounterCondition> list4 = new List<QuestConditionCounterCondition>();
				if (c == 'A')
				{
					QuestConditionCounterCondition questConditionCounterCondition = new QuestConditionCounterCondition
					{
						Id = new MongoId(RandHex()),
						DynamicLocale = true,
						ConditionType = "ExitStatus"
					};
					List<string> list5 = new List<string>();
					list5.Add("Survived");
					questConditionCounterCondition.Status = list5;
					list4.Add(questConditionCounterCondition);
				}
				else
				{
					List<QuestConditionCounterCondition> list6 = list4;
					QuestConditionCounterCondition questConditionCounterCondition2 = new QuestConditionCounterCondition { Id = default, DynamicLocale = true, ConditionType = "Kills" };
					questConditionCounterCondition2.Id = new MongoId(RandHex());
					questConditionCounterCondition2.DynamicLocale = true;
					questConditionCounterCondition2.ConditionType = "Kills";
					QuestConditionCounterCondition questConditionCounterCondition3 = questConditionCounterCondition2;
					questConditionCounterCondition3.Target = new ListOrT<string>(null, c switch
					{
						'C' => "AnyPmc", 
						'B' => "Savage", 
						_ => "Any", 
					});
					questConditionCounterCondition2.Value = 1;
					questConditionCounterCondition2.CompareMethod = ">=";
					questConditionCounterCondition2.Distance = new CounterConditionDistance
					{
						Value = 0.0,
						CompareMethod = ">="
					};
					questConditionCounterCondition2.Weapon = new HashSet<string>();
					questConditionCounterCondition2.WeaponCaliber = new List<string>();
					questConditionCounterCondition2.SavageRole = new List<string>();
					questConditionCounterCondition2.BodyPartsWithEffects = new List<EnemyHealthEffect>();
					questConditionCounterCondition2.EnemyHealthEffects = new List<EnemyHealthEffect>();
					questConditionCounterCondition2.ResetOnSessionEnd = false;
					list6.Add(questConditionCounterCondition2);
				}
				if (list2 != null)
				{
					list4.Add(new QuestConditionCounterCondition
					{
						Id = new MongoId(RandHex()),
						DynamicLocale = true,
						ConditionType = "Location",
						Target = new ListOrT<string>(new List<string>(list2), null)
					});
				}
				int num2 = c switch
				{
					'C' => (list2 != null) ? 2 : 5, 
					'B' => (list2 == null) ? 1 : 4, 
					'A' => (list2 == null) ? 3 : 0, 
					_ => (list2 != null) ? 6 : 7, 
				};
				List<QuestCondition> list7 = list;
				QuestCondition questCondition = new QuestCondition { Id = default, DynamicLocale = false, ConditionType = "CounterCreator" };
				questCondition.Id = new MongoId("ef0e0" + num2.ToString("x") + RandHex().Substring(6));
				questCondition.Index = list.Count;
				questCondition.ConditionType = "CounterCreator";
				questCondition.DynamicLocale = false;
				questCondition.GlobalQuestCounterId = "";
				questCondition.ParentId = "";
				questCondition.VisibilityConditions = new List<VisibilityCondition>();
				questCondition.Type = ((c == 'A') ? "Completion" : "Elimination");
				QuestCondition questCondition2 = questCondition;
				questCondition2.Value = c switch
				{
					'C' => 2, 
					'B' => 3, 
					'A' => 1, 
					_ => 5, 
				};
				questCondition.OneSessionOnly = false;
				questCondition.IsResetOnConditionFailed = false;
				questCondition.IsNecessary = false;
				questCondition.DoNotResetIfCounterCompleted = false;
				questCondition.CompleteInSeconds = 0.0;
				questCondition.Counter = new QuestConditionCounter
				{
					Id = RandHex(),
					Conditions = list4
				};
				list7.Add(questCondition);
			}
		}
	}

	private static Exception AfterRepeatables(Exception __exception, List<PmcDataRepeatableQuest> __result)
	{
		try
		{
			foreach (RepeatableQuestConfig item in s_removed)
			{
				if (!s_questConfig.RepeatableQuests.Contains(item))
				{
					s_questConfig.RepeatableQuests.Add(item);
				}
			}
			s_removed.Clear();
		}
		catch
		{
		}
		finally
		{
			if (Monitor.IsEntered(s_lock))
			{
				Monitor.Exit(s_lock);
			}
		}
		return __exception;
	}

	static RefExtraQuests()
	{
		cfg = new Settings();
		ArenaTpl = new HashSet<string> { "665828f490486915542256c6", "66572bb3ac60f009f270d1df", "66572b3f6a723f7f005a066c" };
		s_extraText = new Dictionary<string, int>();
		ExtraTr = new Dictionary<string, string[]>
		{
			{
				"en",
				new string[8] { "Survive and extract from this location", "Eliminate Scavs on any location", "Eliminate PMC operatives on this location", "Survive and extract from any location", "Eliminate Scavs on this location", "Eliminate PMC operatives on any location", "Eliminate any enemies on this location", "Eliminate any enemies on any location" }
			},
			{
				"fr",
				new string[8] { "Survivre et s'extraire de cette zone", "Éliminer des Scavs sur n'importe quelle zone", "Éliminer des opérateurs PMC sur cette zone", "Survivre et s'extraire de n'importe quelle zone", "Éliminer des Scavs sur cette zone", "Éliminer des opérateurs PMC sur n'importe quelle zone", "Éliminer des ennemis de tout type sur cette zone", "Éliminer des ennemis de tout type sur n'importe quelle zone" }
			},
			{
				"ru",
				new string[8] { "Выжить и выйти с этой локации", "Ликвидировать Диких на любой локации", "Ликвидировать ЧВК на этой локации", "Выжить и выйти с любой локации", "Ликвидировать Диких на этой локации", "Ликвидировать ЧВК на любой локации", "Ликвидировать любых противников на этой локации", "Ликвидировать любых противников на любой локации" }
			},
			{
				"ge",
				new string[8] { "Überlebe und extrahiere aus diesem Gebiet", "Eliminiere Scavs in einem beliebigen Gebiet", "Eliminiere PMC-Operatoren in diesem Gebiet", "Überlebe und extrahiere aus einem beliebigen Gebiet", "Eliminiere Scavs in diesem Gebiet", "Eliminiere PMC-Operatoren in einem beliebigen Gebiet", "Eliminiere beliebige Feinde in diesem Gebiet", "Eliminiere beliebige Feinde in einem beliebigen Gebiet" }
			},
			{
				"es",
				new string[8] { "Sobrevive y extrae de esta zona", "Elimina Scavs en cualquier zona", "Elimina operadores PMC en esta zona", "Sobrevive y extrae de cualquier zona", "Elimina Scavs en esta zona", "Elimina operadores PMC en cualquier zona", "Elimina enemigos de cualquier tipo en esta zona", "Elimina enemigos de cualquier tipo en cualquier zona" }
			},
			{
				"es-mx",
				new string[8] { "Sobrevive y extrae de esta zona", "Elimina Scavs en cualquier zona", "Elimina operadores PMC en esta zona", "Sobrevive y extrae de cualquier zona", "Elimina Scavs en esta zona", "Elimina operadores PMC en cualquier zona", "Elimina enemigos de cualquier tipo en esta zona", "Elimina enemigos de cualquier tipo en cualquier zona" }
			},
			{
				"ch",
				new string[8] { "在此地图存活并撤离", "在任意地图消灭Scav", "在此地图消灭PMC", "在任意地图存活并撤离", "在此地图消灭Scav", "在任意地图消灭PMC", "在此地图消灭任意敌人", "在任意地图消灭任意敌人" }
			},
			{
				"jp",
				new string[8] { "このロケーションで生存して脱出する", "任意のロケーションでScavを排除する", "このロケーションでPMCを排除する", "任意のロケーションで生存して脱出する", "このロケーションでScavを排除する", "任意のロケーションでPMCを排除する", "このロケーションで任意の敵を排除する", "任意のロケーションで任意の敵を排除する" }
			},
			{
				"kr",
				new string[8] { "이 지역에서 생존하여 탈출", "아무 지역에서나 스캐브 제거", "이 지역에서 PMC 제거", "아무 지역에서나 생존하여 탈출", "이 지역에서 스캐브 제거", "아무 지역에서나 PMC 제거", "이 지역에서 모든 적 제거", "아무 지역에서나 모든 적 제거" }
			},
			{
				"pl",
				new string[8] { "Przeżyj i ewakuuj się z tej lokacji", "Wyeliminuj Scavów na dowolnej lokacji", "Wyeliminuj operatorów PMC na tej lokacji", "Przeżyj i ewakuuj się z dowolnej lokacji", "Wyeliminuj Scavów na tej lokacji", "Wyeliminuj operatorów PMC na dowolnej lokacji", "Wyeliminuj dowolnych wrogów na tej lokacji", "Wyeliminuj dowolnych wrogów na dowolnej lokacji" }
			},
			{
				"po",
				new string[8] { "Sobreviva e extraia deste local", "Elimine Scavs em qualquer local", "Elimine operadores PMC neste local", "Sobreviva e extraia de qualquer local", "Elimine Scavs neste local", "Elimine operadores PMC em qualquer local", "Elimine inimigos de qualquer tipo neste local", "Elimine inimigos de qualquer tipo em qualquer local" }
			},
			{
				"cz",
				new string[8] { "Přežij a extrahuj se z této lokace", "Zlikviduj Scavy na libovolné lokaci", "Zlikviduj operátory PMC na této lokaci", "Přežij a extrahuj se z libovolné lokace", "Zlikviduj Scavy na této lokaci", "Zlikviduj operátory PMC na libovolné lokaci", "Zlikviduj libovolné nepřátele na této lokaci", "Zlikviduj libovolné nepřátele na libovolné lokaci" }
			},
			{
				"tu",
				new string[8] { "Bu bölgede hayatta kal ve tahliye ol", "Herhangi bir bölgede Scav etkisiz hâle getir", "Bu bölgede PMC operatörlerini etkisiz hâle getir", "Herhangi bir bölgede hayatta kal ve tahliye ol", "Bu bölgede Scav etkisiz hâle getir", "Herhangi bir bölgede PMC operatörlerini etkisiz hâle getir", "Bu bölgede her türlü düşmanı etkisiz hâle getir", "Herhangi bir bölgede her türlü düşmanı etkisiz hâle getir" }
			},
			{
				"it",
				new string[8] { "Sopravvivi ed estrai da questa zona", "Elimina Scav in qualsiasi zona", "Elimina operatori PMC in questa zona", "Sopravvivi ed estrai da qualsiasi zona", "Elimina Scav in questa zona", "Elimina operatori PMC in qualsiasi zona", "Elimina nemici di qualsiasi tipo in questa zona", "Elimina nemici di qualsiasi tipo in qualsiasi zona" }
			},
			{
				"hu",
				new string[8] { "Éld túl és menekülj ki erről a helyszínről", "Iktass ki Scaveket bármelyik helyszínen", "Iktass ki PMC operátorokat ezen a helyszínen", "Éld túl és menekülj ki bármelyik helyszínről", "Iktass ki Scaveket ezen a helyszínen", "Iktass ki PMC operátorokat bármelyik helyszínen", "Iktass ki bármilyen ellenséget ezen a helyszínen", "Iktass ki bármilyen ellenséget bármelyik helyszínen" }
			},
			{
				"ro",
				new string[8] { "Supraviețuiește și extrage-te din această locație", "Elimină Scavi în orice locație", "Elimină operatori PMC în această locație", "Supraviețuiește și extrage-te din orice locație", "Elimină Scavi în această locație", "Elimină operatori PMC în orice locație", "Elimină inamici de orice tip în această locație", "Elimină inamici de orice tip în orice locație" }
			},
			{
				"sk",
				new string[8] { "Prežiť a extrahovať sa z tejto lokality", "Zlikvidovať Scavov na ľubovoľnej lokalite", "Zlikvidovať operátorov PMC na tejto lokalite", "Prežiť a extrahovať sa z ľubovoľnej lokality", "Zlikvidovať Scavov na tejto lokalite", "Zlikvidovať operátorov PMC na ľubovoľnej lokalite", "Zlikvidovať ľubovoľných nepriateľov na tejto lokalite", "Zlikvidovať ľubovoľných nepriateľov na ľubovoľnej lokalite" }
			}
		};
		s_removed = new List<RepeatableQuestConfig>();
		s_lock = new object();
		s_modQuestIds = new HashSet<string>();
	}

	private static void MarkRegen(string a, string b)
	{
		if (!s_regen)
		{
			s_regenDaily = false;
			s_regenWeekly = false;
		}
		string[] array = a.Split('|');
		string[] array2 = b.Split('|');
		for (int i = 0; i < array2.Length; i++)
		{
			if (array.Length == array2.Length && array[i] == array2[i])
			{
				continue;
			}
			if (i != 1 && i != 14 && i != 16 && (i < 28 || i == 32))
			{
				s_regenDaily = true;
			}
			switch (i)
			{
			case 0:
			case 13:
			case 15:
			case 24:
			case 25:
			case 26:
			case 27:
				continue;
			}
			if (i != 32)
			{
				s_regenWeekly = true;
			}
		}
	}

	private static bool ShouldRegen(string name)
	{
		if (name == "Daily_Ref")
		{
			return s_regenDaily;
		}
		if (name == "Weekly_Ref")
		{
			return s_regenWeekly;
		}
		return false;
	}

	private static void PatchKeepPickup()
	{
		try
		{
			Type type = typeof(IOnLoad).Assembly.GetType("SPTarkov.Server.Core.DisabledModdedContent.Handlers.QuestContentHandler");
			MethodInfo methodInfo = ((type == null) ? null : AccessTools.Method(type, "IsBrokenRepeatable"));
			if (methodInfo == null)
			{
				s_self.Log.Warning("[RefExtraQuests] Ref pickup tasks : SPT method not found, they may be lost on restart");
			}
			else
			{
				new Harmony("com.praedlab.refextraquests.keeppickup").Patch(methodInfo, null, new HarmonyMethod(typeof(RefExtraQuests), "KeepPickup"));
			}
		}
		catch (Exception ex)
		{
			s_self.Log.Warning("[RefExtraQuests] Ref pickup tasks may be lost on restart : " + ex.Message);
		}
	}

	private static void KeepPickup(RepeatableQuest quest, ref bool __result)
	{
		if (!__result || quest == null)
		{
			return;
		}
		try
		{
			if (quest.TraderId.ToString() != "6617beeaa9cfa777ca915b7c" || !IsRefPickup(quest))
			{
				return;
			}
			if (quest.Rewards != null && quest.Rewards.TryGetValue("Success", out List<Reward> value))
			{
				foreach (Reward item in value)
				{
					if (item.Type != RewardType.Item || item.Items == null)
					{
						continue;
					}
					foreach (Item item2 in item.Items)
					{
						if (!s_self.Templates.Items.ContainsKey(item2.Template))
						{
							return;
						}
					}
				}
			}
			__result = false;
		}
		catch
		{
		}
	}

	private static bool IsRefPickup(RepeatableQuest quest)
	{
		if (s_pickup == null || quest.Conditions == null || quest.Conditions.AvailableForFinish == null)
		{
			return false;
		}
		foreach (QuestCondition item in quest.Conditions.AvailableForFinish)
		{
			if (item.ConditionType != "FindItem" || item.Target == null || item.Target.List == null)
			{
				continue;
			}
			foreach (string item2 in item.Target.List)
			{
				foreach (PickupTypeWithMaxCount item3 in s_pickup.ItemTypeToFetchWithMaxCount)
				{
					if (item3.ItemType.ToString() == item2)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	private static string AddWeekly(string key)
	{
		return string.Join("|", key, cfg.WeeklyWeightElimination.ToString(), cfg.WeeklyWeightCompletion.ToString(), cfg.WeeklyWeightExploration.ToString(), cfg.WeeklyWeightPickup.ToString(), cfg.DailyTarcoins.ToString(), cfg.WeeklyTarcoins.ToString());
	}

	private static List<string> TypeListWeekly()
	{
		List<string> list = new List<string>();
		for (int i = 0; i < cfg.WeeklyWeightElimination; i++)
		{
			list.Add("Elimination");
		}
		for (int j = 0; j < cfg.WeeklyWeightCompletion; j++)
		{
			list.Add("Completion");
		}
		for (int k = 0; k < cfg.WeeklyWeightExploration; k++)
		{
			list.Add("Exploration");
		}
		if (s_pickup != null)
		{
			for (int l = 0; l < cfg.WeeklyWeightPickup; l++)
			{
				list.Add("Pickup");
			}
		}
		if (list.Count == 0)
		{
			list.Add("Elimination");
		}
		return list;
	}

	private static void AddTarcoins(object result, RepeatableQuestConfig config)
	{
		try
		{
			RepeatableQuest repeatableQuest = result as RepeatableQuest;
			if (repeatableQuest == null || config == null || repeatableQuest.Rewards == null)
			{
				return;
			}
			int num = ((config.Name == "Daily_Ref") ? Math.Min(1000, cfg.DailyTarcoins) : ((config.Name == "Weekly_Ref") ? Math.Min(5000, cfg.WeeklyTarcoins) : 0));
			if (num <= 0 || !repeatableQuest.Rewards.TryGetValue("Success", out List<Reward> value))
			{
				return;
			}
			List<string> list = new List<string>();
			foreach (Reward item in value)
			{
				if (item.GameMode != null)
				{
					list.AddRange(item.GameMode);
					break;
				}
			}
			Reward reward = new Reward();
			reward.Id = new MongoId();
			reward.Unknown = false;
			reward.GameMode = list;
			reward.AvailableInGameEditions = new HashSet<string>();
			reward.Index = value.Count;
			reward.Value = num;
			reward.Type = RewardType.Tarcoin;
			value.Add(reward);
		}
		catch
		{
		}
	}

	private static void QuestCoins(TemplateTable table)
	{
		int num = Math.Min(1000, cfg.QuestTarcoins);
		foreach (string s_modQuestId in s_modQuestIds)
		{
			if (!table.Quests.TryGetValue(new MongoId(s_modQuestId), out Quest value) || value == null || value.Rewards == null || !value.Rewards.TryGetValue("Success", out List<Reward> value2) || value2 == null)
			{
				continue;
			}
			for (int num2 = value2.Count - 1; num2 >= 0; num2--)
			{
				if (value2[num2].Type == RewardType.Tarcoin)
				{
					value2.RemoveAt(num2);
				}
			}
			if (num <= 0)
			{
				continue;
			}
			List<string> list = new List<string>();
			foreach (Reward item in value2)
			{
				if (item.GameMode != null)
				{
					list.AddRange(item.GameMode);
					break;
				}
			}
			if (list.Count == 0)
			{
				list.Add("regular");
				list.Add("pve");
			}
			Reward reward = new Reward();
			reward.Id = new MongoId();
			reward.Unknown = false;
			reward.GameMode = list;
			reward.AvailableInGameEditions = new HashSet<string>();
			reward.Index = value2.Count;
			reward.Value = num;
			reward.Type = RewardType.Tarcoin;
			value2.Add(reward);
		}
	}

	private static void ReworkArena(TemplateTable table, ModHelper helper, string folder)
	{
		string text = System.IO.Path.Combine(folder, "db");
		if (!File.Exists(System.IO.Path.Combine(text, "arena.json")))
		{
			return;
		}
		if (s_arenaBase == null)
		{
			s_arenaBase = new Dictionary<string, object[]>();
		}
		Dictionary<string, List<QuestCondition>> jsonDataFromFile = helper.GetJsonDataFromFile<Dictionary<string, List<QuestCondition>>>(text, "arena.json");
		Dictionary<string, Dictionary<string, string>> dictionary = new Dictionary<string, Dictionary<string, string>>();
		Dictionary<string, Dictionary<string, string>> dictionary2 = new Dictionary<string, Dictionary<string, string>>();
		string path = System.IO.Path.Combine(text, "arena_texts.json");
		if (File.Exists(path))
		{
			dictionary2 = JsonSerializer.Deserialize<Dictionary<string, Dictionary<string, string>>>(File.ReadAllText(path));
		}
		foreach (KeyValuePair<string, List<QuestCondition>> item in jsonDataFromFile)
		{
			if (!table.Quests.TryGetValue(new MongoId(item.Key), out Quest value) || value == null)
			{
				continue;
			}
			if (!s_arenaBase.TryGetValue(item.Key, out var value2))
			{
				value2 = new object[1] { value.Conditions.AvailableForFinish };
				s_arenaBase[item.Key] = value2;
			}
			value.Conditions.AvailableForFinish = ((item.Value.Count > 0) ? item.Value : ((List<QuestCondition>)value2[0]));
			value.Conditions.Fail = new List<QuestCondition>();
			value.ProgressSource = "eft";
			value.GameModes = new List<string>();
			value.ArenaLocations = new List<string>();
			if (value.Localization == null)
			{
				continue;
			}
			foreach (KeyValuePair<string, Dictionary<string, string>> item2 in value.Localization)
			{
				if (item2.Value == null)
				{
					continue;
				}
				if (!dictionary2.TryGetValue(item2.Key, out var value3) && !dictionary2.TryGetValue("en", out value3))
				{
					value3 = new Dictionary<string, string>();
				}
				List<QuestCondition> list = (List<QuestCondition>)value2[0];
				for (int i = 0; i < 3 + list.Count; i++)
				{
					string key = ((i > 2) ? list[i - 3].Id.ToString() : (item.Key + i switch
					{
						1 => " successMessageText", 
						0 => " description", 
						_ => " name", 
					}));
					if (value3.TryGetValue(key, out var value4))
					{
						item2.Value[key] = value4;
					}
				}
				if (!dictionary.TryGetValue(item2.Key, out var value5))
				{
					string path2 = System.IO.Path.Combine(text, "locales", item2.Key + ".json");
					if (!File.Exists(path2))
					{
						path2 = System.IO.Path.Combine(text, "locales", "en.json");
					}
					value5 = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(path2));
					dictionary[item2.Key] = value5;
				}
				foreach (QuestCondition item3 in item.Value)
				{
					if (value5.TryGetValue(item3.Id.ToString(), out var value6))
					{
						item2.Value[item3.Id.ToString()] = value6;
					}
				}
			}
		}
	}

	private static bool ArenaFailed(TemplateTable table, ModHelper helper, string folder)
	{
		s_arenaError = null;
		try
		{
			QuestCoins(table);
			ReworkArena(table, helper, folder);
		}
		catch (Exception ex)
		{
			s_arenaError = "[RefExtraQuests] Arena quest rework failed : " + ex.Message;
		}
		return s_arenaError != null;
	}
}
