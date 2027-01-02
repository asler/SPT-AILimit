using System;
using AIlimit;

namespace dvize.AILimit
{
    internal static class ConfigManager
    {
        public static event Action<int> OnFactoryDistanceChanged;
        public static event Action<int> OnFactoryEventDistanceChanged;
        public static event Action<int> OnGroundZeroDistanceChanged;
        public static event Action<int> OnInterchangeDistanceChanged;
        public static event Action<int> OnLaboratoryDistanceChanged;
        public static event Action<int> OnLaboratoryEventDistanceChanged;
        public static event Action<int> OnLaboratoryDarkDistanceChanged;
        public static event Action<int> OnLabyrinthDistanceChanged;
        public static event Action<int> OnLighthouseDistanceChanged;
        public static event Action<int> OnReserveDistanceChanged;
        public static event Action<int> OnShorelineDistanceChanged;
        public static event Action<int> OnWoodsDistanceChanged;
        public static event Action<int> OnCustomsDistanceChanged;
        public static event Action<int> OnTarkovStreetsDistanceChanged;
        public static event Action<int> OnTerminalDistanceChanged;
        public static event Action<int> OnIcebreakerDistanceChanged;
        public static event Action OnOtherConfigChanger;

        public static void Initialize()
        {
            // Subscribe to the SettingChanged event for each ConfigEntry
            AILimitPlugin.factoryDistance.SettingChanged += (sender, e) => OnFactoryDistanceChanged?.Invoke(AILimitPlugin.factoryDistance.Value);
            AILimitPlugin.factoryEventDistance.SettingChanged += (sender, e) => OnFactoryEventDistanceChanged?.Invoke(AILimitPlugin.factoryEventDistance.Value);
            AILimitPlugin.groundZeroDistance.SettingChanged += (sender, e) => OnGroundZeroDistanceChanged?.Invoke(AILimitPlugin.groundZeroDistance.Value);
            AILimitPlugin.interchangeDistance.SettingChanged += (sender, e) => OnInterchangeDistanceChanged?.Invoke(AILimitPlugin.interchangeDistance.Value);
            AILimitPlugin.laboratoryDistance.SettingChanged += (sender, e) => OnLaboratoryDistanceChanged?.Invoke(AILimitPlugin.laboratoryDistance.Value);
            AILimitPlugin.laboratoryEventDistance.SettingChanged += (sender, e) => OnLaboratoryEventDistanceChanged?.Invoke(AILimitPlugin.laboratoryEventDistance.Value);
            AILimitPlugin.laboratoryDarkDistance.SettingChanged += (sender, e) => OnLaboratoryDarkDistanceChanged?.Invoke(AILimitPlugin.laboratoryDarkDistance.Value);
            AILimitPlugin.labyrinthDistance.SettingChanged += (sender, e) => OnLabyrinthDistanceChanged?.Invoke(AILimitPlugin.labyrinthDistance.Value);
            AILimitPlugin.lighthouseDistance.SettingChanged += (sender, e) => OnLighthouseDistanceChanged?.Invoke(AILimitPlugin.lighthouseDistance.Value);
            AILimitPlugin.reserveDistance.SettingChanged += (sender, e) => OnReserveDistanceChanged?.Invoke(AILimitPlugin.reserveDistance.Value);
            AILimitPlugin.shorelineDistance.SettingChanged += (sender, e) => OnShorelineDistanceChanged?.Invoke(AILimitPlugin.shorelineDistance.Value);
            AILimitPlugin.woodsDistance.SettingChanged += (sender, e) => OnWoodsDistanceChanged?.Invoke(AILimitPlugin.woodsDistance.Value);
            AILimitPlugin.customsDistance.SettingChanged += (sender, e) => OnCustomsDistanceChanged?.Invoke(AILimitPlugin.customsDistance.Value);
            AILimitPlugin.tarkovstreetsDistance.SettingChanged += (sender, e) => OnTarkovStreetsDistanceChanged?.Invoke(AILimitPlugin.tarkovstreetsDistance.Value);
            AILimitPlugin.terminalDistance.SettingChanged += (sender, e) => OnTerminalDistanceChanged?.Invoke(AILimitPlugin.terminalDistance.Value);
            AILimitPlugin.icebreakerDistance.SettingChanged += (sender, e) => OnIcebreakerDistanceChanged?.Invoke(AILimitPlugin.icebreakerDistance.Value);
        }
    }
}
