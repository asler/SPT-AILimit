using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using AIlimit;
using BepInEx.Logging;
using Comfort.Common;
using dvize.AILimit;
using EFT;
using UnityEngine;

namespace AILimit
{
    public class AILimitComponent : MonoBehaviour
    {
        internal static float botDistance;
        internal static string currentLocation;
        private static int botCount;
        private static GameWorld gameWorld;

        private int frameCounter = 3000;
        private List<botPlayer> disabledBotsLastFrame = new List<botPlayer>();

        private static Dictionary<int, PlayerInfo> playerInfoMapping = new Dictionary<int, PlayerInfo>();
        private static List<botPlayer> botList = new List<botPlayer>();
        private List<Player> players = new List<Player>();

        private botPlayer bot;
        private Player player;
        private int maxBots;

        private static BotSpawner botSpawnerClass;
        private bool lastPluginState;

        private Action<BotOwner> onBotCreatedAction;
        private Action<BotOwner> onBotRemovedAction;

        private Action<int> onFactoryDistChanged;
        private Action<int> onFactoryEventDistChanged;
        private Action<int> onGroundZeroDistChanged;
        private Action<int> onInterchangeDistChanged;
        private Action<int> onLaboratoryDistChanged;
        private Action<int> onLaboratoryEventDistChanged;
        private Action<int> onLaboratoryDarkDistChanged;
        private Action<int> onLabyrinthDistChanged;
        private Action<int> onLighthouseDistChanged;
        private Action<int> onReserveDistChanged;
        private Action<int> onShorelineDistChanged;
        private Action<int> onWoodsDistChanged;
        private Action<int> onCustomsDistChanged;
        private Action<int> onStreetsDistChanged;
        private Action<int> onTerminalDistChanged;
        private Action<int> onIcebreakerDistChanged;

        protected static ManualLogSource Logger
        {
            get; private set;
        }

        private int botLimit;

        private static readonly object _lockObject = new object();

        public AILimitComponent(IntPtr pointer) : base(pointer)
        {
        }

        private void Awake()
        {
            if (Logger == null)
            {
                Logger = BepInEx.Logging.Logger.CreateLogSource(nameof(AILimitComponent));
            }
        }

        private void Start()
        {
            SetupBotDistanceForMap();
            lastPluginState = false;

            playerInfoMapping = new Dictionary<int, PlayerInfo>();
            botList = new List<botPlayer>();

            Logger.LogDebug("Setup Bot Distance for Map: " + botDistance);

            GetPlayers();

            if (botSpawnerClass != null)
            {
                maxBots = botSpawnerClass.MaxBots;
#if DEBUG
                Logger.LogMessage("Players: " + players.Count);
                botSpawnerClass.MaxBots = (int)(AILimitPlugin.MaxBotsMultiplier.Value * maxBots);
#endif
            }
        }

        public static void Enable()
        {
            if (Singleton<IBotGame>.Instantiated)
            {
                gameWorld = Singleton<GameWorld>.Instance;
                botSpawnerClass = Singleton<IBotGame>.Instance.BotsController.BotSpawner;
                gameWorld.GetOrAddComponent<AILimitComponent>();
#if DEBUG
                Logger.LogMessage($"AILimit Enabled.");
#endif
            }
        }

