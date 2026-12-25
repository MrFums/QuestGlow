using System;
using System.Globalization;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;

namespace QuestGlow
{
    public enum BothMode
    {
        GoldAndBlue,
        GoldOnly,
        BlueOnly
    }

    // SPTushonka Core sets up the server connection, so it should load first for QuestList.Fetch.
    // Soft, so a renamed Core only costs a fetch retry instead of keeping Quest Glow from loading.
    [BepInPlugin(Guid, Name, Version)]
    [BepInDependency("com.sptushonka.core", BepInDependency.DependencyFlags.SoftDependency)]
    public class Plugin : BasePlugin
    {
        public const string Guid = "com.fums.questglow";
        public const string Name = "Fums-QuestGlow";
        public const string Version = "2.0.0";

        internal static new ManualLogSource Log;

        internal static ConfigEntry<bool> Enabled;
        internal static ConfigEntry<bool> ShowKappa;
        internal static ConfigEntry<bool> ShowLightkeeper;
        internal static ConfigEntry<BothMode> Both;
        internal static ConfigEntry<bool> ShowLockout;
        internal static ConfigEntry<bool> ShowPinned;
        internal static ConfigEntry<bool> ShowThisMap;
        internal static ConfigEntry<bool> ShowEvent;
        internal static ConfigEntry<bool> ShowModded;
        internal static ConfigEntry<int> MaxLights;

        internal static ConfigEntry<string> KappaColor;
        internal static ConfigEntry<string> LightkeeperColor;
        internal static ConfigEntry<string> LockoutColor;
        internal static ConfigEntry<string> PinnedColor;
        internal static ConfigEntry<string> ThisMapColor;
        internal static ConfigEntry<string> EventColor;
        internal static ConfigEntry<string> ModdedColor;
        internal static ConfigEntry<float> LapSeconds;
        internal static ConfigEntry<float> BeamLength;
        internal static ConfigEntry<float> Thickness;
        internal static ConfigEntry<float> Glow;
        internal static ConfigEntry<float> OutlineOpacity;

        // the colour settings, read once and again when they change, so the beam doesn't parse text every frame
        internal static Rgba Kappa, Lightkeeper, Lockout, Pinned, ThisMap, Event, Modded;

