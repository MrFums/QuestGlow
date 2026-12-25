using SPTarkov.Server.Core.Models.Spt.Mod;

namespace QuestGlow.Server;

public record ModMetadata : IModMetadata
{
    public string ModGuid { get; init; } = "com.fums.questglow.server";
    public string Name { get; init; } = "Quest Glow";
    public string Author { get; init; } = "Fums";
    public List<string>? Contributors { get; init; }
    public SemanticVersioning.Version Version { get; init; } = new("1.1.0");
    // the -0 lets SPT 5.0's pre-releases (5.0.0-BLEEDINGEDGEMODS) in too, plain ~5.0.0 would refuse them
    public SemanticVersioning.Range SptVersion { get; init; } = new("~5.0.0-0");
    public bool HasPrepatcher { get; init; } = false;
    public List<string>? Incompatibilities { get; init; }
    public Dictionary<string, SemanticVersioning.Range>? ModDependencies { get; init; }
    public string? Url { get; init; } = "https://github.com/MrFums/QuestGlow";
    public string License { get; init; } = "MIT";
}
