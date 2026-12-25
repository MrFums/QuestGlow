using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT;
using EFT.Quests;

namespace QuestGlow
{
    // Which map a quest is on, and whether that's the one the player is in.
    internal static class QuestMaps
    {
        // A quest names its map by the server's id for it, the raid by name.
        private static readonly Dictionary<string, string> Names = new Dictionary<string, string>
        {
            ["55f2d3fd4bdc2d5f408b4567"] = "factory",     // day
            ["59fc81d786f774390775787e"] = "factory",     // night
            ["6a8dd1325e15a5ea2e010820"] = "factory_event",
            ["56f40101d2720b2a4d8b45d6"] = "bigmap",      // Customs
            ["5704e3c2d2720bac5b8b4567"] = "woods",
            ["5704e554d2720bac5b8b456e"] = "shoreline",
            ["5714dbc024597771384a510d"] = "interchange",
            ["5704e5fad2720bc05b8b4567"] = "rezervbase",
            ["5704e4dad2720bb55b8b4567"] = "lighthouse",
            ["5714dc692459777137212e12"] = "tarkovstreets",
            ["653e6760052c01c1c805532f"] = "sandbox",     // Ground Zero
            ["65b8d6f5cdde2479cb2a3125"] = "sandbox",     // Ground Zero, level 21+
            ["68236e8153654e8c1200798a"] = "sandbox",
            ["5b0fc42d86f7744a585f9105"] = "laboratory",
            ["6a294a5b5eb5f9a1700417b7"] = "laboratory",  // dark Labs
            ["6a8dd0941fc6ba7a9505908f"] = "laboratory_event",
            ["6733700029c367a3d40b02af"] = "labyrinth",
            ["69af492a4819ea4ba10a69c5"] = "icebreaker"
        };

        // In raid, with something of this quest left to do on the map the player is in.
        public static bool IsHere(Quest quest)
        {
            if (quest.QuestStatus != EQuestStatus.Started)
                return false;

            string here = Singleton<GameWorld>.Instance?.LocationId?.ToLowerInvariant();
            if (string.IsNullOrEmpty(here) || here == "hideout")
                return false;

            // the quest's own map, in any version of it
            if (Names.TryGetValue(quest.Template.LocationId ?? "", out string map) && map == Family(here))
                return true;

            // then the ones its objectives name ("any" quests, or ones on two maps). Those are exact, some
            // only count on Factory at night, say.
            string[] maps = QuestList.Maps(quest.Template.Id);
            return maps != null && Array.IndexOf(maps, here) >= 0;
        }

        // Day and night Factory, the Ground Zero level brackets and dark Labs are one map to the player.
        // The Halloween versions of Factory and Labs are maps of their own, with their own quests.
        private static string Family(string name)
        {
            if (name.EndsWith("_event", StringComparison.Ordinal))
                return name;
            return name.StartsWith("factory", StringComparison.Ordinal) ? "factory"
                : name.StartsWith("sandbox", StringComparison.Ordinal) ? "sandbox"
                : name.StartsWith("laboratory", StringComparison.Ordinal) ? "laboratory"
                : name;
        }
    }
}