        public override void Load()
        {
            Log = base.Log;

            Enabled = Config.Bind("1. Quests", "Enabled", true,
                "Show the moving outline on quests.");
            ShowKappa = Config.Bind("1. Quests", "Mark Kappa quests", true,
                "Gold outline on quests needed for the Collector (Kappa container).");
            ShowLightkeeper = Config.Bind("1. Quests", "Mark Lightkeeper quests", true,
                "Blue outline on quests needed to unlock Lightkeeper.");
            Both = Config.Bind("1. Quests", "Quests needed for both", BothMode.GoldAndBlue,
                "GoldAndBlue: a gold and a blue beam chase each other round the box. "
                + "GoldOnly / BlueOnly: just the one colour.");
            ShowLockout = Config.Bind("1. Quests", "Mark lock-out quests", true,
                "Red outline on quests that fail for good if you start or complete a rival quest, "
                + "such as Big Customer, Out of Curiosity and Chemical - Part 4. Pick before you hand one in.");
            ShowPinned = Config.Bind("1. Quests", "Mark pinned quests", true,
                "White outline on quests you've pinned on Character > Tasks, so you can pick what to focus on. "
                + "Shows on the trader screen too.");
            ShowThisMap = Config.Bind("1. Quests", "Mark quests on this map", true,
                "Teal outline, in raid only, on quests you can work on in the map you're in.");
            ShowEvent = Config.Bind("1. Quests", "Mark event quests", true,
                "Purple outline on event quests, such as Halloween and Scourge.");
            ShowModded = Config.Bind("1. Quests", "Mark modded quests", true,
                "Green outline on quests added by a server mod. Needs Quest Glow's server part.");
            MaxLights = Config.Bind("1. Quests", "Most lights per quest", 3,
                new ConfigDescription("A quest that is more than one thing gets a light for each, up to this many. "
                    + "Pinned and lock-out come first, modded last.",
                    new AcceptableValueRange<int>(1, 4)));

            // BepInEx for IL2CPP games can't store colours, so they are kept as hex text
            KappaColor = BindColor("Kappa colour", "#FFC740", "Colour of the Kappa beam.", c => Kappa = c);
            LightkeeperColor = BindColor("Lightkeeper colour", "#409EFF", "Colour of the Lightkeeper beam.", c => Lightkeeper = c);
            LockoutColor = BindColor("Lock-out colour", "#FF4538", "Colour of the lock-out beam.", c => Lockout = c);
            PinnedColor = BindColor("Pinned colour", "#FFFFFF", "Colour of the pinned quest beam.", c => Pinned = c);
            ThisMapColor = BindColor("This map colour", "#2FE6D0", "Colour of the beam on quests for the map you're in.", c => ThisMap = c);
            EventColor = BindColor("Event colour", "#B45CFF", "Colour of the event quest beam.", c => Event = c);
            ModdedColor = BindColor("Modded colour", "#6BE34A", "Colour of the modded quest beam.", c => Modded = c);
            LapSeconds = Config.Bind("2. Look", "Seconds per lap", 4f,
                new ConfigDescription("How long the beam takes to go once round the box.",
                    new AcceptableValueRange<float>(1f, 20f)));
            BeamLength = Config.Bind("2. Look", "Beam length", 0.6f,
                new ConfigDescription("Length of the beam and its tail, as a share of the box outline.",
                    new AcceptableValueRange<float>(0.05f, 0.9f)));
            Thickness = Config.Bind("2. Look", "Line thickness", 2f,
                new ConfigDescription("Width of the beam's head in pixels. The tail thins out behind it.",
                    new AcceptableValueRange<float>(1f, 6f)));
            Glow = Config.Bind("2. Look", "Glow size", 4f,
                new ConfigDescription("How far the soft glow spreads outside the box. 0 turns it off.",
                    new AcceptableValueRange<float>(0f, 12f)));
            OutlineOpacity = Config.Bind("2. Look", "Resting outline opacity", 0.5f,
                new ConfigDescription("A faint steady outline drawn under the beam. 0 turns it off.",
                    new AcceptableValueRange<float>(0f, 1f)));

            var harmony = new Harmony(Guid);
            try
            {
                // the beam is a Unity component written in C#, so the game has to be told about it first
                ClassInjector.RegisterTypeInIl2Cpp<QuestBeam>();
                Patches.Apply(harmony);
            }
            catch (Exception e)
            {
                harmony.UnpatchSelf();
                Log.LogError($"{Name} {Version} failed to patch the quest UI, nothing will be shown: {e}");
                return;
            }

            Log.LogInfo($"{Name} {Version} loaded ({QuestList.Count} quests in the built-in list).");
            QuestList.Fetch();
        }

        private ConfigEntry<string> BindColor(string key, string fallback, string description, Action<Rgba> store)
        {
            var entry = Config.Bind("2. Look", key, fallback,
                description + " Hex, like " + fallback + ", with optional alpha (#RRGGBBAA).");
            Rgba defaultColor = ParseHex(fallback, default, null);

            void Read() => store(ParseHex(entry.Value, defaultColor, key));
            entry.SettingChanged += (_, _) => Read();
            Read();
            return entry;
        }

        // #RRGGBB or #RRGGBBAA, the # optional. Anything else falls back to the default colour.
        internal static Rgba ParseHex(string text, Rgba fallback, string key)
        {
            string hex = (text ?? "").Trim().TrimStart('#');
            if ((hex.Length == 6 || hex.Length == 8)
                && uint.TryParse(hex, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out uint value))
            {
                if (hex.Length == 6)
                    value = (value << 8) | 0xFF;
                return new Rgba(
                    ((value >> 24) & 0xFF) / 255f,
                    ((value >> 16) & 0xFF) / 255f,
                    ((value >> 8) & 0xFF) / 255f,
                    (value & 0xFF) / 255f);
            }

            if (key != null)
                Log.LogWarning($"\"{text}\" isn't a colour for {key}, using the default. Use hex like #FFC740.");
            return fallback;
        }
    }
}
