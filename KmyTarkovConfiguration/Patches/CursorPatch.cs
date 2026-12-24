#if !UNITY_EDITOR

using System.Reflection;
using EFT;
using HarmonyLib;
using KmyTarkovConfiguration.Models;
using SPTushonka.Reflection.Patching;

namespace KmyTarkovConfiguration.Patches
{
    /// <summary>
    ///     Keeps the cursor free while the window is open
    /// </summary>
    /// <remarks>
    ///     The setters of <see cref="UnityEngine.Cursor" /> are inlined into the game code, a patch on them never runs.
    ///     This is the method <see cref="EFT.InputSystem.InputManager" /> calls every frame the cursor isn't as it wants
    /// </remarks>
    public class CursorPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(ClientApplicationInitOperation),
                nameof(ClientApplicationInitOperation.CursorVisibilityChangedHandler));
        }

        [PatchPrefix]
        private static bool PatchPrefix()
        {
            return EFTConfigurationModel.Instance is not { Unlock: true };
        }
    }
}

#endif
