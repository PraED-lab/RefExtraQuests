using System;
using System.Collections.Generic;

namespace RefExtraQuestsConfig;

internal static class Tr
{
	internal static readonly Dictionary<string, string[]> Extra;

	internal static string[] Keys;

	internal static readonly Dictionary<string, string[]> Sections;

	internal static readonly Dictionary<string, string[]> Items;

	static Tr()
	{
		Extra = new Dictionary<string, string[]>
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
		Keys = new string[34]
		{
			"refDailiesPerDay", "refWeekliesPerWeek", "dailyGp", "weeklyGp", "allowBosses", "minPlayerLevel", "freeChanges", "gpMultiplier", "roublesMultiplier", "dollarsEurosMultiplier",
			"xpMultiplier", "standingMultiplier", "arenaCrates", "headshotObjectives", "extraObjectiveCount", "objectiveCountMultiplier", "weightElimination", "weightCompletion", "weightExploration", "weightPickup",
			"killTargets", "killCountMultiplier", "weaponCategoryChance", "distanceChance", "minDistance", "maxDistance", "specificLocationChance", "deliveryFoundInRaid", "deliveryCountMultiplier", "specificExitChance",
			"pickupCountMultiplier", "dailyExtraObjectiveCount", "weeklyExtraObjectiveCount", "resetQuests"
		};
		Sections = new Dictionary<string, string[]>
		{
			{
				"fr",
				new string[8] { "1. Journalières et hebdos de Ref", "2. Récompenses", "3. Objectifs", "4. Types de quêtes journalières et hebdos", "5. Détails des journalières et hebdos de Ref", "6. Maintenance", "(appliqué en direct)", "(appliqué au prochain lancement)" }
			},
			{
				"ru",
				new string[8] { "1. Ежедневные и еженедельные Рефа", "2. Награды", "3. Цели", "4. Типы ежедневных и еженедельных", "5. Детали ежедневных и еженедельных Рефа", "6. Обслуживание", "(применяется сразу)", "(применяется при следующем запуске)" }
			},
			{
				"ge",
				new string[8] { "1. Ref-Tages- und Wochenaufgaben", "2. Belohnungen", "3. Ziele", "4. Aufgabentypen", "5. Details der Ref-Aufgaben", "6. Wartung", "(sofort angewendet)", "(beim nächsten Spielstart angewendet)" }
			},
			{
				"es",
				new string[8] { "1. Diarias y semanales de Ref", "2. Recompensas", "3. Objetivos", "4. Tipos de misiones diarias y semanales", "5. Detalles de diarias y semanales de Ref", "6. Mantenimiento", "(se aplica al instante)", "(se aplica en el próximo inicio)" }
			},
			{
				"it",
				new string[8] { "1. Giornaliere e settimanali di Ref", "2. Ricompense", "3. Obiettivi", "4. Tipi di missioni", "5. Dettagli delle missioni di Ref", "6. Manutenzione", "(applicato subito)", "(applicato al prossimo avvio)" }
			},
			{
				"po",
				new string[8] { "1. Diárias e semanais do Ref", "2. Recompensas", "3. Objetivos", "4. Tipos de missões", "5. Detalhes das missões do Ref", "6. Manutenção", "(aplicado na hora)", "(aplicado no próximo início)" }
			},
			{
				"pl",
				new string[8] { "1. Dzienne i tygodniowe Refa", "2. Nagrody", "3. Cele", "4. Typy zadań", "5. Szczegóły zadań Refa", "6. Konserwacja", "(stosowane od razu)", "(stosowane przy następnym uruchomieniu)" }
			},
			{
				"cz",
				new string[8] { "1. Denní a týdenní úkoly Refa", "2. Odměny", "3. Cíle", "4. Typy úkolů", "5. Podrobnosti úkolů Refa", "6. Údržba", "(použito ihned)", "(použito při dalším spuštění)" }
			},
			{
				"sk",
				new string[8] { "1. Denné a týždenné úlohy Refa", "2. Odmeny", "3. Ciele", "4. Typy úloh", "5. Podrobnosti úloh Refa", "6. Údržba", "(použité ihneď)", "(použité pri ďalšom spustení)" }
			},
			{
				"hu",
				new string[8] { "1. Ref napi és heti feladatai", "2. Jutalmak", "3. Célok", "4. Feladattípusok", "5. Ref feladatainak részletei", "6. Karbantartás", "(azonnal érvényes)", "(a következő indításkor érvényes)" }
			},
			{
				"ro",
				new string[8] { "1. Misiuni zilnice și săptămânale Ref", "2. Recompense", "3. Obiective", "4. Tipuri de misiuni", "5. Detalii misiuni Ref", "6. Întreținere", "(aplicat imediat)", "(aplicat la următoarea pornire)" }
			},
			{
				"tu",
				new string[8] { "1. Ref günlük ve haftalık görevleri", "2. Ödüller", "3. Hedefler", "4. Görev türleri", "5. Ref görev ayrıntıları", "6. Bakım", "(anında uygulanır)", "(bir sonraki açılışta uygulanır)" }
			},
			{
				"ch",
				new string[8] { "1. Ref 每日与每周任务", "2. 奖励", "3. 目标", "4. 任务类型", "5. Ref 任务细节", "6. 维护", "（即时生效）", "（下次启动游戏时生效）" }
			},
			{
				"jp",
				new string[8] { "1. Ref のデイリー/ウィークリー", "2. 報酬", "3. 目標", "4. タスクの種類", "5. Ref タスクの詳細", "6. メンテナンス", "（即時反映）", "（次回起動時に反映）" }
			},
			{
				"kr",
				new string[8] { "1. Ref 일일 및 주간 임무", "2. 보상", "3. 목표", "4. 임무 유형", "5. Ref 임무 세부 설정", "6. 유지 관리", "(즉시 적용)", "(다음 실행 시 적용)" }
			},
			{
				"es-mx",
				new string[8] { "1. Diarias y semanales de Ref", "2. Recompensas", "3. Objetivos", "4. Tipos de misiones diarias y semanales", "5. Detalles de diarias y semanales de Ref", "6. Mantenimiento", "(se aplica al instante)", "(se aplica en el próximo inicio)" }
			}
		};
		Items = new Dictionary<string, string[]>
		{
			{
				"fr",
				new string[68]
				{
					"Journalières par jour", "Nombre de journalières de Ref (0 = aucune)", "Hebdos par semaine", "Nombre d'hebdos de Ref (0 = aucune)", "GP par journalière", "GP de base d'une journalière de Ref (SPT le baisse un peu selon la difficulté)", "GP par hebdo", "GP de base d'une hebdo de Ref", "Autoriser les boss", "Autorise les kills de boss dans les journalières et hebdos de Ref",
					"Niveau minimum du joueur", "Niveau requis avant l'apparition des journalières et hebdos de Ref", "Remplacements gratuits", "Journalières/hebdos de Ref remplaçables gratuitement", "Multiplicateur de GP", "Multiplie les récompenses en GP", "Multiplicateur de roubles", "Multiplie les récompenses en roubles", "Multiplicateur dollars/euros", "Multiplie les récompenses en dollars et euros",
					"Multiplicateur d'XP", "Multiplie les récompenses d'expérience", "Multiplicateur de réputation Ref", "Multiplie les récompenses de réputation", "Caisses d'Arena", "Garde les caisses d'Arena dans les récompenses", "Objectifs headshot", "Désactivé = les kills à la tête acceptent toute partie du corps", "Objectifs en plus (196 quêtes)", "Ajoute jusqu'à 4 objectifs aux quêtes du mod, sans contrainte : survivre et s'extraire, 3 Scavs, 2 PMC, 5 ennemis de tout type (0 = aucun)",
					"Multiplicateur d'objectifs", "Multiplie les kills et objets demandés par les quêtes du mod", "Poids élimination", "Part des quêtes de kills (0 = jamais)", "Poids livraison", "Part des quêtes de livraison (0 = jamais)", "Poids exploration", "Part des quêtes d'extraction (0 = jamais)", "Poids ramassage", "Part des quêtes d'objets à trouver (0 = jamais)",
					"Cibles", "Qui tuer dans les quêtes d'élimination", "Multiplicateur de kills", "Multiplie le nombre de kills demandés", "Chance de type d'arme (%)", "Chance qu'un type d'arme soit imposé (-1 = valeur de SPT)", "Chance de distance (%)", "Chance qu'une distance de kill soit imposée (-1 = valeur de SPT)", "Distance minimum (m)", "Distance de kill imposée la plus courte (-1 = valeur de SPT)",
					"Distance maximum (m)", "Distance de kill imposée la plus longue (-1 = valeur de SPT)", "Chance de zone (%)", "Chance que les kills se fassent dans une zone précise (-1 = valeur de SPT)", "Livraisons trouvées en raid", "Les objets livrés doivent être trouvés en raid", "Multiplicateur de livraison", "Multiplie le nombre d'objets demandés", "Chance d'extraction précise (%)", "Chance qu'une extraction soit imposée (-1 = valeur de SPT)",
					"Multiplicateur de ramassage", "Multiplie le nombre d'objets à trouver", "Objectifs en plus (journalières)", "Ajoute jusqu'à 4 objectifs aux journalières de Ref, sans contrainte : survivre et s'extraire, 3 Scavs, 2 PMC, 5 ennemis de tout type (0 = aucun)", "Objectifs en plus (hebdos)", "Ajoute jusqu'à 4 objectifs aux hebdos de Ref, sans contrainte : survivre et s'extraire, 3 Scavs, 2 PMC, 5 ennemis de tout type (0 = aucun)", "Remettre à zéro les quêtes de Ref", "Cocher pour recommencer toutes les quêtes de Ref du mod (progression perdue, récompenses reçues gardées). Se décoche tout seul"
				}
			},
			{
				"ru",
				new string[68]
				{
					"Ежедневных в день", "Число ежедневных Рефа (0 = нет)", "Еженедельных в неделю", "Число еженедельных Рефа (0 = нет)", "GP за ежедневную", "Базовые GP за ежедневную Рефа (SPT немного снижает по сложности)", "GP за еженедельную", "Базовые GP за еженедельную Рефа", "Разрешить боссов", "Разрешить убийства боссов в заданиях Рефа",
					"Минимальный уровень", "Уровень игрока, с которого появляются задания Рефа", "Бесплатные замены", "Сколько заданий Рефа можно заменить бесплатно", "Множитель GP", "Умножает награды в GP", "Множитель рублей", "Умножает награды в рублях", "Множитель долларов/евро", "Умножает награды в долларах и евро",
					"Множитель опыта", "Умножает награды опытом", "Множитель репутации Рефа", "Умножает награды репутацией", "Ящики Арены", "Оставить ящики Арены в наградах", "Цели в голову", "Выкл = убийства в голову засчитываются в любую часть тела", "Дополнительные цели (196 заданий)", "Добавляет до 4 целей к заданиям мода без ограничений: выжить и выйти, 3 Диких, 2 ЧВК, 5 любых противников (0 = нет)",
					"Множитель целей", "Умножает число убийств и предметов в заданиях мода", "Вес ликвидации", "Доля заданий на убийства (0 = никогда)", "Вес доставки", "Доля заданий на доставку (0 = никогда)", "Вес разведки", "Доля заданий на выход (0 = никогда)", "Вес поиска", "Доля заданий на поиск предметов (0 = никогда)",
					"Цели", "Кого убивать в заданиях на ликвидацию", "Множитель убийств", "Умножает число требуемых убийств", "Шанс типа оружия (%)", "Шанс, что тип оружия будет задан (-1 = значение SPT)", "Шанс дистанции (%)", "Шанс, что дистанция убийства будет задана (-1 = значение SPT)", "Мин. дистанция (м)", "Самая короткая заданная дистанция (-1 = значение SPT)",
					"Макс. дистанция (м)", "Самая длинная заданная дистанция (-1 = значение SPT)", "Шанс зоны (%)", "Шанс, что убийства нужны в конкретной зоне (-1 = значение SPT)", "Доставка найденного в рейде", "Доставляемые предметы должны быть найдены в рейде", "Множитель доставки", "Умножает число требуемых предметов", "Шанс конкретного выхода (%)", "Шанс, что выход будет задан (-1 = значение SPT)",
					"Множитель поиска", "Умножает число предметов для поиска", "Дополнительные цели (ежедневные)", "Добавляет до 4 целей к ежедневным Рефа без ограничений: выжить и выйти, 3 Диких, 2 ЧВК, 5 любых противников (0 = нет)", "Дополнительные цели (еженедельные)", "Добавляет до 4 целей к еженедельным Рефа без ограничений: выжить и выйти, 3 Диких, 2 ЧВК, 5 любых противников (0 = нет)", "Сбросить задания Рефа", "Отметьте, чтобы начать все задания Рефа мода заново (прогресс теряется, полученные награды остаются). Снимается сам"
				}
			},
			{
				"ge",
				new string[68]
				{
					"Tagesaufgaben pro Tag", "Anzahl der Ref-Tagesaufgaben (0 = keine)", "Wochenaufgaben pro Woche", "Anzahl der Ref-Wochenaufgaben (0 = keine)", "GP pro Tagesaufgabe", "Basis-GP einer Ref-Tagesaufgabe (SPT senkt sie je nach Schwierigkeit etwas)", "GP pro Wochenaufgabe", "Basis-GP einer Ref-Wochenaufgabe", "Bosse erlauben", "Erlaubt Boss-Kills in Ref-Aufgaben",
					"Mindeststufe", "Spielerstufe, ab der Ref-Aufgaben erscheinen", "Kostenlose Wechsel", "Ref-Aufgaben, die kostenlos ersetzt werden können", "GP-Multiplikator", "Multipliziert GP-Belohnungen", "Rubel-Multiplikator", "Multipliziert Rubel-Belohnungen", "Dollar/Euro-Multiplikator", "Multipliziert Dollar- und Euro-Belohnungen",
					"XP-Multiplikator", "Multipliziert Erfahrungsbelohnungen", "Ref-Ansehen-Multiplikator", "Multipliziert Ansehensbelohnungen", "Arena-Kisten", "Arena-Kisten in den Belohnungen behalten", "Kopfschuss-Ziele", "Aus = Kopfschuss-Kills zählen bei jedem Körperteil", "Zusätzliche Ziele (196 Aufgaben)", "Fügt den Mod-Aufgaben bis zu 4 Ziele ohne Auflagen hinzu: überleben und extrahieren, 3 Scavs, 2 PMC, 5 beliebige Feinde (0 = keine)",
					"Ziel-Multiplikator", "Multipliziert die Kills und Gegenstände der Mod-Aufgaben", "Gewicht Eliminierung", "Anteil der Kill-Aufgaben (0 = nie)", "Gewicht Lieferung", "Anteil der Lieferaufgaben (0 = nie)", "Gewicht Erkundung", "Anteil der Extraktionsaufgaben (0 = nie)", "Gewicht Suche", "Anteil der Suchaufgaben (0 = nie)",
					"Ziele", "Wer in Eliminierungsaufgaben getötet wird", "Kill-Multiplikator", "Multipliziert die Anzahl der Kills", "Waffentyp-Chance (%)", "Chance, dass ein Waffentyp vorgegeben wird (-1 = SPT-Wert)", "Distanz-Chance (%)", "Chance, dass eine Kill-Distanz vorgegeben wird (-1 = SPT-Wert)", "Mindestdistanz (m)", "Kürzeste vorgegebene Distanz (-1 = SPT-Wert)",
					"Maximaldistanz (m)", "Längste vorgegebene Distanz (-1 = SPT-Wert)", "Gebiets-Chance (%)", "Chance, dass Kills in einem bestimmten Gebiet nötig sind (-1 = SPT-Wert)", "Im Raid gefundene Lieferungen", "Gelieferte Gegenstände müssen im Raid gefunden sein", "Liefer-Multiplikator", "Multipliziert die Anzahl der Gegenstände", "Chance auf festen Ausgang (%)", "Chance, dass ein Ausgang vorgegeben wird (-1 = SPT-Wert)",
					"Such-Multiplikator", "Multipliziert die Anzahl zu findender Gegenstände", "Zusätzliche Ziele (Tagesaufgaben)", "Fügt Ref-Tagesaufgaben bis zu 4 Ziele ohne Auflagen hinzu: überleben und extrahieren, 3 Scavs, 2 PMC, 5 beliebige Feinde (0 = keine)", "Zusätzliche Ziele (Wochenaufgaben)", "Fügt Ref-Wochenaufgaben bis zu 4 Ziele ohne Auflagen hinzu: überleben und extrahieren, 3 Scavs, 2 PMC, 5 beliebige Feinde (0 = keine)", "Ref-Aufgaben zurücksetzen", "Ankreuzen, um alle Ref-Aufgaben des Mods neu zu starten (Fortschritt geht verloren, erhaltene Belohnungen bleiben). Hakt sich selbst aus"
				}
			},
			{
				"es",
				new string[68]
				{
					"Diarias por día", "Número de diarias de Ref (0 = ninguna)", "Semanales por semana", "Número de semanales de Ref (0 = ninguna)", "GP por diaria", "GP base de una diaria de Ref (SPT lo baja un poco según la dificultad)", "GP por semanal", "GP base de una semanal de Ref", "Permitir jefes", "Permite matar jefes en las misiones de Ref",
					"Nivel mínimo", "Nivel necesario para que aparezcan las misiones de Ref", "Cambios gratis", "Misiones de Ref que se pueden cambiar gratis", "Multiplicador de GP", "Multiplica las recompensas en GP", "Multiplicador de rublos", "Multiplica las recompensas en rublos", "Multiplicador dólares/euros", "Multiplica las recompensas en dólares y euros",
					"Multiplicador de XP", "Multiplica las recompensas de experiencia", "Multiplicador de reputación", "Multiplica las recompensas de reputación con Ref", "Cajas de Arena", "Mantener las cajas de Arena en las recompensas", "Objetivos de disparo a la cabeza", "Desactivado = las bajas a la cabeza aceptan cualquier parte del cuerpo", "Objetivos extra (196 misiones)", "Añade hasta 4 objetivos a las misiones del mod, sin restricciones: sobrevivir y extraer, 3 Scavs, 2 PMC, 5 enemigos de cualquier tipo (0 = ninguno)",
					"Multiplicador de objetivos", "Multiplica las bajas y objetos de las misiones del mod", "Peso eliminación", "Parte de misiones de bajas (0 = nunca)", "Peso entrega", "Parte de misiones de entrega (0 = nunca)", "Peso exploración", "Parte de misiones de extracción (0 = nunca)", "Peso búsqueda", "Parte de misiones de buscar objetos (0 = nunca)",
					"Objetivos", "A quién matar en las misiones de eliminación", "Multiplicador de bajas", "Multiplica el número de bajas pedidas", "Probabilidad de tipo de arma (%)", "Probabilidad de imponer un tipo de arma (-1 = valor de SPT)", "Probabilidad de distancia (%)", "Probabilidad de imponer una distancia (-1 = valor de SPT)", "Distancia mínima (m)", "Distancia impuesta más corta (-1 = valor de SPT)",
					"Distancia máxima (m)", "Distancia impuesta más larga (-1 = valor de SPT)", "Probabilidad de zona (%)", "Probabilidad de que las bajas sean en una zona concreta (-1 = valor de SPT)", "Entregas encontradas en incursión", "Los objetos entregados deben encontrarse en incursión", "Multiplicador de entrega", "Multiplica el número de objetos pedidos", "Probabilidad de salida concreta (%)", "Probabilidad de imponer una salida (-1 = valor de SPT)",
					"Multiplicador de búsqueda", "Multiplica el número de objetos a encontrar", "Objetivos extra (diarias)", "Añade hasta 4 objetivos a las diarias de Ref, sin restricciones: sobrevivir y extraer, 3 Scavs, 2 PMC, 5 enemigos de cualquier tipo (0 = ninguno)", "Objetivos extra (semanales)", "Añade hasta 4 objetivos a las semanales de Ref, sin restricciones: sobrevivir y extraer, 3 Scavs, 2 PMC, 5 enemigos de cualquier tipo (0 = ninguno)", "Reiniciar misiones de Ref", "Marca para reiniciar todas las misiones de Ref del mod (se pierde el progreso, las recompensas recibidas se mantienen). Se desmarca sola"
				}
			},
			{
				"it",
				new string[68]
				{
					"Giornaliere al giorno", "Numero di giornaliere di Ref (0 = nessuna)", "Settimanali a settimana", "Numero di settimanali di Ref (0 = nessuna)", "GP per giornaliera", "GP base di una giornaliera di Ref (SPT lo riduce un po' in base alla difficoltà)", "GP per settimanale", "GP base di una settimanale di Ref", "Consenti boss", "Consente uccisioni di boss nelle missioni di Ref",
					"Livello minimo", "Livello richiesto per vedere le missioni di Ref", "Sostituzioni gratuite", "Missioni di Ref sostituibili gratis", "Moltiplicatore GP", "Moltiplica le ricompense in GP", "Moltiplicatore rubli", "Moltiplica le ricompense in rubli", "Moltiplicatore dollari/euro", "Moltiplica le ricompense in dollari ed euro",
					"Moltiplicatore XP", "Moltiplica le ricompense di esperienza", "Moltiplicatore reputazione", "Moltiplica le ricompense di reputazione con Ref", "Casse dell'Arena", "Mantieni le casse dell'Arena nelle ricompense", "Obiettivi alla testa", "Disattivato = le uccisioni alla testa valgono per qualsiasi parte del corpo", "Obiettivi extra (196 missioni)", "Aggiunge fino a 4 obiettivi alle missioni del mod, senza vincoli: sopravvivi ed estrai, 3 Scav, 2 PMC, 5 nemici di qualsiasi tipo (0 = nessuno)",
					"Moltiplicatore obiettivi", "Moltiplica uccisioni e oggetti delle missioni del mod", "Peso eliminazione", "Quota di missioni di uccisione (0 = mai)", "Peso consegna", "Quota di missioni di consegna (0 = mai)", "Peso esplorazione", "Quota di missioni di estrazione (0 = mai)", "Peso raccolta", "Quota di missioni di ricerca oggetti (0 = mai)",
					"Bersagli", "Chi uccidere nelle missioni di eliminazione", "Moltiplicatore uccisioni", "Moltiplica il numero di uccisioni richieste", "Probabilità tipo d'arma (%)", "Probabilità di imporre un tipo d'arma (-1 = valore di SPT)", "Probabilità distanza (%)", "Probabilità di imporre una distanza (-1 = valore di SPT)", "Distanza minima (m)", "Distanza imposta più corta (-1 = valore di SPT)",
					"Distanza massima (m)", "Distanza imposta più lunga (-1 = valore di SPT)", "Probabilità zona (%)", "Probabilità che le uccisioni siano in una zona precisa (-1 = valore di SPT)", "Consegne trovate in raid", "Gli oggetti consegnati devono essere trovati in raid", "Moltiplicatore consegne", "Moltiplica il numero di oggetti richiesti", "Probabilità uscita precisa (%)", "Probabilità di imporre un'uscita (-1 = valore di SPT)",
					"Moltiplicatore raccolta", "Moltiplica il numero di oggetti da trovare", "Obiettivi extra (giornaliere)", "Aggiunge fino a 4 obiettivi alle giornaliere di Ref, senza vincoli: sopravvivi ed estrai, 3 Scav, 2 PMC, 5 nemici di qualsiasi tipo (0 = nessuno)", "Obiettivi extra (settimanali)", "Aggiunge fino a 4 obiettivi alle settimanali di Ref, senza vincoli: sopravvivi ed estrai, 3 Scav, 2 PMC, 5 nemici di qualsiasi tipo (0 = nessuno)", "Azzera missioni di Ref", "Spunta per ricominciare tutte le missioni di Ref del mod (progressi persi, ricompense ricevute mantenute). Si deseleziona da sola"
				}
			},
			{
				"po",
				new string[68]
				{
					"Diárias por dia", "Número de diárias do Ref (0 = nenhuma)", "Semanais por semana", "Número de semanais do Ref (0 = nenhuma)", "GP por diária", "GP base de uma diária do Ref (o SPT reduz um pouco conforme a dificuldade)", "GP por semanal", "GP base de uma semanal do Ref", "Permitir chefes", "Permite abates de chefes nas missões do Ref",
					"Nível mínimo", "Nível necessário para as missões do Ref aparecerem", "Trocas grátis", "Missões do Ref que podem ser trocadas de graça", "Multiplicador de GP", "Multiplica as recompensas em GP", "Multiplicador de rublos", "Multiplica as recompensas em rublos", "Multiplicador dólares/euros", "Multiplica as recompensas em dólares e euros",
					"Multiplicador de XP", "Multiplica as recompensas de experiência", "Multiplicador de reputação", "Multiplica as recompensas de reputação com o Ref", "Caixas da Arena", "Manter as caixas da Arena nas recompensas", "Objetivos de tiro na cabeça", "Desligado = abates na cabeça aceitam qualquer parte do corpo", "Objetivos extras (196 missões)", "Adiciona até 4 objetivos às missões do mod, sem restrições: sobreviver e extrair, 3 Scavs, 2 PMC, 5 inimigos de qualquer tipo (0 = nenhum)",
					"Multiplicador de objetivos", "Multiplica os abates e itens das missões do mod", "Peso eliminação", "Parte das missões de abate (0 = nunca)", "Peso entrega", "Parte das missões de entrega (0 = nunca)", "Peso exploração", "Parte das missões de extração (0 = nunca)", "Peso coleta", "Parte das missões de encontrar itens (0 = nunca)",
					"Alvos", "Quem matar nas missões de eliminação", "Multiplicador de abates", "Multiplica o número de abates pedidos", "Chance de tipo de arma (%)", "Chance de impor um tipo de arma (-1 = valor do SPT)", "Chance de distância (%)", "Chance de impor uma distância (-1 = valor do SPT)", "Distância mínima (m)", "Distância imposta mais curta (-1 = valor do SPT)",
					"Distância máxima (m)", "Distância imposta mais longa (-1 = valor do SPT)", "Chance de zona (%)", "Chance de os abates serem numa zona precisa (-1 = valor do SPT)", "Entregas encontradas na incursão", "Os itens entregues devem ser encontrados na incursão", "Multiplicador de entrega", "Multiplica o número de itens pedidos", "Chance de saída precisa (%)", "Chance de impor uma saída (-1 = valor do SPT)",
					"Multiplicador de coleta", "Multiplica o número de itens a encontrar", "Objetivos extras (diárias)", "Adiciona até 4 objetivos às diárias do Ref, sem restrições: sobreviver e extrair, 3 Scavs, 2 PMC, 5 inimigos de qualquer tipo (0 = nenhum)", "Objetivos extras (semanais)", "Adiciona até 4 objetivos às semanais do Ref, sem restrições: sobreviver e extrair, 3 Scavs, 2 PMC, 5 inimigos de qualquer tipo (0 = nenhum)", "Reiniciar missões do Ref", "Marque para recomeçar todas as missões do Ref do mod (progresso perdido, recompensas recebidas mantidas). Desmarca sozinho"
				}
			},
			{
				"pl",
				new string[68]
				{
					"Dziennych na dzień", "Liczba dziennych zadań Refa (0 = brak)", "Tygodniowych na tydzień", "Liczba tygodniowych zadań Refa (0 = brak)", "GP za dzienne", "Bazowe GP za dzienne zadanie Refa (SPT lekko obniża wg trudności)", "GP za tygodniowe", "Bazowe GP za tygodniowe zadanie Refa", "Zezwól na bossów", "Pozwala na zabójstwa bossów w zadaniach Refa",
					"Minimalny poziom", "Poziom gracza, od którego pojawiają się zadania Refa", "Darmowe wymiany", "Zadania Refa, które można wymienić za darmo", "Mnożnik GP", "Mnoży nagrody w GP", "Mnożnik rubli", "Mnoży nagrody w rublach", "Mnożnik dolarów/euro", "Mnoży nagrody w dolarach i euro",
					"Mnożnik XP", "Mnoży nagrody doświadczenia", "Mnożnik reputacji", "Mnoży nagrody reputacji u Refa", "Skrzynie Areny", "Zachowaj skrzynie Areny w nagrodach", "Cele w głowę", "Wył. = zabójstwa w głowę zaliczają każdą część ciała", "Dodatkowe cele (196 zadań)", "Dodaje do 4 celów do zadań moda, bez ograniczeń: przeżyj i ewakuuj się, 3 Scavów, 2 PMC, 5 dowolnych wrogów (0 = brak)",
					"Mnożnik celów", "Mnoży zabójstwa i przedmioty w zadaniach moda", "Waga eliminacji", "Udział zadań na zabójstwa (0 = nigdy)", "Waga dostaw", "Udział zadań dostawy (0 = nigdy)", "Waga eksploracji", "Udział zadań ewakuacji (0 = nigdy)", "Waga zbierania", "Udział zadań szukania przedmiotów (0 = nigdy)",
					"Cele", "Kogo zabijać w zadaniach eliminacji", "Mnożnik zabójstw", "Mnoży liczbę wymaganych zabójstw", "Szansa na typ broni (%)", "Szansa na narzucenie typu broni (-1 = wartość SPT)", "Szansa na dystans (%)", "Szansa na narzucenie dystansu (-1 = wartość SPT)", "Min. dystans (m)", "Najkrótszy narzucony dystans (-1 = wartość SPT)",
					"Maks. dystans (m)", "Najdłuższy narzucony dystans (-1 = wartość SPT)", "Szansa na strefę (%)", "Szansa, że zabójstwa muszą być w konkretnej strefie (-1 = wartość SPT)", "Dostawy znalezione w rajdzie", "Dostarczane przedmioty muszą być znalezione w rajdzie", "Mnożnik dostaw", "Mnoży liczbę wymaganych przedmiotów", "Szansa na konkretne wyjście (%)", "Szansa na narzucenie wyjścia (-1 = wartość SPT)",
					"Mnożnik zbierania", "Mnoży liczbę przedmiotów do znalezienia", "Dodatkowe cele (dzienne)", "Dodaje do 4 celów do dziennych zadań Refa, bez ograniczeń: przeżyj i ewakuuj się, 3 Scavów, 2 PMC, 5 dowolnych wrogów (0 = brak)", "Dodatkowe cele (tygodniowe)", "Dodaje do 4 celów do tygodniowych zadań Refa, bez ograniczeń: przeżyj i ewakuuj się, 3 Scavów, 2 PMC, 5 dowolnych wrogów (0 = brak)", "Zresetuj zadania Refa", "Zaznacz, aby zacząć od nowa wszystkie zadania Refa z moda (postęp tracony, otrzymane nagrody zostają). Odznacza się samo"
				}
			},
			{
				"cz",
				new string[68]
				{
					"Denních za den", "Počet denních úkolů Refa (0 = žádné)", "Týdenních za týden", "Počet týdenních úkolů Refa (0 = žádné)", "GP za denní", "Základní GP za denní úkol Refa (SPT je podle obtížnosti trochu sníží)", "GP za týdenní", "Základní GP za týdenní úkol Refa", "Povolit bosse", "Povolí zabití bossů v úkolech Refa",
					"Minimální úroveň", "Úroveň hráče, od které se úkoly Refa objeví", "Výměny zdarma", "Úkoly Refa, které lze vyměnit zdarma", "Násobič GP", "Násobí odměny v GP", "Násobič rublů", "Násobí odměny v rublech", "Násobič dolarů/eur", "Násobí odměny v dolarech a eurech",
					"Násobič XP", "Násobí odměny zkušeností", "Násobič reputace", "Násobí odměny reputace u Refa", "Bedny Arény", "Ponechat bedny Arény v odměnách", "Cíle na hlavu", "Vyp. = zabití do hlavy platí pro jakoukoli část těla", "Cíle navíc (196 úkolů)", "Přidá až 4 cíle k úkolům modu, bez omezení: přežij a extrahuj se, 3 Scavové, 2 PMC, 5 libovolných nepřátel (0 = žádné)",
					"Násobič cílů", "Násobí zabití a předměty v úkolech modu", "Váha eliminace", "Podíl úkolů na zabití (0 = nikdy)", "Váha dodávek", "Podíl úkolů na dodávku (0 = nikdy)", "Váha průzkumu", "Podíl úkolů na extrakci (0 = nikdy)", "Váha sběru", "Podíl úkolů na hledání předmětů (0 = nikdy)",
					"Cíle", "Koho zabíjet v úkolech na eliminaci", "Násobič zabití", "Násobí počet požadovaných zabití", "Šance na typ zbraně (%)", "Šance, že bude určen typ zbraně (-1 = hodnota SPT)", "Šance na vzdálenost (%)", "Šance, že bude určena vzdálenost (-1 = hodnota SPT)", "Min. vzdálenost (m)", "Nejkratší určená vzdálenost (-1 = hodnota SPT)",
					"Max. vzdálenost (m)", "Nejdelší určená vzdálenost (-1 = hodnota SPT)", "Šance na zónu (%)", "Šance, že zabití musí být v určené zóně (-1 = hodnota SPT)", "Dodávky nalezené v raidu", "Dodávané předměty musí být nalezené v raidu", "Násobič dodávek", "Násobí počet požadovaných předmětů", "Šance na určený východ (%)", "Šance, že bude určen východ (-1 = hodnota SPT)",
					"Násobič sběru", "Násobí počet předmětů k nalezení", "Cíle navíc (denní)", "Přidá až 4 cíle k denním úkolům Refa, bez omezení: přežij a extrahuj se, 3 Scavové, 2 PMC, 5 libovolných nepřátel (0 = žádné)", "Cíle navíc (týdenní)", "Přidá až 4 cíle k týdenním úkolům Refa, bez omezení: přežij a extrahuj se, 3 Scavové, 2 PMC, 5 libovolných nepřátel (0 = žádné)", "Resetovat úkoly Refa", "Zaškrtněte pro restart všech úkolů Refa z modu (postup se ztratí, získané odměny zůstanou). Odškrtne se samo"
				}
			},
			{
				"sk",
				new string[68]
				{
					"Denných za deň", "Počet denných úloh Refa (0 = žiadne)", "Týždenných za týždeň", "Počet týždenných úloh Refa (0 = žiadne)", "GP za dennú", "Základné GP za dennú úlohu Refa (SPT ich podľa obtiažnosti trochu zníži)", "GP za týždennú", "Základné GP za týždennú úlohu Refa", "Povoliť bossov", "Povolí zabitie bossov v úlohách Refa",
					"Minimálna úroveň", "Úroveň hráča, od ktorej sa úlohy Refa objavia", "Výmeny zadarmo", "Úlohy Refa, ktoré možno vymeniť zadarmo", "Násobič GP", "Násobí odmeny v GP", "Násobič rubľov", "Násobí odmeny v rubľoch", "Násobič dolárov/eur", "Násobí odmeny v dolároch a eurách",
					"Násobič XP", "Násobí odmeny skúseností", "Násobič reputácie", "Násobí odmeny reputácie u Refa", "Debny Arény", "Ponechať debny Arény v odmenách", "Ciele na hlavu", "Vyp. = zabitia do hlavy platia pre akúkoľvek časť tela", "Ciele navyše (196 úloh)", "Pridá až 4 ciele k úlohám modu, bez obmedzení: prežiť a extrahovať sa, 3 Scavovia, 2 PMC, 5 ľubovoľných nepriateľov (0 = žiadne)",
					"Násobič cieľov", "Násobí zabitia a predmety v úlohách modu", "Váha eliminácie", "Podiel úloh na zabitie (0 = nikdy)", "Váha dodávok", "Podiel úloh na dodávku (0 = nikdy)", "Váha prieskumu", "Podiel úloh na extrakciu (0 = nikdy)", "Váha zberu", "Podiel úloh na hľadanie predmetov (0 = nikdy)",
					"Ciele", "Koho zabíjať v úlohách na elimináciu", "Násobič zabití", "Násobí počet požadovaných zabití", "Šanca na typ zbrane (%)", "Šanca, že bude určený typ zbrane (-1 = hodnota SPT)", "Šanca na vzdialenosť (%)", "Šanca, že bude určená vzdialenosť (-1 = hodnota SPT)", "Min. vzdialenosť (m)", "Najkratšia určená vzdialenosť (-1 = hodnota SPT)",
					"Max. vzdialenosť (m)", "Najdlhšia určená vzdialenosť (-1 = hodnota SPT)", "Šanca na zónu (%)", "Šanca, že zabitia musia byť v určenej zóne (-1 = hodnota SPT)", "Dodávky nájdené v raide", "Dodávané predmety musia byť nájdené v raide", "Násobič dodávok", "Násobí počet požadovaných predmetov", "Šanca na určený východ (%)", "Šanca, že bude určený východ (-1 = hodnota SPT)",
					"Násobič zberu", "Násobí počet predmetov na nájdenie", "Ciele navyše (denné)", "Pridá až 4 ciele k denným úlohám Refa, bez obmedzení: prežiť a extrahovať sa, 3 Scavovia, 2 PMC, 5 ľubovoľných nepriateľov (0 = žiadne)", "Ciele navyše (týždenné)", "Pridá až 4 ciele k týždenným úlohám Refa, bez obmedzení: prežiť a extrahovať sa, 3 Scavovia, 2 PMC, 5 ľubovoľných nepriateľov (0 = žiadne)", "Resetovať úlohy Refa", "Zaškrtnite pre reštart všetkých úloh Refa z modu (postup sa stratí, získané odmeny zostanú). Odškrtne sa samo"
				}
			},
			{
				"hu",
				new string[68]
				{
					"Napi feladat naponta", "Ref napi feladatainak száma (0 = nincs)", "Heti feladat hetente", "Ref heti feladatainak száma (0 = nincs)", "GP napi feladatért", "Alap GP egy Ref napi feladatért (az SPT a nehézség szerint kicsit csökkenti)", "GP heti feladatért", "Alap GP egy Ref heti feladatért", "Bossok engedélyezése", "Boss-ölések engedélyezése Ref feladataiban",
					"Minimális szint", "Játékosszint, amelytől Ref feladatai megjelennek", "Ingyenes cserék", "Ingyen cserélhető Ref feladatok", "GP szorzó", "Szorozza a GP jutalmakat", "Rubel szorzó", "Szorozza a rubel jutalmakat", "Dollár/euró szorzó", "Szorozza a dollár és euró jutalmakat",
					"XP szorzó", "Szorozza a tapasztalati jutalmakat", "Hírnév szorzó", "Szorozza a Ref hírnév jutalmakat", "Aréna ládák", "Aréna ládák megtartása a jutalmakban", "Fejlövés célok", "Ki = a fejlövéses ölések bármely testrészre számítanak", "Extra célok (196 feladat)", "Legfeljebb 4 célt ad a mod feladataihoz, korlátozás nélkül: túlélni és kimenekülni, 3 Scav, 2 PMC, 5 bármilyen ellenség (0 = nincs)",
					"Cél szorzó", "Szorozza a mod feladatainak öléseit és tárgyait", "Eliminálás súlya", "Ölési feladatok aránya (0 = soha)", "Szállítás súlya", "Szállítási feladatok aránya (0 = soha)", "Felderítés súlya", "Kimenekülési feladatok aránya (0 = soha)", "Gyűjtés súlya", "Tárgykeresési feladatok aránya (0 = soha)",
					"Célpontok", "Kit kell megölni az eliminálási feladatokban", "Ölés szorzó", "Szorozza a kért ölések számát", "Fegyvertípus esély (%)", "Esély, hogy fegyvertípus van előírva (-1 = SPT érték)", "Távolság esély (%)", "Esély, hogy öléstávolság van előírva (-1 = SPT érték)", "Min. távolság (m)", "Legrövidebb előírt távolság (-1 = SPT érték)",
					"Max. távolság (m)", "Leghosszabb előírt távolság (-1 = SPT érték)", "Zóna esély (%)", "Esély, hogy az öléseknek adott zónában kell lenniük (-1 = SPT érték)", "Raidben talált szállítás", "A leadott tárgyaknak raidben találtnak kell lenniük", "Szállítás szorzó", "Szorozza a kért tárgyak számát", "Adott kijárat esély (%)", "Esély, hogy kijárat van előírva (-1 = SPT érték)",
					"Gyűjtés szorzó", "Szorozza a megtalálandó tárgyak számát", "Extra célok (napi)", "Legfeljebb 4 célt ad Ref napi feladataihoz, korlátozás nélkül: túlélni és kimenekülni, 3 Scav, 2 PMC, 5 bármilyen ellenség (0 = nincs)", "Extra célok (heti)", "Legfeljebb 4 célt ad Ref heti feladataihoz, korlátozás nélkül: túlélni és kimenekülni, 3 Scav, 2 PMC, 5 bármilyen ellenség (0 = nincs)", "Ref feladatok visszaállítása", "Jelöld be, hogy a mod összes Ref feladata elölről induljon (a haladás elvész, a kapott jutalmak megmaradnak). Magától kikapcsol"
				}
			},
			{
				"ro",
				new string[68]
				{
					"Zilnice pe zi", "Numărul misiunilor zilnice Ref (0 = niciuna)", "Săptămânale pe săptămână", "Numărul misiunilor săptămânale Ref (0 = niciuna)", "GP pe zilnică", "GP de bază pentru o zilnică Ref (SPT îl scade puțin după dificultate)", "GP pe săptămânală", "GP de bază pentru o săptămânală Ref", "Permite boși", "Permite uciderea boșilor în misiunile Ref",
					"Nivel minim", "Nivelul de la care apar misiunile Ref", "Înlocuiri gratuite", "Misiuni Ref care pot fi înlocuite gratuit", "Multiplicator GP", "Multiplică recompensele în GP", "Multiplicator ruble", "Multiplică recompensele în ruble", "Multiplicator dolari/euro", "Multiplică recompensele în dolari și euro",
					"Multiplicator XP", "Multiplică recompensele de experiență", "Multiplicator reputație", "Multiplică recompensele de reputație la Ref", "Lăzi Arena", "Păstrează lăzile Arena în recompense", "Obiective la cap", "Oprit = uciderile la cap acceptă orice parte a corpului", "Obiective extra (196 misiuni)", "Adaugă până la 4 obiective misiunilor modului, fără restricții: supraviețuiește și extrage-te, 3 Scavi, 2 PMC, 5 inamici de orice tip (0 = niciunul)",
					"Multiplicator obiective", "Multiplică uciderile și obiectele cerute de misiunile modului", "Pondere eliminare", "Proporția misiunilor de ucidere (0 = niciodată)", "Pondere livrare", "Proporția misiunilor de livrare (0 = niciodată)", "Pondere explorare", "Proporția misiunilor de extragere (0 = niciodată)", "Pondere colectare", "Proporția misiunilor de găsit obiecte (0 = niciodată)",
					"Ținte", "Pe cine să ucizi în misiunile de eliminare", "Multiplicator ucideri", "Multiplică numărul de ucideri cerute", "Șansă tip armă (%)", "Șansa de a impune un tip de armă (-1 = valoarea SPT)", "Șansă distanță (%)", "Șansa de a impune o distanță (-1 = valoarea SPT)", "Distanță minimă (m)", "Cea mai scurtă distanță impusă (-1 = valoarea SPT)",
					"Distanță maximă (m)", "Cea mai lungă distanță impusă (-1 = valoarea SPT)", "Șansă zonă (%)", "Șansa ca uciderile să fie într-o zonă precisă (-1 = valoarea SPT)", "Livrări găsite în raid", "Obiectele livrate trebuie găsite în raid", "Multiplicator livrare", "Multiplică numărul de obiecte cerute", "Șansă ieșire precisă (%)", "Șansa de a impune o ieșire (-1 = valoarea SPT)",
					"Multiplicator colectare", "Multiplică numărul de obiecte de găsit", "Obiective extra (zilnice)", "Adaugă până la 4 obiective misiunilor zilnice Ref, fără restricții: supraviețuiește și extrage-te, 3 Scavi, 2 PMC, 5 inamici de orice tip (0 = niciunul)", "Obiective extra (săptămânale)", "Adaugă până la 4 obiective misiunilor săptămânale Ref, fără restricții: supraviețuiește și extrage-te, 3 Scavi, 2 PMC, 5 inamici de orice tip (0 = niciunul)", "Resetează misiunile Ref", "Bifează pentru a reporni toate misiunile Ref ale modului (progresul se pierde, recompensele primite rămân). Se debifează singur"
				}
			},
			{
				"tu",
				new string[68]
				{
					"Günlük görev sayısı", "Ref günlük görev sayısı (0 = yok)", "Haftalık görev sayısı", "Ref haftalık görev sayısı (0 = yok)", "Günlük başına GP", "Ref günlük görevinin temel GP'si (SPT zorluğa göre biraz düşürür)", "Haftalık başına GP", "Ref haftalık görevinin temel GP'si", "Bosslara izin ver", "Ref görevlerinde boss öldürmeye izin verir",
					"Minimum seviye", "Ref görevlerinin göründüğü oyuncu seviyesi", "Ücretsiz değişim", "Ücretsiz değiştirilebilen Ref görevleri", "GP çarpanı", "GP ödüllerini çarpar", "Ruble çarpanı", "Ruble ödüllerini çarpar", "Dolar/euro çarpanı", "Dolar ve euro ödüllerini çarpar",
					"XP çarpanı", "Deneyim ödüllerini çarpar", "İtibar çarpanı", "Ref itibar ödüllerini çarpar", "Arena sandıkları", "Arena sandıklarını ödüllerde tut", "Kafa vuruşu hedefleri", "Kapalı = kafa vuruşu öldürmeleri her vücut bölgesini kabul eder", "Ek hedefler (196 görev)", "Mod görevlerine kısıtlamasız en fazla 4 hedef ekler: hayatta kal ve tahliye ol, 3 Scav, 2 PMC, 5 her türlü düşman (0 = yok)",
					"Hedef çarpanı", "Mod görevlerindeki öldürme ve eşyaları çarpar", "Eleme ağırlığı", "Öldürme görevlerinin payı (0 = asla)", "Teslimat ağırlığı", "Teslimat görevlerinin payı (0 = asla)", "Keşif ağırlığı", "Tahliye görevlerinin payı (0 = asla)", "Toplama ağırlığı", "Eşya bulma görevlerinin payı (0 = asla)",
					"Hedefler", "Eleme görevlerinde kimin öldürüleceği", "Öldürme çarpanı", "İstenen öldürme sayısını çarpar", "Silah türü şansı (%)", "Silah türü zorunlu olma şansı (-1 = SPT değeri)", "Mesafe şansı (%)", "Öldürme mesafesi zorunlu olma şansı (-1 = SPT değeri)", "Minimum mesafe (m)", "Zorunlu en kısa mesafe (-1 = SPT değeri)",
					"Maksimum mesafe (m)", "Zorunlu en uzun mesafe (-1 = SPT değeri)", "Bölge şansı (%)", "Öldürmelerin belirli bir bölgede olma şansı (-1 = SPT değeri)", "Baskında bulunmuş teslimat", "Teslim edilen eşyalar baskında bulunmuş olmalı", "Teslimat çarpanı", "İstenen eşya sayısını çarpar", "Belirli çıkış şansı (%)", "Bir çıkışın zorunlu olma şansı (-1 = SPT değeri)",
					"Toplama çarpanı", "Bulunacak eşya sayısını çarpar", "Ek hedefler (günlük)", "Ref günlük görevlerine kısıtlamasız en fazla 4 hedef ekler: hayatta kal ve tahliye ol, 3 Scav, 2 PMC, 5 her türlü düşman (0 = yok)", "Ek hedefler (haftalık)", "Ref haftalık görevlerine kısıtlamasız en fazla 4 hedef ekler: hayatta kal ve tahliye ol, 3 Scav, 2 PMC, 5 her türlü düşman (0 = yok)", "Ref görevlerini sıfırla", "Moddaki tüm Ref görevlerini baştan başlatmak için işaretle (ilerleme kaybolur, alınan ödüller kalır). Kendiliğinden kalkar"
				}
			},
			{
				"ch",
				new string[68]
				{
					"每日任务数", "Ref 每日任务数量（0 = 无）", "每周任务数", "Ref 每周任务数量（0 = 无）", "每日任务 GP", "Ref 每日任务基础 GP（SPT 会按难度略微降低）", "每周任务 GP", "Ref 每周任务基础 GP", "允许 Boss", "允许 Ref 任务要求击杀 Boss",
					"最低玩家等级", "Ref 任务出现所需的玩家等级", "免费更换次数", "可免费更换的 Ref 任务数", "GP 倍率", "GP 奖励倍率", "卢布倍率", "卢布奖励倍率", "美元/欧元倍率", "美元与欧元奖励倍率",
					"经验倍率", "经验奖励倍率", "Ref 声望倍率", "声望奖励倍率", "竞技场箱子", "奖励中保留竞技场箱子", "爆头目标", "关闭 = 爆头击杀任意部位均可", "额外目标 (196 个任务)", "为模组任务最多增加 4 个无限制目标：存活并撤离、3 名 Scav、2 名 PMC、5 名任意敌人（0 = 无）",
					"目标倍率", "模组任务的击杀与物品数量倍率", "消灭权重", "击杀任务比例（0 = 从不）", "交付权重", "交付任务比例（0 = 从不）", "探索权重", "撤离任务比例（0 = 从不）", "拾取权重", "寻找物品任务比例（0 = 从不）",
					"目标对象", "消灭任务中要击杀谁", "击杀倍率", "所需击杀数倍率", "武器类型几率（%）", "指定武器类型的几率（-1 = SPT 默认）", "距离几率（%）", "指定击杀距离的几率（-1 = SPT 默认）", "最小距离（米）", "指定的最短距离（-1 = SPT 默认）",
					"最大距离（米）", "指定的最长距离（-1 = SPT 默认）", "区域几率（%）", "要求在特定区域击杀的几率（-1 = SPT 默认）", "交付需战局内找到", "交付物品必须是战局内找到的", "交付倍率", "所需物品数量倍率", "指定撤离点几率（%）", "指定撤离点的几率（-1 = SPT 默认）",
					"拾取倍率", "需寻找物品数量倍率", "额外目标 (每日)", "为 Ref 每日任务最多增加 4 个无限制目标：存活并撤离、3 名 Scav、2 名 PMC、5 名任意敌人（0 = 无）", "额外目标 (每周)", "为 Ref 每周任务最多增加 4 个无限制目标：存活并撤离、3 名 Scav、2 名 PMC、5 名任意敌人（0 = 无）", "重置 Ref 任务", "勾选以重新开始模组的所有 Ref 任务（进度丢失，已领奖励保留）。完成后自动取消勾选"
				}
			},
			{
				"jp",
				new string[68]
				{
					"1日のデイリー数", "Ref のデイリー数（0 = なし）", "1週間のウィークリー数", "Ref のウィークリー数（0 = なし）", "デイリーの GP", "Ref デイリーの基本 GP（難易度に応じて SPT が少し下げます）", "ウィークリーの GP", "Ref ウィークリーの基本 GP", "ボスを許可", "Ref タスクでのボスキルを許可",
					"最低プレイヤーレベル", "Ref タスクが出現するレベル", "無料入れ替え", "無料で入れ替えできる Ref タスク数", "GP 倍率", "GP 報酬の倍率", "ルーブル倍率", "ルーブル報酬の倍率", "ドル/ユーロ倍率", "ドルとユーロ報酬の倍率",
					"経験値倍率", "経験値報酬の倍率", "Ref 信頼度倍率", "信頼度報酬の倍率", "アリーナの箱", "報酬にアリーナの箱を残す", "ヘッドショット目標", "オフ = ヘッドショットキルはどの部位でも可", "追加目標 (196 タスク)", "Mod のタスクに制限なしの目標を最大4つ追加：生存して脱出、Scav 3人、PMC 2人、任意の敵 5人（0 = なし）",
					"目標倍率", "Mod タスクのキル数とアイテム数の倍率", "排除の比重", "キルタスクの割合（0 = なし）", "納品の比重", "納品タスクの割合（0 = なし）", "探索の比重", "脱出タスクの割合（0 = なし）", "回収の比重", "アイテム探しタスクの割合（0 = なし）",
					"ターゲット", "排除タスクで倒す相手", "キル倍率", "必要キル数の倍率", "武器種の確率（%）", "武器種が指定される確率（-1 = SPT 既定値）", "距離の確率（%）", "キル距離が指定される確率（-1 = SPT 既定値）", "最小距離（m）", "指定される最短距離（-1 = SPT 既定値）",
					"最大距離（m）", "指定される最長距離（-1 = SPT 既定値）", "エリアの確率（%）", "特定エリアでのキルが必要になる確率（-1 = SPT 既定値）", "レイド内入手の納品", "納品アイテムはレイド内入手品が必要", "納品倍率", "必要アイテム数の倍率", "脱出地点指定の確率（%）", "脱出地点が指定される確率（-1 = SPT 既定値）",
					"回収倍率", "探すアイテム数の倍率", "追加目標 (デイリー)", "Ref のデイリーに制限なしの目標を最大4つ追加：生存して脱出、Scav 3人、PMC 2人、任意の敵 5人（0 = なし）", "追加目標 (ウィークリー)", "Ref のウィークリーに制限なしの目標を最大4つ追加：生存して脱出、Scav 3人、PMC 2人、任意の敵 5人（0 = なし）", "Ref タスクをリセット", "チェックすると Mod の Ref タスクをすべて最初から（進行状況は失われ、受け取った報酬は残ります）。自動で外れます"
				}
			},
			{
				"kr",
				new string[68]
				{
					"하루 일일 임무 수", "Ref 일일 임무 수 (0 = 없음)", "주간 임무 수", "Ref 주간 임무 수 (0 = 없음)", "일일 임무 GP", "Ref 일일 임무 기본 GP (난이도에 따라 SPT가 약간 낮춤)", "주간 임무 GP", "Ref 주간 임무 기본 GP", "보스 허용", "Ref 임무에서 보스 처치 허용",
					"최소 레벨", "Ref 임무가 나타나는 플레이어 레벨", "무료 교체", "무료로 교체할 수 있는 Ref 임무 수", "GP 배율", "GP 보상 배율", "루블 배율", "루블 보상 배율", "달러/유로 배율", "달러와 유로 보상 배율",
					"경험치 배율", "경험치 보상 배율", "Ref 평판 배율", "평판 보상 배율", "아레나 상자", "보상에 아레나 상자 유지", "헤드샷 목표", "끄기 = 헤드샷 처치가 모든 부위로 인정", "추가 목표 (196개 임무)", "모드 임무에 제한 없는 목표를 최대 4개 추가: 생존 후 탈출, 스캐브 3명, PMC 2명, 모든 적 5명 (0 = 없음)",
					"목표 배율", "모드 임무의 처치 수와 아이템 수 배율", "제거 비중", "처치 임무 비율 (0 = 없음)", "납품 비중", "납품 임무 비율 (0 = 없음)", "탐색 비중", "탈출 임무 비율 (0 = 없음)", "수집 비중", "아이템 찾기 임무 비율 (0 = 없음)",
					"대상", "제거 임무에서 처치할 대상", "처치 배율", "요구 처치 수 배율", "무기 유형 확률 (%)", "무기 유형이 지정될 확률 (-1 = SPT 기본값)", "거리 확률 (%)", "처치 거리가 지정될 확률 (-1 = SPT 기본값)", "최소 거리 (m)", "지정되는 최단 거리 (-1 = SPT 기본값)",
					"최대 거리 (m)", "지정되는 최장 거리 (-1 = SPT 기본값)", "구역 확률 (%)", "특정 구역에서 처치해야 할 확률 (-1 = SPT 기본값)", "레이드에서 찾은 납품", "납품 아이템은 레이드에서 찾은 것이어야 함", "납품 배율", "요구 아이템 수 배율", "특정 탈출구 확률 (%)", "탈출구가 지정될 확률 (-1 = SPT 기본값)",
					"수집 배율", "찾을 아이템 수 배율", "추가 목표 (일일)", "Ref 일일 임무에 제한 없는 목표를 최대 4개 추가: 생존 후 탈출, 스캐브 3명, PMC 2명, 모든 적 5명 (0 = 없음)", "추가 목표 (주간)", "Ref 주간 임무에 제한 없는 목표를 최대 4개 추가: 생존 후 탈출, 스캐브 3명, PMC 2명, 모든 적 5명 (0 = 없음)", "Ref 임무 초기화", "체크하면 모드의 모든 Ref 임무를 처음부터 다시 시작 (진행도는 사라지고 받은 보상은 유지). 자동으로 해제됨"
				}
			},
			{
				"es-mx",
				new string[68]
				{
					"Diarias por día", "Número de diarias de Ref (0 = ninguna)", "Semanales por semana", "Número de semanales de Ref (0 = ninguna)", "GP por diaria", "GP base de una diaria de Ref (SPT lo baja un poco según la dificultad)", "GP por semanal", "GP base de una semanal de Ref", "Permitir jefes", "Permite matar jefes en las misiones de Ref",
					"Nivel mínimo", "Nivel necesario para que aparezcan las misiones de Ref", "Cambios gratis", "Misiones de Ref que se pueden cambiar gratis", "Multiplicador de GP", "Multiplica las recompensas en GP", "Multiplicador de rublos", "Multiplica las recompensas en rublos", "Multiplicador dólares/euros", "Multiplica las recompensas en dólares y euros",
					"Multiplicador de XP", "Multiplica las recompensas de experiencia", "Multiplicador de reputación", "Multiplica las recompensas de reputación con Ref", "Cajas de Arena", "Mantener las cajas de Arena en las recompensas", "Objetivos de disparo a la cabeza", "Desactivado = las bajas a la cabeza aceptan cualquier parte del cuerpo", "Objetivos extra (196 misiones)", "Añade hasta 4 objetivos a las misiones del mod, sin restricciones: sobrevivir y extraer, 3 Scavs, 2 PMC, 5 enemigos de cualquier tipo (0 = ninguno)",
					"Multiplicador de objetivos", "Multiplica las bajas y objetos de las misiones del mod", "Peso eliminación", "Parte de misiones de bajas (0 = nunca)", "Peso entrega", "Parte de misiones de entrega (0 = nunca)", "Peso exploración", "Parte de misiones de extracción (0 = nunca)", "Peso búsqueda", "Parte de misiones de buscar objetos (0 = nunca)",
					"Objetivos", "A quién matar en las misiones de eliminación", "Multiplicador de bajas", "Multiplica el número de bajas pedidas", "Probabilidad de tipo de arma (%)", "Probabilidad de imponer un tipo de arma (-1 = valor de SPT)", "Probabilidad de distancia (%)", "Probabilidad de imponer una distancia (-1 = valor de SPT)", "Distancia mínima (m)", "Distancia impuesta más corta (-1 = valor de SPT)",
					"Distancia máxima (m)", "Distancia impuesta más larga (-1 = valor de SPT)", "Probabilidad de zona (%)", "Probabilidad de que las bajas sean en una zona concreta (-1 = valor de SPT)", "Entregas encontradas en incursión", "Los objetos entregados deben encontrarse en incursión", "Multiplicador de entrega", "Multiplica el número de objetos pedidos", "Probabilidad de salida concreta (%)", "Probabilidad de imponer una salida (-1 = valor de SPT)",
					"Multiplicador de búsqueda", "Multiplica el número de objetos a encontrar", "Objetivos extra (diarias)", "Añade hasta 4 objetivos a las diarias de Ref, sin restricciones: sobrevivir y extraer, 3 Scavs, 2 PMC, 5 enemigos de cualquier tipo (0 = ninguno)", "Objetivos extra (semanales)", "Añade hasta 4 objetivos a las semanales de Ref, sin restricciones: sobrevivir y extraer, 3 Scavs, 2 PMC, 5 enemigos de cualquier tipo (0 = ninguno)", "Reiniciar misiones de Ref", "Marca para reiniciar todas las misiones de Ref del mod (se pierde el progreso, las recompensas recibidas se mantienen). Se desmarca sola"
				}
			}
		};
		SplitWeights();
		Keys = Append(Keys, new string[3] { "dailyTarcoins", "weeklyTarcoins", "questTarcoins" });
		Items["fr"] = Append(Items["fr"], new string[6] { "TarCoins par journalière", "TarCoins donnés par chaque journalière de Ref, en plus du reste (0 = aucun)", "TarCoins par hebdo", "TarCoins donnés par chaque hebdo de Ref, en plus du reste (0 = aucun)", "TarCoins par quête", "TarCoins donnés par chaque quête du mod, en plus du reste (0 = aucun)" });
		Items["ru"] = Append(Items["ru"], new string[6] { "TarCoins за ежедневную", "TarCoins за каждую ежедневную Рефа, сверх остального (0 = нет)", "TarCoins за еженедельную", "TarCoins за каждую еженедельную Рефа, сверх остального (0 = нет)", "TarCoins за задание", "TarCoins за каждое задание мода, сверх остального (0 = нет)" });
		Items["ge"] = Append(Items["ge"], new string[6] { "TarCoins pro Tagesaufgabe", "TarCoins für jede Ref-Tagesaufgabe, zusätzlich zum Rest (0 = keine)", "TarCoins pro Wochenaufgabe", "TarCoins für jede Ref-Wochenaufgabe, zusätzlich zum Rest (0 = keine)", "TarCoins pro Aufgabe", "TarCoins für jede Aufgabe der Mod, zusätzlich zum Rest (0 = keine)" });
		Items["es"] = Append(Items["es"], new string[6] { "TarCoins por diaria", "TarCoins por cada diaria de Ref, además del resto (0 = ninguno)", "TarCoins por semanal", "TarCoins por cada semanal de Ref, además del resto (0 = ninguno)", "TarCoins por misión", "TarCoins por cada misión del mod, además del resto (0 = ninguno)" });
		Items["it"] = Append(Items["it"], new string[6] { "TarCoins per giornaliera", "TarCoins per ogni giornaliera di Ref, oltre al resto (0 = nessuno)", "TarCoins per settimanale", "TarCoins per ogni settimanale di Ref, oltre al resto (0 = nessuno)", "TarCoins per missione", "TarCoins per ogni missione della mod, oltre al resto (0 = nessuno)" });
		Items["po"] = Append(Items["po"], new string[6] { "TarCoins por diária", "TarCoins por cada diária do Ref, além do resto (0 = nenhum)", "TarCoins por semanal", "TarCoins por cada semanal do Ref, além do resto (0 = nenhum)", "TarCoins por missão", "TarCoins por cada missão do mod, além do resto (0 = nenhum)" });
		Items["pl"] = Append(Items["pl"], new string[6] { "TarCoins za dzienne", "TarCoins za każde dzienne zadanie Refa, oprócz reszty (0 = brak)", "TarCoins za tygodniowe", "TarCoins za każde tygodniowe zadanie Refa, oprócz reszty (0 = brak)", "TarCoins za zadanie", "TarCoins za każde zadanie z moda, oprócz reszty (0 = brak)" });
		Items["cz"] = Append(Items["cz"], new string[6] { "TarCoins za denní", "TarCoins za každý denní úkol Refa, navíc ke zbytku (0 = žádné)", "TarCoins za týdenní", "TarCoins za každý týdenní úkol Refa, navíc ke zbytku (0 = žádné)", "TarCoins za úkol", "TarCoins za každý úkol modu, navíc ke zbytku (0 = žádné)" });
		Items["sk"] = Append(Items["sk"], new string[6] { "TarCoins za dennú", "TarCoins za každú dennú úlohu Refa, navyše k zvyšku (0 = žiadne)", "TarCoins za týždennú", "TarCoins za každú týždennú úlohu Refa, navyše k zvyšku (0 = žiadne)", "TarCoins za úlohu", "TarCoins za každú úlohu modu, navyše k zvyšku (0 = žiadne)" });
		Items["hu"] = Append(Items["hu"], new string[6] { "TarCoins napi feladatért", "TarCoins minden Ref napi feladatért, a többi mellett (0 = nincs)", "TarCoins heti feladatért", "TarCoins minden Ref heti feladatért, a többi mellett (0 = nincs)", "TarCoins feladatonként", "TarCoins a mod minden feladatáért, a többi mellett (0 = nincs)" });
		Items["ro"] = Append(Items["ro"], new string[6] { "TarCoins pe zilnică", "TarCoins pentru fiecare zilnică Ref, pe lângă rest (0 = niciunul)", "TarCoins pe săptămânală", "TarCoins pentru fiecare săptămânală Ref, pe lângă rest (0 = niciunul)", "TarCoins pe misiune", "TarCoins pentru fiecare misiune a modului, pe lângă rest (0 = niciunul)" });
		Items["tu"] = Append(Items["tu"], new string[6] { "Günlük başına TarCoins", "Her Ref günlük görevi için ek olarak verilen TarCoin (0 = yok)", "Haftalık başına TarCoins", "Her Ref haftalık görevi için ek olarak verilen TarCoin (0 = yok)", "Görev başına TarCoins", "Modun her görevi için ek olarak verilen TarCoin (0 = yok)" });
		Items["ch"] = Append(Items["ch"], new string[6] { "每日任务 TarCoins", "每个 Ref 每日任务额外给予的 TarCoins（0 = 无）", "每周任务 TarCoins", "每个 Ref 每周任务额外给予的 TarCoins（0 = 无）", "每个任务 TarCoins", "模组的每个任务额外给予的 TarCoins（0 = 无）" });
		Items["jp"] = Append(Items["jp"], new string[6] { "デイリーの TarCoins", "Ref のデイリーごとに追加でもらえる TarCoins（0 = なし）", "ウィークリーの TarCoins", "Ref のウィークリーごとに追加でもらえる TarCoins（0 = なし）", "タスクごとの TarCoins", "この MOD のタスクごとに追加でもらえる TarCoins（0 = なし）" });
		Items["kr"] = Append(Items["kr"], new string[6] { "일일 임무 TarCoins", "Ref 일일 임무마다 추가로 주는 TarCoins (0 = 없음)", "주간 임무 TarCoins", "Ref 주간 임무마다 추가로 주는 TarCoins (0 = 없음)", "임무당 TarCoins", "모드의 임무마다 추가로 주는 TarCoins (0 = 없음)" });
		Items["es-mx"] = Append(Items["es-mx"], new string[6] { "TarCoins por diaria", "TarCoins por cada diaria de Ref, además del resto (0 = ninguno)", "TarCoins por semanal", "TarCoins por cada semanal de Ref, además del resto (0 = ninguno)", "TarCoins por misión", "TarCoins por cada misión del mod, además del resto (0 = ninguno)" });
	}