        private void OnEnable()
        {
            if (botSpawnerClass != null)
            {
                onBotCreatedAction = new Action<BotOwner>(OnPlayerAdded);
                onBotRemovedAction = new Action<BotOwner>(OnPlayerRemoved);
                botSpawnerClass.OnBotCreated += onBotCreatedAction;
                botSpawnerClass.OnBotRemoved += onBotRemovedAction;
            }

            onFactoryDistChanged = newValue => SettingsHandler.HandleMapDistanceChange("factory", newValue);
            onFactoryEventDistChanged = newValue => SettingsHandler.HandleMapDistanceChange("factory_event", newValue);
            onGroundZeroDistChanged = newValue => SettingsHandler.HandleMapDistanceChange("groundzero", newValue);
            onInterchangeDistChanged = newValue => SettingsHandler.HandleMapDistanceChange("interchange", newValue);
            onLaboratoryDistChanged = newValue => SettingsHandler.HandleMapDistanceChange("laboratory", newValue);
            onLaboratoryEventDistChanged = newValue => SettingsHandler.HandleMapDistanceChange("laboratory_event", newValue);
            onLaboratoryDarkDistChanged = newValue => SettingsHandler.HandleMapDistanceChange("laboratory_dark", newValue);
            onLabyrinthDistChanged = newValue => SettingsHandler.HandleMapDistanceChange("labyrinth", newValue);
            onLighthouseDistChanged = newValue => SettingsHandler.HandleMapDistanceChange("lighthouse", newValue);
            onReserveDistChanged = newValue => SettingsHandler.HandleMapDistanceChange("reserve", newValue);
            onShorelineDistChanged = newValue => SettingsHandler.HandleMapDistanceChange("shoreline", newValue);
            onWoodsDistChanged = newValue => SettingsHandler.HandleMapDistanceChange("woods", newValue);
            onCustomsDistChanged = newValue => SettingsHandler.HandleMapDistanceChange("customs", newValue);
            onStreetsDistChanged = newValue => SettingsHandler.HandleMapDistanceChange("tarkovstreets", newValue);
            onTerminalDistChanged = newValue => SettingsHandler.HandleMapDistanceChange("terminal", newValue);
            onIcebreakerDistChanged = newValue => SettingsHandler.HandleMapDistanceChange("icebreaker", newValue);

            ConfigManager.OnFactoryDistanceChanged += onFactoryDistChanged;
            ConfigManager.OnFactoryEventDistanceChanged += onFactoryEventDistChanged;
            ConfigManager.OnGroundZeroDistanceChanged += onGroundZeroDistChanged;
            ConfigManager.OnInterchangeDistanceChanged += onInterchangeDistChanged;
            ConfigManager.OnLaboratoryDistanceChanged += onLaboratoryDistChanged;
            ConfigManager.OnLaboratoryEventDistanceChanged += onLaboratoryEventDistChanged;
            ConfigManager.OnLaboratoryDarkDistanceChanged += onLaboratoryDarkDistChanged;
            ConfigManager.OnLabyrinthDistanceChanged += onLabyrinthDistChanged;
            ConfigManager.OnLighthouseDistanceChanged += onLighthouseDistChanged;
            ConfigManager.OnReserveDistanceChanged += onReserveDistChanged;
            ConfigManager.OnShorelineDistanceChanged += onShorelineDistChanged;
            ConfigManager.OnWoodsDistanceChanged += onWoodsDistChanged;
            ConfigManager.OnCustomsDistanceChanged += onCustomsDistChanged;
            ConfigManager.OnTarkovStreetsDistanceChanged += onStreetsDistChanged;
            ConfigManager.OnTerminalDistanceChanged += onTerminalDistChanged;
            ConfigManager.OnIcebreakerDistanceChanged += onIcebreakerDistChanged;
        }

