using AIlimit;
using AILimit;

namespace dvize.AILimit
{
    internal class SettingsHandler
    {
        internal static void HandleMapDistanceChange(string mapName, float newValue)
        {
            string activeLoc = AILimitComponent.currentLocation;
            if (string.IsNullOrEmpty(activeLoc))
                return;

            switch (mapName)
            {
                case "factory":
                    if (activeLoc == "factory4_day" || activeLoc == "factory4_night")
                        AILimitComponent.botDistance = AILimitPlugin.factoryDistance.Value;
                    break;
                case "factory_event":
                    if (activeLoc == "factory_event")
                        AILimitComponent.botDistance = AILimitPlugin.factoryEventDistance.Value;
                    break;
                case "customs":
                    if (activeLoc == "bigmap")
                        AILimitComponent.botDistance = AILimitPlugin.customsDistance.Value;
                    break;
                case "groundzero":
                    if (activeLoc == "sandbox" || activeLoc == "sandbox_high")
                        AILimitComponent.botDistance = AILimitPlugin.groundZeroDistance.Value;
                    break;
                case "interchange":
                    if (activeLoc == "interchange")
                        AILimitComponent.botDistance = AILimitPlugin.interchangeDistance.Value;
                    break;
                case "reserve":
                    if (activeLoc == "rezervbase")
                        AILimitComponent.botDistance = AILimitPlugin.reserveDistance.Value;
                    break;
                case "laboratory":
                    if (activeLoc == "laboratory")
                        AILimitComponent.botDistance = AILimitPlugin.laboratoryDistance.Value;
                    break;
                case "laboratory_event":
                    if (activeLoc == "laboratory_event")
                        AILimitComponent.botDistance = AILimitPlugin.laboratoryEventDistance.Value;
                    break;
                case "laboratory_dark":
                    if (activeLoc == "laboratory_dark")
                        AILimitComponent.botDistance = AILimitPlugin.laboratoryDarkDistance.Value;
                    break;
                case "labyrinth":
                    if (activeLoc == "labyrinth")
                        AILimitComponent.botDistance = AILimitPlugin.labyrinthDistance.Value;
                    break;
                case "lighthouse":
                    if (activeLoc == "lighthouse")
                        AILimitComponent.botDistance = AILimitPlugin.lighthouseDistance.Value;
                    break;
                case "shoreline":
                    if (activeLoc == "shoreline")
                        AILimitComponent.botDistance = AILimitPlugin.shorelineDistance.Value;
                    break;
                case "woods":
                    if (activeLoc == "woods")
                        AILimitComponent.botDistance = AILimitPlugin.woodsDistance.Value;
                    break;
                case "tarkovstreets":
                    if (activeLoc == "tarkovstreets")
                        AILimitComponent.botDistance = AILimitPlugin.tarkovstreetsDistance.Value;
                    break;
                case "terminal":
                    if (activeLoc == "terminal")
                        AILimitComponent.botDistance = AILimitPlugin.terminalDistance.Value;
                    break;
                case "icebreaker":
                    if (activeLoc == "icebreaker")
                        AILimitComponent.botDistance = AILimitPlugin.icebreakerDistance.Value;
                    break;
            }
        }
    }
}
