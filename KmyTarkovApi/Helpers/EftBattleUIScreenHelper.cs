using System;
using EFT.UI;
using KmyTarkovReflection;

// ReSharper disable UnusedMember.Global
// ReSharper disable MemberCanBePrivate.Global
// ReSharper disable NotAccessedField.Global

namespace KmyTarkovApi.Helpers
{
    public class EftBattleUIScreenHelper
    {
        private static readonly Lazy<EftBattleUIScreenHelper> Lazy =
            new Lazy<EftBattleUIScreenHelper>(() => new EftBattleUIScreenHelper());

        public static EftBattleUIScreenHelper Instance => Lazy.Value;

        public EftBattleUIScreen EftBattleUIScreen { get; private set; }

        public AmmoCountPanel AmmoCountPanel => RefAmmoCountPanel.GetValue(EftBattleUIScreen);

        /// <summary>
        ///     Init Action, runs each time the screen opens
        /// </summary>
        public readonly RefHelper.HookRef Show;

        /// <summary>
        ///     The constructor is inlined on 5.0 and can't be hooked, this is <see cref="Show" />
        /// </summary>
        [Obsolete("Used Show")]
        public RefHelper.HookRef Constructor => Show;

        public readonly RefHelper.FieldRef<EftBattleUIScreen, AmmoCountPanel> RefAmmoCountPanel;

        private EftBattleUIScreenHelper()
        {
            var battleUIScreenBaseType = typeof(EftBattleUIScreen).BaseType;

            RefAmmoCountPanel =
                RefHelper.FieldRef<EftBattleUIScreen, AmmoCountPanel>.Create(battleUIScreenBaseType, "_ammoCountPanel");

            Show = RefHelper.HookRef.Create(battleUIScreenBaseType?.GetMethod("Show",
                new[] { typeof(EftBattleUIScreen.EftBattleUIScreenController) }));
        }

        [EFTHelperHook]
        private void Hook()
        {
            Show.Add(this, nameof(OnShow));
        }

        private static void OnShow(EftBattleUIScreen __instance)
        {
            //null for another screen, all screens with this base type share the method
            if (__instance != null)
            {
                Instance.EftBattleUIScreen = __instance;
            }
        }
    }
}