        private void SetupBotDistanceForMap()
        {
            currentLocation = gameWorld.LocationId.ToLower();

            switch (currentLocation)
            {
                case "factory4_day":
                case "factory4_night":
                    botLimit = AILimitPlugin.BotLimitFactory.Value;
                    botDistance = AILimitPlugin.factoryDistance.Value;
                    break;
                case "factory_event":
                    botLimit = AILimitPlugin.BotLimitFactoryEvent.Value;
                    botDistance = AILimitPlugin.factoryEventDistance.Value;
                    break;
                case "bigmap":
                    botLimit = AILimitPlugin.BotLimitCustoms.Value;
                    botDistance = AILimitPlugin.customsDistance.Value;
                    break;
                case "sandbox":
                case "sandbox_high":
                    botLimit = AILimitPlugin.BotLimitGroundZero.Value;
                    botDistance = AILimitPlugin.groundZeroDistance.Value;
                    break;
                case "interchange":
                    botLimit = AILimitPlugin.BotLimitInterchange.Value;
                    botDistance = AILimitPlugin.interchangeDistance.Value;
                    break;
                case "rezervbase":
                    botLimit = AILimitPlugin.BotLimitReserveBase.Value;
                    botDistance = AILimitPlugin.reserveDistance.Value;
                    break;
                case "laboratory":
                    botLimit = AILimitPlugin.BotLimitLaboratory.Value;
                    botDistance = AILimitPlugin.laboratoryDistance.Value;
                    break;
                case "laboratory_event":
                    botLimit = AILimitPlugin.BotLimitLaboratoryEvent.Value;
                    botDistance = AILimitPlugin.laboratoryEventDistance.Value;
                    break;
                case "laboratory_dark":
                    botLimit = AILimitPlugin.BotLimitLaboratoryDark.Value;
                    botDistance = AILimitPlugin.laboratoryDarkDistance.Value;
                    break;
                case "labyrinth":
                    botLimit = AILimitPlugin.BotLimitLabyrinth.Value;
                    botDistance = AILimitPlugin.labyrinthDistance.Value;
                    break;
                case "lighthouse":
                    botLimit = AILimitPlugin.BotLimitLighthouse.Value;
                    botDistance = AILimitPlugin.lighthouseDistance.Value;
                    break;
                case "shoreline":
                    botLimit = AILimitPlugin.BotLimitShoreline.Value;
                    botDistance = AILimitPlugin.shorelineDistance.Value;
                    break;
                case "woods":
                    botLimit = AILimitPlugin.BotLimitWoods.Value;
                    botDistance = AILimitPlugin.woodsDistance.Value;
                    break;
                case "tarkovstreets":
                    botLimit = AILimitPlugin.BotLimitStreets.Value;
                    botDistance = AILimitPlugin.tarkovstreetsDistance.Value;
                    break;
                case "terminal":
                    botLimit = AILimitPlugin.BotLimitTerminal.Value;
                    botDistance = AILimitPlugin.terminalDistance.Value;
                    break;
                case "icebreaker":
                    botLimit = AILimitPlugin.BotLimitIcebreaker.Value;
                    botDistance = AILimitPlugin.icebreakerDistance.Value;
                    break;
                default:
                    botLimit = AILimitPlugin.BotLimitFactory.Value;
                    botDistance = 200.0f;
                    break;
            }
#if DEBUG
            Logger.LogMessage($"The location detected is: {currentLocation} with radius: {botDistance}");
#endif
        }

        private void GetPlayers()
        {
            foreach (var player in gameWorld.AllAlivePlayersList)
            {
                if (!player.IsAI)
                {
                    players.Add(player);
                }
            }

#if DEBUG
            Logger.LogMessage($"{players.Count} Players in game.");
#endif
        }

        public void OnPlayerAdded(BotOwner botOwner)
        {
            if (botOwner.GetPlayer.IsAI)
            {
                player = botOwner.GetPlayer;
#if DEBUG
                Logger.LogMessage("In OnPlayerAdded Method: " + player.gameObject.name);
#endif
                ProcessPlayer(player);

                if (botList.Count != gameWorld.AllAlivePlayersList.Count - 1)
                {
                    foreach (var p in gameWorld.AllAlivePlayersList)
                    {
                        if (p.IsAI)
                        {
                            ProcessPlayer(p);
                        }
                    }
                }
#if DEBUG
                Logger.LogMessage($"{botList.Count} bots in list from total {gameWorld.AllAlivePlayersList.Count - 1} bots.");
#endif
            }
        }

        public static void ProcessPlayer(Player player)
        {
            lock (_lockObject)
            {
                if (!playerInfoMapping.ContainsKey(player.Id))
                {
                    var playerInfo = new PlayerInfo
                    {
                        Player = player,
                        Bot = new botPlayer(player.Id)
                    };

                    playerInfoMapping.Add(player.Id, playerInfo);
                    botList.Add(playerInfo.Bot);

#if DEBUG
                    Logger.LogMessage("Added: " + player.Profile.Info.Settings.Role + " - " + player.Profile.Nickname + " to botList");
#endif

                    var bot = playerInfo.Bot;
                    bot.Distance = Vector3.SqrMagnitude(player.Position - gameWorld.MainPlayer.Position);

                    BotStandBy standBy = player.AIData.BotOwner.StandBy;
                    if (standBy != null)
                    {
                        standBy.CanDoStandBy = true;
                    }

                    if (!bot.timer.Enabled && player.CameraPosition != null)
                    {
                        bot.timer.Enabled = true;
                        bot.timer.Start();
                    }
                    else
                    {
#if DEBUG
                        Logger.LogMessage("Bot Timer dont start");
#endif
                    }
                }
            }
        }

