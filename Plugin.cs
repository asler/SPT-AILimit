using AILimit;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using dvize.AILimit;
using EFT;
using Il2CppInterop.Runtime.Injection;
using SPTushonka.Reflection.Patching;
using System;
using System.Reflection;

namespace AIlimit
{
    [BepInPlugin("com.dvize.ailimit", "dvize.AILimit", "1.10.1")]
    [BepInDependency("com.fika.core", BepInDependency.DependencyFlags.SoftDependency)]
    public class AILimitPlugin : BasePlugin
    {
        public static ConfigEntry<bool> PluginEnabled;
        public static ConfigEntry<int> BotLimitFactory;
        public static ConfigEntry<int> BotLimitFactoryEvent;
        public static ConfigEntry<int> BotLimitLaboratory;
        public static ConfigEntry<int> BotLimitLaboratoryEvent;
        public static ConfigEntry<int> BotLimitLaboratoryDark;
        public static ConfigEntry<int> BotLimitLabyrinth;
        public static ConfigEntry<int> BotLimitGroundZero;
        public static ConfigEntry<int> BotLimitCustoms;
        public static ConfigEntry<int> BotLimitReserveBase;
        public static ConfigEntry<int> BotLimitInterchange;
        public static ConfigEntry<int> BotLimitStreets;
        public static ConfigEntry<int> BotLimitWoods;
        public static ConfigEntry<int> BotLimitShoreline;
        public static ConfigEntry<int> BotLimitLighthouse;
        public static ConfigEntry<int> BotLimitTerminal;
        public static ConfigEntry<int> BotLimitIcebreaker;

#if DEBUG
        public static ConfigEntry<float> MaxBotsMultiplier;
#endif
        public static ConfigEntry<float> BotDistance;
        public static ConfigEntry<float> TimeAfterSpawn;
        public static ConfigEntry<int> FramesToCheck;

        public static ConfigEntry<int> factoryDistance;
        public static ConfigEntry<int> factoryEventDistance;
        public static ConfigEntry<int> interchangeDistance;
        public static ConfigEntry<int> laboratoryDistance;
        public static ConfigEntry<int> laboratoryEventDistance;
        public static ConfigEntry<int> laboratoryDarkDistance;
        public static ConfigEntry<int> labyrinthDistance;
        public static ConfigEntry<int> lighthouseDistance;
        public static ConfigEntry<int> reserveDistance;
        public static ConfigEntry<int> shorelineDistance;
        public static ConfigEntry<int> woodsDistance;
        public static ConfigEntry<int> customsDistance;
        public static ConfigEntry<int> tarkovstreetsDistance;
        public static ConfigEntry<int> groundZeroDistance;
        public static ConfigEntry<int> terminalDistance;
        public static ConfigEntry<int> icebreakerDistance;

