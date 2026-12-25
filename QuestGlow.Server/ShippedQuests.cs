using System.Text.Json;
using SPTarkov.DI.Annotations;
using SPTarkov.Common.Models.Logging;

namespace QuestGlow.Server;

// The ids of the quests SPT itself ships, read from its own quest file. A quest the server has that isn't
// in there was added by a mod.
[Injectable(InjectionType.Singleton)]
public class ShippedQuests(ISptLogger<ShippedQuests> logger)
{
    private static readonly string QuestFile =
        System.IO.Path.Combine(AppContext.BaseDirectory, "SPT_Data", "database", "templates", "quests.json");

    private readonly Lazy<HashSet<string>?> _ids = new(() => Read(logger));

    // null when the file couldn't be read: better to mark nothing as modded than everything
    public HashSet<string>? Ids => _ids.Value;

    private static HashSet<string>? Read(ISptLogger<ShippedQuests> logger)
    {
        try
        {
            var reader = new Utf8JsonReader(File.ReadAllBytes(QuestFile), new JsonReaderOptions
            {
                CommentHandling = JsonCommentHandling.Skip,
                AllowTrailingCommas = true
            });

            // only the names on the top level, everything under them is skipped
            var ids = new HashSet<string>();
            reader.Read();
            while (reader.Read() && reader.TokenType == JsonTokenType.PropertyName)
            {
                ids.Add(reader.GetString()!);
                reader.Skip();
            }

            return ids.Count > 0 ? ids : null;
        }
        catch (Exception e)
        {
            logger.Warning($"[Quest Glow] Couldn't read SPT's own quest list, so modded quests won't be marked: {e.Message}");
            return null;
        }
    }
}
