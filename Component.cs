using AIlimit;
using BepInEx.Logging;
using Comfort.Common;
using dvize.AILimit;
using EFT;
using EFT.UI.Ragfair;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Timers;
using UnityEngine;
using static EFT.SpeedTree.TreeWind;

namespace AILimit
{
    public class AILimitComponent : MonoBehaviour
    {
        internal static float botDistance;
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
        private static string location;

        protected static ManualLogSource Logger
        {
            get; private set;
        }

        private int botLimit;

        private static readonly object _lockObject = new object();
        

        public AILimitComponent()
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
            //reset static vars to work with new raid
            playerInfoMapping = new Dictionary<int, PlayerInfo>
            {
            };

            botList = new List<botPlayer>
            {
            };

            Logger.LogDebug("Setup Bot Distance for Map: " + botDistance);

            GetPlayers();
            

            botSpawnerClass.OnBotCreated += OnPlayerAdded;
            botSpawnerClass.OnBotRemoved += OnPlayerRemoved;
            maxBots = botSpawnerClass.MaxBots;

#if DEBUG
            Logger.LogMessage("Players: " + players.Count);
            botSpawnerClass.MaxBots = (int)(AILimitPlugin.MaxBotsMultiplier.Value * maxBots);
#endif

        }

        private void Awake()
        {
        }
        public static void Enable()
        {
            if (Singleton<IBotGame>.Instantiated)
            {
                gameWorld = Singleton<GameWorld>.Instance;
                gameWorld.GetOrAddComponent<AILimitComponent>();

                //botspawner is wrong class. bots being enabled here will limit bots spawned.
                botSpawnerClass = (Singleton<IBotGame>.Instance).BotsController.BotSpawner;
#if DEBUG
                Logger.LogMessage($"AILimit Enabled.");
#endif
            }
        }
        private void OnEnable()
        {
            // Map distance changes all handled by the same method
            ConfigManager.OnFactoryDistanceChanged += newValue => SettingsHandler.HandleMapDistanceChange("factory", newValue);
            ConfigManager.OnGroundZeroDistanceChanged += newValue => SettingsHandler.HandleMapDistanceChange("groundzero", newValue);
            ConfigManager.OnInterchangeDistanceChanged += newValue => SettingsHandler.HandleMapDistanceChange("interchange", newValue);
            ConfigManager.OnLaboratoryDistanceChanged += newValue => SettingsHandler.HandleMapDistanceChange("laboratory", newValue);
            ConfigManager.OnLighthouseDistanceChanged += newValue => SettingsHandler.HandleMapDistanceChange("lighthouse", newValue);
            ConfigManager.OnReserveDistanceChanged += newValue => SettingsHandler.HandleMapDistanceChange("reserve", newValue);
            ConfigManager.OnShorelineDistanceChanged += newValue => SettingsHandler.HandleMapDistanceChange("shoreline", newValue);
            ConfigManager.OnWoodsDistanceChanged += newValue => SettingsHandler.HandleMapDistanceChange("woods", newValue);
            ConfigManager.OnCustomsDistanceChanged += newValue => SettingsHandler.HandleMapDistanceChange("customs", newValue);
            ConfigManager.OnTarkovStreetsDistanceChanged += newValue => SettingsHandler.HandleMapDistanceChange("tarkovstreets", newValue);
            //ConfigManager.OnOtherConfigChanger += () => botSpawnerClass.MaxBots = (int)(AILimitPlugin.MaxBotsMultiplier.Value * maxBots);
        }