        public void OnPlayerRemoved(BotOwner botOwner)
        {
        }

        private void AddBotsAtRaidStart()
        {
            foreach (var player in gameWorld.AllAlivePlayersList)
            {
                if (player.IsAI)
                {
                    ProcessPlayer(player);
                }
            }
        }

        private void Update()
        {
            if (AILimitPlugin.PluginEnabled.Value)
            {
                lastPluginState = AILimitPlugin.PluginEnabled.Value;
                frameCounter++;

                if (frameCounter >= AILimitPlugin.FramesToCheck.Value)
                {
                    if (botList.Count == 0)
                    {
                        AddBotsAtRaidStart();
                    }

                    UpdateBots();
                    frameCounter = 0;
                }
                else if (frameCounter == 1 && disabledBotsLastFrame.Count > 0)
                {
                    UpdateBotsWithDisabledList();
                }
            }
            else if (lastPluginState != AILimitPlugin.PluginEnabled.Value)
            {
                lastPluginState = AILimitPlugin.PluginEnabled.Value;
                lock (_lockObject)
                {
                    foreach (var bot in botList)
                    {
                        player = playerInfoMapping[bot.Id].Player;
                        if (player == null) continue;

                        BotStandBy standBy = player.AIData.BotOwner.StandBy;
                        standBy.Activate();
                        standBy._nextCheckTime = Time.time + 10f;
                        player.gameObject.SetActive(true);
                    }
                }
            }
        }

        private float getMinDistanceToBot(Player botPlayer)
        {
            List<float> dists = new List<float>();
            foreach (Player player in players)
            {
                if (player != null)
                {
                    dists.Add(Vector3.SqrMagnitude(botPlayer.Position - player.Position));
                }
            }

            return dists.Count > 0 ? dists.Min() : float.MaxValue;
        }

        private void UpdateBots()
        {
            botCount = 0;
            lock (_lockObject)
            {
                float maxBotDistSqr = botDistance * botDistance;
                botList.ForEach(bot => bot.Distance = getMinDistanceToBot(playerInfoMapping[bot.Id].Player));
                botList.Sort((a, b) => a.Distance.CompareTo(b.Distance));

                foreach (var bot in botList)
                {
                    var player = playerInfoMapping[bot.Id].Player;

                    if (player == null)
                    {
                        continue;
                    }

                    BotOwner owner = player.AIData.BotOwner;

                    if (owner.IsDead)
                    {
                        if (!player.gameObject.activeSelf) player.gameObject.SetActive(true);
                        continue;
                    }

                    BotStandBy standBy = owner.StandBy;

                    if (standBy == null)
                    {
                        continue;
                    }

                    if (botCount < botLimit &&
                        bot.Distance < maxBotDistSqr &&
                        bot.eligibleNow)
                    {
                        if (player.gameObject.activeSelf == false || standBy.StandByType == BotStandByType.paused)
                        {
                            standBy.Activate();
                            standBy._nextCheckTime = Time.time + 10f;
                            player.gameObject.SetActive(true);
                            owner.BotState = EBotState.Active;
                        }
                        botCount++;
                    }
                    else if (bot.eligibleNow && !disabledBotsLastFrame.Contains(bot))
                    {
                        if (player.gameObject.activeSelf == true || standBy.StandByType != BotStandByType.paused)
                        {
                            owner.Memory.GoalEnemy = null;
                            owner.Settings.FileSettings.Mind.CAN_STAND_BY = true;
                            standBy.CanDoStandBy = true;
                            if (standBy._owner != null)
                            {
                                standBy.DoStay();
                            }
                            standBy._nextCheckTime = Time.time + 1000f;
                            owner.BotState = EBotState.NonActive;
                            disabledBotsLastFrame.Add(bot);
                        }
                    }
                }
            }
#if DEBUG
            Logger.LogMessage("Active bots count: " + botCount + ". Inactive bots count: " + disabledBotsLastFrame.Count + ". BotList: " + botList.Count);
#endif
        }

