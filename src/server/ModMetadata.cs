using System.Collections.Generic;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SemanticVersioning;

namespace RefExtraQuests;

public record ModMetadata : IModMetadata
{
	public string ModGuid { get; init; } = "com.praedlab.refextraquests";

	public string Name { get; init; } = "Ref Extra Quests";

	public string Author { get; init; } = "PraED-lab";

	public List<string>? Contributors { get; init; }

	public Version Version { get; init; } = new Version("3.0.0");

	public Range SptVersion { get; init; } = new Range("~5.0.0");

	public bool HasPrepatcher { get; init; }

	public List<string>? Incompatibilities { get; init; }

	public Dictionary<string, Range>? ModDependencies { get; init; }

	public string? Url { get; init; }

	public string License { get; init; } = "MIT";
}
