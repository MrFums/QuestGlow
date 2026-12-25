using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using SPTushonka.Common.Http;

namespace QuestGlow
{
    [Flags]
    internal enum Need
    {
        None = 0,
        Collector = 1,
        Lightkeeper = 2,
        Lockout = 4,
        Event = 8,
        Modded = 16,
        // these two are worked out by the client, the server never sends them
        Pinned = 32,
        ThisMap = 64
    }

    internal static partial class QuestList
    {
        // short names so the table in QuestList.Data.cs stays readable
        private const Need C = Need.Collector;
        private const Need L = Need.Lightkeeper;
        private const Need X = Need.Lockout;
        private const Need E = Need.Event;

        // Quest Glow's server part. It works the list out from the server's own quest data, so quests
        // and requirements changed by other mods are right. The game only sends the client the quests
        // the player can see, so the client can't work it out itself.
        private const string Route = "/questglow/quests";

        // a server without the server part answers every try with an error, so give up after a few
        private const int MaxTries = 3;
        private static readonly TimeSpan RetryAfter = TimeSpan.FromMinutes(1);

        private sealed class Answer
        {
            public Dictionary<string, int> flags { get; set; }
            public Dictionary<string, string[]> maps { get; set; }
        }

        // The built-in table, replaced whole by the server's answer so a reader never sees a half-built one.
        private static volatile Dictionary<string, Need> _lookup;
        private static volatile Dictionary<string, string[]> _maps = new Dictionary<string, string[]>();
        private static volatile bool _fromServer;
        private static int _fetching;
        private static int _tries;
        private static DateTime _lastTry = DateTime.MinValue;

        // runs after the field initialisers of both parts, so Entries is filled in
        static QuestList()
        {
            var table = new Dictionary<string, Need>(Entries.Length);
            foreach (var entry in Entries)
            {
                // a quest listed twice (needed for the Collector and a lock-out) gets both flags
                table.TryGetValue(entry.Id, out var need);
                table[entry.Id] = need | entry.Need;
            }
            _lookup = table;
        }

        public static int Count => _lookup.Count;

        public static Need Get(string questId)
        {
            if (string.IsNullOrEmpty(questId))
                return Need.None;

            Fetch();
            return _lookup.TryGetValue(questId, out var need) ? need : Need.None;
        }

        // The maps a quest's objectives name, or null. Only known with the server part.
        public static string[] Maps(string questId)
        {
            return questId != null && _maps.TryGetValue(questId, out var maps) ? maps : null;
        }

        // Asks the server in the background, so the quest screen never waits on it.
        public static void Fetch()
        {
            if (_fromServer || _tries >= MaxTries || DateTime.UtcNow - _lastTry < RetryAfter)
                return;
            if (Interlocked.Exchange(ref _fetching, 1) == 1)
                return;

            _tries++;
            _lastTry = DateTime.UtcNow;
            Task.Run(() =>
            {
                try
                {
                    var answer = JsonSerializer.Deserialize<Answer>(RequestHandler.GetJson(Route));
                    if (answer?.flags == null || answer.flags.Count == 0)
                        throw new InvalidOperationException("empty answer");

                    var lookup = answer.flags.ToDictionary(pair => pair.Key, pair => (Need)pair.Value);
                    _maps = answer.maps ?? new Dictionary<string, string[]>();
                    _lookup = lookup;
                    _fromServer = true;
                    Plugin.Log.LogInfo($"Using the server's quest data ({lookup.Count} quests marked, "
                        + $"{lookup.Values.Count(need => (need & Need.Event) != 0)} event, "
                        + $"{lookup.Values.Count(need => (need & Need.Modded) != 0)} modded).");
                }
                catch (Exception e)
                {
                    if (_tries >= MaxTries)
                        Plugin.Log.LogInfo($"Quest Glow's server part didn't answer ({e.Message}), using the built-in quest list.");
                }
                finally
                {
                    Interlocked.Exchange(ref _fetching, 0);
                }
            });
        }
    }
}