        private void SetupBotDistanceForMap()
        {
            location = gameWorld.LocationId.ToLower();

            switch (location)
            {
                case "factory4_day":
                case "factory4_night":
                    botLimit = AILimitPlugin.BotLimitFactory.Value;
                    botDistance = AILimitPlugin.factoryDistance.Value;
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
                default:
                    botLimit = AILimitPlugin.BotLimitFactory.Value;
                    botDistance = 200.0f;
                    break;
            }
#if DEBUG
            Logger.LogMessage($"The location detected is: {location} with radius: {botDistance}");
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
                    foreach (var player in gameWorld.AllAlivePlayersList)
                    {
                        if (player.IsAI)
                        {
                            ProcessPlayer(player);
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

                    // Add bot to the botList immediately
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
                        //player.AIData.BotOwner.BotTalk.Say(EPhraseTrigger.MumblePhrase, true);
                        if (bot.Distance < 10000f)
                        {
                            //player.Say(EPhraseTrigger.MumblePhrase, true);
                        }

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
            /*player = botOwner.GetPlayer;
            if (playerInfoMapping.ContainsKey(player.Id))
            {
                var playerInfo = playerInfoMapping[player.Id];
                if (botList.Contains(playerInfo.Bot))
                {
                    botList.Remove(playerInfo.Bot);
                }

                if (disabledBotsLastFrame.Contains(playerInfo.Bot))
                {
                    disabledBotsLastFrame.Remove(playerInfo.Bot);
                }

                playerInfoMapping.Remove(player.Id);
            }*/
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
                    frameCounter = 0; // Reset the frame counter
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
                dists.Add(Vector3.SqrMagnitude(botPlayer.Position - player.Position));
            }
            
            return dists.Min();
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
                        // Clear AI decision queue so they don't do anything when they are disabled.
                        if (player.gameObject.activeSelf == true || standBy.StandByType != BotStandByType.paused)
                        {
                            //player.AIData.BotOwner.DecisionQueue.Clear();

                            owner.Memory.GoalEnemy = null;
                            owner.Settings.FileSettings.Mind.CAN_STAND_BY = true;
                            standBy.CanDoStandBy = true;
                            if (standBy._owner != null)
                            {
                                standBy.DoStay();
                            }
                            standBy._nextCheckTime = Time.time + 1000f;
                            //player.gameObject.SetActive(false);
                            owner.BotState = EBotState.NonActive;
                            disabledBotsLastFrame.Add(bot);
                        }
                    }
                }
            }
#if DEBUG
            Logger.LogMessage("Active bots count: " + botCount + ". Inactive bots count: " + disabledBotsLastFrame.Count+ ". BotList: " + botList.Count);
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
#if DEBUG
            Logger.LogMessage("Wait for Bot # " + playerInfoMapping[botplayer.Id].Player.gameObject.name);
#endif
            //async while loop with await until bot actually in game
            int count = 0;

            bool isWaiting = true;
            while (isWaiting)
            {
                lock (_lockObject)
                {
                    isWaiting = playerInfoMapping[botplayer.Id] == null || count == 100;
                }
                if (!isWaiting) await Task.Delay(1000);
                count++;
            }

            isWaiting = true;
            while (isWaiting)
            {
                lock (_lockObject)
                {
                    isWaiting = playerInfoMapping[botplayer.Id].Player.CameraPosition == null;
                }
                if (!isWaiting) await Task.Delay(1000);
            }
            //		Message	"get_gameObject can only be called from the main thread.
            //		Constructors and field initializers will be executed from the loading thread when loading a scene.
            //		Don't use this function in the constructor or field initializers, instead move initialization code to the Awake or Start function."	string

            botplayer.timer.Stop();
            botplayer.eligibleNow = true;
#if DEBUG
            Logger.LogMessage("Bot # " + playerInfoMapping[botplayer.Id].Player.gameObject.name + " is now eligible.");
#endif
            return null;
        }


        private void OnDisable()
        {
            // Unsubscribe from map distance changes
            ConfigManager.OnFactoryDistanceChanged -= newValue => SettingsHandler.HandleMapDistanceChange("factory", newValue);
            ConfigManager.OnGroundZeroDistanceChanged -= newValue => SettingsHandler.HandleMapDistanceChange("groundzero", newValue);
            ConfigManager.OnInterchangeDistanceChanged -= newValue => SettingsHandler.HandleMapDistanceChange("interchange", newValue);
            ConfigManager.OnLaboratoryDistanceChanged -= newValue => SettingsHandler.HandleMapDistanceChange("laboratory", newValue);
            ConfigManager.OnLighthouseDistanceChanged -= newValue => SettingsHandler.HandleMapDistanceChange("lighthouse", newValue);
            ConfigManager.OnReserveDistanceChanged -= newValue => SettingsHandler.HandleMapDistanceChange("reserve", newValue);
            ConfigManager.OnShorelineDistanceChanged -= newValue => SettingsHandler.HandleMapDistanceChange("shoreline", newValue);
            ConfigManager.OnWoodsDistanceChanged -= newValue => SettingsHandler.HandleMapDistanceChange("woods", newValue);
            ConfigManager.OnCustomsDistanceChanged -= newValue => SettingsHandler.HandleMapDistanceChange("customs", newValue);
            ConfigManager.OnTarkovStreetsDistanceChanged -= newValue => SettingsHandler.HandleMapDistanceChange("tarkovstreets", newValue);
            //ConfigManager.OnOtherConfigChanger -= () => botSpawnerClass.MaxBots = (int)(AILimitPlugin.MaxBotsMultiplier.Value * maxBots);
        }

        private class PlayerInfo
        {
            public Player Player
            {
                get; set;
            }
            public botPlayer Bot
            {
                get; set;
            }
        }

        private class botPlayer
        {
            public int Id
            {
                get; set;
            }
            public float Distance
            {
                get; set;
            }
            public bool eligibleNow
            {
                get; set;
            }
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