	private static void SplitWeights()
	{
		string[] array = new string[Items.Count];
		Items.Keys.CopyTo(array, 0);
		string[] array2 = new string[38];
		Array.Copy(Keys, array2, 34);
		array2[34] = "weeklyWeightElimination";
		array2[35] = "weeklyWeightCompletion";
		array2[36] = "weeklyWeightExploration";
		array2[37] = "weeklyWeightPickup";
		int num = Array.IndexOf(Keys, "weightElimination");
		int num2 = Array.IndexOf(Keys, "dailyExtraObjectiveCount");
		for (int i = 0; i < array.Length; i++)
		{
			string[] array3 = Items[array[i]];
			string[] array4 = new string[76];
			Array.Copy(array3, array4, 68);
			string text = array3[num2 * 2].Substring(array3[num2 * 2].LastIndexOf('('));
			string text2 = array3[num2 * 2 + 2].Substring(array3[num2 * 2 + 2].LastIndexOf('('));
			for (int j = 0; j < 4; j++)
			{
				string text3 = array3[(num + j) * 2];
				array4[(num + j) * 2] = text3 + " " + text;
				array4[68 + j * 2] = text3 + " " + text2;
				array4[69 + j * 2] = array3[(num + j) * 2 + 1];
			}
			Items[array[i]] = array4;
		}
		Keys = array2;
	}

	private static string[] Append(string[] a, string[] b)
	{
		string[] array = new string[a.Length + b.Length];
		Array.Copy(a, array, a.Length);
		Array.Copy(b, 0, array, a.Length, b.Length);
		return array;
	}
}