        private void UpdateBotsWithDisabledList()
        {
            lock (_lockObject)
            {
                foreach (var bot in disabledBotsLastFrame)
                {
                    player = playerInfoMapping[bot.Id].Player;

                    if (player == null || !player.HealthController.IsAlive || player.AIData.BotOwner.IsDead)
                    {
                        continue;
                    }

                    if (bot.eligibleNow)
                    {
                        BotOwner owner = player.AIData.BotOwner;
                        owner.DecisionQueue.Clear();
                        owner.Memory.GoalEnemy = null;
                        if (player.gameObject.activeSelf)
                        {
                            player.gameObject.SetActive(false);
                            owner.BotState = EBotState.NonActive;
                        }
#if DEBUG
                        Logger.LogMessage("Bot # " + player.gameObject.name + " deactivated.");
#endif
                    }
                }
            }
            disabledBotsLastFrame.Clear();
        }

        private static async Task<ElapsedEventHandler> EligiblePool(botPlayer botplayer)
        {
            int count = 0;
            bool isWaiting = true;
            while (isWaiting)
            {
                lock (_lockObject)
                {
                    isWaiting = !playerInfoMapping.ContainsKey(botplayer.Id) || count >= 100;
                }
                if (isWaiting) await Task.Delay(1000);
                count++;
            }

            botplayer.timer.Stop();
            botplayer.eligibleNow = true;
            return null;
        }

        private void OnDisable()
        {
            if (botSpawnerClass != null)
            {
                if (onBotCreatedAction != null) botSpawnerClass.OnBotCreated -= onBotCreatedAction;
                if (onBotRemovedAction != null) botSpawnerClass.OnBotRemoved -= onBotRemovedAction;
            }

            ConfigManager.OnFactoryDistanceChanged -= onFactoryDistChanged;
            ConfigManager.OnFactoryEventDistanceChanged -= onFactoryEventDistChanged;
            ConfigManager.OnGroundZeroDistanceChanged -= onGroundZeroDistChanged;
            ConfigManager.OnInterchangeDistanceChanged -= onInterchangeDistChanged;
            ConfigManager.OnLaboratoryDistanceChanged -= onLaboratoryDistChanged;
            ConfigManager.OnLaboratoryEventDistanceChanged -= onLaboratoryEventDistChanged;
            ConfigManager.OnLaboratoryDarkDistanceChanged -= onLaboratoryDarkDistChanged;
            ConfigManager.OnLabyrinthDistanceChanged -= onLabyrinthDistChanged;
            ConfigManager.OnLighthouseDistanceChanged -= onLighthouseDistChanged;
            ConfigManager.OnReserveDistanceChanged -= onReserveDistChanged;
            ConfigManager.OnShorelineDistanceChanged -= onShorelineDistChanged;
            ConfigManager.OnWoodsDistanceChanged -= onWoodsDistChanged;
            ConfigManager.OnCustomsDistanceChanged -= onCustomsDistChanged;
            ConfigManager.OnTarkovStreetsDistanceChanged -= onStreetsDistChanged;
            ConfigManager.OnTerminalDistanceChanged -= onTerminalDistChanged;
            ConfigManager.OnIcebreakerDistanceChanged -= onIcebreakerDistChanged;

            currentLocation = null;

            lock (_lockObject)
            {
                foreach (var bot in botList)
                {
                    bot.timer?.Stop();
                    bot.timer?.Dispose();
                }
            }
        }

        private class PlayerInfo
        {
            public Player Player { get; set; }
            public botPlayer Bot { get; set; }
        }

        private class botPlayer
        {
            public int Id { get; set; }
            public float Distance { get; set; }
            public bool eligibleNow { get; set; }
            public System.Timers.Timer timer;

            public botPlayer(int newID)
            {
                Id = newID;
                eligibleNow = false;

                timer = new System.Timers.Timer();
                timer.Elapsed += async (sender, e) => await EligiblePool(this);
                timer.Interval = AILimitPlugin.TimeAfterSpawn.Value * 1000;
                timer.Enabled = false;
                timer.AutoReset = false;
            }
        }
    }
}
