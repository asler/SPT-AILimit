using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using HarmonyLib;
using SPT.Reflection.Patching;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace dvize.AILimit.Patches
{
    internal class BotPatch1 : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {

            return AccessTools.Method(typeof(BotWeaponSelector), nameof(BotWeaponSelector.OnWeaponTaken));
        }

        [PatchPrefix]
        static bool Prefix(BotWeaponSelector __instance, Result<IHandsController> x)
        {
            __instance.IsChanging = false;
            bool flag = false;
            if (x.Succeed && x.Value != null)
            {
                __instance._owner.WeaponManager.UpdateHandsController(x.Value, out flag);
            }
            if (__instance._owner.BotState != EBotState.Active)
            {
                if (__instance._owner.BotState != EBotState.PreActive)
                {
                    __instance._owner.AITaskManager.RegisterDelayedTask(__instance._owner, 0.5f, new Action(__instance.TakeMainWeapon));
                }
                return false;
            }
            if (!flag)
            {
                __instance._errorCounter++;
                if (__instance._errorCounter < 20)
                {
                    __instance._owner.AITaskManager.RegisterDelayedTask(__instance._owner, 0.5f, new Action(__instance.TakeMainWeapon));
                }
            }
            return false;
        }
    }
}