        public override void Load()
        {
            ClassInjector.RegisterTypeInIl2Cpp<AILimitComponent>();

            PluginEnabled = Config.Bind(
                "Main Settings",
                "1. Plugin on/off",
                true,
                "");
#if DEBUG
            MaxBotsMultiplier = Config.Bind(
                "Main Settings",
                "2. Map Max Bots Multiplier",
                2f,
                new ConfigDescription("", new AcceptableValueRange<float>(.2f, 3f)));
#endif

            TimeAfterSpawn = Config.Bind(
                "Main Settings",
                "4. Time After Spawn",
                10f,
                "Time (sec) to wait before disabling");

            FramesToCheck = Config.Bind(
                "Main Settings",
                "5. Delay frames before recheck bots",
                300,
                "Time (frames) to wait before rechecking bots");


            // Bot Limits
            BotLimitFactory = Config.Bind(
                "Bot Limit (At Distance)",
                "01. Factory",
                6,
                new ConfigDescription("Based on your distance selected, limits up to this many # of bots moving at one time", new AcceptableValueRange<int>(0, 20))
            );

            BotLimitFactoryEvent = Config.Bind(
                "Bot Limit (At Distance)",
                "02. Factory Event",
                6,
                new ConfigDescription("Based on your distance selected, limits up to this many # of bots moving at one time", new AcceptableValueRange<int>(0, 20))
            );

            BotLimitLaboratory = Config.Bind(
                "Bot Limit (At Distance)",
                "03. Laboratory",
                6,
                new ConfigDescription("Based on your distance selected, limits up to this many # of bots moving at one time", new AcceptableValueRange<int>(0, 20))
            );

            BotLimitLaboratoryEvent = Config.Bind(
                "Bot Limit (At Distance)",
                "04. Laboratory Event",
                6,
                new ConfigDescription("Based on your distance selected, limits up to this many # of bots moving at one time", new AcceptableValueRange<int>(0, 20))
            );

            BotLimitLaboratoryDark = Config.Bind(
                "Bot Limit (At Distance)",
                "05. Laboratory Dark",
                6,
                new ConfigDescription("Based on your distance selected, limits up to this many # of bots moving at one time", new AcceptableValueRange<int>(0, 20))
            );

            BotLimitLabyrinth = Config.Bind(
                "Bot Limit (At Distance)",
                "06. Labyrinth",
                6,
                new ConfigDescription("Based on your distance selected, limits up to this many # of bots moving at one time", new AcceptableValueRange<int>(0, 20))
            );

            BotLimitGroundZero = Config.Bind(
                "Bot Limit (At Distance)",
                "07. Ground Zero",
                6,
                new ConfigDescription("Based on your distance selected, limits up to this many # of bots moving at one time", new AcceptableValueRange<int>(0, 20))
            );

            BotLimitCustoms = Config.Bind(
                "Bot Limit (At Distance)",
                "08. Customs",
                6,
                new ConfigDescription("Based on your distance selected, limits up to this many # of bots moving at one time", new AcceptableValueRange<int>(0, 20))
            );

            BotLimitReserveBase = Config.Bind(
                "Bot Limit (At Distance)",
                "09. Reserve Base",
                6,
                new ConfigDescription("Based on your distance selected, limits up to this many # of bots moving at one time", new AcceptableValueRange<int>(0, 20))
            );

            BotLimitInterchange = Config.Bind(
                "Bot Limit (At Distance)",
                "10. Interchange",
                6,
                new ConfigDescription("Based on your distance selected, limits up to this many # of bots moving at one time", new AcceptableValueRange<int>(0, 20))
            );

            BotLimitStreets = Config.Bind(
                "Bot Limit (At Distance)",
                "11. Streets",
                6,
                new ConfigDescription("Based on your distance selected, limits up to this many # of bots moving at one time", new AcceptableValueRange<int>(0, 20))
            );

            BotLimitWoods = Config.Bind(
                "Bot Limit (At Distance)",
                "12. Woods",
                6,
                new ConfigDescription("Based on your distance selected, limits up to this many # of bots moving at one time", new AcceptableValueRange<int>(0, 20))
            );

            BotLimitShoreline = Config.Bind(
                "Bot Limit (At Distance)",
                "13. Shoreline",
                6,
                new ConfigDescription("Based on your distance selected, limits up to this many # of bots moving at one time", new AcceptableValueRange<int>(0, 20))
            );

            BotLimitLighthouse = Config.Bind(
                "Bot Limit (At Distance)",
                "14. Lighthouse",
                6,
                new ConfigDescription("Based on your distance selected, limits up to this many # of bots moving at one time", new AcceptableValueRange<int>(0, 20))
            );

            BotLimitTerminal = Config.Bind(
                "Bot Limit (At Distance)",
                "15. Terminal",
                6,
                new ConfigDescription("Based on your distance selected, limits up to this many # of bots moving at one time", new AcceptableValueRange<int>(0, 20))
            );

            BotLimitIcebreaker = Config.Bind(
                "Bot Limit (At Distance)",
                "16. Icebreaker",
                6,
                new ConfigDescription("Based on your distance selected, limits up to this many # of bots moving at one time", new AcceptableValueRange<int>(0, 20))
            );


            // Map Distances
            factoryDistance = Config.Bind(
                "Map Related",
                "01. Factory",
                150,
                new ConfigDescription("Distance after which bots are disabled.", new AcceptableValueRange<int>(50, 400))
            );

            factoryEventDistance = Config.Bind(
                "Map Related",
                "02. Factory Event",
                150,
                new ConfigDescription("Distance after which bots are disabled.", new AcceptableValueRange<int>(50, 400))
            );

            laboratoryDistance = Config.Bind(
                "Map Related",
                "03. Laboratory",
                150,
                new ConfigDescription("Distance after which bots are disabled.", new AcceptableValueRange<int>(50, 400))
            );

            laboratoryEventDistance = Config.Bind(
                "Map Related",
                "04. Laboratory Event",
                150,
                new ConfigDescription("Distance after which bots are disabled.", new AcceptableValueRange<int>(50, 400))
            );

            laboratoryDarkDistance = Config.Bind(
                "Map Related",
                "05. Laboratory Dark",
                150,
                new ConfigDescription("Distance after which bots are disabled.", new AcceptableValueRange<int>(50, 400))
            );

            labyrinthDistance = Config.Bind(
                "Map Related",
                "06. Labyrinth",
                150,
                new ConfigDescription("Distance after which bots are disabled.", new AcceptableValueRange<int>(50, 400))
            );

            groundZeroDistance = Config.Bind(
                "Map Related",
                "07. Ground Zero",
                210,
                new ConfigDescription("Distance after which bots are disabled.", new AcceptableValueRange<int>(50, 400))
            );

            customsDistance = Config.Bind(
                "Map Related",
                "08. Customs",
                270,
                new ConfigDescription("Distance after which bots are disabled.", new AcceptableValueRange<int>(50, 400))
            );

            reserveDistance = Config.Bind(
                "Map Related",
                "09. Reserve Base",
                225,
                new ConfigDescription("Distance after which bots are disabled.", new AcceptableValueRange<int>(50, 400))
            );

            interchangeDistance = Config.Bind(
                "Map Related",
                "10. Interchange",
                300,
                new ConfigDescription("Distance after which bots are disabled.", new AcceptableValueRange<int>(50, 400))
            );

            tarkovstreetsDistance = Config.Bind(
                "Map Related",
                "11. Streets",
                270,
                new ConfigDescription("Distance after which bots are disabled.", new AcceptableValueRange<int>(50, 400))
            );

            woodsDistance = Config.Bind(
                "Map Related",
                "12. Woods",
                275,
                new ConfigDescription("Distance after which bots are disabled.", new AcceptableValueRange<int>(50, 400))
            );

            shorelineDistance = Config.Bind(
                "Map Related",
                "13. Shoreline",
                275,
                new ConfigDescription("Distance after which bots are disabled.", new AcceptableValueRange<int>(50, 400))
            );

            lighthouseDistance = Config.Bind(
                "Map Related",
                "14. Lighthouse",
                270,
                new ConfigDescription("Distance after which bots are disabled.", new AcceptableValueRange<int>(50, 400))
            );

            terminalDistance = Config.Bind(
                "Map Related",
                "15. Terminal",
                270,
                new ConfigDescription("Distance after which bots are disabled.", new AcceptableValueRange<int>(50, 400))
            );

            icebreakerDistance = Config.Bind(
                "Map Related",
                "16. Icebreaker",
                270,
                new ConfigDescription("Distance after which bots are disabled.", new AcceptableValueRange<int>(50, 400))
            );

            ConfigManager.Initialize();
            new NewGamePatch().Enable();
            new Patch2().Enable();
        }
    }

    //re-initializes each new game
    internal class NewGamePatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod() => typeof(GameWorld).GetMethod(nameof(GameWorld.OnGameStarted));

        [PatchPrefix]
        public static void PatchPrefix()
        {
            AILimitComponent.Enable();
        }
    }

    internal class Patch2 : ModulePatch
    {
        protected override MethodBase GetTargetMethod() => typeof(Player).GetMethod(nameof(Player.ComplexUpdate));

        [PatchPrefix]
        public static bool PatchPrefix(Player __instance)
        {
            if (__instance.gameObject.activeSelf)
            {
                return true;
            }
            return false;
        }
    }
}
