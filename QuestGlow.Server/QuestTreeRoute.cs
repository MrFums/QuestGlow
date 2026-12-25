using Microsoft.AspNetCore.Http;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Models.Spt.Config;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Servers.Http;
using SPTarkov.Server.Core.Utils;

namespace QuestGlow.Server;

// GET /questglow/quests for the client plugin:
//   flags: quest id -> what it is (1 = Kappa, 2 = Lightkeeper, 4 = lock-out, 8 = event, 16 = added by a mod)
//   maps:  quest id -> the maps its objectives name, for quests that don't have one map of their own
// Worked out from the server's quest data on every call, so quests and requirements changed by other mods
// are included. The client only ever gets the quests the player can see, so it can't do this itself.
[Injectable(InjectionType.Singleton, TypePriority = OnLoadOrder.Preload)]
public class QuestTreeRoute(
    TemplateTable templates,
    QuestConfig questConfig,
    ShippedQuests shipped,
    RequestEncryptionUtil encryption,
    JsonUtil jsonUtil) : IHttpListener
{
    public const string Path = "/questglow/quests";

    private const string Collector = "5c51aac186f77432ea65c552";
    private const string KnockKnock = "625d7005a4eb80027c4f2e09";

    // same values as the client's Need flags
    private const int Kappa = 1;
    private const int Lightkeeper = 2;
    private const int Lockout = 4;
    private const int Event = 8;
    private const int Modded = 16;

    // a quest whose objectives name more maps than this can be done nearly anywhere
    private const int MostMaps = 4;

    public bool CanHandle(HttpContext context)
    {
        return context.Request.Path.Equals(Path, StringComparison.OrdinalIgnoreCase);
    }

    public async Task HandleAsync(MongoId sessionId, HttpContext context, CancellationToken cancellationToken)
    {
        var quests = templates.Quests.Values.ToDictionary(quest => quest.Id.ToString());
        var answer = new Dictionary<string, object>
        {
            ["flags"] = Flags(quests),
            ["maps"] = Maps(quests)
        };
        await ClientWire.WriteJsonAsync(context, encryption, jsonUtil.Serialize(answer) ?? "{}", cancellationToken);
    }

    private Dictionary<string, int> Flags(Dictionary<string, Quest> quests)
    {
        var flags = new Dictionary<string, int>();

        void Mark(IEnumerable<string> ids, int flag)
        {
            foreach (var id in ids)
            {
                flags[id] = flags.GetValueOrDefault(id) | flag;
            }
        }

        Mark(Prerequisites(quests, Collector), Kappa);
        Mark(Prerequisites(quests, KnockKnock), Lightkeeper);

        // starting or completing the target fails this quest for good, so both sides are a choice to make
        foreach (var quest in quests.Values)
        {
            foreach (var condition in QuestLinks(quest.Conditions.Fail).Where(IsChoice))
            {
                Mark(Targets(condition).Append(quest.Id.ToString()), Lockout);
            }
        }

        // SPT's own list of event quests. Mods that add event quests put theirs in it too.
        Mark(questConfig.EventQuests.Keys.Select(id => id.ToString()).Where(quests.ContainsKey), Event);

        if (shipped.Ids is { } shippedIds)
        {
            Mark(quests.Keys.Where(id => !shippedIds.Contains(id)), Modded);
        }

        return flags;
    }

    private static Dictionary<string, List<string>> Maps(Dictionary<string, Quest> quests)
    {
        var maps = new Dictionary<string, List<string>>();
        foreach (var (id, quest) in quests)
        {
            var named = (quest.Conditions.AvailableForFinish ?? [])
                .SelectMany(condition => condition.Counter?.Conditions ?? [])
                .Where(condition => condition.ConditionType == "Location")
                .SelectMany(Targets)
                .Select(location => location.ToLowerInvariant())
                .Distinct()
                .ToList();

            if (named.Select(Family).Distinct().Count() is > 0 and <= MostMaps)
            {
                maps[id] = named;
            }
        }

        return maps;
    }

    // Day and night Factory, the Ground Zero level brackets and dark Labs count as one map each
    private static string Family(string map)
    {
        return map.StartsWith("factory") ? "factory"
            : map.StartsWith("sandbox") ? "sandbox"
            : map.StartsWith("laboratory") ? "laboratory"
            : map;
    }

    // Everything a quest needs before it can be started, all the way back. A link that also accepts
    // the earlier quest failed can be met by finishing a rival that fails it (Big Customer fails
    // Chemical - Part 4), so those rivals are on the way too.
    private static HashSet<string> Prerequisites(Dictionary<string, Quest> quests, string root)
    {
        var seen = new HashSet<string>();
        var todo = new Stack<string>();
        todo.Push(root);

        while (todo.Count > 0)
        {
            var id = todo.Pop();
            if (!quests.TryGetValue(id, out var quest) || !seen.Add(id))
            {
                continue;
            }

            foreach (var link in QuestLinks(quest.Conditions.AvailableForStart))
            {
                foreach (var target in Targets(link))
                {
                    todo.Push(target);

                    if (link.Status?.Contains(QuestStatusEnum.Fail) == true && quests.TryGetValue(target, out var linked))
                    {
                        foreach (var rival in QuestLinks(linked.Conditions.Fail).SelectMany(Targets))
                        {
                            todo.Push(rival);
                        }
                    }
                }
            }
        }

        return seen;
    }

    private static IEnumerable<QuestCondition> QuestLinks(List<QuestCondition>? conditions)
    {
        return conditions?.Where(condition => condition.ConditionType == "Quest") ?? [];
    }

    // SPT 5.0's story quests also fail a quest when another one fails. That's a knock-on, not a
    // choice the player makes, so only starting or completing the other quest counts as a lock-out.
    private static bool IsChoice(QuestCondition condition)
    {
        return condition.Status is not { Count: > 0 }
            || condition.Status.Contains(QuestStatusEnum.Success)
            || condition.Status.Contains(QuestStatusEnum.Started);
    }

    private static IEnumerable<string> Targets(QuestCondition condition)
    {
        if (condition.Target?.IsList == true)
        {
            return condition.Target.List!;
        }

        return condition.Target?.Item is { } item ? [item] : [];
    }

    private static IEnumerable<string> Targets(QuestConditionCounterCondition condition)
    {
        if (condition.Target?.IsList == true)
        {
            return condition.Target.List!;
        }

        return condition.Target?.Item is { } item ? [item] : [];
    }
}
