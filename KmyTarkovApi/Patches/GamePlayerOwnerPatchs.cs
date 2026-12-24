using System.Collections.Generic;
using System.Reflection;
using EFT;
using HarmonyLib;
using KmyTarkovApi.Helpers;
using KmyTarkovReflection.Patching;

namespace KmyTarkovApi.Patches
{
    public class GamePlayerOwnerPatchs : ModulePatchs
    {
        protected override IEnumerable<MethodBase> GetTargetMethods()
        {
            //GamePlayerOwner.Init itself is empty on 5.0 and shares its code with every other empty method
            yield return typeof(EftGamePlayerOwner).GetMethod("Init", AccessTools.allDeclared);
            yield return typeof(HideoutPlayerOwner).GetMethod("Init", AccessTools.allDeclared);
        }

        [PatchPostfix]
        private static void PatchPostfix(GamePlayerOwner __instance)
        {
            PlayerHelper.GamePlayerOwnerData.Instance.GamePlayerOwner = __instance;
        }
    }
}
